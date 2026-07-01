using System;
using System;
using GamePlay.AnimationSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Effects;
using GamePlay.Items;
using Pools;
using TMPro;
using UnityEngine;

public class DiamondSpike : StatModifierItem<StatModifierDiamondSpikeData>
{
    [Header("Diamond Spike Settings")]
    //[SerializeField] protected BlockDebrisController _debrisController;
    [SerializeField] protected Item_Curency _diamondPiecePrefab;
    [SerializeField] protected Transform[] _diamondSpawnPositions; // Vị trí xuất hiện của mỗi diamond
    [SerializeField] protected Transform _diamondTargetPosition; // Điểm đến chung cho tất cả diamonds

    [Header("Armor Visual Settings")]
    [SerializeField] protected GameObject armorParent; // Object cha chứa các mảnh giáp
    [SerializeField] protected TextMeshPro armorText; // Text hiển thị số armor


    protected int _diamondsReleased;
    protected bool _hasArmor;
    protected bool _hasArmorBreaked;

    protected virtual void OnEnable()
    {
        GameEventBus.OnStartGamePlay += OnStartGamePlayHandler;
    }

    protected virtual void OnDisable()
    {
        GameEventBus.OnStartGamePlay -= OnStartGamePlayHandler;
    }

    protected virtual void OnStartGamePlayHandler()
    {
        ApplyWeaponScaledHp();
        ActiveSpawnPoint();
    }

    protected void ActiveSpawnPoint()
    {
        _diamondsReleased = 0;
        for (int i = 0; i < _diamondSpawnPositions.Length; i++)
        {
            if (_diamondSpawnPositions[i] != null)
            {
                _diamondSpawnPositions[i].gameObject.SetActive(true);
            }
        }
    }

    public override void Initialize()
    {
        base.Initialize();
    }

    protected virtual void ApplyWeaponScaledHp()
    {
        var era = ConfigHolder.Instance?.GetCurrentEraConfig();
        if (era == null || era.SpikeHpMultiplierConfig == null || era.CharacterList == null)
            return;

        int cardLevel = Mathf.Max(1, UICardBar.LastUnit0);
        var charData = era.CharacterList.GetCharacterByIdOrLevel(cardLevel);
        int weaponDamage = charData?.Damage ?? cardLevel;

        int scaledHp = Mathf.Max(1, Mathf.RoundToInt(weaponDamage * era.SpikeHpMultiplierConfig.HpMultiplier));

        foreach (var comp in Components)
        {
            if (comp.Value is HealthComponent healthComponent)
            {
                healthComponent.SetMaxHP(scaledHp);
                return;
            }
        }
    }

    protected override void HandleHealthChange(int current, int max)
    {
        // Validate dữ liệu
        if (_diamondSpawnPositions == null || _diamondSpawnPositions.Length == 0)
        {
            base.HandleHealthChange(current, max);
            return;
        }

        int totalDiamonds = _diamondSpawnPositions.Length;

        // FIX 1: Dùng float để tính threshold chính xác hơn, tránh lỗi làm tròn số nguyên
        float healthPerDiamond = (float)max / totalDiamonds;

        // FIX 2: Tính toán số lượng vật phẩm CẦN PHẢI RƠI tính đến thời điểm hiện tại
        // Logic: Tổng số - Số phần máu còn lại = Số phần đã vỡ
        // Mathf.CeilToInt: Ví dụ còn 2.1 phần máu -> Tính là còn 3 phần (chưa vỡ phần thứ 3)
        // Nếu current <= 0 -> Ceil(0) = 0 -> targetReleasedCount = totalDiamonds (Rơi hết)
        int currentSegmentsAlive = Mathf.CeilToInt(current / healthPerDiamond);
        int targetReleasedCount = totalDiamonds - currentSegmentsAlive;

        // Clamp để đảm bảo không vượt quá giới hạn
        targetReleasedCount = Mathf.Clamp(targetReleasedCount, 0, totalDiamonds);

        // FIX 3: Dùng vòng lặp WHILE để "đuổi kịp" số lượng cần rơi
        // Ví dụ: Đã rơi 1, giờ cần rơi 3 -> Vòng lặp chạy 2 lần cho index 1 và 2
        while (_diamondsReleased < targetReleasedCount)
        {
            if (_diamondsReleased < _diamondSpawnPositions.Length)
            {
                ReleaseDiamond(_diamondsReleased);
            }

            _diamondsReleased++;
        }

        // Kiểm tra nếu DiamondSpike bị phá hủy hoàn toàn (HP <= 0)
        if (current <= 0)
        {
            this.Despawn();
        }

        // Logic Armor cũ của bạn (nếu cần)
        // UpdateArmor(false);

        base.HandleHealthChange(current, max);
    }

    /// <summary>
    /// Trả về giá trị GemGainPerPiece cho mỗi item drop.
    /// Base value từ Data.GemGainPerPierce cộng thêm DiamondOreCapacity từ Reborn snapshot.
    /// Subclass có thể override để thay đổi giá trị (vd: CashSpike dùng income points).
    /// </summary>
    protected virtual int GetGemGainPerPiece()
    {
        var reborn = CardSystem.BuffSystems.IngameBuffEffectSystem.GetCombatRebornUpgradeSnapshot();
        int totalPieces = Mathf.Max(1, _diamondSpawnPositions?.Length ?? 1);
        // DiamondOreCapacity = total gem value across all pieces in this spike.
        // When upgraded, it overrides the base per-piece data value.
        if (reborn != null && reborn.DiamondOreCapacity > 0)
            return Mathf.Max(0, Mathf.RoundToInt(reborn.DiamondOreCapacity)) / totalPieces;
        return Data?.GemGainPerPierce ?? 0;
    }

    /// <summary>
    /// Tính số lượng item cần rơi tại thời điểm current HP.
    /// Subclass có thể override để thay đổi cách chia đoạn HP (vd: 2 stacks per break).
    /// </summary>
    protected virtual int ComputeTargetReleasedCount(int current, int max, int totalDiamonds)
    {
        float healthPerDiamond = (float)max / totalDiamonds;
        int currentSegmentsAlive = Mathf.CeilToInt(current / healthPerDiamond);
        return Mathf.Clamp(totalDiamonds - currentSegmentsAlive, 0, totalDiamonds);
    }



    /// <summary>
    /// Hiện ra 1 viên diamond tại vị trí spawn và cho bay đến vị trí target chung
    /// </summary>
    protected void ReleaseDiamond(int diamondIndex)
    {
        // Validate prefab và spawn positions
        if (_diamondPiecePrefab == null)
        {
            Debug.LogWarning("DiamondSpike: Missing diamond prefab!");
            return;
        }

        if (_diamondSpawnPositions == null || _diamondSpawnPositions.Length == 0)
        {
            Debug.LogWarning("DiamondSpike: Missing diamond spawn positions!");
            return;
        }

        // Lấy vị trí spawn
        if (diamondIndex < 0 || diamondIndex >= _diamondSpawnPositions.Length)
        {
            Debug.LogWarning($"DiamondSpike: Diamond index {diamondIndex} out of range!");
            return;
        }

        Transform spawnTransform = _diamondSpawnPositions[diamondIndex];
        if (spawnTransform == null)
        {
            Debug.LogWarning($"DiamondSpike: Spawn position at index {diamondIndex} is null!");
            return;
        }

        spawnTransform.gameObject.SetActive(false);

        // Lấy vị trí target (nếu không có thì dùng vị trí của DiamondSpike làm mặc định)
        Vector3 targetPosition = _diamondTargetPosition != null
            ? _diamondTargetPosition.position
            : transform.position + Vector3.up * 5f; // Mặc định bay lên cao 5 đơn vị

        // Spawn diamond piece tại vị trí spawn (sử dụng PoolManager)
        Vector3 startPosition = spawnTransform.position;
        Item_Curency diamond = Pools.PoolSystem.Spawn(_diamondPiecePrefab, startPosition, Quaternion.identity);
        if (diamond != null)
        {
            diamond.GemGainPerPiece = GetGemGainPerPiece();
            diamond.Active(startPosition, targetPosition);
        }
    }


    // Lưu ý: Cần đảm bảo biến _diamondsReleased được reset về 0 khi Object được Spawn hoặc Enable lại
    public override void OnSpawn() // Hoặc OnEnable / Initialize
    {
        base.OnSpawn();
        _diamondsReleased = 0;

        // Reset HP về maxHp để tránh stale currentHp từ lần dùng trước (pool reuse)
        if ((ActiveFlags & CapabilityFlags.Heal) != 0) Pack.Healable.Initialize();

        // Reset lại các vị trí spawn (SetActive true) nếu cần thiết để tái sử dụng
        if (_diamondSpawnPositions != null)
        {
            foreach (var pos in _diamondSpawnPositions)
            {
                if (pos != null) pos.gameObject.SetActive(true);
            }
        }
    }

    protected void UpdateArmor(bool isInitialize)
    {
        // 2. Logic hiển thị ban đầu
        if (Data.Armor > 0)
        {
            if (isInitialize)
            {
                _hasArmor = true;
                _hasArmorBreaked = false;

                if (armorParent != null && !armorParent.activeInHierarchy) ShowArmor();
            }

            if (armorText != null) armorText.text = Data.Armor.ToString();
        }
        else
        {
            if (isInitialize)
            {
                _hasArmor = false;
                _hasArmorBreaked = true;

                if (armorParent != null && armorParent.activeInHierarchy) HideArmor();
            }
            else if (_hasArmor)
            {
                if (!_hasArmorBreaked)
                {
                    _hasArmorBreaked = true;

                    if (armorText != null) armorText.text = null;

                    Pack.Animator.PlayAnimation(AnimationType.Break, waitForAction: 0.3f, onComplete: DissolveArmor);
                }
            }
        }
    }

    #region Armor

    protected void ShowArmor()
    {
        armorParent.SetActive(true);
    }

    protected void HideArmor()
    {
        try
        {
            armorParent.SetActive(false);
        }
        catch (Exception e) { }
    }

    protected void DissolveArmor()
    {
        Pack.Effector.PlayEffect(EffectType.Break, waitForAction: 0.5f, onComplete: HideArmor);
    }

    #endregion


}

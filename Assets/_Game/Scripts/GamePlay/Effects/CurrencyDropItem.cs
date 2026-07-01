using System;
using System.Collections.Generic;
using GamePlay.Entities;
using GamePlay.Items;
using UnityEngine;
using Random = UnityEngine.Random;

public class CurrencyDropItem : ItemUnit
{
    private static readonly List<CurrencyDropItem> s_activeDrops = new List<CurrencyDropItem>(128);
    public CurrencyType Type;
using System;
using System.Collections.Generic;
using GamePlay.Entities;
using GamePlay.Items;
using UnityEngine;
using Random = UnityEngine.Random;

public class CurrencyDropItem : ItemUnit
{
    private static readonly List<CurrencyDropItem> s_activeDrops = new List<CurrencyDropItem>(128);
    public CurrencyType Type;
    public float Amount;

    [Header("Playable Settings")]
    [Tooltip("Nếu true: chạm đất sẽ tự claim và despawn.")]
    [SerializeField] private bool autoClaimOnGround = true;

    [Tooltip("Giữ nguyên Amount hoặc random thêm (playable dễ tùy biến).")]
    [SerializeField] private Vector2 randomBonusRange = Vector2.zero;
    
    [Tooltip("Thời gian delay (giây) trước khi claim (bay lên panel) sau khi chạm đất.")]
    [SerializeField] private float claimDelayOnGround = 0.5f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip claimClip; // [FIX] Direct reference for Luna
    [SerializeField] private AudioClipName claimSfx;
    [SerializeField] private AudioSource ownAudioSource;

    // [FIX] Cache loaded clip for Luna (Resources.Load can be slow/fail on repeated calls)
    private static AudioClip _cachedMoneyClip;

    // Physics
    private Vector3 _initialVelocity;
    private float _gravity = 20f;
    [SerializeField] private float groundY = 0f;

    private bool _isSimulating;
    private bool _registeredForTick;
    private Vector3 _simVelocity;
    private Vector3 _simPosition;

    public bool canClaim;

    /// <summary>
    /// Hook cho playable: bên ngoài có thể nghe để update UI fake, counter, v.v.
    /// (Không phụ thuộc DataManager/Reward/GameplayManager)
    /// </summary>
    public static event Action<CurrencyType, int> OnClaimed;

    public override void Initialize()
    {
        base.Initialize();
        canClaim = true;
    }

    public static void TickActiveDrops(float dt)
    {
        if (s_activeDrops.Count == 0) return;

        for (int i = s_activeDrops.Count - 1; i >= 0; i--)
        {

    private void OnDisable()
    {
        StopSimulation();
    }

    private void OnDestroy()
    {
        StopSimulation();
    }

    private void RegisterActiveDrop()
    {
        if (_registeredForTick) return;
        _registeredForTick = true;
        s_activeDrops.Add(this);
    }

    private static void RemoveAtSwapBack(int index)
    {
        int last = s_activeDrops.Count - 1;
        if (index < 0 || index > last) return;
        s_activeDrops[index] = s_activeDrops[last];
        s_activeDrops.RemoveAt(last);
    }

    public static void ClearActiveDrops()
    {
        s_activeDrops.Clear();
        s_activeDrops.TrimExcess();
    }
}

[Serializable]
public enum CurrencyType
{
    Gold = 1,
    Cash = 3,
    Gem = 5,
    Diamond = 7
}

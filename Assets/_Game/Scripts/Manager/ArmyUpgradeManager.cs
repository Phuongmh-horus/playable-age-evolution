using System;
using UnityEngine;
using PlayerArmy;

public class ArmyUpgradeManager : MonoBehaviour
{
    public static ArmyUpgradeManager Instance { get; private set; }

    [SerializeField] private CharacterVisualConfigSO characterVisualConfig;
    [SerializeField] private WeaponVisualConfigSO weaponVisualConfig;
    
    [SerializeField] private int startLevelIndex = 0;
    
    private int _currentLevelIndex;
    public int CurrentLevel => _currentLevelIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _currentLevelIndex = startLevelIndex;
    }

    public void UpgradeLevel()
    {
        _currentLevelIndex++;
        
        // Cập nhật Asset cho PlayerArmy
        var armySystem = FindObjectOfType<PlayerArmySystem>();
        if (armySystem != null)
        {
            var charVisual = GetCurrentCharacterVisual();
            var weaponVisual = GetCurrentWeaponVisual();
            
            // Hàm này sẽ được định nghĩa trong PlayerArmySystem
            armySystem.ApplyLevelUpgrade(_currentLevelIndex, charVisual, weaponVisual);
        }
    }

    public CharacterVisualConfigSO.CharacterVisualEntry GetCurrentCharacterVisual()
    {
        if (characterVisualConfig == null) return null;
        return characterVisualConfig.GetEntry(_currentLevelIndex);
    }

    public WeaponVisualConfigSO.WeaponVisualEntry GetCurrentWeaponVisual()
    {
        if (weaponVisualConfig == null) return null;
        return weaponVisualConfig.GetEntry(_currentLevelIndex);
    }
}

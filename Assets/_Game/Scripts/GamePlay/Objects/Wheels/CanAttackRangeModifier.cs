using UnityEngine;

public class CanAttackRangeModifier : MonoBehaviour
{
    [SerializeField] private WheelVariable wheelVariable;
    [SerializeField] private Vector2 bonusConfig;

    public void ApplyBonus()
    {
        int bonusPoint = Mathf.Max(0, Mathf.RoundToInt(bonusConfig.x + bonusConfig.y));
        if (bonusPoint <= 0)
        {
            return;
        }

        if (GameplayManager.Instance != null && GameplayManager.Instance.gamePlayVariable != null)
        {
            GameplayManager.Instance.gamePlayVariable.ChangeFireRangeVariable(bonusPoint);
            GameplayManager.Instance.ActiveArmy?.ApplyFireRangeModifier(bonusPoint);
        }
    }
}

using System;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.HealthSystems
{
	public class HealthComponent : MonoBehaviour, IComponent, IHealable
	{
		[SerializeField]
		private int maxHealth = 10;

		[SerializeField]
		private int currentHealth = 10;

		[SerializeField]
		private bool isImmortal = false;

		public int MaxHealth => maxHealth;

		public int CurrentHealth => currentHealth;

		public bool IsDead => currentHealth <= 0;

		public bool IsImmortal => isImmortal;

		public Transform Transform => base.transform;

		public bool IsEnabled => base.isActiveAndEnabled;

		public event Action<int> OnTakeDamaged;

		public event Action OnDead;

		public event Action<int, int> OnHealthChanged;

		public event Action<int, int> OnHealthChange;

		public void Initialize()
		{
			maxHealth = Mathf.Max(1, maxHealth);
			currentHealth = Mathf.Clamp(currentHealth, isImmortal ? 1 : 0, maxHealth);
			NotifyHealthChanged();
		}

		public void OnUpdate(float dt)
		{
		}

		public void Dispose()
		{
		}

		public void TakeDamage(IAttacker source)
		{
			if (source != null)
			{
				TakeDamage(source.Damage);
			}
		}

		public int GetCurrentHealth()
		{
			return currentHealth;
		}

		public int GetMaxHealth()
		{
			return maxHealth;
		}

		public void SetMaxHealth(int value, bool refill = true)
		{
			maxHealth = Mathf.Max(1, value);
			if (refill)
			{
				currentHealth = maxHealth;
			}
			else
			{
				currentHealth = Mathf.Clamp(currentHealth, isImmortal ? 1 : 0, maxHealth);
			}
			NotifyHealthChanged();
		}

		public void SetHealth(int value)
		{
			int minValue = (isImmortal ? 1 : 0);
			int newValue = Mathf.Clamp(value, minValue, maxHealth);
			if (newValue != currentHealth)
			{
				currentHealth = newValue;
				NotifyHealthChanged();
				if (currentHealth <= 0 && !isImmortal)
				{
					this.OnDead?.Invoke();
				}
			}
		}

		public void Heal(int amount)
		{
			if (amount > 0 && !IsDead)
			{
				SetHealth(currentHealth + amount);
			}
		}

		public void TakeDamage(int amount)
		{
			if (amount <= 0 || IsDead)
			{
				return;
			}
			this.OnTakeDamaged?.Invoke(amount);
			if (!isImmortal)
			{
				currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
				NotifyHealthChanged();
				if (currentHealth <= 0)
				{
					this.OnDead?.Invoke();
				}
			}
		}

		public void SetImmortal(bool value, bool clampCurrent = true)
		{
			if (isImmortal != value)
			{
				isImmortal = value;
				if (clampCurrent)
				{
					currentHealth = Mathf.Clamp(currentHealth, isImmortal ? 1 : 0, maxHealth);
					NotifyHealthChanged();
				}
			}
		}

		private void NotifyHealthChanged()
		{
			this.OnHealthChanged?.Invoke(currentHealth, maxHealth);
			this.OnHealthChange?.Invoke(currentHealth, maxHealth);
		}
	}
}

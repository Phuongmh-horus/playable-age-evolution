using System;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public class JumpComponent : BaseComponent, IJumper, IComponent
	{
		[Header("Jump Config (Active Check)")]
		[SerializeField]
		protected EntityType jumpTarget;

		[SerializeField]
		[Tooltip("Auto-calculated from EntityType")]
		protected uint targetMask;

		public uint TargetMask => targetMask;

		public event Action<IHitable> OnJumperComplete = delegate
		{
		};

		public override void Initialize()
		{
			base.Initialize();
			this.OnJumperComplete = delegate
			{
			};
		}

		public override void Dispose()
		{
			base.Dispose();
			this.OnJumperComplete = null;
		}

		public void OnJumpSucceed(IHitable target)
		{
			this.OnJumperComplete?.Invoke(target);
		}

		private uint GetTarget()
		{
			uint mask = 0u;
			int targetVal = (int)jumpTarget;
			if (targetVal <= 0 || targetVal >= 32)
			{
				return 0u;
			}
			return mask | (uint)(1 << targetVal);
		}
	}
}

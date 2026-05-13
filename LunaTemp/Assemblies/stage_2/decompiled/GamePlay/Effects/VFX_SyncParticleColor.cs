using UnityEngine;

namespace GamePlay.Effects
{
	public class VFX_SyncParticleColor : MonoBehaviour
	{
		[Header("Target Particles")]
		[SerializeField]
		private ParticleSystem[] particles;

		[Header("Shader Settings")]
		[Tooltip("Tên biến màu của Particle đích (Legacy/Mobile thường là _TintColor, Standard là _Color)")]
		[SerializeField]
		protected string targetPropertyName = "_Color";

		private ParticleSystemRenderer[] _cachedRenderers;

		private ParticleSystem[] _cachedParticles;

		private MaterialPropertyBlock _propBlock;

		private void Awake()
		{
			_propBlock = new MaterialPropertyBlock();
			if (particles != null)
			{
				_cachedRenderers = new ParticleSystemRenderer[particles.Length];
				_cachedParticles = new ParticleSystem[particles.Length];
				for (int j = 0; j < particles.Length; j++)
				{
					ParticleSystem ps2 = particles[j];
					if (!(ps2 == null))
					{
						_cachedParticles[j] = ps2;
						_cachedRenderers[j] = ps2.GetComponent<ParticleSystemRenderer>();
					}
				}
			}
			else
			{
				ParticleSystem[] ps = (_cachedParticles = GetComponentsInChildren<ParticleSystem>(true));
				_cachedRenderers = new ParticleSystemRenderer[ps.Length];
				for (int i = 0; i < ps.Length; i++)
				{
					_cachedRenderers[i] = ps[i].GetComponent<ParticleSystemRenderer>();
				}
			}
		}

		public void SyncColorFrom(Renderer sourceMesh)
		{
			if (sourceMesh == null || _cachedRenderers == null || _cachedRenderers.Length == 0)
			{
				return;
			}
			Material sourceMat = sourceMesh.sharedMaterial;
			if (sourceMat == null)
			{
				return;
			}
			Color targetColor = Color.white;
			if (sourceMat.HasProperty(targetPropertyName))
			{
				targetColor = sourceMat.GetColor(targetPropertyName);
			}
			else if (sourceMat.HasProperty("_BaseColor"))
			{
				targetColor = sourceMat.GetColor("_BaseColor");
			}
			else if (sourceMat.HasProperty("_Color"))
			{
				targetColor = sourceMat.GetColor("_Color");
			}
			_propBlock.Clear();
			_propBlock.SetColor(targetPropertyName, targetColor);
			if (targetPropertyName != "_BaseColor")
			{
				_propBlock.SetColor("_BaseColor", targetColor);
			}
			if (targetPropertyName != "_TintColor")
			{
				_propBlock.SetColor("_TintColor", targetColor);
			}
			if (targetPropertyName != "_Color")
			{
				_propBlock.SetColor("_Color", targetColor);
			}
			int count = _cachedRenderers.Length;
			for (int i = 0; i < count; i++)
			{
				ParticleSystemRenderer renderer = _cachedRenderers[i];
				if (!(renderer == null))
				{
					renderer.SetPropertyBlock(_propBlock);
					ParticleSystem ps = null;
					if (_cachedParticles != null && i < _cachedParticles.Length)
					{
						ps = _cachedParticles[i];
					}
					if (ps != null)
					{
						ParticleSystem.MainModule main = ps.main;
						main.startColor = targetColor;
					}
				}
			}
		}
	}
}

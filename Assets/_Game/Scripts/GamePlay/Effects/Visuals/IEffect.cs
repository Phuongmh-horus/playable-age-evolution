using UnityEngine;

namespace GamePlay.ComponentSystems
{
    public interface IEffect
    {
        void Initialize(Transform ownerTransform);
        void Dispose();

        void Apply();
        void Cancel();
    }
}

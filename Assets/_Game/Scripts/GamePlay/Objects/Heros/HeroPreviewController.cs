using System;
using System.Collections.Generic;
using GamePlay.AnimationSystems;
using DG.Tweening;
using UnityEngine;

namespace GamePlay.Heros
{
    /// <summary>
    /// Class gắn vào Hero Prefab để quản lý việc hiển thị model trong Shop/UI Preview.
    /// Cho phép chơi animation, tự động xoay và các hiệu ứng tương tác.
    /// </summary>
    public class HeroPreviewController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Animator của hero")]
        [SerializeField] private Animator animator;
        [SerializeField] private List<Animator> subAnimators;

        [Tooltip("Root của model để thực hiện các hiệu ứng xoay, scale")]
        [SerializeField] private Transform modelRoot;

        [Header("Auto Rotation")]
        [Tooltip("Tốc độ xoay tự động (độ/giây)")]
        [SerializeField] private float rotationSpeed = 30f;

        [Tooltip("Có tự động xoay khi start không")]
        [SerializeField] private bool rotateOnStart = false;

        public Vector3 basePosition;
        private void Awake()
        {
            // Auto find components if not assigned
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (modelRoot == null) modelRoot = transform;
            basePosition = modelRoot.position;
        }

        private void OnDisable()
        {
            if (modelRoot)
            {
                modelRoot.DOKill();
                modelRoot.localPosition = Vector3.zero;
            }
        }

        private void OnDestroy()
        {
            if (modelRoot)
            {
                modelRoot.DOKill();
            }
        }

        /// <summary>
        /// Chơi animation theo AnimationType.
        /// Giả định Animator Controller có các Trigger trùng tên với enum AnimationType.
        /// </summary>
        public void PlayAnimation(AnimationType animationType)
        {
            if (animator == null) return;

            // Reset trigger để tránh bị queue animation
            animator.ResetTrigger(animationType.ToString());
            animator.SetTrigger(animationType.ToString());
            foreach (var anim in subAnimators)
            {
                anim.ResetTrigger(animationType.ToString());
                anim.SetTrigger(animationType.ToString());
            }
        }

        /// <summary>
        /// Hiệu ứng khi người dùng chọn hero hoặc click vào hero trong shop.
        /// Kết hợp animation Attack/Jump và hiệu ứng Scale bounce.
        /// </summary>
        public void PlayInteractionEffect()
        {
            // 1. Chơi animation tương tác (ví dụ: Attack hoặc Jump)
            PlayAnimation(AnimationType.Attack);

            // 2. Hiệu ứng Scale Bounce sử dụng DOTween
            if (modelRoot != null)
            {
                modelRoot.DOKill(true); // Complete any existing tween on modelRoot
                modelRoot.DOScale(Vector3.one * 1.15f, 0.2f)
                    .SetEase(Ease.OutQuad)
                    .SetLoops(2, LoopType.Yoyo);
            }
        }

    }
}

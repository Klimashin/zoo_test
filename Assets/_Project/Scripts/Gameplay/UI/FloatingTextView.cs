using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.Gameplay.UI
{
    public class FloatingTextView : MonoBehaviour
    {
        [SerializeField] private TMP_Text textLabel;
        [SerializeField] private float moveUpDistance = 1.5f;

        private Action<FloatingTextView> _onCompleted;

        private Sequence _sequence;

        public void Show(
            string text,
            Vector3 worldPosition,
            Color color,
            float duration,
            Camera targetCamera,
            Action<FloatingTextView> onCompleted)
        {
            _onCompleted = onCompleted;

            transform.position = worldPosition;

            textLabel.text = text;
            textLabel.color = color;

            var cameraForward = targetCamera.transform.forward;
            transform.rotation = Quaternion.LookRotation(cameraForward);

            PlayAnimation(duration);
        }

        public void OnRelease()
        {
            if (_sequence != null)
            {
                _sequence.Kill();
                _sequence = null;
            }

            _onCompleted = null;
        }

        private void PlayAnimation(float duration)
        {
            var targetPos = transform.position + Vector3.up * moveUpDistance;

            _sequence = DOTween.Sequence();
            _sequence.Join(transform.DOMove(targetPos, duration));
            _sequence.Join(textLabel.DOFade(0f, duration));
            _sequence.OnComplete(() => { _onCompleted?.Invoke(this); });
        }
    }
}

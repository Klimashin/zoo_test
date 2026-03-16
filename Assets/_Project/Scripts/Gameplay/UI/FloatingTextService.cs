using System;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace _Project.Scripts.Gameplay.UI
{
    public class FloatingTextService : IDisposable
    {
        private readonly FloatingTextView _prefab;
        private readonly Transform _floatingTextRoot;
        private readonly Camera _mainCamera;
        private readonly ObjectPool<FloatingTextView> _pool;

        public FloatingTextService(FloatingTextView prefab, Transform floatingTextRoot, Camera mainCamera)
        {
            _prefab = prefab;
            _floatingTextRoot = floatingTextRoot;
            _mainCamera = mainCamera;

            _pool = new ObjectPool<FloatingTextView>(
                CreatePooledItem,
                view => view.gameObject.SetActive(true),
                view =>
                {
                    view.OnRelease();
                    view.gameObject.SetActive(false);
                },
                view => Object.Destroy(view.gameObject));
        }

        public void Show(string text, Vector3 worldPosition, Color color, float duration = 1f)
        {
            var view = _pool.Get();
            view.Show(text, worldPosition, color, duration, _mainCamera, OnCompleted);
        }

        public void ShowTasty(Vector3 worldPosition)
        {
            Show("Tasty!", worldPosition + Vector3.up * 1.2f, Color.white, 1.5f);
        }

        private FloatingTextView CreatePooledItem()
        {
            var instance = Object.Instantiate(_prefab, _floatingTextRoot);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private void OnCompleted(FloatingTextView view)
        {
            _pool.Release(view);
        }

        public void Dispose()
        {
            _pool?.Dispose();
        }
    }
}
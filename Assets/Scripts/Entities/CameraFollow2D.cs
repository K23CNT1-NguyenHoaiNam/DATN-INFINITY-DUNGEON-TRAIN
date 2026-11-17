using UnityEngine;

namespace InfiniteDungeon.Entities
{
    public class CameraFollow2D : MonoBehaviour
    {
        public static CameraFollow2D Instance { get; private set; }

        public Transform target;
        public float smoothSpeed = 8f;
        public Vector2 minBounds = new Vector2(0f, -20f);
        public Vector2 maxBounds = new Vector2(0f, 20f);

        private float _shakeTimer = 0f;
        private float _shakeMagnitude = 0f;
        private Coroutine _hitStopRoutine;

        private void Awake()
        {
            Instance = this;
        }

        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            minBounds = new Vector2(minX, minY);
            maxBounds = new Vector2(maxX, maxY);
        }

        /// <summary>
        /// Tạo hiệu ứng rung lắc màn hình (Screen Shake)
        /// </summary>
        public void Shake(float duration, float magnitude)
        {
            _shakeTimer = duration;
            _shakeMagnitude = magnitude;
        }

        /// <summary>
        /// Hiệu ứng khựng đòn đánh (Hit Stop / Micro-pause) tạo sức nặng cho đòn chém
        /// </summary>
        public void HitStop(float duration = 0.04f)
        {
            if (_hitStopRoutine != null) StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopRoutine(duration));
        }

        private System.Collections.IEnumerator HitStopRoutine(float duration)
        {
            float prevScale = Time.timeScale;
            Time.timeScale = 0.04f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = prevScale > 0f ? prevScale : 1.0f;
            _hitStopRoutine = null;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                var player = PlayerController2D.Instance;
                if (player != null) target = player.transform;
                return;
            }

            Vector3 desiredPosition = new Vector3(
                Mathf.Clamp(target.position.x, minBounds.x, maxBounds.x),
                Mathf.Clamp(target.position.y, minBounds.y, maxBounds.y),
                -10f
            );

            // Xử lý rung camera
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                Vector3 shakeOffset = (Vector3)Random.insideUnitCircle * _shakeMagnitude;
                desiredPosition += shakeOffset;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.unscaledDeltaTime);
        }
    }
}

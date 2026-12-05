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
        private bool _isHitStopping = false;

        private void Awake()
        {
            Instance = this;
            Core.GameSettingsManager.EnsureInitialized();
            smoothSpeed = 8f * Core.GameSettingsManager.CameraSmoothFactor;
            if (GetComponent<AudioListener>() == null && FindObjectOfType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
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
            if (!Core.GameSettingsManager.CameraShakeEnabled) return;
            _shakeTimer = duration;
            _shakeMagnitude = magnitude;
        }

        /// <summary>
        /// Hiệu ứng khựng đòn đánh (Hit Stop / Micro-pause) tạo sức nặng cho đòn chém.
        /// Chống lỗi xếp chồng coroutine làm kẹt Time.timeScale ở mức làm chậm.
        /// </summary>
        public void HitStop(float duration = 0.04f)
        {
            if (!Core.GameSettingsManager.HitStopEnabled) return;
            if (_isHitStopping) return; // Đang khựng hình thì không kích hoạt lại
            if (_hitStopRoutine != null) StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopRoutine(duration));
        }

        private System.Collections.IEnumerator HitStopRoutine(float duration)
        {
            _isHitStopping = true;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(duration);

            // Kiểm tra xem có menu hoặc túi đồ nào đang mở không
            bool isModalOpen = (UI.PauseUI.Instance != null && UI.PauseUI.Instance.IsOpen) ||
                               (UI.SettingsUI.Instance != null && UI.SettingsUI.Instance.IsOpen) ||
                               (UI.InventoryUI.Instance != null && UI.InventoryUI.Instance.IsOpen) ||
                               (UI.LevelUpUI.Instance != null && UI.LevelUpUI.Instance.IsOpen) ||
                               (UI.GameOverUI.Instance != null && UI.GameOverUI.Instance.IsOpen) ||
                               (UI.MainMenuUI.Instance != null && UI.MainMenuUI.Instance.IsOpen);

            Time.timeScale = isModalOpen ? 0f : 1.0f;
            _isHitStopping = false;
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

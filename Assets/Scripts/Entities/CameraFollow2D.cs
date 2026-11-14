using UnityEngine;

namespace InfiniteDungeon.Entities
{
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public float smoothSpeed = 8f;
        public Vector2 minBounds = new Vector2(0f, -20f);
        public Vector2 maxBounds = new Vector2(0f, 20f);

        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            minBounds = new Vector2(minX, minY);
            maxBounds = new Vector2(maxX, maxY);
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

            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.unscaledDeltaTime);
        }
    }
}

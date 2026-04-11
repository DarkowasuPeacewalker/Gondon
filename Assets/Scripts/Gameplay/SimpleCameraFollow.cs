using UnityEngine;

namespace PrimitiveKnight.Gameplay
{
    public class SimpleCameraFollow : MonoBehaviour
    {
        [SerializeField] private float smoothTime = 0.15f;
        [SerializeField] private Vector3 offset = new(2f, 1f, -10f);

        private Transform _target;
        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (_target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _target = player.transform;
                }
                return;
            }

            var desired = _target.position + offset;
            desired.z = -10f;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);
        }
    }
}

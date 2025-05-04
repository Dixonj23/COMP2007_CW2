using UnityEngine;

namespace MimicSpace
{
    /// <summary>
    /// Handles movement either via player input or by following a target automatically.
    /// Optionally maintains height above ground or flies freely.
    /// </summary>
    public class Movement : MonoBehaviour
    {
        [Header("Mode")]
        [Tooltip("If true, the object will follow the target automatically. If false, it uses manual input.")]
        public bool followTarget = false;

        [Tooltip("If true, the object will not stay at a fixed height above ground (can fly).")]
        public bool allowFlying = false;

        [Header("Follow Settings")]
        [Tooltip("The object this mimic will follow (e.g. the Player)")]
        public Transform target;

        [Header("Controls")]
        [Tooltip("Body Height from ground")]
        [Range(0.5f, 5f)]
        public float height = 0.8f;

        public float speed = 5f;
        public float velocityLerpCoef = 4f;

        private Vector3 velocity = Vector3.zero;
        private Mimic myMimic;

        private void Start()
        {
            myMimic = GetComponent<Mimic>();

            if (followTarget && target == null)
                Debug.LogWarning("Follow mode is enabled, but no target is assigned.");
        }

        private void Update()
        {
            // Choose movement direction
            Vector3 desiredVelocity = Vector3.zero;

            if (followTarget && target != null)
            {
                Vector3 directionToTarget = (target.position - transform.position);
                directionToTarget.y = 0f; // Ignore vertical difference unless flying
                desiredVelocity = directionToTarget.normalized * speed;
            }
            else
            {
                Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;
                desiredVelocity = inputDir * speed;
            }

            // Smooth velocity
            velocity = Vector3.Lerp(velocity, desiredVelocity, velocityLerpCoef * Time.deltaTime);

            // Update mimic's velocity
            myMimic.velocity = velocity;

            // Move object
            transform.position += velocity * Time.deltaTime;

            // Handle grounded or flying mode
            if (!allowFlying)
            {
                RaycastHit hit;
                Vector3 destHeight = transform.position;
                if (Physics.Raycast(transform.position + Vector3.up * 5f, Vector3.down, out hit))
                {
                    destHeight = new Vector3(transform.position.x, hit.point.y + height, transform.position.z);
                }

                transform.position = Vector3.Lerp(transform.position, destHeight, velocityLerpCoef * Time.deltaTime);
            }
        }
    }
}

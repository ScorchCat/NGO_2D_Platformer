using UnityEngine;

namespace ScorchSoft
{
    public class PlayerGraphicSmoother : MonoBehaviour
    {
        [SerializeField] private Transform targetTransform;
        [SerializeField] private float smoothingSpeed = 1.0f;     // 1 = reach target in 1 tick
        [SerializeField] private float snapThreshold = 0.05f;
        [SerializeField] private bool isSmoothingEnabled = true;

        public void Initialize(Transform target, bool enableSmoothing)
        {
            targetTransform = target;
            isSmoothingEnabled = enableSmoothing;
        }

        public void TickSmoothing()
        {
            if (!isSmoothingEnabled || targetTransform == null) return;

            Vector3 targetPos = targetTransform.position;
            float distance = Vector3.Distance(transform.position, targetPos);

            if (distance > snapThreshold)
            {
                transform.position = Vector3.Lerp(
                    transform.position,
                    targetPos,
                    smoothingSpeed
                );
            }
            else
            {
                transform.position = targetPos;
            }
        }
    }
}
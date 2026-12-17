
using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [Header("Camera Knockback")]
    [SerializeField] private float knockbackAngle = 5f;
    [SerializeField] private float knockbackSpeed = 12f;
    [SerializeField] private float recoverySpeed = 5f;

    [Header("References")]
    [SerializeField] private Transform player;

    private Vector3 currentRotation;
    private Vector3 targetRotation;

    private void LateUpdate()
    {
        currentRotation = Vector3.Lerp(currentRotation, targetRotation, knockbackSpeed * Time.deltaTime);

        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, recoverySpeed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(currentRotation);
    }

    public void ApplyKnockback(Vector3 direction)
    {
        direction.y = 0f;
        direction.Normalize();

        Vector3 localDirection = player.InverseTransformDirection(direction);

        targetRotation = new Vector3(-knockbackAngle, -localDirection.x * knockbackAngle * 0.5f, -localDirection.x * knockbackAngle);
    }

   //public void ResetEffects()
   //{
   //    currentRotation = Vector3.zero;
   //    targetRotation = Vector3.zero;
   //
   //    transform.localRotation = Quaternion.identity;
   //}
}

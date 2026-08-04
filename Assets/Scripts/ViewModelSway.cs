using UnityEngine;

public class ViewModelSway : MonoBehaviour
{
    [Header("Referans")]
    [Tooltip("Fare ile d�nd���n ana obje (PlayerCameraRoot)")]
    public Transform cameraPivot;

    [Header("A��rl�k Hissiyat�")]
    public float swaySpeed = 15f;

    private void LateUpdate()
    {
        if (cameraPivot == null) return;

        transform.position = cameraPivot.position;

      
        transform.rotation = Quaternion.Slerp(transform.rotation, cameraPivot.rotation, Time.deltaTime * swaySpeed);
    }
}
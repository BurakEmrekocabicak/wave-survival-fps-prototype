using UnityEngine;

public class ViewModelSway : MonoBehaviour
{
    [Header("Referans")]
    [Tooltip("Fare ile döndüðün ana obje (PlayerCameraRoot)")]
    public Transform cameraPivot;

    [Header("Aðýrlýk Hissiyatý")]
    public float swaySpeed = 15f;

    private void LateUpdate()
    {
        if (cameraPivot == null) return;

        // Pozisyonu kamerayla eþitle
        transform.position = cameraPivot.position;

        // Rotasyonu yumuþak bir þekilde (gecikmeli) takip et
        transform.rotation = Quaternion.Slerp(transform.rotation, cameraPivot.rotation, Time.deltaTime * swaySpeed);
    }
}
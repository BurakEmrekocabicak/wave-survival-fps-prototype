using UnityEngine;

public class ZeminPlakasi : MonoBehaviour
{
    public bool doluMu = false;
    public Vector3 TuzakKurulmaNoktasi()
    {
        Collider col = GetComponent<Collider>();
        return new Vector3(transform.position.x, col.bounds.max.y, transform.position.z);
    }
}
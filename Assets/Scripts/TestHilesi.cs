using UnityEngine;

public class TestHilesi : MonoBehaviour
{
    [Header("Test Edilecek Tuzak")]
    public TrapSO testTuzagi;

    void Update()
    {
        // Klavyeden 'T' tuþuna basýldýðýnda sanki marketten almýþýz gibi sisteme baðýr!
        if (Input.GetKeyDown(KeyCode.T) && testTuzagi != null)
        {
            EventManager.Shop.OnTuzakSatinAlindi?.Invoke(testTuzagi);
            Debug.Log("Hile kullanýldý: 1 adet tuzak eklendi!");
        }
    }
}
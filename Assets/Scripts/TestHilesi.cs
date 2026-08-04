using UnityEngine;

public class TestHilesi : MonoBehaviour
{
    [Header("Test Edilecek Tuzak")]
    public TrapSO testTuzagi;

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.T) && testTuzagi != null)
        {
            EventManager.Shop.OnTuzakSatinAlindi?.Invoke(testTuzagi);
            Debug.Log("Hile kullan�ld�: 1 adet tuzak eklendi!");
        }
    }
}
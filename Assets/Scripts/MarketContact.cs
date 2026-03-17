using StarterAssets;
using UnityEngine;

public class MarketContact : MonoBehaviour
{
    public GameObject marketPanel;

    void Update()
    {
        RaycastHit hit;
                                                                      // Kameranýn ortasýndan ileriye doðru 3 metre (3f) uzunluðunda bir ýþýn yollADIM
        {
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 3f)) 
         if (Input.GetKeyDown(KeyCode.E) && hit.collider.CompareTag("Market"))
         {
                OpenMarket();
          }
    }
  }
    void OpenMarket()
    {
        marketPanel.SetActive(true);
        var playerController = GameObject.FindWithTag("Player").GetComponent<FirstPersonController>();
        playerController.enabled = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    void CloseMarket()
    {
        marketPanel.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

    }
}

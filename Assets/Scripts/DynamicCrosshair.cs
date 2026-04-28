using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DynamicCrosshair : MonoBehaviour
{
    [SerializeField] RectTransform topLine;
    [SerializeField] RectTransform bottomLine;
    [SerializeField] RectTransform leftLine;
    [SerializeField] RectTransform rightLine;

    private float anlikHitMarkerSuresi = 0f;

    [SerializeField] Image hitMarkerImage;
    [SerializeField] float hitMarkerSuresi = 0.1f;

    [Header("Hareket Ayarlarý")]
    [SerializeField] float durmaAraligi = 5f;
    [SerializeField] float maksimumAralik = 35f;
    [SerializeField] float yumusaklik = 15f;

    private float guncelAralik;
    private float hedefAralik;

    private void OnEnable()
    {
        EventManager.Combat.OnHitMarkerCagir += GosterHitMarker;
        EventManager.Combat.OnCrosshairHareket += GenisligiAyarla;
    }

    private void OnDisable()
    {
        EventManager.Combat.OnHitMarkerCagir -= GosterHitMarker;
        EventManager.Combat.OnCrosshairHareket -= GenisligiAyarla;
    }

    private void Update()
    {
        // Crosshair hareketi
        guncelAralik = Mathf.Lerp(guncelAralik, hedefAralik, Time.deltaTime * yumusaklik);

        topLine.anchoredPosition = new Vector2(0, guncelAralik);
        bottomLine.anchoredPosition = new Vector2(0, -guncelAralik);
        leftLine.anchoredPosition = new Vector2(-guncelAralik, 0);
        rightLine.anchoredPosition = new Vector2(guncelAralik, 0);

        hedefAralik = Mathf.Lerp(hedefAralik, durmaAraligi, Time.deltaTime * yumusaklik);

        // Hit marker kontrolü
        if (anlikHitMarkerSuresi > 0)
        {
            anlikHitMarkerSuresi -= Time.deltaTime;
            hitMarkerImage.color = new Color(1f, 0f, 0f, 1f);
        }
        else
        {
            hitMarkerImage.color = new Color(1f, 0f,0f, 0f);
        }
    }

    private void GenisligiAyarla(float hizCarpani)
    {
        hedefAralik = durmaAraligi + (hizCarpani * maksimumAralik);
    }

    private void GosterHitMarker()
    {
        anlikHitMarkerSuresi = hitMarkerSuresi;
    }
}
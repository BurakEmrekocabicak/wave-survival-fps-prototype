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
    [SerializeField] Color bodyHitColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] Color headHitColor = new Color(1f, 0.95f, 0.2f, 1f);

    private Color aktifHitRenk;

    [Header("Hareket Ayarlar")]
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

        // Hit marker kontrol
        if (anlikHitMarkerSuresi > 0)
        {
            anlikHitMarkerSuresi -= Time.deltaTime;
            hitMarkerImage.color = aktifHitRenk;
        }
        else if (hitMarkerImage != null)
        {
            Color c = aktifHitRenk;
            c.a = 0f;
            hitMarkerImage.color = c;
        }
    }

    private void GenisligiAyarla(float hizCarpani)
    {
        hedefAralik = durmaAraligi + (hizCarpani * maksimumAralik);
    }

    private void GosterHitMarker(ZombieHitbox.BodyPart bodyPart)
    {
        anlikHitMarkerSuresi = bodyPart == ZombieHitbox.BodyPart.Head ? hitMarkerSuresi * 1.35f : hitMarkerSuresi;
        aktifHitRenk = bodyPart == ZombieHitbox.BodyPart.Head ? headHitColor : bodyHitColor;
    }
}
using System;
using UnityEngine;
public static class EventManager
{
    // Ýçindeki <int> Ben öldüm ve içimde þu kadar altýn var bilgisini taþýr.
    public static Action<int> OnDusmanOldu;
    public static Action OnBaseHasarAldi;
    public static Action<GameObject> OnDusmanHavuzaDondu;
    public static Action OnAtesEdildi;
    public static Action OnDusmanVuruldu;
    public static Action<int, int> OnMermiDegisti;
    public static Action OnReloadBasladi;
    public static Action<int> OnBaseCanDegisti;
    public static Action OnBaseYikildi;
    public static Action<bool> OnMarketDurumuDegisti;
    public static Action OnTekmeAtildi;
    public static Action OnHazirlikBasladi;
    public static Action OnDalgaBasladi;
    public static Action<int> OnMolaSayaciDegisti;
    public static Action<int, int> OnDalgaDegisti;
    public static Action<string> OnOzelSayacMesaji;

}
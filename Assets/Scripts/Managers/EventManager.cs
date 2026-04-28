using System;
using UnityEngine;

public static class EventManager
{
    public static class Combat
    {
        public static Action<int> OnDusmanOldu;
        public static Action<GameObject> OnDusmanHavuzaDondu;
        public static Action OnDusmanVuruldu;
        public static Action OnTekmeAtildi;
        public static Action OnHitMarkerCagir;
        public static Action<float> OnCrosshairHareket;
    }
    public static class Player
    {
        public static Action OnAtesEdildi;
        public static Action<int, int> OnMermiDegisti;
        public static Action OnReloadBasladi;
        public static Action<int> OnSilahSecildi;
        public static Action<WeaponSO> OnSilahSatinAlindi;
    }
    public static class Wave
    {
        public static Action OnHazirlikBasladi;
        public static Action OnDalgaBasladi;
        public static Action<int, int> OnDalgaDegisti;
        public static Action OnBaseHasarAldi;
        public static Action<int> OnBaseCanDegisti;
        public static Action OnBaseYikildi;
        public static Action<int> OnMolaSayaciDegisti;

        public static Action<string> OnOzelSayacMesaji;
    }
    public static class Shop
    {
        public static Action<bool> OnMarketDurumuDegisti;
        public static Action<TrapSO, int> OnTuzakSecildi;
        public static Action<TrapSO> OnTuzakSatinAlindi;
        public static Action OnTuzakBitti;
        public static Action<int> OnTuzakKuruldu;
    }
}
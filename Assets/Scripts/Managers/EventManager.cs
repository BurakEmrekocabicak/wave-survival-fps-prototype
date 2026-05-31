using System;
using UnityEngine;

public static class EventManager
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Init()
    {
        ResetAll();
    }

    public static void ResetAll()
    {
        Combat.Reset();
        Player.Reset();
        Wave.Reset();
        Shop.Reset();
    }

    public static class Combat
    {
        public static Action<int> OnDusmanOldu;
        public static Action<GameObject> OnDusmanHavuzaDondu;
        public static Action<ZombieHitbox.BodyPart> OnDusmanVuruldu;
        public static Action OnTekmeAtildi;
        public static Action<ZombieHitbox.BodyPart> OnHitMarkerCagir;
        public static Action<float> OnCrosshairHareket;

        public static void Reset()
        {
            OnDusmanOldu = null;
            OnDusmanHavuzaDondu = null;
            OnDusmanVuruldu = null;
            OnTekmeAtildi = null;
            OnHitMarkerCagir = null;
            OnCrosshairHareket = null;
        }
    }

    public static class Player
    {
        public static Action<WeaponSO> OnAtesEdildi;
        public static Action<int, int> OnMermiDegisti;
        public static Action OnReloadBasladi;
        public static Action<int> OnSilahSecildi;
        public static Action<WeaponSO> OnSilahSatinAlindi;

        // YENÝ: Mermi panik durumunu tetikleyen event
        public static Action<bool> OnAmmoPanicStateChanged;

        public static void Reset()
        {
            OnAtesEdildi = null;
            OnMermiDegisti = null;
            OnReloadBasladi = null;
            OnSilahSecildi = null;
            OnSilahSatinAlindi = null;
            OnAmmoPanicStateChanged = null;
        }
    }

    public static class Wave
    {
        public static Action OnHazirlikBasladi;
        public static Action OnDalgaBasladi;
        public static Action<int, int> OnDalgaDegisti;
        public static Action OnTumDalgalarTamamlandi;
        public static Action OnBaseHasarAldi;
        public static Action<int> OnBaseCanDegisti;
        public static Action OnBaseYikildi;
        public static Action<int> OnMolaSayaciDegisti;
        public static Action<string> OnOzelSayacMesaji;

        public static void Reset()
        {
            OnHazirlikBasladi = null;
            OnDalgaBasladi = null;
            OnDalgaDegisti = null;
            OnTumDalgalarTamamlandi = null;
            OnBaseHasarAldi = null;
            OnBaseCanDegisti = null;
            OnBaseYikildi = null;
            OnMolaSayaciDegisti = null;
            OnOzelSayacMesaji = null;
        }
    }

    public static class Shop
    {
        public static Action<bool> OnMarketDurumuDegisti;
        public static Action<TrapSO, int> OnTuzakSecildi;
        public static Action<TrapSO> OnTuzakSatinAlindi;
        public static Action OnTuzakBitti;
        public static Action<int> OnTuzakKuruldu;

        public static void Reset()
        {
            OnMarketDurumuDegisti = null;
            OnTuzakSecildi = null;
            OnTuzakSatinAlindi = null;
            OnTuzakBitti = null;
            OnTuzakKuruldu = null;
        }
    }
}
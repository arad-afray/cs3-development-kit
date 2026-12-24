using UnityEngine;

namespace CS3.Gameplay.Combat
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "CS3/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Basic Info")]
        public string weaponName;
        public WeaponType weaponType;
        public int price;
        public int killReward;
        public Sprite icon;
        
        [Header("Stats")]
        public float damage = 30f;
        public float fireRate = 0.1f;
        public float reloadTime = 2.5f;
        public int magazineSize = 30;
        public int reserveAmmo = 90;
        public float range = 100f;
        
        [Header("Accuracy")]
        public float baseSpread = 0.5f;
        public float movementSpread = 2f;
        public float jumpSpread = 5f;
        public float crouchSpread = 0.3f;
        
        [Header("Recoil")]
        public float recoilX = 0.5f;
        public float recoilY = 1f;
        public float recoilRecovery = 5f;
        
        [Header("Visuals")]
        public GameObject weaponModel;
        public GameObject muzzleFlash;
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public AudioClip emptySound;
        
        public enum WeaponType { Pistol, Rifle, Sniper, SMG, Shotgun, Knife, Grenade }
    }
}
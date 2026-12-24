using UnityEngine;

namespace CS3.Gameplay.Combat
{
    public class WeaponSystem : MonoBehaviour
    {
        [Header("Weapon Stats")]
        public string weaponName = "Rifle";
        public int damage = 25;
        public float fireRate = 0.1f;
        public int magazineSize = 30;
        public int reserveAmmo = 90;
        public float reloadTime = 2.5f;
        public float recoilAmount = 2f;
        
        [Header("References")]
        public Transform firePoint;
        public GameObject muzzleFlash;
        public GameObject impactEffect;
        
        private int currentAmmo;
        private float nextFireTime = 0f;
        private bool isReloading = false;
        
        // Public properties for UI
        public string WeaponName => weaponName;
        public int CurrentAmmo => currentAmmo;
        public int ReserveAmmo => reserveAmmo;
        public bool IsReloading => isReloading;
        
        private void Start()
        {
            currentAmmo = magazineSize;
        }
        
        private void Update()
        {
            if (isReloading) return;
            
            if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
            {
                if (currentAmmo > 0)
                {
                    Shoot();
                    nextFireTime = Time.time + 1f / fireRate;
                }
                else
                {
                    Reload();
                }
            }
            
            if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize && reserveAmmo > 0)
            {
                Reload();
            }
        }
        
        private void Shoot()
        {
            currentAmmo--;
            
            // Muzzle flash
            if (muzzleFlash != null)
            {
                muzzleFlash.SetActive(true);
                Invoke(nameof(HideMuzzleFlash), 0.05f);
            }
            
            // Raycast hit detection
            if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, 100f))
            {
                // Apply damage
                var healthSystem = hit.collider.GetComponent<HealthSystem>();
                if (healthSystem != null)
                {
                    // Headshot check
                    if (hit.collider.CompareTag("Head"))
                    {
                        healthSystem.TakeDamage(damage * 4);
                    }
                    else
                    {
                        healthSystem.TakeDamage(damage);
                    }
                }
                
                // Impact effect
                if (impactEffect != null)
                {
                    Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                }
            }
            
            // Recoil
            transform.Rotate(-recoilAmount, 0, 0);
        }
        
        private void HideMuzzleFlash()
        {
            if (muzzleFlash != null)
            {
                muzzleFlash.SetActive(false);
            }
        }
        
        private void Reload()
        {
            isReloading = true;
            Invoke(nameof(FinishReload), reloadTime);
        }
        
        private void FinishReload()
        {
            int ammoNeeded = magazineSize - currentAmmo;
            int ammoToReload = Mathf.Min(ammoNeeded, reserveAmmo);
            
            currentAmmo += ammoToReload;
            reserveAmmo -= ammoToReload;
            
            isReloading = false;
        }
    }
}

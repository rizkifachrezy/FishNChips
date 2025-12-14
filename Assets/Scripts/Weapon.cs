using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;

    void Update()
    {
        // 1. Logika Mengatur Arah Tembakan (Memutar FirePoint)
        // Jika menekan D (Kanan)
        if (Input.GetAxisRaw("Horizontal") > 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 0); // Menghadap Kanan (0 derajat)
        }
        // Jika menekan A (Kiri)
        else if (Input.GetAxisRaw("Horizontal") < 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 180); // Menghadap Kiri (180 derajat)
        }
        // Jika menekan W (Atas)
        else if (Input.GetAxisRaw("Vertical") > 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, 90); // Menghadap Atas (90 derajat)
        }
        // Jika menekan S (Bawah)
        else if (Input.GetAxisRaw("Vertical") < 0)
        {
            firePoint.rotation = Quaternion.Euler(0, 0, -90); // Menghadap Bawah (-90 derajat)
        }

        // 2. Logika Menembak
        if (Input.GetButtonDown("Fire1")) 
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Munculkan peluru sesuai rotasi FirePoint saat ini
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
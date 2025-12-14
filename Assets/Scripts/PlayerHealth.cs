using UnityEngine;
using UnityEngine.UI; // Wajib ada biar bisa atur Image UI

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10; // Total nyawa
    public int currentHealth;

    public Image healthBarFill; // Tempat naruh gambar hijau

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar(); // Update tampilan awal
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Darah Player Sisa: " + currentHealth);

        UpdateBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateBar()
    {
        // Ubah nyawa jadi desimal (0.0 - 1.0) buat gambar
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("Player Mati!");
        // Matikan Player (Hilang dari layar)
        gameObject.SetActive(false);
    }
}
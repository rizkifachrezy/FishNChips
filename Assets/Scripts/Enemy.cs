using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Status Musuh")]
    public int health = 3;

    [Header("Settingan Serangan")]
    public float attackRange = 1.5f;   // Jarak mulai nyerang
    public int attackDamage = 1;       // Damage ke player
    public float attackCooldown = 1.5f;// Jeda antar serangan
    public float damageDelay = 0.4f;   // Waktu tunggu tangan turun

    // Variabel Privat (Internal)
    private Animator anim;
    private Transform player;
    private PlayerHealth playerHealth;
    private float lastAttackTime = 0f;
    private MonoBehaviour enemyAI; // Untuk mematikan gerakan saat sakit

    void Start()
    {
        anim = GetComponent<Animator>();
        
        // Cari script AI (sesuaikan nama script AI kamu, misal 'SkeletonAI')
        enemyAI = GetComponent<SkeletonAI>(); 

        // Cari Player otomatis lewat Tag "Player"
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        // 1. LOGIKA MENYERANG
        // Kalau player ada, dan jaraknya dekat, dan cooldown sudah lewat
        if (player != null && health > 0)
        {
            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= attackRange && Time.time > lastAttackTime + attackCooldown)
            {
                StartAttack();
            }
        }
    }

    // --- BAGIAN MENYERANG (ATTACK) ---
    void StartAttack()
    {
        lastAttackTime = Time.time;
        
        // Mainkan Animasi Nyerang
        if (anim != null) anim.SetTrigger("Attack");

        // Tunda damage biar pas sama ayunan tangan
        Invoke("DealDamage", damageDelay);
    }

    void DealDamage()
    {
        // Cek lagi apakah player masih dekat saat tangan turun?
        if (player != null && playerHealth != null)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            if (distance <= attackRange)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }

    // --- BAGIAN DISERANG (TAKE DAMAGE) ---
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Musuh Kena! Sisa HP: " + health);

        // Matikan AI sebentar biar gak jalan pas lagi sakit
        if (enemyAI != null) enemyAI.enabled = false;

        // Animasi Sakit
        if (anim != null) anim.SetTrigger("Hurt");

        // Cek Mati
        if (health <= 0)
        {
            Die();
        }
        else
        {
            // Nyalakan AI lagi setelah 0.5 detik
            Invoke("EnableAI", 0.5f);
        }
    }

    void EnableAI()
    {
        if (enemyAI != null && health > 0) enemyAI.enabled = true;
    }

    void Die()
    {
        // Matikan segalanya
        if (enemyAI != null) enemyAI.enabled = false;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false; // Matikan script ini biar gak nyerang lagi

        if (anim != null) anim.SetTrigger("Die");

        Destroy(gameObject, 1f);
    }

    // Gambar Lingkaran Merah di Scene buat ngecek jarak
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
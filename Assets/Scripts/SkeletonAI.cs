using UnityEngine;

public class SkeletonAI : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 2f;
    public float attackRange = 1.0f; // Jarak dekat baru serang
    public int maxHealth = 3;

    private Animator anim;
    private Transform player; // Target yang dikejar
    private bool isDead = false;
    private int currentHealth;

    void Start()
    {
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;

        // Script mencari otomatis object yang punya Tag "Player"
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) 
        {
            player = p.transform;
        }
    }

    void Update()
    {
        // Kalau mati atau player tidak ketemu, diam saja
        if (isDead || player == null) return;

        // Hitung jarak skeleton ke player
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            // --- LOGIKA SERANG ---
            // Panggil animasi "Skeleton_Attack"
            // (Pastikan nama ini SAMA PERSIS dengan nama file animasi kamu)
            anim.Play("Skeleton_Attack"); 
        }
        else
        {
            // --- LOGIKA KEJAR ---
            anim.Play("Skeleton_Walk");

            // Bergerak mendekati player
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

            // Flip Badan (Hadap Kiri/Kanan sesuai posisi player)
            if (player.position.x > transform.position.x)
                transform.localScale = new Vector3(1, 1, 1); // Hadap Kanan
            else
                transform.localScale = new Vector3(-1, 1, 1); // Hadap Kiri
        }
    }

    // Fungsi untuk menerima damage (dipanggil nanti sama peluru)
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        anim.Play("Skeleton_Death"); // Mainkan animasi mati
        
        // Matikan collider supaya mayatnya bisa diinjak/dilewati
        GetComponent<Collider2D>().enabled = false; 
        
        // Hapus mayat dari dunia setelah 2 detik
        Destroy(gameObject, 2f); 
    }
}
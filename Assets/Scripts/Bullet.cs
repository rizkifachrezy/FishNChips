using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;
    public GameObject bloodEffect; // Kita isi nanti

    void Start()
    {
        // Hancur sendiri setelah 3 detik biar gak menuhin memori
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // Gerak lurus ke kanan (sesuai arah hadap)
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

   void OnTriggerEnter2D(Collider2D hitInfo)
    {
        Enemy enemy = hitInfo.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject); // <--- WAJIB ADA! Biar peluru tidak "menggergaji" musuh
        }
    }
}
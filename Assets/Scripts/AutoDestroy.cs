using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    void Start()
    {
        // Hancurkan objek ini setelah 1 detik
        Destroy(gameObject, 1f);
    }
}
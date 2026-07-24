using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.velocity = Vector3.back * moveSpeed;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
            Destroy(gameObject);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Engel geçildi, puan ver
            GameManager.Instance.AddScore(10);
        }
    }

    private void Update()
    {
        // Ekrandan çıkanları sil
        if (transform.position.z < -50f)
        {
            Destroy(gameObject);
        }
    }
}

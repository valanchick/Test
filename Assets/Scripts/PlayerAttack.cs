using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float attackCooldown = 0.5f;
    private float attackTimer = 0f;

    private void Update()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown && Input.GetMouseButtonDown(0))
        {
            Shoot();
            attackTimer = 0f;
        }
    }

    private void Shoot()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = -Camera.main.transform.position.z;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        Vector2 direction = (worldPosition - transform.position).normalized;
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet prefab missing Rigidbody2D component!");
        }

        bullet.transform.right = direction;

        Debug.Log("Player shot!");
    }
}
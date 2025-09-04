using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] public int damage;
    [SerializeField] public float speed;
    [SerializeField] public float lifetime;
    [SerializeField] public string targetTag;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            MonoBehaviour[] scripts = other.GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                var method = script.GetType().GetMethod("TakeDamage");
                if (method != null)
                {
                    method.Invoke(script, new object[] { damage });
                    break;
                }
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
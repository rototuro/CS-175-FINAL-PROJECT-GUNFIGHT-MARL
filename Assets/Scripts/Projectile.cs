using UnityEngine;
using UnityEngine.Serialization;

public class RicochetProjectile : MonoBehaviour
{
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private int maximumRicochets = 1;
    private int _ricochets;

    private Rigidbody2D _rb;
    private Vector2 _currentVelocity;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Fire(Vector2.right);
    }
    
    /* Update cycle synchronized with physics engine.
     Use when physics, forces, or velocity is involved. */
    void FixedUpdate()
    {
        if (_rb.linearVelocity.sqrMagnitude > 0.001f)
        {
            _rb.linearVelocity = _currentVelocity = _rb.linearVelocity.normalized * projectileSpeed;
        }
        
        transform.up = _rb.linearVelocity.normalized;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Wall"))
        {
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            collision.gameObject.TryGetComponent<Player>(out var player);
            
            /* Damage increments per number of ricochets. */
            player.TakeDamage(1 + _ricochets);

            return;
        }

        if (_ricochets++ >= maximumRicochets)
        {
            Destroy(gameObject);
            return;
        }
        
        var normal = collision.GetContact(0).normal;
        _rb.linearVelocity = _currentVelocity = 
            Vector2.Reflect(_currentVelocity, normal).normalized * projectileSpeed;
    }

    public void Fire(Vector2 direction)
    {
        _rb.linearVelocity = _currentVelocity = direction.normalized * projectileSpeed;
    }
}

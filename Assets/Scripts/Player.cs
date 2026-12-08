using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int maximumHitpoints = 3;
    private int _hitpoints;
    
    void Start()
    {
        _hitpoints = maximumHitpoints;
    }
    
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        _hitpoints -= damage;
    }
}

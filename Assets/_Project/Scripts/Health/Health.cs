using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;

    public UnityAction<int> HealthChanged;

    public int MaxHealth => _maxHealth;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage >= 0)
        {
            _currentHealth -= damage;
        }

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
        }

        HealthChanged?.Invoke(_currentHealth);
    }

    public void AddHealth(int healthPoints)
    {
        _currentHealth = Mathf.Min(_currentHealth + healthPoints, _maxHealth);

        HealthChanged?.Invoke(_currentHealth);
    }
}

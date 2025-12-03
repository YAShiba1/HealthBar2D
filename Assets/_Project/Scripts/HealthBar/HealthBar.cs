using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] protected Health CharacterHealth;

    private void OnEnable()
    {
        CharacterHealth.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        CharacterHealth.HealthChanged -= OnHealthChanged;
    }

    protected virtual void OnHealthChanged(int health) { }
}

using UnityEngine;

public class DamageButton : ButtonHandler
{
    [SerializeField] private int _damage = 20;

    protected override void OnButtonClick()
    {
        Health.TakeDamage(_damage);
    }
}

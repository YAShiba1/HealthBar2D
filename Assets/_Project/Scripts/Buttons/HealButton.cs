using UnityEngine;

public class HealButton : ButtonHandler
{
    [SerializeField] private int _healingPoints = 20;

    protected override void OnButtonClick()
    {
        Health.AddHealth(_healingPoints);
    }
}

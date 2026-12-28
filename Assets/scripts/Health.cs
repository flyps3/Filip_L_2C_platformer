using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float StartingHealth;
    public float CurrentHealth;

    private void Awake()
    {
        CurrentHealth = StartingHealth;
    }

    public void TakeDamage(float _damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - _damage, 0, StartingHealth);
      
        if(CurrentHealth > 0)
        {
            //player hurt
        }
        else
        {
            //player dead
        }
    }
}

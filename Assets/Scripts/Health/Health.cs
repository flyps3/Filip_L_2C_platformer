using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float StartingHealth;
    public float CurrentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    private void Awake()
    {
        CurrentHealth = StartingHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float _damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - _damage, 0, StartingHealth);
      
        if(CurrentHealth > 0)
        {
            anim.SetTrigger("hurt");
        }
        else
        {
            anim.SetTrigger("die");
            GetComponent<playermovement>().enabled = false;
            dead = true;
        }
    }

    public void AddHealth(float _value)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + _value, 0, StartingHealth);
    }

    public void Respawn()
    {
        AddHealth(StartingHealth);
        anim.ResetTrigger("die");
        anim.Play("idle");
        GetComponent<playermovement>().enabled = true;
        dead = false;
    }
}

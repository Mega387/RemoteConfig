using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class weapon : MonoBehaviour
{
    public float damage;
    public float cooldown;
    public void ApplyConfig(float newDamage, float newCooldown)
    {
        damage = newDamage;
        cooldown = newCooldown;

        Debug.Log($"| Damage=[{damage}] | Cooldown=[{cooldown}] |");
    }
}
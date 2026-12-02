using JetBrains.Annotations;
using UnityEngine;

public class Espinhos : MonoBehaviour, WeaponModel
{
    PlayerBaseStats PlStats;
    BemOuMal BM;
    Health health;

    public void Actions()
    {
        if (CompareTag("Player"))
        {
            health.TakeDamage(10);
        }

        else if (CompareTag("Enemy"))
        {
            health.TakeDamage(10);
        }
    }
    public void GetHonor()
    {
        PlStats.honor += 1;
        BM.dobem += 1;
    }
    public void awake()
    {
        PlStats = GetComponent<PlayerBaseStats>();
    }
}

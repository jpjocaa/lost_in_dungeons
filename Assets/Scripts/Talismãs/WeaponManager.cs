using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private List<WeaponModel> armas = new List<WeaponModel>();
    void Update()
    {
        foreach (var poder in armas)
        {
            poder.Action();
        }
    }
    
}

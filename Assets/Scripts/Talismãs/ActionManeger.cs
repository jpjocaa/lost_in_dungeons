using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponManeger : MonoBehaviour
{
    [SerializeField] public List<WeaponModel> Arma = new List<WeaponModel>();
    
    public void Update()
    {
        foreach (WeaponModel Poder in Arma)
        {
            Poder.Actions();
        }
    }
}
using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActionManeger : MonoBehaviour
{
    [SerializeField] private List<String> Arma = new List<String>();

    public void Update()
    {
        foreach (sla armas in Arma)
        {
           Action();
        }
    }
}
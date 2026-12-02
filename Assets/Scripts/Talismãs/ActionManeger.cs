using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActionManeger : MonoBehaviour
{
    [SerializeField] private List<IPowerModel> Power = new List<IPowerModel>();

    public void Update()
    {
        foreach (IPowerModel poder in Power)
        {
           poder.Action();
        }
    }
}
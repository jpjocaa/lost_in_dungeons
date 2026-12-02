using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActionManeger : MonoBehaviour
{
    [SerializeField] public List<ActionModel> Arma = new List<ActionModel>();
    
    public void Update()
    {
        foreach (ActionModel Poder in Arma)
        {
            Poder.Actions();
        }
    }
}
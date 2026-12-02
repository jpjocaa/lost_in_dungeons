using System.Collections;
using System.Threading;
using UnityEngine;

public class BemOuMal : MonoBehaviour
{
    public int dobem = 0;

    public int domal = 0;

    public bool subiu;

    Health health = new Health();
    public void awake()
    {
        StartCoroutine(visao(subiu));
        subiu = true;
    }
    public void Balancear()
    {
        if (dobem > domal)
        {
            health.Maxhealth = health.Maxhealth / 1.2f;
        }
        else if (domal > dobem)
        {
            health.Maxhealth = health.Maxhealth * 1.5f;
        }
        else
        {
            return;
        }
    }
    public IEnumerator visao(bool subiu) 
    {
        yield return new WaitUntil(() => subiu == true);
        Balancear();
        
        subiu = false;
    }
}

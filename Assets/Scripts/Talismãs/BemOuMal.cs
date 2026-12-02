using System.Collections;
using System.Threading;
using UnityEngine;

public class BemOuMal : MonoBehaviour
{
    public int dobem = 0;

    public int domal = 0;

    public bool subiu;

    Health health = new Health();
    public void SubiuLvl()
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
    IEnumerator visao(bool subiu) 
    {
        yield return new WaitUntil(() => subiu == true);

        SubiuLvl();
        
        subiu = false;
    }
}

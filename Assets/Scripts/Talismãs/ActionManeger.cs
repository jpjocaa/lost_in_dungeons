using System.Collections.Generic;
using UnityEngine;

public class WeaponManeger : MonoBehaviour //olha, eu usei ia para corrigir os bugs somente, eu juro
{
   
    [SerializeField] private List<WeaponModel> Arma = new List<WeaponModel>();

    public void AddPower(GameObject powerPrefab) //metodo par adicionar poder
    {
        if (powerPrefab == null)
        {
            Debug.LogWarning("O PowerModel NÃO tem um ---prefarb--- de poder.");
            return;
        }


        GameObject instancia = Instantiate(powerPrefab, transform); //se não for prefarb vai dar erro

        instancia.name = powerPrefab.name;
        instancia.SetActive(true);

        MonoBehaviour[] componentes = instancia.GetComponents<MonoBehaviour>();
        bool encontrouImplementacao = false;

        foreach (MonoBehaviour componente in componentes)   //basicamente vai ver todos os codigos dentro e tentar achar um WeaponModel
        {
            if (componente is WeaponModel poder)
            {
                if (!Arma.Contains(poder))
                    Arma.Add(poder);

                encontrouImplementacao = true;
            } else {
                Debug.Log("N é um WeaponModel");
            }
        }

        if (!encontrouImplementacao)
        {
            Debug.Log( $"O prefab '{powerPrefab.name}' não tem um WeaponModel!!!");
            Destroy(instancia); 
        }
    }

    public void Update()
    {
        // Percorre os poderes registrados e executa suas ações.
        for (int i = 0; i < Arma.Count; i++)
        {
            if (Arma[i] != null)
                Arma[i].Actions();
                //Debug.Log("Teste");
        }
    }
}

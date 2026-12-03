using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardSystem : MonoBehaviour
{
    [SerializeField] private PlayerBaseStats playerStats;
    [SerializeField] private RewardMenu menu;
    [SerializeField] private Health health;

    [SerializeField] private List<PowerModel> model = new List<PowerModel>();

    [SerializeField] private Button[] powerButtons;
    [SerializeField] private WeaponManeger weaponManager;

    private  List<PowerModel> selectedPowers = new List<PowerModel>();
            //segundo o google, readonly é uma variavel que não pode ser mudada após sua criação, parecido com const. Eu tive que usar isso
            //para não ficar mudando os poderes selecionados durante o jogo POR ENQUANTO


    // Chame este método quando o menu de recompensas for aberto.
    // Ele sorteia uma opção diferente para cada botão.
    public void PrepareRewards()
    {
        selectedPowers.Clear();

        if (powerButtons == null || powerButtons.Length == 0)
        {
            Debug.LogWarning("Se esqueceu de colocar os botões no RewardSystem seu bobinho");
            return;
        }

        List<PowerModel> available = new List<PowerModel>();

        foreach (PowerModel power in model)
        {
            if (power != null && power.powerobject != null)
                available.Add(power);
        }

        foreach (Button button in powerButtons)
        {
            if (button == null)
                continue;

            button.onClick.RemoveAllListeners();

            if (available.Count == 0)
            {
                button.interactable = false;
                continue;
            }

            int randomIndex = Random.Range(0, available.Count);
            PowerModel chosenPower = available[randomIndex];
            available.RemoveAt(randomIndex);

            selectedPowers.Add(chosenPower);
            ConfigureButton(button, chosenPower);

            // Cada botão fica associado ao poder sorteado para ele.
            PowerModel capturedPower = chosenPower;
            button.onClick.AddListener(() => ChoosePower(capturedPower));
        }
    }

    private void ConfigureButton(Button button, PowerModel power) //aqui eu usei gpt, mas po só pra texto e imagem é fogo tbm né
    {
        button.interactable = true;

        TMP_Text texto = button.GetComponentInChildren<TMP_Text>();
        if (texto != null)
        {
            texto.text = string.IsNullOrWhiteSpace(power.name)  
                ? power.name
                : power.name + "\n" + power.description;
        }

        if (button.image != null && power.powersprite != null)
            button.image.sprite = power.powersprite;
    }

    private void ChoosePower(PowerModel power)
    {
        if (power == null || weaponManager == null)
        {
            Debug.Log("Poder não está no inspetor, COLOCAAAAAA.");
            return;
        }
        else if (weaponManager == null)
        {
            Debug.Log("WeaponManager não está no inspetor, COLOCAAAA");
        }
        weaponManager.AddPower(power.powerobject);
        menu.CloseMenu();
    }
}

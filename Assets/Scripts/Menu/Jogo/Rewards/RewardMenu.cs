using UnityEngine;

public class RewardMenu : MonoBehaviour
{
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private RewardSystem reward;

    private bool MenuAberto;


    private void Start()
    {
        reward = GetComponent<RewardSystem>();
    }
    

    public void OpenMenu()
    {

        if(MenuAberto) return;

        MenuAberto = true;


        rewardPanel.SetActive(true);
        reward.PrepareRewards();
        Time.timeScale = 0f;
    }

    public void CloseMenu()
    {
        rewardPanel.SetActive(false);
        MenuAberto = false;
        Time.timeScale = 1f;
    }
}

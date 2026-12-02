using UnityEngine;

public enum Honor
{
    High,
    Low,
    Neutral

}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Celestial
}



[CreateAssetMenu(fileName = "PowerModel", menuName = "Scriptable Objects/PowerModel")]
public class PowerModel : ScriptableObject
{
    [Header("Descrições")]
    public string name;
    public string description;
    public Sprite powersprite;  

    [Header("Detalhes do poder")]
    public Honor honor;
    public Rarity rarity;
    public int maxlevel;

    [Header("Scripts")]
    public GameObject powerobject;
    
    
}

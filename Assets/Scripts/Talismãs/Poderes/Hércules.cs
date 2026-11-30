using UnityEngine;

public class Hércules : MonoBehaviour
{
    private int lvl = 0;
    public float forca;
    public void Strenght()
    {
        //mudei coisas no código Health também
        if (lvl == 0)
        {
            forca = 1f;
        }
        else if (lvl == 1)
        {
            forca = 1.1f;
        }
        else if (lvl == 2)
        {
            forca = 1.2f;
        }
        else if (lvl == 3)
        {
            forca = 1.3f;
        }
        else if (lvl == 4)
        {
            forca = 1.4f;
        }
        else if (lvl == 5)
        {
            forca = 1.5f;
        }
        else if (lvl == 6)
        {
            forca = 2f;
            //tem que colocar para não dar mais para conseguir subir esse de nível
        }
    }
}

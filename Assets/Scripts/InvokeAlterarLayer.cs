using UnityEngine;

public class AlterarLayer : MonoBehaviour
{
    public GameObject imagemUI;

    void Start()
    {
        if(imagemUI != null)
        {
            imagemUI.SetActive(true);
            Invoke("EsconderImagem", 3f);
        }

    }

    void EsconderImagem()
    {
        if(imagemUI != null)
        {
            imagemUI.SetActive(false);
        }
    }


}

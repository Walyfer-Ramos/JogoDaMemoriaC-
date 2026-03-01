using System.Collections.Generic;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    private List<Carta> revelandoCards = new List<Carta>();
    private bool canFlip = true;


    public void CardRevelada(Carta card)
    {
        revelandoCards.Add(card);

        if(revelandoCards.Count == 2)
        {
            canFlip = false;
            StartCoroutine(ChecarPar());
        }
    }

    public IEnumerator<System.Object> ChecarPar()
    {
        yield return new WaitForSeconds(1f);

        if(revelandoCards[0].cardId == revelandoCards[1].cardId)
        {
            revelandoCards[0].BloquearBotao();
            revelandoCards[1].BloquearBotao();
            Debug.Log("Par Encontrado");
        }
        else
        {
            revelandoCards[0].VirarPraBaixo();
            revelandoCards[1].VirarPraBaixo();
            Debug.Log("Não Encontrado");
        }
        revelandoCards.Clear();
        canFlip = true;
    }
    public bool CanFlip()
    {
        return canFlip;
    }

}

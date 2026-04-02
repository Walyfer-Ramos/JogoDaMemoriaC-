using UnityEngine;

public class RotacaoTela : MonoBehaviour
{
    void Start()
    {
        // Ajusta para se adaptar ao tamanho da tela
        Screen.orientation = ScreenOrientation.AutoRotation;

        // Permite rotação em ambas direções
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = true;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
    }


}

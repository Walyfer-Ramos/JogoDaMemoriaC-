using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CadastrarJogador : MonoBehaviour
{

    public TMP_InputField inputNome;
    public TMP_InputField inputEmail;
    public TMP_InputField inputTelefone;
    public Button botaoContinue;


    void Start()
    {
        botaoContinue.interactable = false;
        inputNome.ActivateInputField();

        inputNome.onValueChanged.AddListener(delegate{VerificarCampo();});
        inputEmail.onValueChanged.AddListener(delegate{VerificarCampo();});
        inputTelefone.onValueChanged.AddListener(delegate{VerificarCampo();});
    }
    public void SalvarCadastro()
    {
        string nome = inputNome.text;
        string email = inputEmail.text;
        string telefone = inputTelefone.text;

        PlayerPrefs.SetString("NomeJogador", nome);
        PlayerPrefs.SetString("EmailJogador", email);
        PlayerPrefs.SetString("TelefoneJogador", telefone);

        PlayerPrefs.Save();

        Debug.Log("Cadastro salvo: " + nome + " / " + email + " / " + telefone);
    }

    void VerificarCampo()
    {
        bool preenchido = !string.IsNullOrEmpty(inputNome.text) &&
                          !string.IsNullOrEmpty(inputEmail.text) &&
                          !string.IsNullOrEmpty(inputTelefone.text);

                          botaoContinue.interactable = preenchido;
    }
}

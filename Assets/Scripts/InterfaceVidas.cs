
using UnityEngine;
using TMPro;

// Atualiza as vidas e mostra a tela de Game Over.
public class InterfaceVidas : MonoBehaviour
{
    [Header("Objetos da interface")]

    // Script que controla as regras e as vidas.
    public GameController gameController;

    // Texto onde aparece a quantidade de vidas.
    public TextMeshProUGUI numeroVidas;

    // Painel que aparece quando o jogo termina.
    public GameObject gameOver;

    void Update()
    {
        // Sem essas referencias, nao podemos atualizar.
        if (gameController == null || numeroVidas == null)
            return;

        // Pega as vidas do GameManager e mostra na tela.
        // ToString transforma o numero em texto.
        numeroVidas.text = gameController.vidas.ToString();

        // Mostra o Game Over somente quando necessario.
        if (gameOver != null)
        {
            // True = aparece. False = fica escondido.
            gameOver.SetActive(gameController.jogoTerminou);
        }
    }
}

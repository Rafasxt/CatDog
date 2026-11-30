
using UnityEngine;
using TMPro;

public class InterfaceVidas : MonoBehaviour
{
    // Controlador das regras do jogo
    public GameManager gameManager;

    // Texto que mostra somente o numero de vidas
    public TextMeshProUGUI numeroVidas;

    // Objeto que contem a mensagem de fim de jogo
    public GameObject gameOver;

    void Update()
    {
        // Verifica se as referencias foram configuradas
        if (gameManager == null || numeroVidas == null)
        {
            return;
        }

        // Atualiza somente o numero de vidas
        numeroVidas.text = gameManager.vidas.ToString();

        // Mostra o GameOver quando a partida termina
        if (gameOver != null)
        {
            gameOver.SetActive(gameManager.jogoTerminou);
        }
    }
}

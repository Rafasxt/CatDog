
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla o botao Jogar do menu inicial.
public class MenuInicialController : MonoBehaviour
{
    // Esta funcao sera chamada quando clicarmos em Jogar.
    public void Jogar()
    {
        // Abre a cena principal do nosso jogo.
        SceneManager.LoadScene("GameScene_RNA");
    }
}

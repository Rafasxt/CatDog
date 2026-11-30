
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Quantidade de vidas no inicio da partida
    public int vidas = 3;

    // Indica se a partida terminou
    public bool jogoTerminou = false;

    // Guarda a quantidade inicial para reiniciar
    private int vidasIniciais;

    void Start()
    {
        vidasIniciais = vidas;
        Debug.Log("Jogo iniciado! Vidas: " + vidas);
    }

    public void PerderVida()
    {
        // Nao perde mais vidas depois do fim do jogo
        if (jogoTerminou)
            return;

        vidas--;

        Debug.Log("O cachorro tocou no gato!");
        Debug.Log("Vidas restantes: " + vidas);

        if (vidas <= 0)
        {
            vidas = 0;
            jogoTerminou = true;

            Debug.Log("FIM DE JOGO!");
        }
    }

    void Update()
    {
        // Reinicia quando o jogador aperta R
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarJogo();
        }
    }

    public void ReiniciarJogo()
    {
        vidas = vidasIniciais;
        jogoTerminou = false;

        Debug.Log("Jogo reiniciado!");
    }
}

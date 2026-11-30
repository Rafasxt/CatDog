
using UnityEngine;

// Controla as vidas e as regras principais do jogo.
public class GameController : MonoBehaviour
{
    [Header("Vidas do cachorro")]
    public int vidas = 3;

    [Header("Estado do jogo")]
    public bool jogoTerminou = false;

    // Guarda as vidas iniciais para usar no reinicio.
    private int vidasIniciais;

    void Start()
    {
        // Lembra com quantas vidas o jogo comecou.
        vidasIniciais = vidas;

        Debug.Log("Jogo iniciado! Vidas: " + vidas);
    }

    // Chamado quando o cachorro encosta no gato.
    public void PerderVida()
    {
        // Se o jogo acabou, nao pode perder mais vidas.
        if (jogoTerminou)
            return;

        // Retira uma vida do cachorro.
        vidas--;

        Debug.Log("O cachorro tocou no gato!");
        Debug.Log("Vidas restantes: " + vidas);

        // Verifica se acabaram as vidas.
        if (vidas <= 0)
        {
            // Evita que o contador fique negativo.
            vidas = 0;

            // Avisa aos outros scripts que o jogo acabou.
            jogoTerminou = true;

            // Acabaram as vidas. Hora de tentar novamente!
            Debug.Log("FIM DE JOGO!");
        }
    }

    void Update()
    {
        // Verifica se o jogador apertou a tecla R.
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarJogo();
        }
    }

    // Restaura as vidas e libera o jogo novamente.
    public void ReiniciarJogo()
    {
        vidas = vidasIniciais;
        jogoTerminou = false;

        Debug.Log("Jogo reiniciado!");
    }
}

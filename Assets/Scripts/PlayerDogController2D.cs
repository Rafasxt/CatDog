
using UnityEngine;

// Controla o cachorro: movimento e colisao com o gato.
public class PlayerDogController2D : MonoBehaviour
{
    [Header("Movimento do cachorro")]
    public float velocidade = 4f;

    // Componente que movimenta o cachorro pela fisica.
    private Rigidbody2D corpo;

    // Guarda a direcao escolhida pelo jogador.
    private Vector2 direcao;

    // Controla as vidas e o fim da partida.
    private GameController gameController;

    // Guarda onde o cachorro comecou o jogo.
    private Vector3 posicaoInicial;

    void Awake()
    {
        // Encontra o Rigidbody2D deste cachorro.
        corpo = GetComponent<Rigidbody2D>();

        // Encontra o controlador das regras do jogo.
        gameController = FindObjectOfType<GameController>();

        // Salva a posicao para voltar apos uma colisao.
        posicaoInicial = transform.position;
    }

    void Update()
    {
        // Se o jogo acabou, o cachorro nao se move.
        if (gameController != null &&
            gameController.jogoTerminou)
        {
            direcao = Vector2.zero;
            return;
        }

        // Horizontal: A/D ou setas esquerda/direita.
        float horizontal = Input.GetAxisRaw("Horizontal");

        // Vertical: W/S ou setas cima/baixo.
        float vertical = Input.GetAxisRaw("Vertical");

        // Junta as duas direcoes.
        // Normalized evita correr mais rapido na diagonal.
        direcao = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        // Para o cachorro quando a partida termina.
        if (gameController != null &&
            gameController.jogoTerminou)
        {
            corpo.velocity = Vector2.zero;
            return;
        }

        // Movimenta o cachorro na direcao escolhida.
        corpo.velocity = direcao * velocidade;
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        // Confere se o cachorro encostou no gato.
        if (colisao.gameObject.name == "Agent")
        {
            // Avisa ao controlador para retirar uma vida.
            if (gameController != null)
            {
                gameController.PerderVida();
            }

            // Para o cachorro e devolve ao inicio.
            corpo.velocity = Vector2.zero;
            direcao = Vector2.zero;
            transform.position = posicaoInicial;
        }
    }
}

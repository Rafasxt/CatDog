
using UnityEngine;

public class CatMovement : MonoBehaviour
{
    // Configuracoes do movimento aleatorio
    public float velocidade = 2.5f;
    public float tempoMudanca = 1.5f;

    // Limites aproximados do campo
    public float limiteX = 3.8f;
    public float limiteY = 3.5f;

    // Componentes e informacoes do gato
    private Rigidbody2D corpo;
    private GameManager gameManager;
    private Vector2 direcao;
    private Vector2 posicaoInicial;
    private float contador;

    void Start()
    {
        corpo = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();

        // Guarda a posicao original do gato
        posicaoInicial = corpo.position;

        EscolherDirecao();
    }

    void Update()
    {
        // Tecla R: volta o gato para o inicio
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarGato();
        }

        // Se acabou o jogo, nao escolhe novas direcoes
        if (gameManager != null && gameManager.jogoTerminou)
        {
            direcao = Vector2.zero;
            return;
        }

        contador -= Time.deltaTime;

        if (contador <= 0f)
        {
            EscolherDirecao();
        }

        // Verifica a proximidade das bordas
        Vector2 posicao = corpo.position;

        if (posicao.x >= limiteX && direcao.x > 0f)
            direcao.x = -Mathf.Abs(direcao.x);

        if (posicao.x <= -limiteX && direcao.x < 0f)
            direcao.x = Mathf.Abs(direcao.x);

        if (posicao.y >= limiteY && direcao.y > 0f)
            direcao.y = -Mathf.Abs(direcao.y);

        if (posicao.y <= -limiteY && direcao.y < 0f)
            direcao.y = Mathf.Abs(direcao.y);

        direcao.Normalize();
    }

    void FixedUpdate()
    {
        // Para o gato quando o jogo termina
        if (gameManager != null && gameManager.jogoTerminou)
        {
            corpo.velocity = Vector2.zero;
            return;
        }

        // Mantem o gato dentro dos limites do campo
        Vector2 posicao = corpo.position;

        posicao.x = Mathf.Clamp(
            posicao.x, -limiteX, limiteX
        );

        posicao.y = Mathf.Clamp(
            posicao.y, -limiteY, limiteY
        );

        // Corrige a posicao caso ultrapasse o limite
        if (Vector2.Distance(corpo.position, posicao) > 0.001f)
        {
            corpo.position = posicao;
        }

        // Aplica o movimento aleatorio
        corpo.velocity = direcao * velocidade;
    }

    void ReiniciarGato()
    {
        // Para o movimento anterior
        corpo.velocity = Vector2.zero;
        corpo.angularVelocity = 0f;

        // Volta para a posicao inicial
        corpo.position = posicaoInicial;

        // Escolhe uma nova direcao
        EscolherDirecao();
    }

    void EscolherDirecao()
    {
        // Sorteia uma direcao aleatoria
        direcao = Random.insideUnitCircle.normalized;

        if (direcao == Vector2.zero)
            direcao = Vector2.right;

        contador = tempoMudanca;
    }
}

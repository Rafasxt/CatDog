
using UnityEngine;

// Controla os movimentos e a fuga inteligente do gato.
public class CatMovement : MonoBehaviour
{
    [Header("Movimento normal")]
    public float velocidade = 2.5f;
    public float tempoMudanca = 1.5f;

    [Header("Limites da arena")]
    public float limiteX = 5f;
    public float limiteY = 5f;

    [Header("Inteligencia artificial")]
    public Transform cachorro;
    public ControladorRNA controladorRNA;
    public ObservadorCachorro observador;

    public float distanciaPerigo = 3f;
    public float velocidadeFuga = 4.5f;
    public float tempoPrevisao = 0.6f;

    [Header("Desvio das paredes")]
    public float margemParede = 0.8f;
    public float distanciaTeste = 1.2f;
    public float suavidadeDirecao = 12f;

    [Header("Estado do gato")]
    public bool fugindo = false;
    public Vector2 direcaoFuga;

    // Componentes usados pelo gato.
    private Rigidbody2D corpo;
    private GameController gameController;

    // Informacoes internas do movimento.
    private Vector2 direcao;
    private Vector2 posicaoInicial;
    private Vector2 direcaoMovimento;
    private float contador;

    void Start()
    {
        // Encontra os componentes necessarios.
        corpo = GetComponent<Rigidbody2D>();
        gameController = FindObjectOfType<GameController>();

        // Guarda a posicao para reiniciar depois.
        posicaoInicial = corpo.position;

        // Comeca andando em uma direcao aleatoria.
        EscolherDirecao();
        direcaoMovimento = direcao;
    }

    void Update()
    {
        // Reinicia a posicao quando o jogador aperta R.
        if (Input.GetKeyDown(KeyCode.R))
            ReiniciarGato();

        // Se o jogo acabou, o gato para.
        if (gameController != null &&
            gameController.jogoTerminou)
        {
            fugindo = false;
            direcaoFuga = Vector2.zero;
            direcaoMovimento = Vector2.zero;
            return;
        }

        // Decide se o gato deve fugir.
        VerificarCachorro();

        // Se nao estiver fugindo, anda aleatoriamente.
        if (!fugindo)
        {
            contador -= Time.deltaTime;

            if (contador <= 0f)
                EscolherDirecao();

            // Evita continuar andando contra uma parede.
            CorrigirDirecaoAleatoria();
        }
    }

    void FixedUpdate()
    {
        // Interrompe o movimento depois do Game Over.
        if (gameController != null &&
            gameController.jogoTerminou)
        {
            corpo.velocity = Vector2.zero;
            return;
        }

        // Escolhe a direcao conforme o estado do gato.
        Vector2 alvo = fugindo ? direcaoFuga : direcao;

        if (alvo.sqrMagnitude > 0.001f)
            alvo.Normalize();

        // Faz a mudanca de direcao de forma suave.
        direcaoMovimento = Vector2.MoveTowards(
            direcaoMovimento,
            alvo,
            suavidadeDirecao * Time.fixedDeltaTime
        );

        // O gato corre mais rapido quando esta fugindo.
        float velocidadeAtual =
            fugindo ? velocidadeFuga : velocidade;

        corpo.velocity = direcaoMovimento * velocidadeAtual;

        // Garante que o gato continue dentro da arena.
        Vector2 posicao = corpo.position;

        posicao.x = Mathf.Clamp(posicao.x, -limiteX, limiteX);
        posicao.y = Mathf.Clamp(posicao.y, -limiteY, limiteY);

        if ((posicao - corpo.position).sqrMagnitude > 0.0001f)
            corpo.position = posicao;
    }

    // Verifica se o cachorro esta perto o suficiente.
    void VerificarCachorro()
    {
        if (cachorro != null)
        {
            float distancia = Vector2.Distance(
                corpo.position,
                cachorro.position
            );

            if (distancia <= distanciaPerigo)
            {
                fugindo = true;
                CalcularFuga();
            }
            else
            {
                fugindo = false;
                direcaoFuga = Vector2.zero;
            }
        }
        else
        {
            fugindo = false;
            direcaoFuga = Vector2.zero;
        }
    }

    // Usa a RNA e procura a melhor rota de fuga.
    void CalcularFuga()
    {
        Vector2 posicaoGato = corpo.position;
        Vector2 posicaoCachorro = cachorro.position;

        // Comeca considerando a posicao atual do cachorro.
        Vector2 posicaoFutura = posicaoCachorro;

        // Se a RNA estiver pronta, consulta sua previsao.
        if (controladorRNA != null &&
            observador != null &&
            controladorRNA.redeTreinada)
        {
            Vector2 previsao = controladorRNA.PreverMovimento(
                observador.movimentoAnterior,
                observador.movimentoAtual
            );

            posicaoFutura += previsao * tempoPrevisao;
        }

        // Combina a posicao atual com a futura.
        Vector2 ameaca = Vector2.Lerp(
            posicaoCachorro,
            posicaoFutura,
            0.6f
        );

        // A direcao ideal seria fugir para longe da ameaca.
        Vector2 fugaIdeal = (posicaoGato - ameaca).normalized;

        // Oito direcoes que o gato pode escolher.
        // Ele avalia as opcoes antes de sair correndo!
        Vector2[] opcoes = new Vector2[]
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,

            new Vector2(1f, 1f).normalized,
            new Vector2(-1f, 1f).normalized,
            new Vector2(1f, -1f).normalized,
            new Vector2(-1f, -1f).normalized
        };

        // Prepara a escolha da melhor direcao.
        float melhorPontuacao = float.NegativeInfinity;
        Vector2 melhorDirecao = Vector2.zero;

        // Calcula a area segura, longe das paredes.
        float margem = Mathf.Min(
            margemParede,
            limiteX * 0.5f,
            limiteY * 0.5f
        );

        float areaX = Mathf.Max(0.1f, limiteX - margem);
        float areaY = Mathf.Max(0.1f, limiteY - margem);

        // Testa cada uma das oito direcoes.
        foreach (Vector2 opcao in opcoes)
        {
            // Verifica onde o gato chegaria nessa direcao.
            Vector2 posicaoTeste =
                posicaoGato + opcao * distanciaTeste;

            // Descarta rotas que saem da area segura.
            if (Mathf.Abs(posicaoTeste.x) > areaX ||
                Mathf.Abs(posicaoTeste.y) > areaY)
                continue;

            // Quanto mais longe da ameaca, melhor.
            float distanciaAmeaca = Vector2.Distance(
                posicaoTeste,
                ameaca
            );

            // Verifica se a rota segue a fuga ideal.
            float alinhamento = Vector2.Dot(opcao, fugaIdeal);

            // Prefere nao mudar de direcao sem necessidade.
            float continuidade = Vector2.Dot(
                opcao,
                direcaoMovimento.normalized
            );

            // Soma os pontos de cada criterio.
            float pontuacao =
                distanciaAmeaca * 2f +
                alinhamento * 1.5f +
                continuidade * 0.3f;

            // Guarda a melhor rota encontrada ate agora.
            if (pontuacao > melhorPontuacao)
            {
                melhorPontuacao = pontuacao;
                melhorDirecao = opcao;
            }
        }

        // Se nenhuma rota foi aceita, volta para dentro.
        if (melhorDirecao == Vector2.zero)
        {
            Vector2 centro = -posicaoGato;

            if (centro.sqrMagnitude > 0.001f)
                melhorDirecao = centro.normalized;
            else
                melhorDirecao = Vector2.up;
        }

        // Usa a melhor direcao encontrada.
        direcaoFuga = melhorDirecao;
    }

    // Evita paredes durante o movimento aleatorio.
    void CorrigirDirecaoAleatoria()
    {
        Vector2 posicao = corpo.position;

        float margem = Mathf.Min(
            margemParede,
            limiteX * 0.5f,
            limiteY * 0.5f
        );

        // Parede da direita: vira para a esquerda.
        if (posicao.x >= limiteX - margem && direcao.x > 0f)
            direcao.x = -Mathf.Abs(direcao.x);

        // Parede da esquerda: vira para a direita.
        if (posicao.x <= -limiteX + margem && direcao.x < 0f)
            direcao.x = Mathf.Abs(direcao.x);

        // Parede de cima: vira para baixo.
        if (posicao.y >= limiteY - margem && direcao.y > 0f)
            direcao.y = -Mathf.Abs(direcao.y);

        // Parede de baixo: vira para cima.
        if (posicao.y <= -limiteY + margem && direcao.y < 0f)
            direcao.y = Mathf.Abs(direcao.y);

        // Mantem a direcao com tamanho padronizado.
        direcao.Normalize();
    }

    // Devolve o gato a sua posicao inicial.
    void ReiniciarGato()
    {
        corpo.velocity = Vector2.zero;
        corpo.angularVelocity = 0f;
        corpo.position = posicaoInicial;

        fugindo = false;
        direcaoFuga = Vector2.zero;

        EscolherDirecao();
        direcaoMovimento = direcao;
    }

    // Sorteia uma direcao para o movimento normal.
    void EscolherDirecao()
    {
        direcao = Random.insideUnitCircle.normalized;

        // Evita escolher uma direcao sem movimento.
        if (direcao.sqrMagnitude < 0.001f)
            direcao = Vector2.right;

        // Define quando faremos outro sorteio.
        contador = tempoMudanca;
    }
}

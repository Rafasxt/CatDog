
using UnityEngine;

// Observa o movimento do cachorro para ajudar a RNA.
public class ObservadorCachorro : MonoBehaviour
{
    [Header("Tempo entre observacoes")]
    public float intervaloObservacao = 0.2f;

    [Header("Movimentos do cachorro")]
    public Vector2 movimentoAnterior;
    public Vector2 movimentoAtual;

    // Quantas vezes o cachorro foi observado.
    public int totalObservacoes = 0;

    // Componentes usados pelo observador.
    private Rigidbody2D corpoCachorro;
    private GameController gameController;

    // Conta o tempo ate a proxima observacao.
    private float contador;

    void Start()
    {
        // Encontra o corpo do cachorro.
        corpoCachorro = GetComponent<Rigidbody2D>();

        // Encontra o controlador do jogo.
        gameController = FindObjectOfType<GameController>();

        // Comeca sem movimentos registrados.
        movimentoAnterior = Vector2.zero;
        movimentoAtual = Vector2.zero;

        // Prepara a primeira observacao.
        contador = intervaloObservacao;
    }

    void Update()
    {
        // Se o jogo terminou, para de observar.
        if (gameController != null &&
            gameController.jogoTerminou)
            return;

        // Diminui o tempo que falta.
        contador -= Time.deltaTime;

        // Chegou a hora de observar o cachorro?
        if (contador <= 0f)
        {
            RegistrarMovimento();

            // Prepara a proxima observacao.
            contador = intervaloObservacao;
        }
    }

    void RegistrarMovimento()
    {
        // Descobre a velocidade atual do cachorro.
        Vector2 velocidade = corpoCachorro.velocity;

        // Comeca considerando que ele esta parado.
        Vector2 direcao = Vector2.zero;

        // Se estiver se movendo, guarda a direcao.
        if (velocidade.sqrMagnitude > 0.01f)
        {
            direcao = velocidade.normalized;
        }

        // O movimento atual vira o anterior.
        movimentoAnterior = movimentoAtual;

        // Guarda a nova direcao.
        movimentoAtual = direcao;

        // Registra mais uma observacao.
        totalObservacoes++;

        // Mostra o resultado a cada 10 observacoes.
        // Nosso pequeno fiscal de movimentos!
        if (totalObservacoes % 10 == 0)
        {
            Debug.Log(
                "Cachorro observado | Anterior: " +
                movimentoAnterior +
                " | Atual: " +
                movimentoAtual
            );
        }
    }
}

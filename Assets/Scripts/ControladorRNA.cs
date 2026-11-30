
using UnityEngine;

// Controla o treinamento e as previsoes da rede neural.
public class ControladorRNA : MonoBehaviour
{
    [Header("Treinamento inicial")]

    // Quantos exemplos a RNA recebe em cada epoca.
    public int quantidadeExemplos = 1000;

    // Quantas vezes repetimos o treinamento.
    public int epocas = 30;

    [Header("Estado da inteligencia artificial")]

    // Indica se o treinamento inicial terminou.
    public bool redeTreinada = false;

    // Guarda a rede neural usada pelo jogo.
    private RedeNeural rede;

    void Start()
    {
        Debug.Log("Iniciando treinamento da IA...");

        // A rede ainda nao terminou de aprender.
        redeTreinada = false;

        // Cria a rede neural.
        rede = new RedeNeural();

        // Inicia o treinamento com exemplos simulados.
        TreinamentoInicial();

        // Avisa que a IA esta pronta para fazer previsoes.
        redeTreinada = true;

        Debug.Log(
            "IA treinada e pronta para realizar previsoes!"
        );
    }

    // Ensina movimentos basicos usando exemplos simulados.
    void TreinamentoInicial()
    {
        // Repete o treinamento pelo numero de epocas.
        for (int epoca = 0; epoca < epocas; epoca++)
        {
            // Apresenta varios exemplos em cada epoca.
            for (int i = 0; i < quantidadeExemplos; i++)
            {
                // Sorteia uma direcao para o cachorro.
                Vector2 movimento = new Vector2(
                    Random.Range(-1, 2),
                    Random.Range(-1, 2)
                );

                // Evita usar uma direcao parada.
                if (movimento == Vector2.zero)
                {
                    movimento = Vector2.right;
                }

                // Mantem o tamanho da direcao padronizado.
                movimento.Normalize();

                // Simula dois movimentos iguais.
                // Cada movimento possui X e Y: 4 entradas.
                float[] entradas = new float[]
                {
                    movimento.x,
                    movimento.y,
                    movimento.x,
                    movimento.y
                };

                // Ensina que o proximo movimento
                // deve continuar na mesma direcao.
                rede.Treinar(entradas, movimento);
            }
        }
    }

    // Recebe dois movimentos e devolve uma previsao.
    public Vector2 PreverMovimento(
        Vector2 movimentoAnterior,
        Vector2 movimentoAtual)
    {
        // Sem rede treinada, nao podemos prever.
        if (!redeTreinada || rede == null)
            return Vector2.zero;

        // Prepara os quatro numeros de entrada.
        float[] entradas = new float[]
        {
            movimentoAnterior.x,
            movimentoAnterior.y,
            movimentoAtual.x,
            movimentoAtual.y
        };

        // Pede a previsao para a rede neural.
        return rede.Prever(entradas);
    }

    // Continua treinando com os movimentos reais.
    public float TreinarMovimentoReal(
        Vector2 movimentoAnterior,
        Vector2 movimentoAtual,
        Vector2 movimentoSeguinte)
    {
        // Verifica se a rede esta disponivel.
        if (!redeTreinada || rede == null)
            return -1f;

        // Os dois movimentos anteriores sao as entradas.
        float[] entradas = new float[]
        {
            movimentoAnterior.x,
            movimentoAnterior.y,
            movimentoAtual.x,
            movimentoAtual.y
        };

        // O terceiro movimento e a resposta correta.
        // A rede aprende e devolve o erro calculado.
        return rede.Treinar(entradas, movimentoSeguinte);
    }
}

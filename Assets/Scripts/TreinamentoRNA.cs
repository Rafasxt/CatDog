
using UnityEngine;

public class TreinamentoRNA : MonoBehaviour
{
    // Quantidade de exemplos de treinamento
    public int quantidadeExemplos = 1000;

    // Quantas vezes a rede percorre os exemplos
    public int epocas = 30;

    // Exemplos separados para avaliacao
    public int exemplosValidacao = 200;

    private RedeNeural rede;

    void Start()
    {
        Debug.Log("=== INICIO DO TREINAMENTO RNA ===");

        // Cria a rede neural
        rede = new RedeNeural();

        // Usa geradores separados para os dois conjuntos
        System.Random sorteioTreino =
            new System.Random(123);

        System.Random sorteioValidacao =
            new System.Random(456);

        // Prepara os exemplos de treinamento
        float[][] entradasTreino =
            new float[quantidadeExemplos][];

        Vector2[] respostasTreino =
            new Vector2[quantidadeExemplos];

        for (int i = 0; i < quantidadeExemplos; i++)
        {
            CriarExemplo(
                sorteioTreino,
                out entradasTreino[i],
                out respostasTreino[i]
            );
        }

        // Prepara exemplos que nao serao treinados
        float[][] entradasValidacao =
            new float[exemplosValidacao][];

        Vector2[] respostasValidacao =
            new Vector2[exemplosValidacao];

        for (int i = 0; i < exemplosValidacao; i++)
        {
            CriarExemplo(
                sorteioValidacao,
                out entradasValidacao[i],
                out respostasValidacao[i]
            );
        }

        // Mede o erro antes de treinar
        float erroAntes = Avaliar(
            entradasValidacao,
            respostasValidacao
        );

        Debug.Log(
            "Erro de validacao ANTES: " +
            erroAntes.ToString("F4")
        );

        // Treina durante varias epocas
        for (int epoca = 1; epoca <= epocas; epoca++)
        {
            float erroTreino = 0f;

            for (int i = 0; i < quantidadeExemplos; i++)
            {
                erroTreino += rede.Treinar(
                    entradasTreino[i],
                    respostasTreino[i]
                );
            }

            erroTreino /= quantidadeExemplos;

            // Mostra resultados a cada 5 epocas
            if (epoca == 1 || epoca % 5 == 0)
            {
                Debug.Log(
                    "Epoca " + epoca +
                    " | Erro treinamento: " +
                    erroTreino.ToString("F4")
                );
            }
        }

        // Mede o erro apos o treinamento
        float erroDepois = Avaliar(
            entradasValidacao,
            respostasValidacao
        );

        Debug.Log(
            "Erro de validacao DEPOIS: " +
            erroDepois.ToString("F4")
        );

        float melhoria = 0f;

        if (erroAntes > 0f)
        {
            melhoria =
                (erroAntes - erroDepois) /
                erroAntes * 100f;
        }

        Debug.Log(
            "Reducao percentual do erro: " +
            melhoria.ToString("F2") + "%"
        );

        Debug.Log("=== FIM DO TREINAMENTO RNA ===");
    }

    // Cria um exemplo de movimento simulado
    void CriarExemplo(
        System.Random sorteio,
        out float[] entradas,
        out Vector2 resposta)
    {
        // Sorteia uma direcao
        float x = sorteio.Next(-1, 2);
        float y = sorteio.Next(-1, 2);

        Vector2 movimento = new Vector2(x, y);

        // Evita movimento parado
        if (movimento == Vector2.zero)
        {
            movimento = Vector2.right;
        }

        // Normaliza movimentos diagonais
        movimento.Normalize();

        // Simula dois movimentos iguais
        entradas = new float[]
        {
            movimento.x,
            movimento.y,
            movimento.x,
            movimento.y
        };

        // O proximo movimento continua igual
        resposta = movimento;
    }

    // Calcula o erro medio em varios exemplos
    float Avaliar(
        float[][] entradas,
        Vector2[] respostas)
    {
        float somaErros = 0f;

        for (int i = 0; i < entradas.Length; i++)
        {
            somaErros += rede.CalcularErro(
                entradas[i],
                respostas[i]
            );
        }

        return somaErros / entradas.Length;
    }
}

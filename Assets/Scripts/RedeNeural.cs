
using UnityEngine;

// Rede neural que tenta prever o proximo movimento do cachorro.
// Usa 4 entradas, 8 neuronios escondidos e 2 saidas.
public class RedeNeural
{
    // Quantidade de neuronios em cada parte da rede.
    private const int entradas = 4;
    private const int ocultos = 8;
    private const int saidas = 2;

    // Os pesos dizem o quanto uma informacao influencia outra.
    private float[,] pesosEntradaOculta;
    private float[,] pesosOcultaSaida;

    // Os biases ajudam a ajustar os resultados dos neuronios.
    private float[] biasOculta;
    private float[] biasSaida;

    // Controla o quanto a rede muda a cada treinamento.
    // Se mudar demais, pode acabar aprendendo tudo errado.
    private float taxaAprendizado = 0.05f;

    // Prepara a rede neural quando ela e criada.
    public RedeNeural()
    {
        // Reserva espaco para guardar os pesos e biases.
        pesosEntradaOculta = new float[entradas, ocultos];
        pesosOcultaSaida = new float[ocultos, saidas];

        biasOculta = new float[ocultos];
        biasSaida = new float[saidas];

        // A rede comeca sem saber muita coisa.
        InicializarPesos();

        Debug.Log("Rede neural inicializada com sucesso!");
    }

    // Sorteia os pesos iniciais da rede.
    private void InicializarPesos()
    {
        // Liga as entradas aos neuronios ocultos.
        for (int i = 0; i < entradas; i++)
        {
            for (int j = 0; j < ocultos; j++)
            {
                pesosEntradaOculta[i, j] =
                    Random.Range(-0.5f, 0.5f);
            }
        }

        // Liga os neuronios ocultos as saidas.
        for (int j = 0; j < ocultos; j++)
        {
            for (int k = 0; k < saidas; k++)
            {
                pesosOcultaSaida[j, k] =
                    Random.Range(-0.5f, 0.5f);
            }
        }
    }

    // Mantem os resultados dos neuronios entre -1 e 1.
    private float Ativacao(float valor)
    {
        return (float)System.Math.Tanh(valor);
    }

    // Ajuda a descobrir quanto cada neuronio precisa mudar.
    private float DerivadaAtivacao(float resultado)
    {
        return 1f - resultado * resultado;
    }

    // Faz as informacoes passarem pela rede ate chegar a uma resposta.
    private void Propagar(
        float[] dadosEntrada,
        out float[] camadaOculta,
        out float[] resultado)
    {
        // Prepara onde vamos guardar os resultados.
        camadaOculta = new float[ocultos];
        resultado = new float[saidas];

        // Primeiro, os 8 neuronios ocultos fazem seus calculos.
        for (int j = 0; j < ocultos; j++)
        {
            float soma = biasOculta[j];

            // Cada neuronio recebe as 4 informacoes de entrada.
            for (int i = 0; i < entradas; i++)
            {
                soma += dadosEntrada[i] *
                        pesosEntradaOculta[i, j];
            }

            camadaOculta[j] = Ativacao(soma);
        }

        // Depois, calculamos as duas respostas finais.
        for (int k = 0; k < saidas; k++)
        {
            float soma = biasSaida[k];

            // As saidas usam o resultado dos 8 neuronios ocultos.
            for (int j = 0; j < ocultos; j++)
            {
                soma += camadaOculta[j] *
                        pesosOcultaSaida[j, k];
            }

            resultado[k] = Ativacao(soma);
        }
    }

    // Faz uma previsao usando o que a rede ja aprendeu.
    // Aqui ela so responde, sem mudar os pesos.
    public Vector2 Prever(float[] dadosEntrada)
    {
        // Precisamos receber exatamente 4 valores.
        if (dadosEntrada == null ||
            dadosEntrada.Length != entradas)
        {
            Debug.LogError(
                "A rede neural precisa de 4 entradas!"
            );

            return Vector2.zero;
        }

        float[] camadaOculta;
        float[] resultado;

        // Passa os movimentos pela rede.
        Propagar(
            dadosEntrada,
            out camadaOculta,
            out resultado
        );

        // Entrega a direcao prevista em X e Y.
        return new Vector2(
            resultado[0],
            resultado[1]
        );
    }

    // Treina a rede comparando a previsao com a resposta correta.
    public float Treinar(
        float[] dadosEntrada,
        Vector2 respostaCorreta)
    {
        // Sem as 4 entradas, nao tem como treinar.
        if (dadosEntrada == null ||
            dadosEntrada.Length != entradas)
        {
            Debug.LogError(
                "Treinamento precisa de 4 entradas!"
            );

            return -1f;
        }

        // Primeiro a rede faz uma previsao.
        float[] camadaOculta;
        float[] resultado;

        Propagar(
            dadosEntrada,
            out camadaOculta,
            out resultado
        );

        // Aqui guardamos a resposta que ela deveria acertar.
        float[] alvo = new float[]
        {
            respostaCorreta.x,
            respostaCorreta.y
        };

        // Calcula o quanto a rede errou nas duas saidas.
        float[] deltaSaida = new float[saidas];
        float erroTotal = 0f;

        for (int k = 0; k < saidas; k++)
        {
            // Compara o resultado com a resposta correta.
            float erro = alvo[k] - resultado[k];

            // Eleva o erro ao quadrado para calcular a media depois.
            erroTotal += erro * erro;

            // Calcula a correcao para essa saida.
            deltaSaida[k] =
                erro * DerivadaAtivacao(resultado[k]);
        }

        // Agora calculamos a parte do erro dos neuronios ocultos.
        float[] deltaOculta = new float[ocultos];

        for (int j = 0; j < ocultos; j++)
        {
            float somaErro = 0f;

            // Cada neuronio tambem teve sua parte no erro.
            for (int k = 0; k < saidas; k++)
            {
                somaErro +=
                    deltaSaida[k] *
                    pesosOcultaSaida[j, k];
            }

            deltaOculta[j] =
                somaErro *
                DerivadaAtivacao(camadaOculta[j]);
        }

        // Ajusta os pesos entre os neuronios ocultos e as saidas.
        for (int j = 0; j < ocultos; j++)
        {
            for (int k = 0; k < saidas; k++)
            {
                pesosOcultaSaida[j, k] +=
                    taxaAprendizado *
                    deltaSaida[k] *
                    camadaOculta[j];
            }
        }

        // Ajusta os biases das saidas.
        for (int k = 0; k < saidas; k++)
        {
            biasSaida[k] +=
                taxaAprendizado * deltaSaida[k];
        }

        // Ajusta os pesos entre as entradas e os neuronios ocultos.
        for (int i = 0; i < entradas; i++)
        {
            for (int j = 0; j < ocultos; j++)
            {
                pesosEntradaOculta[i, j] +=
                    taxaAprendizado *
                    deltaOculta[j] *
                    dadosEntrada[i];
            }
        }

        // Por ultimo, ajusta os biases dos neuronios ocultos.
        for (int j = 0; j < ocultos; j++)
        {
            biasOculta[j] +=
                taxaAprendizado * deltaOculta[j];
        }

        // Devolve o erro medio para acompanhar o aprendizado.
        // Errar faz parte, o importante e ir ajustando.
        return erroTotal / saidas;
    }

    // Mede o erro de uma previsao sem alterar a rede.
    public float CalcularErro(
        float[] dadosEntrada,
        Vector2 respostaCorreta)
    {
        // Pede uma previsao usando o aprendizado atual.
        Vector2 previsao = Prever(dadosEntrada);

        // Descobre a diferenca entre previsao e realidade.
        float erroX = respostaCorreta.x - previsao.x;
        float erroY = respostaCorreta.y - previsao.y;

        // Calcula a media dos erros ao quadrado.
        return (
            erroX * erroX +
            erroY * erroY
        ) / saidas;
    }
}

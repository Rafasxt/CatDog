
using UnityEngine;

public class TestePrevisaoReal : MonoBehaviour
{
    [Header("Objetos usados")]

    // Script que observa o cachorro.
    public ObservadorCachorro observador;

    // Script que controla a rede neural.
    public ControladorRNA controladorRNA;

    [Header("Resultados do teste")]

    // Guarda a previsao mais recente da RNA.
    public Vector2 ultimaPrevisao;

    // Conta quantas previsoes foram feitas.
    public int totalPrevisoes = 0;

    // Guarda o numero da ultima observacao utilizada.
    private int ultimaObservacaoProcessada = 0;

    void Update()
    {
        // Sem os objetos conectados, nao podemos testar.
        if (observador == null || controladorRNA == null)
            return;

        // Espera a rede terminar o treinamento inicial.
        if (!controladorRNA.redeTreinada)
            return;

        // So continua se houver uma observacao nova.
        // A RNA nao precisa responder a mesma pergunta mil vezes!
        if (observador.totalObservacoes <=
            ultimaObservacaoProcessada)
            return;

        // Marca a observacao como utilizada.
        ultimaObservacaoProcessada =
            observador.totalObservacoes;

        // Pede para a IA prever o proximo movimento.
        ultimaPrevisao = controladorRNA.PreverMovimento(
            observador.movimentoAnterior,
            observador.movimentoAtual
        );

        // Registra mais uma previsao.
        totalPrevisoes++;

        // Mostra uma mensagem a cada 10 previsoes.
        if (totalPrevisoes % 10 == 0)
        {
            Debug.Log(
                "RNA | Movimento anterior: " +
                observador.movimentoAnterior +
                " | Movimento atual: " +
                observador.movimentoAtual +
                " | Previsao: " +
                ultimaPrevisao
            );
        }
    }
}

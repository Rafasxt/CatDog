
using UnityEngine;

// Ensina a RNA usando os movimentos reais do cachorro.
public class AprendizadoContinuoRNA : MonoBehaviour
{
    [Header("Objetos usados")]

    // Observa os movimentos do cachorro.
    public ObservadorCachorro observador;

    // Controla a rede neural.
    public ControladorRNA controladorRNA;

    [Header("Resultados do aprendizado")]

    // Quantas vezes a rede foi treinada.
    public int totalTreinamentos = 0;

    // Erro do treinamento mais recente.
    public float ultimoErro = 0f;

    // Media dos erros registrados.
    public float erroMedio = 0f;

    // Guarda dois movimentos anteriores.
    private Vector2 primeiroMovimento;
    private Vector2 segundoMovimento;

    // Controla quais observacoes ja foram utilizadas.
    private int ultimaObservacaoProcessada = 0;

    // Conta quantos movimentos ja foram guardados.
    private int movimentosRegistrados = 0;

    // Soma os erros para calcular a media.
    private float somaErros = 0f;

    void Update()
    {
        // Verifica se os objetos estao conectados.
        if (observador == null || controladorRNA == null)
            return;

        // Espera a RNA terminar o treinamento inicial.
        if (!controladorRNA.redeTreinada)
            return;

        // Nao utiliza a mesma observacao duas vezes.
        if (observador.totalObservacoes <=
            ultimaObservacaoProcessada)
            return;

        // Marca a observacao como processada.
        ultimaObservacaoProcessada =
            observador.totalObservacoes;

        // Pega o movimento mais recente do cachorro.
        Vector2 novoMovimento = observador.movimentoAtual;

        // Primeiro, precisamos guardar dois movimentos.
        if (movimentosRegistrados == 0)
        {
            primeiroMovimento = novoMovimento;
            movimentosRegistrados = 1;
            return;
        }

        if (movimentosRegistrados == 1)
        {
            segundoMovimento = novoMovimento;
            movimentosRegistrados = 2;
            return;
        }

        // Ja temos os movimentos necessarios.
        // Agora podemos ensinar a rede!
        TreinarComMovimento(novoMovimento);
    }

    // Treina a RNA usando tres movimentos consecutivos.
    void TreinarComMovimento(Vector2 novoMovimento)
    {
        // Os dois primeiros movimentos sao as entradas.
        // O terceiro e a resposta que queremos aprender.
        ultimoErro = controladorRNA.TreinarMovimentoReal(
            primeiroMovimento,
            segundoMovimento,
            novoMovimento
        );

        // Erro negativo indica que o treino nao ocorreu.
        if (ultimoErro < 0f)
            return;

        // Conta mais um treinamento realizado.
        totalTreinamentos++;

        // Atualiza a media de todos os erros registrados.
        somaErros += ultimoErro;
        erroMedio = somaErros / totalTreinamentos;

        // Atualiza o historico para a proxima tentativa.
        // A RNA aprende com o passado, sem ficar presa nele!
        primeiroMovimento = segundoMovimento;
        segundoMovimento = novoMovimento;

        // Mostra os resultados a cada 10 treinamentos.
        if (totalTreinamentos % 10 == 0)
        {
            Debug.Log(
                "APRENDIZADO REAL | Treinamentos: " +
                totalTreinamentos +
                " | Ultimo erro: " +
                ultimoErro.ToString("F4") +
                " | Erro medio: " +
                erroMedio.ToString("F4")
            );
        }
    }
}

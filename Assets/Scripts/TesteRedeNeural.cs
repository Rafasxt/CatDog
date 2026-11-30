
using UnityEngine;

public class TesteRedeNeural : MonoBehaviour
{
    void Start()
    {
        // Cria uma nova rede neural
        RedeNeural rede = new RedeNeural();

        // Simula dois movimentos para a direita
        float[] entradas = new float[]
        {
            1f, 0f,
            1f, 0f
        };

        // Solicita uma previsao
        Vector2 previsao = rede.Prever(entradas);

        // Mostra os resultados no Console
        Debug.Log("=== TESTE DA REDE NEURAL ===");

        Debug.Log("Entradas: [1, 0, 1, 0]");

        Debug.Log(
            "Previsao X: " + previsao.x.ToString("F3")
        );

        Debug.Log(
            "Previsao Y: " + previsao.y.ToString("F3")
        );

        Debug.Log("=== FIM DO TESTE ===");
    }
}

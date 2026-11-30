
using UnityEngine;
using TMPro;

// Controla o texto que mostra o aprendizado do gato.
public class InterfaceIA : MonoBehaviour
{
    [Header("Objetos usados")]
    public ControladorRNA controladorRNA;
    public TMP_Text textoAprendeu;

    [Header("Tempo da primeira mensagem")]
    public float tempoExibicao = 3f;

    // Guarda quantos segundos ja passaram.
    private float contador = 0f;

    void Awake()
    {
        // Mostra a primeira mensagem ao iniciar.
        if (textoAprendeu != null)
        {
            textoAprendeu.text = "IA sendo treinada...";
        }
    }

    void Update()
    {
        // Sem texto, nao ha nada para atualizar.
        if (textoAprendeu == null)
            return;

        // Conta o tempo que passou.
        contador += Time.deltaTime;

        // Verifica se a rede neural terminou de treinar.
        bool iaTreinada = controladorRNA != null &&
                          controladorRNA.redeTreinada;

        // So mostra o resultado quando a IA estiver
        // treinada E o tempo minimo tiver passado.
        if (iaTreinada && contador >= tempoExibicao)
        {
            textoAprendeu.text = "O gato Aprendeu!";
        }
        else
        {
            textoAprendeu.text = "IA sendo treinada...";
        }
    }
}

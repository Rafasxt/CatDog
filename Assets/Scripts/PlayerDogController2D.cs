
using UnityEngine;

public class DogController2D : MonoBehaviour
{
    public float velocidade = 4f;

    private Rigidbody2D corpo;
    private Vector2 direcao;

    // Referencia ao controlador de vidas
    private GameManager gameManager;

    // Guarda a posicao inicial do cachorro
    private Vector3 posicaoInicial;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();

        gameManager = FindObjectOfType<GameManager>();

        posicaoInicial = transform.position;
    }

    void Update()
    {
        if (gameManager != null && gameManager.jogoTerminou)
        {
            direcao = Vector2.zero;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        direcao = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        if (gameManager != null && gameManager.jogoTerminou)
        {
            corpo.velocity = Vector2.zero;
            return;
        }

        corpo.velocity = direcao * velocidade;
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        // Verifica se o objeto tocado e o gato
        if (colisao.gameObject.name == "Agent")
        {
            if (gameManager != null)
            {
                gameManager.PerderVida();
            }

            // Para o movimento e separa os personagens
            corpo.velocity = Vector2.zero;
            direcao = Vector2.zero;
            transform.position = posicaoInicial;
        }
    }
}

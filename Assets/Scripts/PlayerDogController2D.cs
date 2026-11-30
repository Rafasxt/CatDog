
using UnityEngine;

public class DogController2D : MonoBehaviour
{
    // Define a velocidade do cachorro
    public float velocidade = 4f;

    // Guarda o componente de fisica do cachorro
    private Rigidbody2D corpo;

    // Guarda a direcao do movimento
    private Vector2 direcao;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Le as teclas A, D ou setas horizontais
        float horizontal = Input.GetAxisRaw("Horizontal");

        // Le as teclas W, S ou setas verticais
        float vertical = Input.GetAxisRaw("Vertical");

        // Define a direcao sem acelerar nas diagonais
        direcao = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        // Aplica a velocidade ao cachorro
        corpo.velocity = direcao * velocidade;
    }
}

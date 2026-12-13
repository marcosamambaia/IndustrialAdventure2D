using UnityEngine;

public class RoboInimigo : MonoBehaviour
{
    [Header("Configuracao do Robo")]
    public float velocidade = 2f;
    public float distanciaParada = 1.5f;

    [Header("Alvo")]
    public Transform jogador;

    private Rigidbody2D rb;
    private float direcao;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Verifica se o jogador foi configurado
        if (jogador == null)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            return;
        }

        // Calcula a distancia horizontal ate o jogador
        float distancia = jogador.position.x - transform.position.x;

        // Persegue o jogador ate chegar perto
        if (Mathf.Abs(distancia) > distanciaParada)
        {
            direcao = Mathf.Sign(distancia);

            rb.linearVelocity = new Vector2(
                direcao * velocidade,
                rb.linearVelocity.y
            );
        }
        else
        {
            // Para quando estiver proximo do jogador
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }
}
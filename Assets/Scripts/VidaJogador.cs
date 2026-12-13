using UnityEngine;
using UnityEngine.UI;

public class VidaJogador : MonoBehaviour
{
    [Header("Sistema de Vida")]
    public int vidaMaxima = 3;
    public int vidaAtual;

    [Header("Barra de Vida")]
    public Slider barraVida;

    [Header("Sistema de Defesa")]
    public KeyCode teclaDefesa = KeyCode.K;
    public float tempoInvulnerabilidade = 1f;

    [Header("Configuracao Visual")]
    public SpriteRenderer visualJogador;

    private bool defendendo = false;
    private bool derrotado = false;
    private float invulneravelAte = 0f;
    private Color corOriginal;

    void Awake()
    {
        vidaAtual = vidaMaxima;

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaAtual;
        }

        // Procura o Sprite Renderer do personagem animado
        if (visualJogador == null)
        {
            Transform visual = transform.Find("VisualJogador");

            if (visual != null)
            {
                visualJogador = visual.GetComponent<SpriteRenderer>();
            }
        }

        if (visualJogador != null)
        {
            corOriginal = visualJogador.color;
        }
        else
        {
            Debug.LogWarning(
                "Sprite Renderer do VisualJogador nao encontrado!"
            );
        }
    }

    void Update()
    {
        if (derrotado)
            return;

        // Segurar K ativa a defesa
        defendendo = Input.GetKey(teclaDefesa);

        // Altera a cor do personagem animado
        if (visualJogador != null)
        {
            visualJogador.color =
                defendendo ? Color.cyan : corOriginal;
        }
    }

    public void ReceberDano(int dano)
    {
        if (derrotado)
            return;

        // Bloqueia o ataque durante a defesa
        if (defendendo)
        {
            Debug.Log("Ataque bloqueado! Defesa ativada.");
            return;
        }

        // Evita danos repetidos rapidamente
        if (Time.time < invulneravelAte)
            return;

        vidaAtual = Mathf.Max(0, vidaAtual - dano);

        if (barraVida != null)
        {
            barraVida.value = vidaAtual;
        }

        invulneravelAte =
            Time.time + tempoInvulnerabilidade;

        Debug.Log(
            "Jogador recebeu dano! Vida: " +
            vidaAtual + "/" + vidaMaxima
        );

        if (vidaAtual <= 0)
        {
            Derrota();
        }
    }

    void Derrota()
    {
        derrotado = true;

        Debug.Log("GAME OVER! Jogador derrotado.");

        MovimentoJogador movimento =
            GetComponent<MovimentoJogador>();

        if (movimento != null)
        {
            movimento.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }

        if (visualJogador != null)
        {
            visualJogador.color = Color.gray;
        }
    }
}
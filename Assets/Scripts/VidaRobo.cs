using UnityEngine;
using UnityEngine.UI;

public class VidaRobo : MonoBehaviour
{
    [Header("Sistema de Vida do Robo")]
    public int vidaMaxima = 10;
    public int vidaAtual;

    [Header("Barra de Vida")]
    public Slider barraVida;

    [Header("Configuracao de Dano")]
    public float tempoInvulnerabilidade = 0.3f;

    [Header("Interface de Vitoria")]
    public GameObject textoVitoria;

    private float invulneravelAte = 0f;
    private bool derrotado = false;

    private SpriteRenderer spriteRenderer;
    private Color corOriginal;

    void Awake()
    {
        vidaAtual = vidaMaxima;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            corOriginal = spriteRenderer.color;
        }

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaAtual;
        }

        // Esconde a mensagem no inicio da fase
        if (textoVitoria != null)
        {
            textoVitoria.SetActive(false);
        }
    }

    public void ReceberDano(int dano)
    {
        if (derrotado)
            return;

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
            "Robo recebeu dano! Vida: " +
            vidaAtual + "/" + vidaMaxima
        );

        if (vidaAtual <= 0)
        {
            Derrota();
            return;
        }

        // Feedback visual ao tomar dano
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.yellow;

            CancelInvoke(nameof(RestaurarCor));

            Invoke(nameof(RestaurarCor), 0.2f);
        }
    }

    void RestaurarCor()
    {
        if (!derrotado && spriteRenderer != null)
        {
            spriteRenderer.color = corOriginal;
        }
    }

    void Derrota()
    {
        derrotado = true;

        Debug.Log(
            "ROBO DERROTADO! FASE CONCLUIDA!"
        );

        RoboInimigo movimento =
            GetComponent<RoboInimigo>();

        if (movimento != null)
        {
            movimento.enabled = false;
        }

        AtaqueRobo ataque =
            GetComponent<AtaqueRobo>();

        if (ataque != null)
        {
            ataque.StopAllCoroutines();
            ataque.enabled = false;
        }

        Rigidbody2D rb =
            GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }

        if (spriteRenderer != null)
        {
            CancelInvoke(nameof(RestaurarCor));
            spriteRenderer.color = Color.gray;
        }

        if (textoVitoria != null)
        {
            textoVitoria.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "TextoVitoria nao configurado no Inspector!"
            );
        }
    }
}
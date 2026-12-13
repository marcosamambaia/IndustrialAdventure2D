using UnityEngine;

public class MovimentoJogador : MonoBehaviour
{
    [Header("Configuracao de Movimento")]
    public float velocidade = 5f;

    [Header("Configuracao de Corrida")]
    public float multiplicadorCorrida = 1.8f;
    public KeyCode teclaCorrer = KeyCode.LeftShift;

    [Header("Configuracao de Ataque")]
    public KeyCode teclaAtaque = KeyCode.J;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip somAtaque;

    [Header("Configuracao de Salto")]
    public float forcaSalto = 8f;
    public Transform verificarChao;
    public float raioVerificacao = 0.2f;
    public LayerMask camadaChao;

    [Header("Configuracao de Animacao")]
    public Animator animator;
    public SpriteRenderer visualJogador;

    private Rigidbody2D rb;
    private float movimentoHorizontal;
    private bool estaNoChao;
    private bool solicitarSalto;
    private bool correndo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movimentoHorizontal = Input.GetAxisRaw("Horizontal");

        correndo =
            Input.GetKey(teclaCorrer) &&
            Mathf.Abs(movimentoHorizontal) > 0.01f;

        // ATAQUE
        if (Input.GetKeyDown(teclaAtaque))
        {
            if (animator != null)
            {
                animator.SetTrigger("Atacar");
            }

            if (audioSource != null && somAtaque != null)
            {
                audioSource.PlayOneShot(somAtaque);
            }
        }

        // ANIMACOES
        if (animator != null)
        {
            bool andando =
                Mathf.Abs(movimentoHorizontal) > 0.01f;

            animator.SetBool("Andando", andando);
            animator.SetBool("Correndo", correndo);
        }

        // VIRAR PERSONAGEM
        if (visualJogador != null)
        {
            if (movimentoHorizontal > 0.01f)
            {
                visualJogador.flipX = false;
            }
            else if (movimentoHorizontal < -0.01f)
            {
                visualJogador.flipX = true;
            }
        }

        // VERIFICAR CHAO
        if (verificarChao != null)
        {
            estaNoChao = Physics2D.OverlapCircle(
                verificarChao.position,
                raioVerificacao,
                camadaChao
            ) != null;
        }

        // PULO
        if (Input.GetKeyDown(KeyCode.Space) &&
            estaNoChao)
        {
            solicitarSalto = true;
        }
    }

    void FixedUpdate()
    {
        float velocidadeAtual = velocidade;

        if (correndo)
        {
            velocidadeAtual *= multiplicadorCorrida;
        }

        rb.linearVelocity = new Vector2(
            movimentoHorizontal * velocidadeAtual,
            rb.linearVelocity.y
        );

        if (solicitarSalto)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaSalto
            );

            solicitarSalto = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (verificarChao != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                verificarChao.position,
                raioVerificacao
            );
        }
    }
}
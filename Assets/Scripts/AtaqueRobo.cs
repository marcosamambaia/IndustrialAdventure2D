using UnityEngine;
using System.Collections;

public class AtaqueRobo : MonoBehaviour
{
    [Header("Configuracao do Ataque")]
    public Transform bracoRobo;
    public Transform jogador;

    public float distanciaAtaque = 1.8f;
    public float intervaloAtaque = 2f;
    public float alcanceBraco = 0.6f;
    public float velocidadeAtaque = 8f;

    [Header("Configuracao de Dano")]
    public int danoAtaque = 1;
    public float distanciaAcerto = 1.8f;

    private Vector3 posicaoInicial;
    private bool atacando = false;
    private float proximoAtaque = 0f;

    private VidaJogador vidaJogador;

    void Start()
    {
        if (bracoRobo != null)
        {
            posicaoInicial = bracoRobo.localPosition;
        }

        if (jogador != null)
        {
            vidaJogador = jogador.GetComponent<VidaJogador>();
        }
    }

    void Update()
    {
        if (jogador == null || bracoRobo == null)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            jogador.position
        );

        if (distancia <= distanciaAtaque &&
            Time.time >= proximoAtaque &&
            !atacando)
        {
            StartCoroutine(ExecutarAtaque());
        }
    }

    IEnumerator ExecutarAtaque()
    {
        atacando = true;

        proximoAtaque = Time.time + intervaloAtaque;

        // Identifica a direcao do jogador
        float direcao = jogador.position.x < transform.position.x
            ? -1f : 1f;

        Vector3 posicaoAtaque = posicaoInicial +
            new Vector3(direcao * alcanceBraco, 0f, 0f);

        // Estende o braco mecanico
        while (Vector3.Distance(
            bracoRobo.localPosition,
            posicaoAtaque) > 0.01f)
        {
            bracoRobo.localPosition = Vector3.MoveTowards(
                bracoRobo.localPosition,
                posicaoAtaque,
                velocidadeAtaque * Time.deltaTime
            );

            yield return null;
        }

        // Verifica se o jogador esta ao alcance do ataque
        if (jogador != null && vidaJogador != null)
        {
            float distanciaAtual = Vector2.Distance(
                transform.position,
                jogador.position
            );

            bool jogadorNaDirecao =
                (jogador.position.x - transform.position.x) * direcao > 0f;

            if (distanciaAtual <= distanciaAcerto &&
                jogadorNaDirecao)
            {
                vidaJogador.ReceberDano(danoAtaque);

                Debug.Log("Robo executou ataque!");
            }
            else
            {
                Debug.Log("Ataque do robo nao acertou o jogador.");
            }
        }

        yield return new WaitForSeconds(0.2f);

        // Recolhe o braco mecanico
        while (Vector3.Distance(
            bracoRobo.localPosition,
            posicaoInicial) > 0.01f)
        {
            bracoRobo.localPosition = Vector3.MoveTowards(
                bracoRobo.localPosition,
                posicaoInicial,
                velocidadeAtaque * Time.deltaTime
            );

            yield return null;
        }

        bracoRobo.localPosition = posicaoInicial;

        atacando = false;
    }
}
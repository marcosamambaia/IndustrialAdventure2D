using UnityEngine;

public class AtaqueJogador : MonoBehaviour
{
    [Header("Configuracao do Ataque")]
    public KeyCode teclaAtaque = KeyCode.J;
    public int danoAtaque = 1;
    public float distanciaAtaque = 1.8f;
    public float intervaloAtaque = 0.6f;

    [Header("Alvo")]
    public Transform robo;

    private VidaRobo vidaRobo;
    private VidaJogador vidaJogador;
    private float proximoAtaque = 0f;

    void Start()
    {
        vidaJogador = GetComponent<VidaJogador>();

        if (robo != null)
        {
            vidaRobo = robo.GetComponent<VidaRobo>();
        }
    }

    void Update()
    {
        // Impede ataques muito rapidos
        if (Time.time < proximoAtaque)
            return;

        // Verifica se a tecla J foi pressionada
        if (Input.GetKeyDown(teclaAtaque))
        {
            ExecutarAtaque();
        }
    }

    void ExecutarAtaque()
    {
        proximoAtaque = Time.time + intervaloAtaque;

        if (robo == null || vidaRobo == null)
        {
            Debug.LogWarning("Robo nao configurado!");
            return;
        }

        // Calcula a distancia entre jogador e robo
        float distancia = Vector2.Distance(
            transform.position,
            robo.position
        );

        if (distancia <= distanciaAtaque)
        {
            vidaRobo.ReceberDano(danoAtaque);

            Debug.Log("Jogador executou ataque!");
        }
        else
        {
            Debug.Log("Ataque falhou! Robo fora do alcance.");
        }
    }
}
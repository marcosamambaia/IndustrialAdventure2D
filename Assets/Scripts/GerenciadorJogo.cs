using UnityEngine;
using TMPro;

public class GerenciadorJogo : MonoBehaviour
{
    public static GerenciadorJogo instancia;

    [Header("Pontuacao")]
    public int pontuacao = 0;

    [Header("Componentes Recuperados")]
    public int componentesColetados = 0;
    public int componentesNecessarios = 3;

    [Header("Interface")]
    public TMP_Text textoPontuacao;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        AtualizarPontuacao();
    }

    public void AdicionarPontos(int pontos)
    {
        pontuacao += pontos;
        componentesColetados++;

        AtualizarPontuacao();

        Debug.Log("Pontuacao total: " + pontuacao);
        Debug.Log("Componentes recuperados: " +
                  componentesColetados + "/" +
                  componentesNecessarios);
    }

    public bool TodosComponentesColetados()
    {
        return componentesColetados >= componentesNecessarios;
    }

    public void ReiniciarComponentes()
    {
        componentesColetados = 0;
    }

    void AtualizarPontuacao()
    {
        if (textoPontuacao != null)
        {
            textoPontuacao.text = "Pontos: " + pontuacao;
        }
    }
}
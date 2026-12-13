using UnityEngine;
using UnityEngine.SceneManagement;

public class PainelControle : MonoBehaviour
{
    [Header("Configuracao do Painel")]
    public int proximaFase = 1;

    private bool faseConcluida = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se o jogador tocou no painel
        if (collision.GetComponent<MovimentoJogador>() == null)
        {
            return;
        }

        // Verifica se existe o gerenciador
        if (GerenciadorJogo.instancia == null)
        {
            Debug.LogError("GerenciadorJogo nao encontrado!");
            return;
        }

        // Verifica se todos os componentes foram coletados
        if (GerenciadorJogo.instancia.TodosComponentesColetados())
        {
            if (!faseConcluida)
            {
                faseConcluida = true;

                Debug.Log("FASE CONCLUIDA!");
                Debug.Log("Todos os componentes recuperados!");

                // Mantém a pontuação, mas reinicia a contagem da fase
                GerenciadorJogo.instancia.ReiniciarComponentes();

                Debug.Log("Carregando proxima fase...");

                // Carrega a próxima fase
                SceneManager.LoadScene(proximaFase);
            }
        }
        else
        {
            int coletados =
                GerenciadorJogo.instancia.componentesColetados;

            int necessarios =
                GerenciadorJogo.instancia.componentesNecessarios;

            Debug.Log(
                "PAINEL BLOQUEADO! Componentes: " +
                coletados + "/" + necessarios
            );
        }
    }
}

using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    [Header("Configuracao do Item")]
    public int pontos = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se o jogador tocou no item
        if (collision.GetComponent<MovimentoJogador>() != null)
        {
            // Adiciona os pontos ao gerenciador
            if (GerenciadorJogo.instancia != null)
            {
                GerenciadorJogo.instancia.AdicionarPontos(pontos);
            }

            Debug.Log("Item coletado! +" + pontos + " pontos");

            // Remove o item coletado
            Destroy(gameObject);
        }
    }
}
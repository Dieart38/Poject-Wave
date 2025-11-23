using UnityEngine;

public class EspinhoAtack : MonoBehaviour
{
    public Rigidbody2D rbEspinho;
    public float velocidadeQueda = 5f;
    void Start()
    {
        rbEspinho.gravityScale = 0;  // Desativa a gravidade no início
    }

   

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            rbEspinho.gravityScale = velocidadeQueda;  // Ativa a gravidade quando o jogador entra no gatilho

            Destroy(gameObject, 2f);  // Destroi o espinho após 2 segundos
        }
    }
}

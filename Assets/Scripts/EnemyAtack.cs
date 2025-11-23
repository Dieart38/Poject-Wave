using UnityEngine;

public class EnemyAtack : MonoBehaviour
{
    public float damage = 10f;
    GameObject player;
    

    // A velocidade do projétil
    public float moveSpeed = 10f; 
    
    // Variável para definir se ele vai para a direita (true) ou esquerda (false)
    public bool shootRight = true; 

    // Variável privada para armazenar a direção constante
    private Vector3 initialDirection;

    void Start()
    {   
        player = GameObject.FindWithTag("Player");
        // Define a direção com base na variável shootRight
        if (shootRight)
        {
            // Direção constante para a direita (X positivo)
            initialDirection = Vector3.right; 
        }
        else
        {
            // Direção constante para a esquerda (X negativo)
            initialDirection = Vector3.left; 
        }
        
        // Se estiver usando 2D, a linha acima funciona, mas o ideal seria usar:
        // initialDirection = shootRight ? Vector2.right : Vector2.left;
    }

    void Update()
    {
        // Move o objeto USANDO A DIREÇÃO CONSTANTE
        // O projétil se move em linha reta horizontalmente
        transform.position += initialDirection * moveSpeed * Time.deltaTime;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player.GetComponent<PlayerController>().currentHP -= damage;

            Destroy(this.gameObject);
            //Debug.Log("Inimigo colidiu com o jogador!");
        }
    }

}

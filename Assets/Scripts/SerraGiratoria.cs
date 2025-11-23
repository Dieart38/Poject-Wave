using UnityEngine;


public class SerraGiratoria : MonoBehaviour
{
    GameObject player;
    public GameObject ponto1;
    public GameObject ponto2;
    private Vector2 targetPosition;
    public float damage = 15f;
    public float speed = 2f;
    public float proximityThreshold = 0.05f; // Ajuste este valor conforme necessário

    public float damageInterval = 0.1f;
    private float timeSinceLastDamage = 0f;
    [SerializeField] private float velocidadeRotacao = 100f;

    void Start()
    {
        targetPosition = ponto1.transform.position; // Define o alvo inicial como ponto2
        player = GameObject.FindWithTag("Player");  // Encontra o objeto com a tag "Player"
    }

    void Update()
    {
        timeSinceLastDamage += Time.deltaTime;       
        transform.Rotate(0, 0, -velocidadeRotacao * Time.deltaTime);
        MovingTrap();
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (timeSinceLastDamage >= damageInterval)
            {
                player.GetComponent<PlayerController>().currentHP -= damage;
                timeSinceLastDamage = 0f; // Reseta o contador de tempo
            }
            

            //Destroy(this.gameObject);
            //Debug.Log("Inimigo colidiu com o jogador!");
        }
    }

    private void MovingTrap()
    {
        // Calcula a distância do objeto até o alvo atual
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);

        // Se estiver perto o suficiente do alvo
        if (distanceToTarget < proximityThreshold) 
        {
            // Se o alvo atual for o ponto1, mude para o ponto2
            if (targetPosition == (Vector2)ponto1.transform.position) 
            {
                targetPosition = ponto2.transform.position;
            }
            // Se o alvo atual for o ponto2, mude para o ponto1
            else if (targetPosition == (Vector2)ponto2.transform.position)
            {
                targetPosition = ponto1.transform.position;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);  // Move a armadilha em direção ao alvo
    }
}

using UnityEngine;

public class MoveTrap : MonoBehaviour
{
    GameObject player;
    public float damage = 15f;
    public float damageInterval = 0.5f;
    private float timeSinceLastDamage = 0f;
    [SerializeField] private float velocidadeRotacao = 100f;

    void Start()
    {
        
        player = GameObject.FindWithTag("Player");  // Encontra o objeto com a tag "Player"
    }

    void Update()
    {
        timeSinceLastDamage += Time.deltaTime;       
        transform.Rotate(0, 0, -velocidadeRotacao * Time.deltaTime);
       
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
}
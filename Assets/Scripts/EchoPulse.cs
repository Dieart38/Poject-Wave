/*using UnityEngine;


public class EchoPulse : MonoBehaviour
{
    // Chamando o evento quando o pulso de eco colide com um alvo
    private void OnTriggerEnter2D(Collider2D other)
    {
        // verifica se o objeto atingido tem a Tag 'EchoTarget'
        if (other.CompareTag("EchoTarget") || other.CompareTag("Espinho"))
        {
            Debug.Log("Pulso Atingiu: " + other.gameObject.name);
            // Tenta obter o script EchoTarget do objeto atingido
            EchoTarget targetScript = other.GetComponent<EchoTarget>();
            EchoTilemap tilemapScript = other.GetComponent<EchoTilemap>();

            if (targetScript != null)
            {
                // Chama o método para revelar o alvo e iniciar a contagem regressiva
               // targetScript.RevealAndStartCountdowm();
                
            }
            if (tilemapScript != null)
            {
                // Chama o método para revelar o alvo e iniciar a contagem regressiva
                tilemapScript.RevealAndStartCountdown();
                
            }
        }
    }
}*/
using UnityEngine;

public class EchoPulse : MonoBehaviour
{
    // Chamando o evento quando o pulso de eco colide com um alvo
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se o objeto atingido tem as tags desejadas
        // Certifique-se de que os seus Tilemaps e Sprites invisíveis tenham uma destas tags!
        if (other.CompareTag("EchoTarget") || other.CompareTag("Espinho"))
        {
            Debug.Log("Pulso Atingiu: " + other.gameObject.name);
            
            // Tenta obter o script unificado (agora chamado EchoTarget) do objeto atingido
            // Nota: Você pode mudar o nome da classe para 'EchoObject' no script, 
            // mas mantive 'EchoTarget' para corresponder ao nome do arquivo que você enviou.
            EchoTarget echoScript = other.GetComponent<EchoTarget>(); 

            // Se o script for encontrado, chama o método de revelação
            if (echoScript != null)
            {
                // **Esta é a chamada correta para o método no script unificado:**
                echoScript.RevealAndStartCountdown(); 
            }
        }
        
        // Opcional: Destrua o projétil de pulso após a colisão.
        // Destroy(gameObject);
    }
}

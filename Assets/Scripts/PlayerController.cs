using UnityEngine;

public class PlayerController : MonoBehaviour
{
     public float moveSpeedX = 0f;
     public float moveSpeedY = 0f;

     public float echoPulseCooldown = 2f;
     private float nextActivationTime = 0f;

     public Transform visualTransform;
     public float maxHP = 100f;
     public float currentHP = 0f;

    // Referência ao objeto de pulso de eco
     [SerializeField] private GameObject echoPulseObject;

    // Referência ao Animator do pulso de eco
     private Animator echoPulseAnimator;

     void Start()
     {
          currentHP = maxHP;
          // Obtém o componente Animator do objeto de pulso de eco
          echoPulseAnimator = echoPulseObject.GetComponent<Animator>();

          // Inicialmente desativa o objeto de pulso de eco
          echoPulseObject.SetActive(false);
     }

     public void ActivateEchoPulse()
     {    
          // Verifica se o pulso de eco pode ser ativado (baseado no cooldown)
          if (Time.time >= nextActivationTime)
        {
            echoPulseObject.SetActive(true); // Ativa o objeto de pulso de eco
            echoPulseAnimator.SetTrigger("StartPulse"); // Chama o Trigger que inicia a animação
            nextActivationTime = Time.time + echoPulseCooldown; // Atualiza o tempoDesativa para reiniciar a animação
            Debug.Log("Pulso de eco ativado!");
        }
          else
          {
               Debug.Log("Pulso de eco em cooldown. Aguarde.");
          }
        
     }

     // movimento do Player
     void WASDMovement()
     {
          // Movimento horizontal
          float horizontal = Input.GetAxis("Horizontal") * moveSpeedX * Time.deltaTime;
          // Movimento vertical
          float vertical = Input.GetAxis("Vertical") * moveSpeedY * Time.deltaTime;

          gameObject.transform.Translate(new Vector3(horizontal * moveSpeedX, vertical * moveSpeedY, 0));

          // flip do sprite do player
          if (horizontal != 0) // Só faz o flip se houver movimento horizontal
        {
            // Se estiver movendo para a direita (X positivo)
            if (horizontal > 0)
            {
                // Garante que a escala X é 1 (normal)
                visualTransform.localScale = new Vector3(1, 1, 1);
            }
            // Se estiver movendo para a esquerda (X negativo)
            else if (horizontal < 0)
            {
                // Inverte a escala X para -1
                visualTransform.localScale = new Vector3(-1, 1, 1);
            }
        }

     }
   
     void Update()
     {
          WASDMovement();
          // Exemplo de ativação do pulso de eco ao pressionar a tecla E
          if (Input.GetKeyDown(KeyCode.E) || Input.GetAxisRaw("Fire1") > 0f )
          {
               ActivateEchoPulse();
          }
     }

}

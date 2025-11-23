using UnityEngine;

public class DisableOnEnd : StateMachineBehaviour
{
   // Chamado no último frame da animação
   public  override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
   {
        // Desativa o GameObject associado ao Animator
    
        animator.gameObject.SetActive(false);
   }
}

using UnityEngine;
using UnityEngine.UI;

public class MoveSliderComponent : MonoBehaviour
{
    // A referência ao componente SliderJoint2D que deve ser atribuída no Inspector.
    public SliderJoint2D sliderJoint;
    
    // JointMotor2D é uma struct e precisa ser reatribuída.
    private JointMotor2D motor;
    
    // Velocidade de movimento (ajustável no Inspector)
    [SerializeField] private float travelSpeed = 1f;

    void Start()
    {
        if (sliderJoint == null)
        {
            Debug.LogError("SliderJoint2D não foi atribuído no Inspector!");
            enabled = false;
            return;
        }
        
        // 1. Obtém o motor atual para modificação
        motor = sliderJoint.motor;
        
        // 2. Define a velocidade inicial (opcional, aqui ele começa indo para o lado positivo)
        motor.motorSpeed = travelSpeed;
        sliderJoint.motor = motor; // Atribui o motor de volta ao Joint
    }

    void Update()
    {
        // Verifica se o componente SliderJoint2D existe
        if (sliderJoint == null) return;
        
        // ATENÇÃO: Corrigido o nome da variável para 'sliderJoint'
        // ATENÇÃO: Corrigido o nome do enum para 'JointLimitState2D'
        
        // Se o limite superior (Upper Limit) for atingido...
        if (sliderJoint.limitState == JointLimitState2D.UpperLimit)
        {
            // Inverte a direção do motor
            motor.motorSpeed = -travelSpeed;
            // É necessário reatribuir o motor ao joint para que a Unity aplique a mudança.
            sliderJoint.motor = motor; 
        }
        // Se o limite inferior (Lower Limit) for atingido...
        else if (sliderJoint.limitState == JointLimitState2D.LowerLimit)
        {
            // Inverte a direção do motor novamente
            motor.motorSpeed = travelSpeed;
            sliderJoint.motor = motor;
        }
    }
}
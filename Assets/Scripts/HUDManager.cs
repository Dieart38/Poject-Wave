using UnityEngine;
using UnityEngine.UI;
public class HUDManager : MonoBehaviour
{
    GameObject jogador;
    public Slider hpBar;
    void Start()
    {
        jogador = GameObject.FindWithTag("Player");
        
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerHP();
    }

    void PlayerHP()
    {
        hpBar.maxValue = jogador.GetComponent<PlayerController>().maxHP;
        hpBar.value = jogador.GetComponent<PlayerController>().currentHP;
    }
}

using UnityEngine;

public class TiroInimigo : MonoBehaviour
{
    [Header("Configurações do Tiro")]
    public Transform pontoDeDisparo;
    public GameObject projetilPrefab;
    public float velocidadeDoProjetil = 10f;

    Rigidbody2D rb;

    [Header("Configurações de Tempo")]
    public float tempoEntreDisparos = 2.0f; // O inimigo atira a cada 2 segundos
    private float tempoProximoDisparo; // Variável interna para controlar o relógio

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Opcional: Se quiser que ele comece esperando, descomente a linha abaixo.
        // tempoProximoDisparo = Time.time + tempoEntreDisparos;
    }

    void Update()
    {
        // VERIFICAÇÃO DO TEMPO
        // Se o relógio do jogo (Time.time) passou do horário agendado para o próximo tiro...
        if (Time.time > tempoProximoDisparo)
        {
            Disparar();
            
            // Agenda o próximo tiro para: Hora Atual + Tempo de Espera
            tempoProximoDisparo = Time.time + tempoEntreDisparos;
        }
    }

    // Dentro da sua função Disparar()

public void Disparar()
{
    if (projetilPrefab == null || pontoDeDisparo == null) 
    {
        Debug.LogError("Faltam referências no Inspector (Prefab ou Ponto)!");
        return;
    }

    // AQUI ESTÁ A MUDANÇA: Usamos Quaternion.identity
    GameObject projetil = Instantiate(projetilPrefab, pontoDeDisparo.position, Quaternion.identity);
    
    // Adiciona velocidade ao projétil (Esta parte já estava correta)
    Rigidbody2D rb = projetil.GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.linearVelocity = pontoDeDisparo.right * velocidadeDoProjetil;
        Destroy(projetil, 5f);
    }
}
}
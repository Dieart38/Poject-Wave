using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;

public class EchoTarget : MonoBehaviour
{
    /*[SerializeField] private float visibilityDuration = 3.0f;
    
    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();

        if (platformCollider != null)
        {
            platformCollider.enabled = true;
            platformCollider.isTrigger = true;
        }
        
        // Define o estado inicial aqui uma única vez
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0f); // Começa transparente
            spriteRenderer.enabled = false; // Começa desligado
        }
    }

    // O Update foi REMOVIDO daqui.

    public void RevealAndStartCountdowm()
    {
        // Se já estiver ativo, reseta para não piscar estranho
        StopAllCoroutines();
        StartCoroutine(FadeIn(0.75f)); 
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(FadeOut(0.5f)); 
    }

    private IEnumerator FadeIn(float duration)
    {
        float counter = 0f;
        
        // Garante que o componente está ligado
        spriteRenderer.enabled = true;
        Color startColor = spriteRenderer.color;

        while (counter < duration)
        {
            counter += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, counter / duration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
        
        StartCoroutine(HideAfterDelay(visibilityDuration));
    }

    private IEnumerator FadeOut(float duration)
    {
        float counter = 0f;
        Color startColor = spriteRenderer.color;

        while (counter < duration)
        {
            counter += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, counter / duration); 
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha); 
            yield return null; 
        }

        // Desliga no final
        spriteRenderer.enabled = false;
    }*/
    // --- 1. CONFIGURAÇÃO (Ajustável no Unity Inspector) ---

    [Tooltip("Tempo em segundos que o objeto ficará totalmente visível.")]
    [SerializeField] private float visibilityDuration = 3.0f; 

    [Tooltip("Tempo em segundos para a transição de aparecimento (Fade In).")]
    [SerializeField] private float fadeInDuration = 0.75f; 

    [Tooltip("Tempo em segundos para a transição de desaparecimento (Fade Out).")]
    [SerializeField] private float fadeOutDuration = 0.5f; 

    // --- 2. COMPONENTES (Usamos 'objectRenderer' para ser genérico) ---

    // Componente de renderização que pode ser Tilemap ou SpriteRenderer
    private Component objectRenderer; 
    private Collider2D objectCollider;
    
    // Variável para guardar a cor inicial, simplificando as operações
    private Color currentColor;


    void Awake()
    {
        // 1. Tenta encontrar Tilemap ou SpriteRenderer
        objectRenderer = GetComponent<Tilemap>();
        if (objectRenderer == null)
        {
            objectRenderer = GetComponent<SpriteRenderer>();
        }

        // 2. Encontra o Collider2D
        objectCollider = GetComponent<Collider2D>();
        
        // --- Configuração Inicial ---

        // Configura o Collider2D (necessário para detectar outros objetos, se for o caso)
        if (objectCollider != null)
        {
            objectCollider.enabled = true;
            objectCollider.isTrigger = true; 
        }

        // Configura a Renderização
        if (objectRenderer != null)
        {
            // Define a cor inicial como totalmente transparente (alpha = 0)
            if (objectRenderer is Tilemap tilemap)
            {
                currentColor = tilemap.color = new Color(1f, 1f, 1f, 0f);
                tilemap.enabled = false; // Começa desligado
            }
            else if (objectRenderer is SpriteRenderer sprite)
            {
                currentColor = sprite.color = new Color(1f, 1f, 1f, 0f);
                sprite.enabled = false; // Começa desligado
            }
        }
        else
        {
            Debug.LogError("EchoObject precisa de um Tilemap ou SpriteRenderer anexado!");
            enabled = false; // Desliga o script se não encontrar o componente necessário
        }
    }
    
    // --- 3. MÉTODO PRINCIPAL DE REVELAÇÃO (Chamado por outro script, como o do Player) ---
    
    /// <summary>
    /// Inicia o ciclo de aparecer, esperar e desaparecer.
    /// Reseta o ciclo se já estiver em andamento.
    /// </summary>
    public void RevealAndStartCountdown()
    {
        // Para qualquer Corrotina anterior (FadeIn/FadeOut/Delay) para evitar conflitos
        StopAllCoroutines(); 
        // Inicia a Corrotina de aparecimento
        StartCoroutine(FadeIn(fadeInDuration)); 
    }

    // --- 4. CORROTINAS (Para Animação Suave) ---

    private IEnumerator FadeIn(float duration)
    {
        float counter = 0f;
        //float startAlpha = GetCurrentAlpha();

        // 1. Liga o componente de renderização se estiver desligado
        SetRendererEnabled(true);
        
        // 2. Animação de Alpha
        while (counter < duration)
        {
            counter += Time.deltaTime;
            // Interpolação suave (Lerp) de transparência
            float alpha = Mathf.Lerp(0f, 1f, counter / duration);
            SetAlpha(alpha);
            yield return null; // Espera um frame
        }

        // 3. Garante que fique totalmente opaco (alpha = 1)
        SetAlpha(1f);

        // 4. Inicia o tempo de espera antes de sumir
        StartCoroutine(HideAfterDelay(visibilityDuration));
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        // Espera o tempo definido antes de começar a sumir
        yield return new WaitForSeconds(delay);
        
        // Inicia a Corrotina de desaparecimento
        StartCoroutine(FadeOut(fadeOutDuration));
    }

    private IEnumerator FadeOut(float duration)
    {
        float counter = 0f;
        float startAlpha = GetCurrentAlpha();

        // 1. Animação de Alpha
        while (counter < duration)
        {
            counter += Time.deltaTime;
            // Interpolação suave (Lerp) de opaco (startAlpha) para transparente (0)
            float alpha = Mathf.Lerp(startAlpha, 0f, counter / duration); 
            SetAlpha(alpha);
            yield return null; // Espera um frame
        }

        // 2. Garante que fique totalmente transparente (alpha = 0)
        SetAlpha(0f);
        
        // 3. Desliga o componente de renderização para otimização
        SetRendererEnabled(false); 
    }

    // --- 5. MÉTODOS AUXILIARES GENÉRICOS ---
    
    // Define o valor Alpha (transparência) do objeto, independente se é Tilemap ou SpriteRenderer
    private void SetAlpha(float alpha)
    {
        if (objectRenderer == null) return;

        currentColor.a = alpha;

        if (objectRenderer is Tilemap tilemap)
        {
            tilemap.color = currentColor;
        }
        else if (objectRenderer is SpriteRenderer sprite)
        {
            sprite.color = currentColor;
        }
    }
    
    // Pega o Alpha atual para começar o Fade de onde parou
    private float GetCurrentAlpha()
    {
        if (objectRenderer == null) return 0f;

        if (objectRenderer is Tilemap tilemap)
        {
            return tilemap.color.a;
        }
        else if (objectRenderer is SpriteRenderer sprite)
        {
            return sprite.color.a;
        }
        return 0f;
    }

    // Liga/Desliga o componente de renderização
    private void SetRendererEnabled(bool enabled)
    {
        if (objectRenderer == null) return;
        
        if (objectRenderer is Tilemap tilemap)
        {
            tilemap.enabled = enabled;
        }
        else if (objectRenderer is SpriteRenderer sprite)
        {
            sprite.enabled = enabled;
        }
    }
}
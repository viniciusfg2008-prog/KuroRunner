using UnityEngine;

/// <summary>
/// Vida extra coletavel. Precisa de um Collider2D marcado como "Is Trigger".
/// O jogador precisa ter a tag "Player" e o componente VidaJogador.
/// Ao coletar, recupera "cura" coracoes, mas SO se o jogador tiver tomado dano.
/// Com a vida cheia (ou morto) o item nao e coletado e continua na fase.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class VidaExtra : MonoBehaviour
{
    [Tooltip("Coracoes recuperados ao coletar (1 = um coracao inteiro)")]
    public float cura = 1f;

    [SerializeField] AudioClip collectSound;
    [SerializeField, Range(0f, 1f)] float soundVolume = 1f;

    [Header("Animacao (flutuar)")]
    [SerializeField] float bobHeight = 0.08f;
    [SerializeField] float bobSpeed = 3f;

    Vector3 startPos;
    bool collected;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (collected) return;
        float offset = Mathf.Sin(Time.time * bobSpeed + startPos.x) * bobHeight;
        transform.position = startPos + Vector3.up * offset;
    }

    void OnTriggerEnter2D(Collider2D other) { Tentar(other); }
    void OnTriggerStay2D(Collider2D other) { Tentar(other); }

    void Tentar(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        VidaJogador vida = other.GetComponentInParent<VidaJogador>();
        if (vida == null || vida.Morto) return;

        // Vida cheia: nao coleta, o item fica para quando o jogador precisar
        if (vida.MeiosAtuais >= vida.MeiosMax) return;

        collected = true;
        vida.Curar(cura);

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position, soundVolume);

        Destroy(gameObject);
    }
}

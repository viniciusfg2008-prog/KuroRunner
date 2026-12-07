using UnityEngine;

/// <summary>
/// Baiacu da Fase 2. Funciona junto com o InimigoPatrulha (que faz ele ir de A ate B e voltar).
/// Em vez do DanoContato, este script controla QUANDO o baiacu pode machucar:
///  - Baiacuzinho (normal)  = nao da dano.
///  - Baiacuzao (inchado)   = da dano ao encostar no jogador.
/// A cada "intervaloDano" segundos ele infla por "duracaoInchado" segundos e depois desincha.
/// O collider acompanha o tamanho do sprite atual.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class BaiacuDano : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite spriteNormal;    // Baiacuzinho
    public Sprite spriteInchado;   // Baiacuzao

    [Header("Dano")]
    [Tooltip("Dano em coracoes (1 = um coracao inteiro)")]
    public float dano = 1f;

    [Tooltip("De quanto em quanto tempo (segundos) ele pode dar dano.")]
    public float intervaloDano = 2f;

    [Tooltip("Quanto tempo (segundos) ele fica inchado (perigoso) em cada ciclo.")]
    public float duracaoInchado = 0.6f;

    [Header("Collider")]
    [Tooltip("Ajusta o BoxCollider2D ao tamanho do sprite atual.")]
    public bool ajustarColliderAoSprite = true;

    SpriteRenderer sr;
    BoxCollider2D box;
    float tempo;
    bool inchado;

    public bool PodeDarDano { get { return inchado; } }

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
    }

    void OnEnable()
    {
        tempo = 0f;
        AplicarEstado(false);
    }

    void Update()
    {
        duracaoInchado = Mathf.Clamp(duracaoInchado, 0.05f, Mathf.Max(0.05f, intervaloDano - 0.05f));

        tempo += Time.deltaTime;
        if (tempo >= intervaloDano) tempo -= intervaloDano;

        // Parte final de cada ciclo = inchado (da dano). O resto = normal (inofensivo).
        bool deveInchar = tempo >= (intervaloDano - duracaoInchado);
        if (deveInchar != inchado) AplicarEstado(deveInchar);
    }

    void AplicarEstado(bool novoInchado)
    {
        inchado = novoInchado;
        if (sr == null) return;

        Sprite s = inchado ? spriteInchado : spriteNormal;
        if (s != null)
        {
            sr.sprite = s;
            if (ajustarColliderAoSprite && box != null)
            {
                box.size = s.bounds.size;
                box.offset = s.bounds.center;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D outro) { Aplicar(outro); }
    void OnTriggerStay2D(Collider2D outro) { Aplicar(outro); }
    void OnCollisionEnter2D(Collision2D col) { Aplicar(col.collider); }
    void OnCollisionStay2D(Collision2D col) { Aplicar(col.collider); }

    void Aplicar(Collider2D outro)
    {
        if (!inchado) return;   // baiacuzinho nao machuca
        VidaJogador vida = outro.GetComponentInParent<VidaJogador>();
        if (vida != null) vida.ReceberDano(dano);
    }
}

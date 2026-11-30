using System.Collections;
using UnityEngine;

/// <summary>
/// Jumppad: toda vez que o jogador pula/passa por cima do bloco, ele e lancado para cima.
/// - Funciona como Trigger (o jogador atravessa/passa por cima) e tambem como colisor solido.
/// - Mantem a velocidade horizontal do jogador, so substitui a velocidade vertical.
/// - Tem um pequeno cooldown para nao lancar varias vezes seguidas no mesmo contato.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Jumppad : MonoBehaviour
{
    [Header("Lancamento")]
    public float forcaLancamento = 20f;        // velocidade vertical aplicada ao jogador
    public bool somenteSeCaindoOuParado = false; // true = ignora se o jogador ja esta subindo mais rapido que a forca
    public float cooldown = 0.2f;              // tempo minimo entre dois lancamentos
    public string tagJogador = "Player";

    [Header("Feedback")]
    public AudioClip somLancamento;
    [Range(0f, 1f)] public float volumeSom = 1f;
    public float escalaYAnimacao = 0.6f;       // quanto o bloco "amassa" ao lancar (1 = sem animacao)
    public float duracaoAnimacao = 0.15f;
    public Color corAtivo = new Color(1f, 1f, 0.6f, 1f);

    private float ultimoLancamento = -999f;
    private Vector3 escalaOriginal;
    private SpriteRenderer sr;
    private Color corOriginal;
    private Coroutine animacao;

    void Reset()
    {
        // Ao adicionar o componente no Editor, deixa o colisor como trigger (jogador "passa por cima")
        var c = GetComponent<Collider2D>();
        if (c != null) c.isTrigger = true;
    }

    void Awake()
    {
        escalaOriginal = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) corOriginal = sr.color;
    }

    void OnTriggerEnter2D(Collider2D outro) { TentarLancar(outro); }
    void OnTriggerStay2D(Collider2D outro) { TentarLancar(outro); }
    void OnCollisionEnter2D(Collision2D col) { TentarLancar(col.collider); }
    void OnCollisionStay2D(Collision2D col) { TentarLancar(col.collider); }

    void TentarLancar(Collider2D outro)
    {
        if (!outro.CompareTag(tagJogador)) return;
        if (Time.time - ultimoLancamento < cooldown) return;

        Rigidbody2D rbJogador = outro.attachedRigidbody;
        if (rbJogador == null) return;

        Vector2 vel = rbJogador.velocity;
        if (somenteSeCaindoOuParado && vel.y > forcaLancamento) return;

        vel.y = forcaLancamento;
        rbJogador.velocity = vel;
        ultimoLancamento = Time.time;

        if (somLancamento != null)
            AudioSource.PlayClipAtPoint(somLancamento, transform.position, volumeSom);

        if (animacao != null) StopCoroutine(animacao);
        animacao = StartCoroutine(AnimarLancamento());
    }

    IEnumerator AnimarLancamento()
    {
        float t = 0f;
        while (t < duracaoAnimacao)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duracaoAnimacao);
            // amassa e volta ao normal
            float f = Mathf.Sin(k * Mathf.PI);
            float y = Mathf.Lerp(1f, escalaYAnimacao, f);
            transform.localScale = new Vector3(escalaOriginal.x, escalaOriginal.y * y, escalaOriginal.z);
            if (sr != null) sr.color = Color.Lerp(corOriginal, corAtivo, f);
            yield return null;
        }
        transform.localScale = escalaOriginal;
        if (sr != null) sr.color = corOriginal;
        animacao = null;
    }

    void OnDisable()
    {
        // garante que o bloco volte ao estado normal se for desativado no meio da animacao
        if (animacao != null)
        {
            transform.localScale = escalaOriginal;
            if (sr != null) sr.color = corOriginal;
            animacao = null;
        }
    }
}

using System;
using UnityEngine;

/// <summary>
/// Vida do jogador em coracoes. Internamente conta em "meios coracoes" (2 por coracao),
/// assim da para ter dano de meio coracao no futuro. Por padrao cada dano tira 1 coracao.
/// Quando a vida zera, mostra a tela de Game Over.
/// </summary>
public class VidaJogador : MonoBehaviour
{
    public const int MeiosPorCoracao = 2;

    [Header("Vida")]
    [Min(1)] public int coracoesMax = 3;
    public float tempoInvulneravel = 1.2f;   // tempo sem levar dano depois de ser atingido

    [Header("Som")]
    public AudioClip somPerderCoracao;       // toca toda vez que um coracao e perdido
    [Range(0f, 1f)] public float volumeSomDano = 1f;

    
[Header("Game Over (opcional - se vazio, e criado sozinho)")]
    public GameOverUI telaGameOver;

    public int CoracoesMax { get { return coracoesMax; } }
    public int MeiosMax { get { return coracoesMax * MeiosPorCoracao; } }
    public int MeiosAtuais { get; private set; }
    public bool Morto { get; private set; }

    /// <summary>Avisa quando a vida muda: (meiosAtuais, meiosMax).</summary>
    public event Action<int, int> AoMudarVida;

    SpriteRenderer sr;
    float invulAte;
    bool piscando;

    void Awake()
    {
        MeiosAtuais = MeiosMax;
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (sr == null || Morto) return;

        bool invulneravel = Time.time < invulAte;
        Color c = sr.color;
        if (invulneravel)
        {
            c.a = Mathf.Sin(Time.time * 40f) > 0f ? 0.35f : 1f;   // pisca ao levar dano
            sr.color = c;
            piscando = true;
        }
        else if (piscando)
        {
            c.a = 1f;
            sr.color = c;
            piscando = false;
        }
    }

    /// <summary>Tira vida. "coracoes" = 1 tira um coracao inteiro. Retorna true se o dano foi aplicado.</summary>
public bool ReceberDano(float coracoes = 1f)
    {
        if (Morto || Time.time < invulAte) return false;

        int coracoesAntes = Mathf.CeilToInt(MeiosAtuais / (float)MeiosPorCoracao);

        int meios = Mathf.Max(1, Mathf.RoundToInt(coracoes * MeiosPorCoracao));
        MeiosAtuais = Mathf.Max(0, MeiosAtuais - meios);
        invulAte = Time.time + tempoInvulneravel;

        int coracoesDepois = Mathf.CeilToInt(MeiosAtuais / (float)MeiosPorCoracao);
        if (coracoesDepois < coracoesAntes) TocarSomPerderCoracao();

        if (AoMudarVida != null) AoMudarVida(MeiosAtuais, MeiosMax);
        if (MeiosAtuais <= 0) Morrer();
        return true;
    }

    void TocarSomPerderCoracao()
    {
        if (somPerderCoracao == null) return;
        Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(somPerderCoracao, pos, volumeSomDano);
    }

    public void Curar(float coracoes = 1f)
    {
        if (Morto) return;
        int meios = Mathf.Max(1, Mathf.RoundToInt(coracoes * MeiosPorCoracao));
        MeiosAtuais = Mathf.Min(MeiosMax, MeiosAtuais + meios);
        if (AoMudarVida != null) AoMudarVida(MeiosAtuais, MeiosMax);
    }

    void Morrer()
    {
        Morto = true;

        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f;
            sr.color = c;
        }

        var movimento = GetComponent<KuroMovimento>();
        if (movimento != null) movimento.enabled = false;

        if (telaGameOver != null) telaGameOver.Exibir();
        else GameOverUI.Mostrar();
    }

    // Para testar no Play: clique com o botao direito no componente e escolha a opcao.
    [ContextMenu("Testar: levar 1 de dano")]
    void TestarDano() { invulAte = 0f; ReceberDano(1f); }
}

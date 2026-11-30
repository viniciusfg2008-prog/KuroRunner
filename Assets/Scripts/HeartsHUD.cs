using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mostra os coracoes de vida. Fica exatamente onde o objeto "Coracoes" foi posicionado dentro do Canvas (posicao, ancora e pivot do RectTransform sao respeitados).
/// Usa os sprites cheio / meio / vazio. Se algum sprite nao for atribuido, desenha um coracao simples por codigo.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class HeartsHUD : MonoBehaviour
{
    public VidaJogador jogador;

    [Header("Sprites (opcional)")]
    public Sprite coracaoCheio;
    public Sprite coracaoMeio;
    public Sprite coracaoVazio;

    [Header("Layout")]
    public float tamanho = 90f;
    public float espaco = 14f;

    Image[] imagens;



    void Start()
    {
        if (jogador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) jogador = go.GetComponent<VidaJogador>();
        }
        if (jogador == null) { enabled = false; return; }

        if (coracaoCheio == null) coracaoCheio = CriarSprite(0);
        if (coracaoMeio == null) coracaoMeio = CriarSprite(1);
        if (coracaoVazio == null) coracaoVazio = CriarSprite(2);

        Construir(jogador.CoracoesMax);
        jogador.AoMudarVida += Atualizar;
        Atualizar(jogador.MeiosAtuais, jogador.MeiosMax);
    }

    void OnDestroy()
    {
        if (jogador != null) jogador.AoMudarVida -= Atualizar;
    }

    void Construir(int quantidade)
    {
        var rt = (RectTransform)transform;
        rt.sizeDelta = new Vector2(quantidade * tamanho + (quantidade - 1) * espaco, tamanho);

        imagens = new Image[quantidade];
        for (int i = 0; i < quantidade; i++)
        {
            var go = new GameObject("Coracao" + (i + 1), typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = new Vector2(0f, 0.5f);
            r.pivot = new Vector2(0f, 0.5f);
            r.sizeDelta = new Vector2(tamanho, tamanho);
            r.anchoredPosition = new Vector2(i * (tamanho + espaco), 0f);

            var img = go.GetComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            imagens[i] = img;
        }
    }

    void Atualizar(int meiosAtuais, int meiosMax)
    {
        if (imagens == null) return;
        for (int i = 0; i < imagens.Length; i++)
        {
            int meios = Mathf.Clamp(meiosAtuais - i * VidaJogador.MeiosPorCoracao, 0, VidaJogador.MeiosPorCoracao);
            imagens[i].sprite = meios >= 2 ? coracaoCheio : (meios == 1 ? coracaoMeio : coracaoVazio);
        }
    }

    // Coracao simples desenhado por codigo (0 = cheio, 1 = meio, 2 = vazio)
    static Sprite CriarSprite(int modo)
    {
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color corCheio = new Color(0.92f, 0.16f, 0.22f, 1f);
        Color bordaCheio = new Color(0.40f, 0.04f, 0.08f, 1f);
        Color corVazio = new Color(0.22f, 0.22f, 0.25f, 0.85f);
        Color bordaVazio = new Color(0.55f, 0.55f, 0.6f, 1f);
        Color nada = new Color(0f, 0f, 0f, 0f);

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float px = ((x + 0.5f) / n - 0.5f) * 2.5f;
                float py = ((y + 0.5f) / n - 0.5f) * 2.5f + 0.1f;
                float a = px * px + py * py - 1f;
                float f = a * a * a - px * px * py * py * py;   // <= 0 dentro do coracao

                Color c = nada;
                if (f <= 0f)
                {
                    bool borda = f > -0.12f;
                    bool cheio = modo == 0 || (modo == 1 && x < n / 2);
                    c = cheio ? (borda ? bordaCheio : corCheio) : (borda ? bordaVazio : corVazio);
                }
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
    }
}

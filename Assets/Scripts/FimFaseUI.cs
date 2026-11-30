using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tela de fim de fase (mesmo estilo do Game Over). Cria o proprio Canvas por cima de tudo,
/// pausa o jogo, mostra as moedas coletadas e os botoes "Proxima fase" (se existir) e "Menu".
/// </summary>
public class FimFaseUI : MonoBehaviour
{
    public static FimFaseUI Instance { get; private set; }

    public string cenaMenu = "Menu";
    public string titulo = "FASE CONCLUIDA!";
    public string tituloUltimaFase = "VOCE ZEROU O JOGO!";
    public TMP_FontAsset fonte;

    GameObject raiz;
    string proximaCena;

    void Awake() { Instance = this; }

    /// <summary>Mostra a tela. proximaCena vazio/nulo = nao ha proxima fase (so aparece o botao Menu).</summary>
    public static void Mostrar(string proximaCena, int moedasFase, int moedasTotal)
    {
        if (Instance == null)
            new GameObject("FimFaseUI").AddComponent<FimFaseUI>();
        Instance.Exibir(proximaCena, moedasFase, moedasTotal);
    }

    public void Exibir(string proxima, int moedasFase, int moedasTotal)
    {
        if (raiz != null) return;
        proximaCena = proxima;
        Time.timeScale = 0f;
        Construir(moedasFase, moedasTotal);
    }

    void Construir(int moedasFase, int moedasTotal)
    {
        // Reaproveita a fonte da tela de Game Over se nenhuma foi definida aqui
        if (fonte == null && GameOverUI.Instance != null) fonte = GameOverUI.Instance.fonte;

        bool temProxima = !string.IsNullOrEmpty(proximaCena);

        raiz = new GameObject("FimFaseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        raiz.transform.SetParent(transform, false);

        var canvas = raiz.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        var scaler = raiz.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Fundo escuro que cobre a tela toda e bloqueia cliques no jogo
        var fundo = new GameObject("Fundo", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(raiz.transform, false);
        var rtFundo = (RectTransform)fundo.transform;
        rtFundo.anchorMin = Vector2.zero;
        rtFundo.anchorMax = Vector2.one;
        rtFundo.offsetMin = rtFundo.offsetMax = Vector2.zero;
        fundo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);

        CriarTexto(raiz.transform, temProxima ? titulo : tituloUltimaFase, 120f, new Vector2(0f, 330f), new Vector2(1600f, 180f), new Color(0.35f, 0.9f, 0.5f, 1f));
        CriarTexto(raiz.transform, "Moedas nesta fase: " + moedasFase, 64f, new Vector2(0f, 175f), new Vector2(1400f, 90f), new Color(1f, 0.85f, 0.25f, 1f));
        CriarTexto(raiz.transform, "Total guardado: " + moedasTotal, 52f, new Vector2(0f, 95f), new Vector2(1400f, 80f), Color.white);

        float y = -60f;
        if (temProxima)
        {
            CriarBotao(raiz.transform, "Proxima fase", new Vector2(0f, y), ProximaFase);
            y -= 160f;
        }
        CriarBotao(raiz.transform, "Menu", new Vector2(0f, y), VoltarMenu);
    }

    TextMeshProUGUI CriarTexto(Transform pai, string conteudo, float tamanhoFonte, Vector2 pos, Vector2 tamanho, Color cor)
    {
        var go = new GameObject("Texto", typeof(RectTransform));
        go.transform.SetParent(pai, false);

        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.fontSize = tamanhoFonte;
        t.alignment = TextAlignmentOptions.Center;
        t.color = cor;
        t.raycastTarget = false;
        if (fonte != null) t.font = fonte;

        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamanho;
        return t;
    }

    void CriarBotao(Transform pai, string rotulo, Vector2 pos, UnityAction acao)
    {
        var go = new GameObject("Botao " + rotulo, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(pai, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(560f, 120f);

        var img = go.GetComponent<Image>();
        img.color = new Color(0.16f, 0.5f, 0.82f, 1f);

        var botao = go.GetComponent<Button>();
        botao.targetGraphic = img;
        botao.onClick.AddListener(acao);

        CriarTexto(go.transform, rotulo, 56f, Vector2.zero, rt.sizeDelta, Color.white);
    }

    void ProximaFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(proximaCena);
    }

    void VoltarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaMenu);
    }
}

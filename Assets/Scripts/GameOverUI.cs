using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tela de Game Over. Cria o proprio Canvas por cima de tudo, pausa o jogo e mostra
/// os botoes "Tentar de novo" e "Menu".
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    public string cenaMenu = "Menu";
    public string titulo = "GAME OVER";
    public TMP_FontAsset fonte;

    GameObject raiz;

    void Awake() { Instance = this; }

    /// <summary>Mostra a tela de Game Over (cria o objeto se a cena ainda nao tiver um).</summary>
    public static void Mostrar()
    {
        if (Instance == null)
            new GameObject("GameOverUI").AddComponent<GameOverUI>();
        Instance.Exibir();
    }

    public void Exibir()
    {
        if (raiz != null) return;
        Time.timeScale = 0f;
        Construir();
    }

    void Construir()
    {
        raiz = new GameObject("GameOverCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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

        CriarTexto(raiz.transform, titulo, 140f, new Vector2(0f, 190f), new Vector2(1400f, 200f), new Color(0.95f, 0.25f, 0.3f, 1f));
        CriarBotao(raiz.transform, "Tentar de novo", new Vector2(0f, 20f), Reiniciar);
        CriarBotao(raiz.transform, "Menu", new Vector2(0f, -140f), VoltarMenu);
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

    void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void VoltarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaMenu);
    }
}

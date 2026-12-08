using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Controles na tela para celular (tela deitada). Desenha tudo sozinho:
///  - GameData.ControleJoystick == true  -> JOYSTICK (esquerda) + botao PULAR (direita)
///  - GameData.ControleJoystick == false -> SETAS esquerda/direita + botao PULAR (direita)
/// Some quando o jogo esta pausado (menu de pause, game over, etc.) e volta sozinho.
/// O KuroMovimento le ControlesMobile.EixoX e ControlesMobile.ConsumirPulo().
///
/// COMO USAR: um GameObject vazio "ControlesMobile" com este script em cada fase.
/// </summary>
public class ControlesMobile : MonoBehaviour
{
    /// <summary>-1 (esquerda) ... 0 ... 1 (direita), vindo do joystick ou das setas.</summary>
    public static float EixoX { get; private set; }

    static bool puloSolicitado;

    /// <summary>Retorna true uma unica vez por toque no botao PULAR.</summary>
    public static bool ConsumirPulo()
    {
        bool r = puloSolicitado;
        puloSolicitado = false;
        return r;
    }

    [Header("Visual (opcional)")]
    [SerializeField] TMP_FontAsset font;
    [SerializeField] Color corBase = new Color(1f, 1f, 1f, 0.28f);
    [SerializeField] Color corBasePressionada = new Color(1f, 1f, 1f, 0.55f);
    [SerializeField] Color corAlca = new Color(1f, 1f, 1f, 0.70f);
    [SerializeField] Color corIconePulo = new Color(1f, 1f, 1f, 0.85f);

    [Header("Joystick")]
    [Tooltip("Abaixo disso o joystick conta como parado.")]
    [SerializeField] float zonaMorta = 0.2f;

    GameObject joystickRoot, setasRoot, puloRoot;
    Sprite circulo, setaCima;
    int estado = -1;

    bool esquerdaSegurando, direitaSegurando;
    float eixoJoystick;

    // ------------------------------------------------------------------ ciclo de vida

    void Awake()
    {
        EixoX = 0f;
        puloSolicitado = false;
        circulo = CriarCirculo(128);
        setaCima = CriarSetaCima(128);
        BuildUI();
    }

    void OnDestroy()
    {
        EixoX = 0f;
        puloSolicitado = false;
    }

    void Update()
    {
        bool visivel = Time.timeScale > 0f && !PauseMenu.IsPaused;
        bool joystick = GameData.ControleJoystick;

        int novo = (visivel ? 1 : 0) + (joystick ? 2 : 0);
        if (novo == estado) return;
        estado = novo;

        // Desativar um controle solta o toque dele (OnDisable zera o eixo).
        joystickRoot.SetActive(visivel && joystick);
        setasRoot.SetActive(visivel && !joystick);
        puloRoot.SetActive(visivel);

        if (!visivel) { esquerdaSegurando = direitaSegurando = false; eixoJoystick = 0f; Atualizar(); }
    }

    void Atualizar()
    {
        float x;
        if (GameData.ControleJoystick)
            x = Mathf.Abs(eixoJoystick) < zonaMorta ? 0f : eixoJoystick;
        else
            x = (direitaSegurando ? 1f : 0f) - (esquerdaSegurando ? 1f : 0f);
        EixoX = Mathf.Clamp(x, -1f, 1f);
    }

    // ------------------------------------------------------------------ construcao da UI

    void BuildUI()
    {
        GameObject canvasGO = new GameObject("ControlesCanvas", typeof(RectTransform), typeof(Canvas),
                                             typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = LayerMask.NameToLayer("UI");
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50; // acima do HUD, abaixo do menu de pause (200)

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f; // casa pela altura (tela deitada)

        RectTransform raiz = (RectTransform)canvasGO.transform;
        BuildJoystick(raiz);
        BuildSetas(raiz);
        BuildPulo(raiz);
    }

    void BuildJoystick(RectTransform raiz)
    {
        // Zona de toque grande (invisivel) no canto inferior esquerdo.
        RectTransform zona = NewRect("Joystick", raiz);
        Posicionar(zona, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(900f, 650f));
        Image zonaImg = zona.gameObject.AddComponent<Image>();
        zonaImg.color = new Color(0f, 0f, 0f, 0f);
        joystickRoot = zona.gameObject;

        Image fundo = NewImage("Base", zona, corBase);
        Posicionar(fundo.rectTransform, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(270f, 270f), new Vector2(340f, 340f));
        fundo.raycastTarget = false;

        Image alca = NewImage("Alca", fundo.rectTransform, corAlca);
        Posicionar(alca.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 150f));
        alca.raycastTarget = false;

        AreaJoystick area = zona.gameObject.AddComponent<AreaJoystick>();
        area.baseRect = fundo.rectTransform;
        area.alca = alca.rectTransform;
        area.raio = 100f;
        area.aoMudar = v => { eixoJoystick = v; Atualizar(); };
    }

    void BuildSetas(RectTransform raiz)
    {
        RectTransform grupo = NewRect("Setas", raiz);
        Stretch(grupo);
        setasRoot = grupo.gameObject;

        CriarBotaoSegurar("SetaEsquerda", grupo, "<", 130f, new Vector2(0f, 0f), new Vector2(190f, 230f),
                          new Vector2(250f, 250f), corBase, corBasePressionada, v => { esquerdaSegurando = v; Atualizar(); });
        CriarBotaoSegurar("SetaDireita", grupo, ">", 130f, new Vector2(0f, 0f), new Vector2(480f, 230f),
                          new Vector2(250f, 250f), corBase, corBasePressionada, v => { direitaSegurando = v; Atualizar(); });
    }

void BuildPulo(RectTransform raiz)
    {
        RectTransform grupo = NewRect("Pulo", raiz);
        Stretch(grupo);
        puloRoot = grupo.gameObject;

        // Mesmo estilo do joystick: circulo transparente com uma seta pra cima.
        CriarBotaoSegurar("BotaoPular", grupo, "", 60f, new Vector2(1f, 0f), new Vector2(-270f, 270f),
                          new Vector2(300f, 300f), corBase, corBasePressionada, v => { if (v) puloSolicitado = true; });

        Transform botao = grupo.Find("BotaoPular");
        Image icone = NewImage("Icone", botao, corIconePulo);
        icone.sprite = setaCima;
        icone.raycastTarget = false;
        Posicionar(icone.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(170f, 170f));
    }

    void CriarBotaoSegurar(string nome, RectTransform pai, string texto, float tamanhoFonte, Vector2 ancora,
                           Vector2 posicao, Vector2 tamanho, Color normal, Color pressionado, Action<bool> aoMudar)
    {
        Image img = NewImage(nome, pai, normal);
        Posicionar(img.rectTransform, ancora, new Vector2(0.5f, 0.5f), posicao, tamanho);

        TextMeshProUGUI t = NewText("Texto", img.rectTransform, texto, tamanhoFonte);
        Stretch(t.rectTransform);

        BotaoSegurar b = img.gameObject.AddComponent<BotaoSegurar>();
        b.img = img;
        b.corNormal = normal;
        b.corPressionada = pressionado;
        b.aoMudar = aoMudar;
    }

    // ------------------------------------------------------------------ componentes de toque

    class AreaJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform baseRect, alca;
        public float raio = 100f;
        public Action<float> aoMudar;

        public void OnPointerDown(PointerEventData e) { Mover(e); }
        public void OnDrag(PointerEventData e) { Mover(e); }
        public void OnPointerUp(PointerEventData e) { Soltar(); }
        void OnDisable() { Soltar(); }

        void Mover(PointerEventData e)
        {
            Vector2 p;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, e.position, e.pressEventCamera, out p);
            p = Vector2.ClampMagnitude(p, raio);
            if (alca != null) alca.anchoredPosition = p;
            if (aoMudar != null) aoMudar(p.x / raio);
        }

        void Soltar()
        {
            if (alca != null) alca.anchoredPosition = Vector2.zero;
            if (aoMudar != null) aoMudar(0f);
        }
    }

    class BotaoSegurar : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Image img;
        public Color corNormal, corPressionada;
        public Action<bool> aoMudar;
        bool ativo;

        public void OnPointerDown(PointerEventData e) { Definir(true); }
        public void OnPointerUp(PointerEventData e) { Definir(false); }
        public void OnPointerExit(PointerEventData e) { Definir(false); }
        void OnDisable() { Definir(false); }

        void Definir(bool v)
        {
            if (ativo == v) return;
            ativo = v;
            if (img != null) img.color = v ? corPressionada : corNormal;
            if (aoMudar != null) aoMudar(v);
        }
    }

    // ------------------------------------------------------------------ utilitarios

    static Sprite CriarCirculo(int tamanho)
    {
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float r = tamanho * 0.5f;
        Color[] pixels = new Color[tamanho * tamanho];
        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                pixels[y * tamanho + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(r - d));
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f);
    }

static Sprite CriarSetaCima(int tamanho)
    {
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Vector2 a = new Vector2(0.18f, 0.32f);
        Vector2 b = new Vector2(0.50f, 0.68f);
        Vector2 c = new Vector2(0.82f, 0.32f);
        float espessura = 0.085f;
        Color[] pixels = new Color[tamanho * tamanho];
        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                Vector2 p = new Vector2((x + 0.5f) / tamanho, (y + 0.5f) / tamanho);
                float d = Mathf.Min(DistanciaSegmento(p, a, b), DistanciaSegmento(p, b, c));
                pixels[y * tamanho + x] = new Color(1f, 1f, 1f, Mathf.Clamp01((espessura - d) * tamanho));
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f);
    }

    static float DistanciaSegmento(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }


    RectTransform NewRect(string nome, Transform pai)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(pai, false);
        return (RectTransform)go.transform;
    }

    Image NewImage(string nome, Transform pai, Color cor)
    {
        RectTransform rt = NewRect(nome, pai);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = circulo;
        img.color = cor;
        return img;
    }

    TextMeshProUGUI NewText(string nome, Transform pai, string conteudo, float tamanho)
    {
        RectTransform rt = NewRect(nome, pai);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.fontSize = tamanho;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        if (font != null) t.font = font;
        return t;
    }

    static void Posicionar(RectTransform rt, Vector2 ancora, Vector2 pivo, Vector2 posicao, Vector2 tamanho)
    {
        rt.anchorMin = ancora;
        rt.anchorMax = ancora;
        rt.pivot = pivo;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}

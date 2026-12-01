using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Menu de pause (layout pensado para celular deitado). Congela o jogo (timeScale 0) e mostra 4 botoes:
/// CONTINUAR, LOJA, CONFIGURACOES e MENU.
///
/// A Loja e as Configuracoes sao desenhadas aqui mesmo (por cima da fase) e usam o GameData,
/// entao moedas, skins, volumes e tipo de controle ficam sempre em sincronia com o Menu principal.
///
/// COMO USAR
/// 1) Crie um GameObject VAZIO na cena da fase (ex.: "PauseMenu") e adicione este script.
/// 2) Arraste o botao de pause do HUD para o campo "Pause Button".
/// </summary>
public class PauseMenu : MonoBehaviour
{
    enum State { Playing, Paused, Shop, Settings }

    public static PauseMenu Instance { get; private set; }
    /// <summary>True enquanto a fase esta pausada (inclusive dentro da loja/configuracoes).</summary>
    public static bool IsPaused { get; private set; }

    [Header("Cenas (precisam estar no Build Settings)")]
    [SerializeField] string menuSceneName = "Menu";

    [Header("Botao de pause do HUD")]
    [SerializeField] Button pauseButton;

    [Header("Comportamento")]
    [Tooltip("Silencia o audio da fase enquanto o jogo esta pausado.")]
    [SerializeField] bool pauseAudio = true;
    [Tooltip("Botao voltar do Android (Esc) abre/fecha o pause.")]
    [SerializeField] bool useBackKey = true;
    [Tooltip("Pausa sozinho quando o jogador sai do app (home / ligacao).")]
    [SerializeField] bool autoPauseWhenAppLoseFocus = true;

    [Header("Visual (opcional)")]
    [SerializeField] TMP_FontAsset font;
    [SerializeField] Sprite panelSprite;
    [SerializeField] Sprite buttonSprite;
    [Tooltip("Sprite mostrado nos cartoes da loja. Se vazio, usa o sprite da Kuro.")]
    [SerializeField] Sprite skinSprite;
    [SerializeField] Color dimColor = new Color(0f, 0f, 0f, 0.65f);
    [SerializeField] Color panelColor = new Color(0.10f, 0.11f, 0.16f, 0.97f);
    [SerializeField] Color continueColor = new Color(0.20f, 0.65f, 0.35f, 1f);
    [SerializeField] Color shopColor = new Color(0.95f, 0.65f, 0.15f, 1f);
    [SerializeField] Color settingsColor = new Color(0.30f, 0.50f, 0.80f, 1f);
    [SerializeField] Color menuColor = new Color(0.75f, 0.25f, 0.25f, 1f);
    [SerializeField] Color backColor = new Color(0.20f, 0.55f, 0.85f, 1f);
    [SerializeField] Color selectedColor = new Color(0.25f, 0.75f, 0.50f, 1f);
    [SerializeField] Color unselectedColor = new Color(0.35f, 0.37f, 0.45f, 1f);

    [Header("Eventos")]
    public UnityEvent onPause;
    public UnityEvent onResume;
    [Tooltip("Chame aqui seu salvamento, se tiver um alem do PlayerPrefs.")]
    public UnityEvent onBeforeLeaveToMenu;
    [Tooltip("Disparado quando a loja fecha.")]
    public UnityEvent onShopClosed;

    State state = State.Playing;
    float previousTimeScale = 1f;

    GameObject canvasGO, pausePanel, settingsPanel, shopPanel;
    Button joystickBtn, buttonsBtn;
    Slider musicSlider, sfxSlider;
    TextMeshProUGUI coinsText;
    RectTransform shopList;

    SpriteRenderer playerSr;
    VidaJogador playerLife;

    // ------------------------------------------------------------------ ciclo de vida

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[PauseMenu] Ja existe outro PauseMenu na cena. Este sera desativado.");
            enabled = false;
            return;
        }
        Instance = this;

        BuildUI();
        canvasGO.SetActive(false);

        if (pauseButton != null)
            pauseButton.onClick.AddListener(Pause);
    }

    void Start()
    {
        EnsureEventSystem();

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerSr = player.GetComponent<SpriteRenderer>();
            playerLife = player.GetComponent<VidaJogador>();
        }
        ApplySkinToPlayer();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        ResetGlobals();
        if (pauseButton != null)
            pauseButton.onClick.RemoveListener(Pause);
    }

    void Update()
    {
        if (!useBackKey || !BackPressed()) return;

        switch (state)
        {
            case State.Playing: Pause(); break;
            case State.Paused: Resume(); break;
            case State.Shop:
            case State.Settings: BackToPause(); break;
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && autoPauseWhenAppLoseFocus && state == State.Playing)
            Pause();
    }

    static bool BackPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    // ------------------------------------------------------------------ API publica

    public void Pause()
    {
        if (state != State.Playing) return;
        if (playerLife != null && playerLife.Morto) return; // Game Over ja esta na tela
        if (Time.timeScale <= 0f) return;                   // jogo ja parado por outra tela

        IsPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        if (pauseAudio) AudioListener.pause = true;

        canvasGO.SetActive(true);
        ShowPanel(State.Paused);
        onPause.Invoke();
    }

    public void Resume()
    {
        if (state != State.Paused) return;
        canvasGO.SetActive(false);
        state = State.Playing;
        IsPaused = false;

        Time.timeScale = previousTimeScale;
        AudioListener.pause = false;
        onResume.Invoke();
    }

    public void GoToMenu()
    {
        if (state != State.Paused) return;
        onBeforeLeaveToMenu.Invoke();
        GameData.Salvar();
        ResetGlobals();
        SceneManager.LoadScene(menuSceneName);
    }

    public void OpenShop()
    {
        if (state != State.Paused) return;
        RefreshShop();
        ShowPanel(State.Shop);
    }

    public void OpenSettings()
    {
        if (state != State.Paused) return;
        RefreshSettings();
        // O jogo continua congelado, mas a musica toca para o jogador ouvir o volume mudando.
        AudioListener.pause = false;
        ShowPanel(State.Settings);
    }

    /// <summary>Volta da Loja/Configuracoes para o menu de pause.</summary>
    public void BackToPause()
    {
        if (state != State.Shop && state != State.Settings) return;

        if (state == State.Settings) GameData.Salvar();
        else onShopClosed.Invoke();

        if (pauseAudio) AudioListener.pause = true;
        ShowPanel(State.Paused);
    }

    // ------------------------------------------------------------------ logica

    void ShowPanel(State s)
    {
        state = s;
        pausePanel.SetActive(s == State.Paused);
        settingsPanel.SetActive(s == State.Settings);
        shopPanel.SetActive(s == State.Shop);
    }

    void ResetGlobals()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        IsPaused = false;
    }

    void ApplySkinToPlayer()
    {
        if (playerSr == null) return;
        Color c = GameData.Skins[GameData.SkinSelecionada].cor;
        c.a = playerSr.color.a; // preserva o pisca de dano
        playerSr.color = c;
    }

    void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;

        GameObject go = new GameObject("EventSystem (PauseMenu)", typeof(EventSystem));
        go.transform.SetParent(transform, false);
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        go.AddComponent<InputSystemUIInputModule>();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    // ---------- Configuracoes ----------

    void SetJoystick(bool joystick)
    {
        GameData.ControleJoystick = joystick;
        RefreshSettings();
    }

    void RefreshSettings()
    {
        bool joy = GameData.ControleJoystick;
        joystickBtn.image.color = joy ? selectedColor : unselectedColor;
        buttonsBtn.image.color = joy ? unselectedColor : selectedColor;
        musicSlider.SetValueWithoutNotify(GameData.VolMusica);
        sfxSlider.SetValueWithoutNotify(GameData.VolSfx);
    }

    static void ApplyAudio()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.AplicarVolumes();
    }

    // ---------- Loja ----------

    void RefreshShop()
    {
        coinsText.text = "Estrelas: " + GameData.Moedas;

        for (int i = shopList.childCount - 1; i >= 0; i--)
            Destroy(shopList.GetChild(i).gameObject);

        for (int i = 0; i < GameData.Skins.Length; i++)
            BuildSkinCard(i);
    }

    void BuildSkinCard(int i)
    {
        GameData.SkinInfo skin = GameData.Skins[i];
        bool owned = GameData.SkinComprada(i);
        bool equipped = GameData.SkinSelecionada == i;

        Image card = NewImage("Skin_" + i, shopList, new Color(0f, 0f, 0f, 0.45f), null, false);
        LayoutElement le = card.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 290f;
        le.preferredHeight = 440f;

        Sprite sprite = skinSprite != null ? skinSprite : (playerSr != null ? playerSr.sprite : null);
        Image preview = NewImage("Preview", card.rectTransform, skin.cor, sprite, false);
        preview.preserveAspect = true;
        preview.raycastTarget = false;
        Anchor(preview.rectTransform, 0.10f, 0.40f, 0.90f, 0.93f);

        TextMeshProUGUI nameText = NewText("Nome", card.rectTransform, skin.nome, 30f, Color.white);
        Anchor(nameText.rectTransform, 0.04f, 0.26f, 0.96f, 0.40f);

        string label;
        Color color;
        if (equipped) { label = "EQUIPADA"; color = selectedColor; }
        else if (owned) { label = "EQUIPAR"; color = backColor; }
        else { label = "COMPRAR (" + skin.preco + ")"; color = shopColor; }

        int idx = i;
        Button btn = MakeButton("Botao", card.rectTransform, label, 30f, Vector2.zero, Vector2.zero, color, () =>
        {
            if (GameData.SkinSelecionada == idx) return;
            if (!GameData.SkinComprada(idx) && !GameData.ComprarSkin(idx)) return;
            GameData.EquiparSkin(idx);
            ApplySkinToPlayer();
            if (CoinManager.Instance != null) CoinManager.Instance.Refresh();
            RefreshShop();
        });
        Anchor((RectTransform)btn.transform, 0.08f, 0.04f, 0.92f, 0.22f);
        if (!owned) btn.interactable = GameData.Moedas >= skin.preco;
    }

    // ------------------------------------------------------------------ construcao da UI
    // Referencia 1920x1080 casando pela ALTURA: o tamanho relativo fica igual em qualquer
    // celular deitado (16:9, 18:9, 20:9...). Botoes grandes para toque.

    void BuildUI()
    {
        canvasGO = CreateCanvas("PauseCanvas", 200);
        RectTransform root = (RectTransform)canvasGO.transform;

        Image dim = NewImage("Fundo", root, dimColor, null, false);
        Stretch(dim.rectTransform, 0f);

        BuildPausePanel(root);
        BuildSettingsPanel(root);
        BuildShopPanel(root);
    }

    void BuildPausePanel(RectTransform root)
    {
        Image panel = NewImage("PainelPause", root, panelColor, panelSprite, true);
        panel.rectTransform.sizeDelta = new Vector2(1000f, 640f);
        pausePanel = panel.gameObject;
        RectTransform p = panel.rectTransform;

        TextMeshProUGUI title = NewText("Titulo", p, "PAUSADO", 80f, Color.white);
        title.rectTransform.sizeDelta = new Vector2(800f, 110f);
        title.rectTransform.anchoredPosition = new Vector2(0f, 235f);

        MakeButton("BtnContinuar", p, "CONTINUAR", 64f, new Vector2(870f, 150f),
                   new Vector2(0f, 80f), continueColor, Resume);

        MakeButton("BtnLoja", p, "LOJA", 48f, new Vector2(280f, 140f),
                   new Vector2(-300f, -115f), shopColor, OpenShop);

        MakeButton("BtnConfig", p, "CONFIGURAÇÕES", 48f, new Vector2(280f, 140f),
                   new Vector2(0f, -115f), settingsColor, OpenSettings);

        MakeButton("BtnMenu", p, "MENU", 48f, new Vector2(280f, 140f),
                   new Vector2(300f, -115f), menuColor, GoToMenu);
    }

    void BuildSettingsPanel(RectTransform root)
    {
        Image panel = NewImage("PainelConfig", root, panelColor, panelSprite, true);
        panel.rectTransform.sizeDelta = new Vector2(1200f, 760f);
        settingsPanel = panel.gameObject;
        RectTransform p = panel.rectTransform;

        TextMeshProUGUI title = NewText("Titulo", p, "CONFIGURAÇÕES", 72f, Color.white);
        title.rectTransform.sizeDelta = new Vector2(1000f, 100f);
        title.rectTransform.anchoredPosition = new Vector2(0f, 290f);

        TextMeshProUGUI ctrl = NewText("LabelControle", p, "CONTROLE", 40f, new Color(0.8f, 0.8f, 0.85f, 1f));
        ctrl.rectTransform.sizeDelta = new Vector2(600f, 60f);
        ctrl.rectTransform.anchoredPosition = new Vector2(0f, 195f);

        buttonsBtn = MakeButton("BtnControleBotoes", p, "BOTÕES", 44f, new Vector2(340f, 110f),
                                new Vector2(-190f, 115f), unselectedColor, () => SetJoystick(false));
        joystickBtn = MakeButton("BtnControleJoystick", p, "JOYSTICK", 44f, new Vector2(340f, 110f),
                                 new Vector2(190f, 115f), unselectedColor, () => SetJoystick(true));

        TextMeshProUGUI musicLabel = NewText("LabelMusica", p, "MÚSICA", 44f, Color.white, TextAlignmentOptions.MidlineLeft);
        musicLabel.rectTransform.sizeDelta = new Vector2(300f, 80f);
        musicLabel.rectTransform.anchoredPosition = new Vector2(-440f, -10f);
        musicSlider = MakeSlider("SliderMusica", p, new Vector2(660f, 80f), new Vector2(130f, -10f),
                                 v => { GameData.VolMusica = v; ApplyAudio(); });

        TextMeshProUGUI sfxLabel = NewText("LabelEfeitos", p, "EFEITOS", 44f, Color.white, TextAlignmentOptions.MidlineLeft);
        sfxLabel.rectTransform.sizeDelta = new Vector2(300f, 80f);
        sfxLabel.rectTransform.anchoredPosition = new Vector2(-440f, -110f);
        sfxSlider = MakeSlider("SliderEfeitos", p, new Vector2(660f, 80f), new Vector2(130f, -110f),
                               v => { GameData.VolSfx = v; ApplyAudio(); });

        MakeButton("BtnVoltar", p, "VOLTAR", 52f, new Vector2(460f, 110f),
                   new Vector2(0f, -270f), backColor, BackToPause);
    }

    void BuildShopPanel(RectTransform root)
    {
        Image panel = NewImage("PainelLoja", root, panelColor, panelSprite, true);
        panel.rectTransform.sizeDelta = new Vector2(1640f, 820f);
        shopPanel = panel.gameObject;
        RectTransform p = panel.rectTransform;

        TextMeshProUGUI title = NewText("Titulo", p, "LOJA", 72f, Color.white, TextAlignmentOptions.MidlineLeft);
        title.rectTransform.sizeDelta = new Vector2(500f, 100f);
        title.rectTransform.anchoredPosition = new Vector2(-560f, 340f);

        coinsText = NewText("Estrelas", p, "Estrelas: 0", 52f, new Color(1f, 0.85f, 0.3f, 1f), TextAlignmentOptions.MidlineRight);
        coinsText.rectTransform.sizeDelta = new Vector2(600f, 100f);
        coinsText.rectTransform.anchoredPosition = new Vector2(500f, 340f);

        shopList = NewRect("ListaSkins", p);
        shopList.sizeDelta = new Vector2(1560f, 470f);
        shopList.anchoredPosition = new Vector2(0f, 10f);
        HorizontalLayoutGroup layout = shopList.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 20f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        MakeButton("BtnVoltar", p, "VOLTAR", 52f, new Vector2(460f, 110f),
                   new Vector2(0f, -340f), backColor, BackToPause);
    }

    GameObject CreateCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas),
                                       typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(transform, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f; // casa pela altura (tela deitada)
        return go;
    }

    RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    Image NewImage(string name, Transform parent, Color color, Sprite sprite, bool sliced)
    {
        RectTransform rt = NewRect(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        if (sprite != null)
        {
            img.sprite = sprite;
            if (sliced) img.type = Image.Type.Sliced;
        }
        return img;
    }

    TextMeshProUGUI NewText(string name, Transform parent, string content, float size, Color color,
                            TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        RectTransform rt = NewRect(name, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = content;
        t.fontSize = size;
        t.fontStyle = FontStyles.Bold;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        t.enableAutoSizing = true;
        t.fontSizeMin = 18f;
        t.fontSizeMax = size;
        if (font != null) t.font = font;
        return t;
    }

    Button MakeButton(string name, Transform parent, string label, float fontSize,
                      Vector2 size, Vector2 position, Color color, UnityAction onClick)
    {
        Image img = NewImage(name, parent, color, buttonSprite, true);
        img.rectTransform.sizeDelta = size;
        img.rectTransform.anchoredPosition = position;

        Button btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        cb.pressedColor = new Color(0.70f, 0.70f, 0.70f, 1f);
        cb.selectedColor = Color.white;
        cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        TextMeshProUGUI txt = NewText("Texto", img.rectTransform, label, fontSize, Color.white);
        Stretch(txt.rectTransform, 10f);
        return btn;
    }

    Slider MakeSlider(string name, Transform parent, Vector2 size, Vector2 position, UnityAction<float> onChange)
    {
        RectTransform root = NewRect(name, parent);
        root.sizeDelta = size;
        root.anchoredPosition = position;

        // Imagem invisivel: aumenta a area de toque do slider inteiro.
        Image hit = root.gameObject.AddComponent<Image>();
        hit.color = new Color(0f, 0f, 0f, 0f);

        Image track = NewImage("Trilho", root, new Color(1f, 1f, 1f, 0.2f), null, false);
        track.raycastTarget = false;
        track.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        track.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        track.rectTransform.offsetMin = new Vector2(0f, -14f);
        track.rectTransform.offsetMax = new Vector2(0f, 14f);

        RectTransform fillArea = NewRect("AreaPreenchimento", root);
        fillArea.anchorMin = new Vector2(0f, 0.5f);
        fillArea.anchorMax = new Vector2(1f, 0.5f);
        fillArea.offsetMin = new Vector2(0f, -14f);
        fillArea.offsetMax = new Vector2(0f, 14f);

        Image fill = NewImage("Preenchimento", fillArea, shopColor, null, false);
        fill.raycastTarget = false;
        Stretch(fill.rectTransform, 0f);

        RectTransform handleArea = NewRect("AreaAlca", root);
        handleArea.anchorMin = new Vector2(0f, 0.5f); // altura 0: o Slider so move a alca na horizontal
        handleArea.anchorMax = new Vector2(1f, 0.5f);
        handleArea.offsetMin = new Vector2(24f, 0f);
        handleArea.offsetMax = new Vector2(-24f, 0f);

        Image handle = NewImage("Alca", handleArea, Color.white, null, false);
        handle.rectTransform.sizeDelta = new Vector2(48f, 64f);

        Slider s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform;
        s.handleRect = handle.rectTransform;
        s.targetGraphic = handle;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0f;
        s.maxValue = 1f;
        s.onValueChanged.AddListener(onChange);
        return s;
    }

    static void Stretch(RectTransform rt, float horizontalPadding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(horizontalPadding, 0f);
        rt.offsetMax = new Vector2(-horizontalPadding, 0f);
    }

    static void Anchor(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Criado automaticamente ao iniciar o jogo (não precisa estar na cena).
/// Controla volume de música/efeitos e garante salvamento ao fechar/pausar.
/// Para ter música: coloque um AudioClip chamado "Musica" em Assets/Resources.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    AudioSource musica, sfx;
    AudioClip clipMenu, clipJogo, clipReserva;
    const string CenaMenu = "Menu";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Criar()
    {
        if (Instance != null) return;
        new GameObject("AudioManager").AddComponent<AudioManager>();
    }

void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true;
        musica.playOnAwake = false;
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        // Em Assets/Resources: MusicaMenu (cena Menu) e MusicaJogo (fases). "Musica" é reserva.
        clipMenu = Resources.Load<AudioClip>("MusicaMenu");
        clipJogo = Resources.Load<AudioClip>("MusicaJogo");
        clipReserva = Resources.Load<AudioClip>("Musica");

        AplicarVolumes();
        SceneManager.sceneLoaded += AoCarregarCena;
    }

void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= AoCarregarCena;
    }

    void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        TocarMusicaDaCena(cena.name);
    }

    void TocarMusicaDaCena(string nomeCena)
    {
        AudioClip clip = nomeCena == CenaMenu ? clipMenu : clipJogo;
        if (clip == null) clip = clipReserva;
        if (clip == null) { musica.Stop(); return; }

        // Mesma música já tocando (ex.: Fase1 -> Fase2): não reinicia.
        if (musica.clip == clip && musica.isPlaying) return;

        musica.clip = clip;
        musica.Play();
    }


    public void AplicarVolumes()
    {
        musica.volume = GameData.VolMusica;
        sfx.volume = GameData.VolSfx;
    }

    public static void TocarSfx(AudioClip clip)
    {
        if (Instance != null && clip != null) Instance.sfx.PlayOneShot(clip);
    }

    // Salvamento automático
    void OnApplicationPause(bool pausado) { if (pausado) GameData.Salvar(); }
    void OnApplicationQuit() { GameData.Salvar(); }
}

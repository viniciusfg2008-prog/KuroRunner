using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Barreira invisivel de fim de fase. Precisa de um Collider2D marcado como "Is Trigger".
/// Quando o jogador (tag "Player") encosta, libera a proxima fase, pausa o jogo e abre a
/// tela FimFaseUI com as opcoes "Proxima fase" e "Menu".
/// As moedas ja ficam salvas na hora que sao coletadas (CoinManager -> GameData),
/// entao a Loja enxerga o total normalmente.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FimJogo : MonoBehaviour
{
    [Tooltip("Deixe vazio para usar automaticamente a proxima cena do Build Settings.")]
    [SerializeField] string proximaCenaManual = "";

    bool ativado;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (ativado || !other.CompareTag("Player")) return;
        ativado = true;

        string proxima = ObterProximaCena();

        // Libera a proxima fase no progresso (numero da fase = indice no Build Settings, Menu = 0)
        int faseAtual = SceneManager.GetActiveScene().buildIndex;
        if (faseAtual >= 1) GameData.CompletarFase(faseAtual);

        int moedasFase = 0, moedasTotal = GameData.Moedas;
        if (CoinManager.Instance != null)
        {
            moedasFase = CoinManager.Instance.LevelCoins;
            moedasTotal = CoinManager.Instance.TotalCoins;
        }

        GameData.Salvar();
        FimFaseUI.Mostrar(proxima, moedasFase, moedasTotal);
    }

    string ObterProximaCena()
    {
        if (!string.IsNullOrEmpty(proximaCenaManual)) return proximaCenaManual;

        int idx = SceneManager.GetActiveScene().buildIndex + 1;
        if (idx >= SceneManager.sceneCountInBuildSettings) return "";

        string caminho = SceneUtility.GetScenePathByBuildIndex(idx);
        return System.IO.Path.GetFileNameWithoutExtension(caminho);
    }
}

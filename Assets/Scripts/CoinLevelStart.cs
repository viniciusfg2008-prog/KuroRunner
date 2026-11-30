using UnityEngine;

/// <summary>
/// Coloque um em cada fase. Zera o contador de moedas da fase ao entrar,
/// para "Moedas nesta fase" mostrar so o que foi coletado ali.
/// </summary>
public class CoinLevelStart : MonoBehaviour
{
    void Start()
    {
        if (CoinManager.Instance != null)
            CoinManager.Instance.StartLevel();
    }
}

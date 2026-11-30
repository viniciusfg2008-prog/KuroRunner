using UnityEngine;

/// <summary>
/// Coloque em qualquer coisa que machuca o jogador (espinho, inimigo, agua viva, etc.).
/// Precisa de um Collider2D (trigger ou solido). Ao encostar no jogador, tira "dano" coracoes.
/// A invulnerabilidade curta do VidaJogador evita tirar varios coracoes no mesmo contato.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DanoContato : MonoBehaviour
{
    [Tooltip("Dano em coracoes (1 = um coracao inteiro, 0.5 = meio coracao)")]
    public float dano = 1f;

    void OnCollisionEnter2D(Collision2D col) { Aplicar(col.collider); }
    void OnCollisionStay2D(Collision2D col) { Aplicar(col.collider); }
    void OnTriggerEnter2D(Collider2D outro) { Aplicar(outro); }
    void OnTriggerStay2D(Collider2D outro) { Aplicar(outro); }

    void Aplicar(Collider2D outro)
    {
        VidaJogador vida = outro.GetComponentInParent<VidaJogador>();
        if (vida != null) vida.ReceberDano(dano);
    }
}

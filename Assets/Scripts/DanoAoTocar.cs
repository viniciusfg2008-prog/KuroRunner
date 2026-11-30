using UnityEngine;

/// <summary>
/// Coloque em qualquer objeto que machuca o jogador (inimigo, espinho, etc.).
/// Precisa de um Collider2D (trigger ou solido). Ao tocar no jogador, tira "dano" coracoes
/// e so pode causar dano de novo depois do "cooldown" (em segundos).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DanoAoTocar : MonoBehaviour
{
    [Tooltip("Dano em coracoes (1 = um coracao inteiro, 0.5 = meio coracao)")]
    public float dano = 1f;

    [Tooltip("Tempo minimo, em segundos, entre um dano e o proximo causado por este objeto")]
    [Min(0f)] public float cooldown = 1f;

    float proximoDano;

    void OnCollisionEnter2D(Collision2D col) { Aplicar(col.collider); }
    void OnCollisionStay2D(Collision2D col) { Aplicar(col.collider); }
    void OnTriggerEnter2D(Collider2D outro) { Aplicar(outro); }
    void OnTriggerStay2D(Collider2D outro) { Aplicar(outro); }

    void Aplicar(Collider2D outro)
    {
        if (Time.time < proximoDano) return;

        VidaJogador vida = outro.GetComponentInParent<VidaJogador>();
        if (vida == null) return;

        if (vida.ReceberDano(dano))
            proximoDano = Time.time + cooldown;
    }
}

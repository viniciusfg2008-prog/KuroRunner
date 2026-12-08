using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Coloque no MESMO objeto da Tilemap. Qualquer celula pintada com "tileDano" machuca o jogador
/// ao encostar (sem colidir, o jogador atravessa como nos corais).
/// </summary>
[RequireComponent(typeof(Tilemap))]
public class DanoTileMapa : MonoBehaviour
{
    [Tooltip("O tile que causa dano (ex.: Tile_QuadradoMenor)")]
    public TileBase tileDano;

    [Tooltip("Dano em coracoes (1 = um coracao inteiro)")]
    public float dano = 1f;

    [Tooltip("Tempo minimo, em segundos, entre um dano e o proximo")]
    [Min(0f)] public float cooldown = 1f;

    Tilemap tm;
    VidaJogador vida;
    Collider2D col;
    float proximoDano;

    void Awake() { tm = GetComponent<Tilemap>(); }

    void Update()
    {
        if (tileDano == null || Time.time < proximoDano) return;

        if (vida == null)
        {
            vida = FindFirstObjectByType<VidaJogador>();
            if (vida == null) return;
            col = vida.GetComponent<Collider2D>();
        }
        if (col == null) return;

        Bounds b = col.bounds;
        b.Expand(-0.05f);
        Vector3Int min = tm.WorldToCell(b.min);
        Vector3Int max = tm.WorldToCell(b.max);

        for (int x = min.x; x <= max.x; x++)
        {
            for (int y = min.y; y <= max.y; y++)
            {
                if (tm.GetTile(new Vector3Int(x, y, 0)) == tileDano)
                {
                    if (vida.ReceberDano(dano)) proximoDano = Time.time + cooldown;
                    return;
                }
            }
        }
    }
}

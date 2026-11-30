using UnityEngine;

/// <summary>
/// Inimigo que anda do ponto A ao ponto B e de B de volta a A, em loop.
/// Dois jeitos de definir o trajeto:
///  1) Arraste dois objetos vazios da cena em pontoA e pontoB (o inimigo anda na horizontal entre eles).
///  2) Sem pontos, use xMin e xMax (posicoes X no mundo).
/// O sprite e espelhado (flipX) conforme a direcao em que anda.
/// O dano ao encostar vem do componente DanoContato (1 = um coracao).
/// </summary>
public class InimigoPatrulha : MonoBehaviour
{
    [Header("Trajeto por pontos (opcional)")]
    public Transform pontoA;
    public Transform pontoB;

    [Header("Trajeto por X (usado se nao houver pontos)")]
    public float xMin;
    public float xMax;

    [Header("Movimento")]
    public float velocidade = 1.5f;

    [Tooltip("Marque se a imagem original do sprite olha para a ESQUERDA (a Karpa olha).")]
    public bool spriteOlhaParaEsquerda = true;

    float dir = 1f;
    SpriteRenderer sr;

    void Awake() { sr = GetComponentInChildren<SpriteRenderer>(); }

    void Start()
    {
        if (pontoA != null && pontoB != null)
        {
            xMin = Mathf.Min(pontoA.position.x, pontoB.position.x);
            xMax = Mathf.Max(pontoA.position.x, pontoB.position.x);

            // Comeca no ponto A e segue em direcao ao B
            Vector3 p = transform.position;
            p.x = pontoA.position.x;
            transform.position = p;
            dir = pontoB.position.x >= pontoA.position.x ? 1f : -1f;
        }
        AtualizarEspelho();
    }

    void Update()
    {
        if (xMax <= xMin) return;

        Vector3 p = transform.position;
        p.x += dir * velocidade * Time.deltaTime;

        if (p.x >= xMax) { p.x = xMax; dir = -1f; }
        else if (p.x <= xMin) { p.x = xMin; dir = 1f; }

        transform.position = p;
        AtualizarEspelho();
    }

    void AtualizarEspelho()
    {
        if (sr == null) return;
        bool indoParaDireita = dir > 0f;
        sr.flipX = spriteOlhaParaEsquerda ? indoParaDireita : !indoParaDireita;
    }

    void OnDrawGizmosSelected()
    {
        float a = xMin, b = xMax;
        if (pontoA != null && pontoB != null)
        {
            a = Mathf.Min(pontoA.position.x, pontoB.position.x);
            b = Mathf.Max(pontoA.position.x, pontoB.position.x);
        }
        float y = transform.position.y;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(a, y, 0f), new Vector3(b, y, 0f));
        Gizmos.DrawWireSphere(new Vector3(a, y, 0f), 0.15f);
        Gizmos.DrawWireSphere(new Vector3(b, y, 0f), 0.15f);
    }
}

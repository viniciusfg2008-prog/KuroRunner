using UnityEngine;

/// <summary>
/// Inimigo que anda na PAREDE: sobe do ponto A ao ponto B e desce de B ate A, em loop
/// (a mesma ideia da Karpa / InimigoPatrulha, mas na vertical).
/// Dois jeitos de definir o trajeto:
///  1) Arraste dois objetos vazios da cena em pontoA e pontoB (o inimigo anda na vertical entre eles).
///  2) Sem pontos, use yMin e yMax (posicoes Y no mundo).
/// O sprite e girado 90 graus para a "barriga" da lesma encostar na parede e e espelhado (flipX)
/// conforme ela sobe ou desce. Marque "paredeADireita" se a parede esta do lado DIREITO da lesma.
/// O dano ao encostar vem do componente DanoContato (1 = um coracao).
/// </summary>
public class InimigoParede : MonoBehaviour
{
    [Header("Trajeto por pontos (opcional)")]
    public Transform pontoA;
    public Transform pontoB;

    [Header("Trajeto por Y (usado se nao houver pontos)")]
    public float yMin;
    public float yMax;

    [Header("Movimento")]
    public float velocidade = 1.5f;

    [Header("Parede")]
    [Tooltip("Marque se a parede esta a DIREITA da lesma. Desmarque se a parede esta a ESQUERDA.")]
    public bool paredeADireita = false;

    [Tooltip("Marque se a imagem original do sprite olha para a ESQUERDA. Se ela subir de costas, inverta esta opcao.")]
    public bool spriteOlhaParaEsquerda = false;

    float dir = 1f; // +1 = subindo, -1 = descendo
    SpriteRenderer sr;

    void Awake() { sr = GetComponentInChildren<SpriteRenderer>(); }

    void Start()
    {
        // Gira o inimigo para ele "deitar" na parede
        transform.rotation = Quaternion.Euler(0f, 0f, paredeADireita ? 90f : -90f);

        if (pontoA != null && pontoB != null)
        {
            yMin = Mathf.Min(pontoA.position.y, pontoB.position.y);
            yMax = Mathf.Max(pontoA.position.y, pontoB.position.y);

            // Comeca no ponto A e segue em direcao ao B
            Vector3 p = transform.position;
            p.y = pontoA.position.y;
            transform.position = p;
            dir = pontoB.position.y >= pontoA.position.y ? 1f : -1f;
        }
        AtualizarEspelho();
    }

    void Update()
    {
        if (yMax <= yMin) return;

        Vector3 p = transform.position;
        p.y += dir * velocidade * Time.deltaTime;

        if (p.y >= yMax) { p.y = yMax; dir = -1f; }
        else if (p.y <= yMin) { p.y = yMin; dir = 1f; }

        transform.position = p;
        AtualizarEspelho();
    }

    void AtualizarEspelho()
    {
        if (sr == null) return;
        bool subindo = dir > 0f;

        // Com a parede a direita o sprite e girado +90 (a direita dele aponta pra cima);
        // com a parede a esquerda e girado -90 (a direita dele aponta pra baixo).
        bool olhandoParaDireitaNoSprite = paredeADireita ? subindo : !subindo;
        sr.flipX = spriteOlhaParaEsquerda ? olhandoParaDireitaNoSprite : !olhandoParaDireitaNoSprite;
    }

    void OnDrawGizmosSelected()
    {
        float a = yMin, b = yMax;
        if (pontoA != null && pontoB != null)
        {
            a = Mathf.Min(pontoA.position.y, pontoB.position.y);
            b = Mathf.Max(pontoA.position.y, pontoB.position.y);
        }
        float x = transform.position.x;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(x, a, 0f), new Vector3(x, b, 0f));
        Gizmos.DrawWireSphere(new Vector3(x, a, 0f), 0.15f);
        Gizmos.DrawWireSphere(new Vector3(x, b, 0f), 0.15f);
    }
}

using System.Collections;
using UnityEngine;

// Portal 2D bidirecional: ao entrar neste portal, o jogador sai no portal "destino".
// Configure um Portal em cada ponto (X e Y), cada um apontando para o outro.
public class Portal : MonoBehaviour
{
    [Header("Portal de destino")]
    public Portal destino;

    [Header("Configuração")]
    public string tagJogador = "Player";
    public float tempoRecarga = 0.5f;                 // evita teleportar de volta na hora
    public Vector2 deslocamentoSaida = Vector2.zero;  // ajuste fino da posição de saída

    // Compartilhado entre todos os portais
    private static bool emRecarga = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (emRecarga || destino == null) return;
        if (!other.CompareTag(tagJogador)) return;

        StartCoroutine(Teleportar(other.transform));
    }

    private IEnumerator Teleportar(Transform jogador)
    {
        emRecarga = true;

        Vector3 novaPos = destino.transform.position + (Vector3)deslocamentoSaida;
        novaPos.z = jogador.position.z; // mantém o Z do jogador

        jogador.position = novaPos;

        var rb = jogador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.position = novaPos;

        Physics2D.SyncTransforms();

        yield return new WaitForSeconds(tempoRecarga);
        emRecarga = false;
    }

    private void OnDisable()
    {
        emRecarga = false;
    }

    private void OnDrawGizmos()
    {
        if (destino == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, destino.transform.position);
    }
}

using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour

{
    [Header("Configurações de Colisão")]
    [SerializeField] private LayerMask layerDeBloqueio;

    [Header("Configurações de Sprite")]
    public SpriteRenderer spriteVisual;

    [Header("Configurações Movimento")]
    public float moveSpeed = 3f;
    private bool isMoving = false;

    void Start()
        {
            // Se registra no gerenciador ao nascer
            TurnManager.Instance.AddEnemy(this);
        }

    public void TakeTurn()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;

            // 1. Guardamos as posições atuais para usar no movimento depois
            Vector3 myPos = transform.position;
            Vector3 playerPos = player.transform.position;

            // 2. Arredondamos para a lógica de Grid (8 direções)
            int pX = Mathf.RoundToInt(playerPos.x);
            int pY = Mathf.RoundToInt(playerPos.y);
            int eX = Mathf.RoundToInt(myPos.x);
            int eY = Mathf.RoundToInt(myPos.y);

            // Distância de Chebyshev (Máximo entre X e Y)
            int distX = Mathf.Abs(pX - eX);
            int distY = Mathf.Abs(pY - eY);
            int maxDist = Mathf.Max(distX, distY);

            // Se o inimigo estiver em qualquer um dos 8 tiles adjacentes, ele para
            if (maxDist <= 1) 
                {
                    Debug.Log("Inimigo em alcance de ataque (8 direções)! Parando.");
                    // AtacarPlayer(); 
                    return; 
                }
            
        // --- Se a distância for maior que 1, ele tenta se mover normalmente ---
        Vector3 primaryDir = Vector3.zero;
        Vector3 secondaryDir = Vector3.zero;

        float diffX = playerPos.x - myPos.x;
        float diffY = playerPos.y - myPos.y;
            // 1. Define as direções baseadas na maior diferença de distância
            if (Mathf.Abs(diffX) > Mathf.Abs(diffY))
                {
                    primaryDir = new Vector3(diffX > 0 ? 1 : -1, 0, 0);
                    secondaryDir = new Vector3(0, diffY > 0 ? 1 : -1, 0);
                }
            else
                {
                    primaryDir = new Vector3(0, diffY > 0 ? 1 : -1, 0);
                    secondaryDir = new Vector3(diffX > 0 ? 1 : -1, 0, 0);
                }
            // --- LÓGICA "WAIT FOR IT" ---          
            // Primeiro, vamos ver o que tem no caminho primário
        Collider2D hitPrimary = Physics2D.OverlapCircle(myPos + primaryDir, 0.1f, layerDeBloqueio);

            if (hitPrimary == null) 
                {
                    // Caminho totalmente livre, pode ir
                    StartCoroutine(EnemyMoveRoutine(primaryDir));
                }
            else 
                {
                // Se bater em algo, verificamos: é o Player?
                    if (hitPrimary.CompareTag("Player"))
                        {
                            // REGRA: Se o player está bloqueando o caminho principal, o inimigo ESPERA.
                            // Isso evita que ele tente dar a volta por um tile que o afaste.
                            Debug.Log("Player bloqueando caminho principal. Inimigo aguardando o momento certo.");
                            return; 
                        }

                // Se NÃO for o player (for uma parede, por exemplo), aí sim tentamos o plano B (secondaryDir)
                    if (secondaryDir != Vector3.zero)
                        {
                            Collider2D hitSecondary = Physics2D.OverlapCircle(myPos + secondaryDir, 0.1f, layerDeBloqueio);
                                if (hitSecondary == null)
                                    {
                                        StartCoroutine(EnemyMoveRoutine(secondaryDir));
                                    }
                        }
                }
        }

    // Função auxiliar para limpar o código e não repetir OverlapCircle
    bool CanMove(Vector3 dir)
    {
        Vector3 targetPos = transform.position + dir;
            
        // Em vez de escrever o nome das camadas, usamos a variável 'layerDeBloqueio'
        Collider2D hit = Physics2D.OverlapCircle(targetPos, 0.1f, layerDeBloqueio);
            
        return hit == null;
    }

    IEnumerator EnemyMoveRoutine(Vector3 direction)
    {
        isMoving = true;
            Vector3 start = transform.position;
            Vector3 end = start + direction;
            float elapsed = 0;
            float duration = 1f / moveSpeed;

        while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, end, elapsed / duration);
                yield return null;
            }

        transform.position = end;
        isMoving = false;
    }
}
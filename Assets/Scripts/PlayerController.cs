using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float jumpHeight = 0.3f;
    public float tiltAmount = 5f;

    [Header("Idle (Balanço)")]
    public float idleSpeed = 2f;
    public float idleTilt = 2f; // Quantos graus ele balança parado

    [Header("Colisões")]
    public LayerMask obstacleLayer; // Vamos selecionar a camada de paredes aqui
    private bool isMoving = false;
    private Vector3 targetGridPos; // A posição "âncora" no grid
    [Header("Movimento")]
    public Transform visualChild; // Verifique se esta linha existe!

    void Start()
    {
        // Garante que o jogo comece com ele alinhado ao grid
        targetGridPos = transform.position;
    }

    void Update()
    {
        if (!isMoving)
        {
            ApplyIdleAnimation();
            HandleInput();
        }
    }

    void HandleInput()
    {
        Vector3 input = Vector3.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) input = Vector3.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) input = Vector3.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) input = Vector3.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) input = Vector3.right;

        if (input != Vector3.zero)
        {
            // VERIFICAÇÃO DE COLISÃO
            Vector3 targetPos = targetGridPos + input;
        
            // Criamos um pequeno círculo invisível na posição de destino para checar se há algo lá
            if (!Physics2D.OverlapCircle(targetPos, 0.1f, obstacleLayer))
            {
            StartCoroutine(MoveRoutine(input));
            }
        else
            {
                Debug.Log("Caminho bloqueado!");
                // Aqui poderíamos tocar um som de "erro" ou uma micro-animação de batida
            }
        }
    }
// Isso desenha uma esfera vermelha no Unity (aba Scene) mostrando onde o script está "olhando"
    void OnDrawGizmos()
    {
    Gizmos.color = Color.red;
    // Desenha onde o Player está agora
    Gizmos.DrawWireSphere(transform.position, 0.1f);

    // Desenha para onde o Player quer ir (O Sensor)
    Vector3 input = Vector3.zero;
    if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input = Vector3.up;
    else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input = Vector3.down;
    else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input = Vector3.left;
    else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input = Vector3.right;

    if (input != Vector3.zero)
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(targetGridPos + input, 0.2f); // Círculo amarelo mostra onde ele vai checar a parede
    }
    }    
    void ApplyIdleAnimation()
    {
        // IMPORTANTE: Aqui resetamos a posição para a âncora do grid 
        // para impedir que ele saia andando sozinho.
        transform.position = targetGridPos;

        // Fazemos apenas um balanço de rotação (Z) para dar vida
        float zTilt = Mathf.Sin(Time.time * idleSpeed) * idleTilt;
        transform.rotation = Quaternion.Euler(0, 0, zTilt);
    }

    IEnumerator MoveRoutine(Vector3 direction)
    {
    isMoving = true;
    
    Vector3 startPos = targetGridPos; 
    Vector3 endPos = startPos + direction;
    targetGridPos = endPos; 

    float duration = 1f / moveSpeed;
    float elapsed = 0;

    // --- O WHILE É APENAS PARA A ANIMAÇÃO ---
    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float percent = Mathf.Clamp01(elapsed / duration);

        Vector3 movePos = Vector3.Lerp(startPos, endPos, percent);
        float height = Mathf.Sin(percent * Mathf.PI) * jumpHeight;
        
        transform.position = new Vector3(movePos.x, movePos.y + height, movePos.z);

        float currentTilt = Mathf.Sin(percent * Mathf.PI) * tiltAmount;
        
        // Se estiver usando o visualChild (Filho), aplique o tilt nele
        if (visualChild != null)
        {
            visualChild.localRotation = Quaternion.Euler(0, 0, direction.x > 0 ? -currentTilt : currentTilt);
        }

        yield return null;
    } // <--- O WHILE TERMINA AQUI!

    // --- TUDO ABAIXO SÓ ACONTECE DEPOIS QUE O PULO TERMINA ---
    transform.position = endPos;
    
    if (visualChild != null) 
        visualChild.localRotation = Quaternion.identity;
    
    transform.rotation = Quaternion.identity; // Reseta rotação do pai também
    isMoving = false;

    // Agora sim, o inimigo só age quando você parou totalmente
    if (TurnManager.Instance != null)
    {
        TurnManager.Instance.ExecuteEnemyTurn();
    }
    }
}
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
    public float idleTilt = 2f;

    [Header("Colisões")]
    public LayerMask obstacleLayer; 
    private bool isMoving = false;
    private Vector3 targetGridPos; 

    [Header("Visual")]
    public Transform visualChild; 

    void Start()
    {
        // Sincroniza a posição inicial com o grid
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
            // O sensor deve olhar a partir do targetGridPos atual
            Vector3 previewPos = targetGridPos + input; 

            // Checa colisão
            Collider2D hit = Physics2D.OverlapCircle(previewPos, 0.1f, obstacleLayer);

            if (hit == null)
            {
                // Se livre, o MoveRoutine vai cuidar do resto
                StartCoroutine(MoveRoutine(input));
            }
            else
            {
                Debug.Log("Bloqueado por: " + hit.name);
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(targetGridPos, 0.2f);
    }

    void ApplyIdleAnimation()
    {
        // Garante que o player fique cravado no grid enquanto respira
        transform.position = targetGridPos;

        float zTilt = Mathf.Sin(Time.time * idleSpeed) * idleTilt;
        transform.rotation = Quaternion.Euler(0, 0, zTilt);
    }

    IEnumerator MoveRoutine(Vector3 direction)
    {
        isMoving = true;
        
        Vector3 startPos = targetGridPos; 
        Vector3 endPos = startPos + direction;
        
        // ATUALIZAMOS O ALVO AQUI (O Gizmo já pula para o destino)
        targetGridPos = endPos; 

        float duration = 1f / moveSpeed;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = Mathf.Clamp01(elapsed / duration);

            // Movimento linear (X, Y)
            Vector3 movePos = Vector3.Lerp(startPos, endPos, percent);
            
            // Arco do Pulo (Altura)
            float height = Mathf.Sin(percent * Mathf.PI) * jumpHeight;
            
            // Aplicamos a posição final
            transform.position = new Vector3(movePos.x, movePos.y + height, movePos.z);

            // Inclinação visual
            if (visualChild != null)
            {
                float currentTilt = Mathf.Sin(percent * Mathf.PI) * tiltAmount;
                visualChild.localRotation = Quaternion.Euler(0, 0, direction.x > 0 ? -currentTilt : currentTilt);
            }
            
            yield return null;
        }

        // Finaliza o movimento exatamente no grid
        transform.position = endPos;
        if (visualChild != null) visualChild.localRotation = Quaternion.identity;
        transform.rotation = Quaternion.identity;
        
        isMoving = false;

        // Avisa o TurnManager
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.ExecuteEnemyTurn();
        }
    }
}
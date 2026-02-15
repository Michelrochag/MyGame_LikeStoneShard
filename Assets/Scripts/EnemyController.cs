using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour

{
    public SpriteRenderer spriteVisual;
    public float moveSpeed = 3f;
    private bool isMoving = false;

    void Start()
    {
        // Se registra no gerenciador ao nascer
        TurnManager.Instance.AddEnemy(this);
    }
    /*colore e faz trac do movimento
    public void TakeTurn()
    {
        // Lógica simples: Tenta mover para a esquerda toda vez que o player se move
        if (!isMoving)
        {
        //if (spriteVisual != null) spriteVisual.color = Color.red;

            StartCoroutine(EnemyMoveRoutine(Vector3.left));
        }
    }*/

public void TakeTurn()
{
    // 1. Acha onde o player está
    GameObject player = GameObject.FindGameObjectWithTag("Player");
    if (player == null) return;

    Vector3 playerPos = player.transform.position;
    Vector3 myPos = transform.position;
    Vector3 direction = Vector3.zero;

    // 2. Decide para onde ir (Horizontal ou Vertical)
    if (Mathf.Abs(playerPos.x - myPos.x) > Mathf.Abs(playerPos.y - myPos.y))
        direction = new Vector3(playerPos.x > myPos.x ? 1 : -1, 0, 0);
    else
        direction = new Vector3(0, playerPos.y > myPos.y ? 1 : -1, 0);

    // 3. Move!
    if (!isMoving) StartCoroutine(EnemyMoveRoutine(direction));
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
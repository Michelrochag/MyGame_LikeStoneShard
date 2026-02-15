using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;
    
    // Lista de todos os inimigos na sala
    private List<EnemyController> enemies = new List<EnemyController>();

    void Awake() { Instance = this; }

    public void AddEnemy(EnemyController enemy) => enemies.Add(enemy);

    // Esta função será chamada pelo Player toda vez que ele terminar um pulo
    public void ExecuteEnemyTurn()
    {
        foreach (EnemyController enemy in enemies)
        {
            enemy.TakeTurn();
        }
    }
}
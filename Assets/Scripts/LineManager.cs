using UnityEngine;
using System.Collections.Generic;

public class LineManager : MonoBehaviour
{
    public float lineLength = 10f;
    public int maxPositions = 3;
    public float positionSpacing = 1f;

    private List<Vector3> occupiedPositions = new List<Vector3>();
    private List<EnemyBehaviour> enemiesOnLine = new List<EnemyBehaviour>();

    public float LineLength { get { return lineLength; } }

    public Vector3 FindAvailablePosition(Vector3 enemyPosition)
    {
        if (enemiesOnLine.Count >= maxPositions)
        {
            Debug.Log("Line is full! " + enemiesOnLine.Count + "/" + maxPositions + " enemies on line");
            return FindPositionNearLine();
        }

        Vector3[] linePositions = CalculateLinePositions();

        for (int i = 0; i < linePositions.Length; i++)
        {
            if (!IsPositionOccupied(linePositions[i]))
            {
                return linePositions[i];
            }
        }

        return FindPositionNearLine();
    }

    private Vector3[] CalculateLinePositions()
    {
        Vector3[] positions = new Vector3[maxPositions];
        float startX = transform.position.x - lineLength / 2;
        float spacing = lineLength / (maxPositions + 1);

        for (int i = 0; i < maxPositions; i++)
        {
            float xPos = startX + spacing * (i + 1);
            positions[i] = new Vector3(xPos, transform.position.y, 0);
        }

        return positions;
    }

    private Vector3 FindPositionNearLine()
    {
        if (enemiesOnLine.Count > 0)
        {
            float maxX = float.MinValue;
            foreach (EnemyBehaviour enemy in enemiesOnLine)
            {
                if (enemy != null && enemy.transform.position.x > maxX)
                {
                    maxX = enemy.transform.position.x;
                }
            }
            return new Vector3(maxX + positionSpacing, transform.position.y, 0);
        }

        return new Vector3(transform.position.x + lineLength / 2 + positionSpacing, transform.position.y, 0);
    }

    private bool IsPositionOccupied(Vector3 position)
    {
        foreach (Vector3 occupiedPos in occupiedPositions)
        {
            if (Vector3.Distance(position, occupiedPos) < positionSpacing * 0.5f)
            {
                return true;
            }
        }
        return false;
    }

    public void RegisterEnemyOnLine(EnemyBehaviour enemy, Vector3 position)
    {
        if (!enemiesOnLine.Contains(enemy) && enemiesOnLine.Count < maxPositions)
        {
            enemiesOnLine.Add(enemy);
            occupiedPositions.Add(position);
            Debug.Log("Enemy registered on line at position: " + position.x);
        }
        else if (enemiesOnLine.Count >= maxPositions)
        {
            Debug.LogWarning("Cannot register enemy - line is full!");
        }
    }

    public void FreePosition(Vector3 position, EnemyBehaviour enemy)
    {
        if (occupiedPositions.Contains(position))
        {
            occupiedPositions.Remove(position);
            Debug.Log("Freed position: " + position.x);
        }

        if (enemiesOnLine.Contains(enemy))
        {
            enemiesOnLine.Remove(enemy);
        }

        Debug.Log("Enemies on line: " + enemiesOnLine.Count + "/" + maxPositions);
    }

    public bool IsLineFull()
    {
        return enemiesOnLine.Count >= maxPositions;
    }

    public int GetEnemiesOnLineCount()
    {
        return enemiesOnLine.Count;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            new Vector3(transform.position.x - lineLength / 2, transform.position.y, 0),
            new Vector3(transform.position.x + lineLength / 2, transform.position.y, 0)
        );

        Gizmos.color = Color.green;
        Vector3[] positions = CalculateLinePositions();
        for (int i = 0; i < positions.Length; i++)
        {
            Gizmos.DrawWireSphere(positions[i], 0.3f);
        }

        Gizmos.color = Color.yellow;
        foreach (Vector3 pos in occupiedPositions)
        {
            Gizmos.DrawCube(pos, Vector3.one * 0.4f);
        }
    }
}
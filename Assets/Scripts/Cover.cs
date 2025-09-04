using UnityEngine;

public class Cover : MonoBehaviour
{
    public bool isOccupied = false;
    private EnemyBehaviour occupiedBy;

    [SerializeField] private Transform coverPosition; 

    public void Occupy(EnemyBehaviour enemy)
    {
        isOccupied = true;
        occupiedBy = enemy;
    }

    public void Free()
    {
        isOccupied = false;
        occupiedBy = null;
    }

    public bool IsAvailable()
    {
        return !isOccupied;
    }
 
    public Vector3 GetCoverPosition()
    {
        if (coverPosition != null)
        {
            return coverPosition.position;
        }
        Vector3 directionToPlayer = (FindObjectOfType<PlayerHealth>().transform.position - transform.position).normalized;
        return transform.position - directionToPlayer * 1.5f; 
    }
}
using UnityEngine;
using System.Collections.Generic;

public class CoverManager : MonoBehaviour
{
    public static CoverManager Instance;

    private List<Cover> allCovers = new List<Cover>();
    [SerializeField] public LayerMask obstacleLayer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        FindAllCovers();
    }

    private void FindAllCovers()
    {
        Cover[] covers = FindObjectsOfType<Cover>();
        allCovers.AddRange(covers);
        Debug.Log("Found " + allCovers.Count + " covers in scene");
    }

    public Cover FindNearestAvailableCover(Vector3 enemyPosition, Vector3 playerPosition)
    {
        Cover nearestCover = null;
        float minDistance = Mathf.Infinity;

        foreach (Cover cover in allCovers)
        {
            if (cover.IsAvailable())
            {
                if (!IsCoverBlocked(cover.transform.position, playerPosition))
                {
                    float distance = Vector3.Distance(enemyPosition, cover.transform.position);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestCover = cover;
                    }
                }
            }
        }

        return nearestCover;
    }

    private bool IsCoverAccessible(Vector3 coverPosition, Vector3 playerPosition, Vector3 coverStandPosition)
    {
        if (Physics2D.Linecast(coverStandPosition, coverStandPosition, obstacleLayer))
        {
            Debug.Log("Cover position is inside obstacle");
            return false;
        }

        Vector2 directionToPlayer = (playerPosition - coverStandPosition).normalized;
        float distanceToPlayer = Vector2.Distance(coverStandPosition, playerPosition);

        RaycastHit2D hit = Physics2D.Raycast(coverStandPosition, directionToPlayer, distanceToPlayer, obstacleLayer);
        Debug.DrawRay(coverStandPosition, directionToPlayer * distanceToPlayer, hit.collider ? Color.red : Color.green, 1f);

        return hit.collider == null;
    }

    private bool IsCoverBlocked(Vector3 coverPosition, Vector3 playerPosition)
    {
        Vector2 direction = (coverPosition - playerPosition).normalized;
        float distance = Vector2.Distance(playerPosition, coverPosition);

        RaycastHit2D hit = Physics2D.Raycast(playerPosition, direction, distance, obstacleLayer);

        Debug.DrawRay(playerPosition, direction * distance, hit.collider ? Color.red : Color.green, 1f);

        if (hit.collider != null)
        {
            Cover cover = hit.collider.GetComponent<Cover>();
            return cover == null;
        }

        return false;
    }

    public void RegisterCover(Cover cover)
    {
        if (!allCovers.Contains(cover))
        {
            allCovers.Add(cover);
        }
    }

    public void UnregisterCover(Cover cover)
    {
        if (allCovers.Contains(cover))
        {
            allCovers.Remove(cover);
        }
    }
}
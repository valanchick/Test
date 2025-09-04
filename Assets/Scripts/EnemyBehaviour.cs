using UnityEngine;
using System.Collections;

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stopDistance = 0.5f;
    [SerializeField] private float attackDistance = 5f;
    [SerializeField] private float crossingCooldown = 5f;
    [SerializeField] private float distance = 1f;

    [Header("References")]
    [SerializeField] private Transform playerPosition;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private LayerMask coverLayer;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private int damagePerAttack = 10;
    [SerializeField] private float lineLength = 10f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;

    private CoverManager coverManager;
    private LineManager lineManager;
    private EnemyState currentState = EnemyState.SEARCHING_COVER;
    private Cover currentCover;
    private Vector3 linePosition;
    private bool canAttack = false;
    private float attackTimer = 0f;
    private float crossingTimer = 0f;
    private Vector3 coverPosition;
    private Vector3 shootingPosition;
    private bool isAtCover = false;

    private enum EnemyState
    {
        SEARCHING_COVER,
        MOVING_TO_COVER,
        IN_COVER,
        MOVING_TO_LINE,
        ON_LINE,
        MOVING_TO_SHOOTINGPLACE,
        SHOOTING,
        RETURNING_TO_COVER
    }

    public void SetPlayer(Transform playerTransform)
    {
        playerPosition = playerTransform;
    }

    private void Start()
    {
        coverManager = FindObjectOfType<CoverManager>();
        lineManager = FindObjectOfType<LineManager>();

        if (coverManager == null)
        {
            Debug.LogError("CoverManager not found in scene!");
        }

        if (lineManager == null)
        {
            Debug.LogError("LineManager not found in scene!");
        }

        if (playerPosition == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerPosition = playerObj.transform;
            }
            else
            {
                Debug.LogError("Player not found and not set in inspector!");
            }
        }

        FindCover();
    }

    private void Update()
    {
        if (playerPosition == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerPosition = playerObj.transform;
            return;
        }

        switch (currentState)
        {
            case EnemyState.SEARCHING_COVER:
                FindCover();
                break;

            case EnemyState.MOVING_TO_COVER:
                MoveToCover();
                break;

            case EnemyState.IN_COVER:
                HandleCoverBehavior();
                break;

            case EnemyState.MOVING_TO_LINE:
                MoveToLine();
                break;

            case EnemyState.ON_LINE:
                HandleLineBehavior();
                break;

            case EnemyState.MOVING_TO_SHOOTINGPLACE:
                MoveToShootPlace();
                break;

            case EnemyState.SHOOTING:
                HandleShooting();
                break;

            case EnemyState.RETURNING_TO_COVER:
                ReturnToCover();
                break;
        }

        // Обрабатываем атаку только в состояниях где враг стоит на месте
        if (currentState == EnemyState.SHOOTING || currentState == EnemyState.ON_LINE)
        {
            HandleAttack();
        }
    }

    private void HandleAttack()
    {
        if (canAttack)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                if (CanSeePlayer())
                {
                    PerformAttack();
                    attackTimer = 0f;
                }
            }
        }
    }

    private bool CanSeePlayer()
    {
        if (playerPosition == null) return false;

        float distanceToPlayer = Vector2.Distance(transform.position, playerPosition.position);
        if (distanceToPlayer > attackDistance) return false;

        Vector2 direction = (playerPosition.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distanceToPlayer, obstacleLayer);

        if (hit.collider == null) return true;
        return hit.collider.CompareTag("Player");
    }

    private void FindCover()
    {
        currentCover = coverManager.FindNearestAvailableCover(transform.position, playerPosition.position);

        if (currentCover != null)
        {
            currentCover.Occupy(this);
            currentState = EnemyState.MOVING_TO_COVER;
            StopAttack(); // Отключаем атаку при начале движения
            Debug.Log($"{name} found cover, moving to it");
        }
        else
        {
            Debug.Log($"{name} no cover found, finding line position");
            FindLinePosition();
        }
    }

    private void MoveToCover()
    {
        if (currentCover == null)
        {
            currentState = EnemyState.SEARCHING_COVER;
            return;
        }

        coverPosition = currentCover.GetCoverPosition();
        transform.position = Vector2.MoveTowards(transform.position, coverPosition, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, coverPosition) <= stopDistance)
        {
            currentState = EnemyState.IN_COVER;
            isAtCover = true;
            crossingTimer = 0f;
            StopAttack(); // Отключаем атаку при достижении укрытия
            Debug.Log($"{name} reached cover, stopping attack");
        }
    }

    private void HandleCoverBehavior()
    {
        if (isAtCover)
        {
            crossingTimer += Time.deltaTime;

            if (crossingTimer >= crossingCooldown)
            {
                CalculateShootingPosition();
                currentState = EnemyState.MOVING_TO_SHOOTINGPLACE;
                isAtCover = false;
                StopAttack(); // Отключаем атаку при начале движения
                Debug.Log($"{name} leaving cover to shoot");
            }
        }

        Cover betterCover = coverManager.FindNearestAvailableCover(transform.position, playerPosition.position);
        if (betterCover != null && betterCover != currentCover)
        {
            currentCover.Free();
            currentCover = betterCover;
            currentCover.Occupy(this);
            currentState = EnemyState.MOVING_TO_COVER;
            StopAttack();
            return;
        }

        if (currentCover == null)
        {
            currentState = EnemyState.SEARCHING_COVER;
            StopAttack();
            return;
        }
    }

    private void CalculateShootingPosition()
    {
        if (currentCover == null) return;

        Collider2D coverCollider = currentCover.GetComponent<Collider2D>();
        if (coverCollider == null) return;

        Bounds coverBounds = coverCollider.bounds;

        Vector2 leftPosition = new Vector2(coverBounds.min.x - distance, coverPosition.y);
        Vector2 rightPosition = new Vector2(coverBounds.max.x + distance, coverPosition.y);

        float distanceToLeft = Vector2.Distance(leftPosition, playerPosition.position);
        float distanceToRight = Vector2.Distance(rightPosition, playerPosition.position);

        shootingPosition = distanceToLeft < distanceToRight ? leftPosition : rightPosition;
    }

    public void MoveToShootPlace()
    {
        transform.position = Vector2.MoveTowards(transform.position, shootingPosition, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, shootingPosition) <= stopDistance)
        {
            currentState = EnemyState.SHOOTING;
            crossingTimer = 0f;
            StartAttack(); // Включаем атаку только когда остановился
            Debug.Log($"{name} reached shooting position, starting attack");
        }
    }

    private void HandleShooting()
    {
        crossingTimer += Time.deltaTime;

        if (crossingTimer >= crossingCooldown)
        {
            currentState = EnemyState.RETURNING_TO_COVER;
            StopAttack(); // Отключаем атаку при начале возвращения
            Debug.Log($"{name} returning to cover");
        }
    }

    private void ReturnToCover()
    {
        if (currentCover == null)
        {
            currentState = EnemyState.SEARCHING_COVER;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, coverPosition, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, coverPosition) <= stopDistance)
        {
            currentState = EnemyState.IN_COVER;
            isAtCover = true;
            crossingTimer = 0f;
            StopAttack(); // Отключаем атаку при возвращении в укрытие
            Debug.Log($"{name} returned to cover, stopping attack");
        }
    }

    private void FindLinePosition()
    {
        if (lineManager.IsLineFull())
        {
            Debug.Log($"{name} line is full, finding alternative position");
            linePosition = FindAlternativePosition();
        }
        else
        {
            linePosition = lineManager.FindAvailablePosition(transform.position);
            lineManager.RegisterEnemyOnLine(this, linePosition);
        }

        currentState = EnemyState.MOVING_TO_LINE;
        StopAttack(); // Отключаем атаку при движении к линии
        Debug.Log($"{name} moving to line position");
    }

    private Vector3 FindAlternativePosition()
    {
        Vector3 lineCenter = lineManager.transform.position;
        float lineEnd = lineCenter.x + lineManager.LineLength / 2 + 2f;
        return new Vector3(lineEnd, lineCenter.y, 0);
    }

    private void MoveToLine()
    {
        transform.position = Vector2.MoveTowards(transform.position, linePosition, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, linePosition) <= stopDistance)
        {
            currentState = EnemyState.ON_LINE;
            StartAttack(); // Включаем атаку только когда остановился на линии

            if (Vector3.Distance(transform.position, lineManager.transform.position) < lineManager.LineLength / 2)
            {
                lineManager.RegisterEnemyOnLine(this, transform.position);
            }

            Debug.Log($"{name} reached line position, starting attack");
        }
    }

    private void HandleLineBehavior()
    {
        Cover availableCover = coverManager.FindNearestAvailableCover(transform.position, playerPosition.position);
        if (availableCover != null)
        {
            currentState = EnemyState.SEARCHING_COVER;
            StopAttack();
            Debug.Log($"{name} found available cover, leaving line");
            return;
        }
    }

    private void StartAttack()
    {
        canAttack = true;
        attackTimer = attackCooldown;
        Debug.Log($"{name} can now attack");
    }

    private void StopAttack()
    {
        canAttack = false;
        Debug.Log($"{name} cannot attack");
    }

    private void PerformAttack()
    {
        if (playerPosition == null) return;

        Debug.Log($"{name} performing attack!");

        Vector2 direction = (playerPosition.position - transform.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = damagePerAttack;
        }

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet prefab missing Rigidbody2D component!");
        }

        bullet.transform.right = direction;
    }

    public void LeaveCover()
    {
        if (currentCover != null)
        {
            currentCover.Free();
            currentCover = null;
        }
        StopAttack();
        currentState = EnemyState.SEARCHING_COVER;
        isAtCover = false;
    }

    private void OnDestroy()
    {
        LeaveCover();

        if (lineManager != null)
        {
            lineManager.FreePosition(linePosition, this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);

        if (playerPosition != null && canAttack)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, playerPosition.position);
        }

        if (currentState == EnemyState.MOVING_TO_SHOOTINGPLACE ||
            currentState == EnemyState.SHOOTING ||
            currentState == EnemyState.RETURNING_TO_COVER)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(shootingPosition, 0.3f);
            Gizmos.DrawLine(transform.position, shootingPosition);
        }
    }
}
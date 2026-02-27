using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Camera mainCamera;
    public LevelBounds levelBounds;
    public Transform platformsParent;

    [Header("Prefabs")]
    public GameObject staticPlatformPrefab;
    public GameObject movingPlatformPrefab;

    [Header("Spawn Timing")]
    public float spawnStartHeight = 8f;
    public float spawnAheadDistance = 18f;
    public float despawnBelowDistance = 30f;

    [Header("Spacing (Reachability)")]
    public float minGapY = 1.5f;
    public float maxGapY = 2.4f;

    public float maxDeltaX = 3.5f;
    public float minDeltaX = 0.8f;
    public float edgePadding = 1.0f;

    [Header("Anti-Overlap")]
    public float overlapRadius = 0.6f;
    public int maxSpawnTries = 12;
    public LayerMask platformOverlapMask;

    [Header("Moving Platforms")]
    public float movingStartHeight = 80f;
    [Range(0f, 1f)] public float movingChance = 0.15f;
    public Vector2 movingSpeedRange = new Vector2(1.2f, 2.2f);
    public Vector2 movingDistanceRange = new Vector2(1.0f, 2.5f);

    [Header("Editor Preview")]
    public int previewCount = 30;
    public int previewSeed = 12345;

    private float startY;
    private float nextSpawnY;
    private Vector2 lastSpawnPos;
    private bool hasLast;

    void Start()
    {
        if (player == null) return;
        if (mainCamera == null) mainCamera = Camera.main;

        startY = player.position.y;

        if (platformsParent == null)
        {
            GameObject holder = new GameObject("Platforms");
            platformsParent = holder.transform;
        }

        nextSpawnY = startY + spawnStartHeight;

        lastSpawnPos = new Vector2(player.position.x, nextSpawnY);
        hasLast = true;
    }

    void Update()
    {
        if (player == null || mainCamera == null || levelBounds == null) return;
        if (staticPlatformPrefab == null) return;

        float cameraTopY = mainCamera.transform.position.y + mainCamera.orthographicSize;
        float targetSpawnY = cameraTopY + spawnAheadDistance;

        while (nextSpawnY < targetSpawnY)
        {
            float y = nextSpawnY;
            float gap = Random.Range(minGapY, maxGapY);
            nextSpawnY += gap;

            TrySpawnOne(y);
        }

        DespawnBelow();
    }

    void TrySpawnOne(float y)
    {
        float leftX = levelBounds.LeftX + edgePadding;
        float rightX = levelBounds.RightX - edgePadding;
        if (rightX <= leftX) return;

        float baseX = hasLast ? lastSpawnPos.x : player.position.x;

        for (int attempt = 0; attempt < maxSpawnTries; attempt++)
        {
            float x;
            int safety = 0;
            do
            {
                x = baseX + Random.Range(-maxDeltaX, maxDeltaX);
                x = Mathf.Clamp(x, leftX, rightX);
                safety++;
            }
            while (Mathf.Abs(x - baseX) < minDeltaX && safety < 10);

            Vector2 spawnPos = new Vector2(x, y);

            if (IsOverlapping(spawnPos))
                continue;

            SpawnAt(spawnPos);
            lastSpawnPos = spawnPos;
            hasLast = true;
            return;
        }

        float clampedBaseX = Mathf.Clamp(baseX, leftX, rightX);

        for (int i = 0; i < 10; i++)
        {
            float offset = minDeltaX * i;
            float tryX1 = Mathf.Clamp(clampedBaseX + offset, leftX, rightX);
            Vector2 pos1 = new Vector2(tryX1, y);
            if (!IsOverlapping(pos1))
            {
                SpawnAt(pos1);
                lastSpawnPos = pos1;
                hasLast = true;
                return;
            }

            float tryX2 = Mathf.Clamp(clampedBaseX - offset, leftX, rightX);
            Vector2 pos2 = new Vector2(tryX2, y);
            if (!IsOverlapping(pos2))
            {
                SpawnAt(pos2);
                lastSpawnPos = pos2;
                hasLast = true;
                return;
            }
        }

        Vector2 rescuePos = new Vector2(clampedBaseX, y);
        SpawnAt(rescuePos);
        lastSpawnPos = rescuePos;
        hasLast = true;
    }

    bool IsOverlapping(Vector2 pos)
    {
        if (platformOverlapMask.value == 0)
        {
            return false;
        }

        Collider2D hit = Physics2D.OverlapCircle(pos, overlapRadius, platformOverlapMask);
        return hit != null;
    }

    void SpawnAt(Vector2 pos)
    {
        bool canSpawnMoving = (pos.y - startY) >= movingStartHeight;
        bool spawnMoving = movingPlatformPrefab != null && canSpawnMoving && Random.value < movingChance;

        GameObject prefab = spawnMoving ? movingPlatformPrefab : staticPlatformPrefab;
        GameObject platform = Instantiate(prefab, new Vector3(pos.x, pos.y, 0f), Quaternion.identity, platformsParent);

        if (spawnMoving)
        {
            MovingPlatform mp = platform.GetComponent<MovingPlatform>();
            if (mp != null)
            {
                mp.globalMinX = levelBounds.LeftX + edgePadding;
                mp.globalMaxX = levelBounds.RightX - edgePadding;

                mp.speed = Random.Range(movingSpeedRange.x, movingSpeedRange.y);
                mp.moveDistance = Random.Range(movingDistanceRange.x, movingDistanceRange.y);

                float width = mp.globalMaxX - mp.globalMinX;
                mp.moveDistance = Mathf.Min(mp.moveDistance, width * 0.5f);
            }
        }
    }

    void DespawnBelow()
    {
        float cameraBottomY = mainCamera.transform.position.y - mainCamera.orthographicSize;
        float killY = cameraBottomY - despawnBelowDistance;

        for (int i = platformsParent.childCount - 1; i >= 0; i--)
        {
            Transform child = platformsParent.GetChild(i);
            if (child.position.y < killY)
                Destroy(child.gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (hasLast)
        {
            Gizmos.DrawWireSphere(lastSpawnPos, overlapRadius);
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            Random.InitState(previewSeed);

            if (player == null || levelBounds == null) return;

            float leftX = levelBounds.LeftX + edgePadding;
            float rightX = levelBounds.RightX - edgePadding;
            if (rightX <= leftX) return;

            float previewY = player.position.y + spawnStartHeight;
            Vector2 previewLast = new Vector2(player.position.x, previewY);

            for (int i = 0; i < previewCount; i++)
            {
                float gap = Random.Range(minGapY, maxGapY);
                previewY += gap;

                float x;
                int safety = 0;
                do
                {
                    x = previewLast.x + Random.Range(-maxDeltaX, maxDeltaX);
                    x = Mathf.Clamp(x, leftX, rightX);
                    safety++;
                }
                while (Mathf.Abs(x - previewLast.x) < minDeltaX && safety < 10);

                Vector2 pos = new Vector2(x, previewY);

                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(pos, 0.2f);

                previewLast = pos;
            }
        }
    }
}
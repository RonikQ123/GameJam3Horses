using UnityEngine;
using System.Collections.Generic;

public class BackgroundCycling : MonoBehaviour
{
    public Transform player;
    public Camera mainCamera;

    [Header("Background Prefabs (same order as thresholds)")]
    public GameObject[] backgroundPrefabs;
    public int[] startScores;

    [Header("Score Conversion")]
    public float unitsToPoints = 10f;

    [Header("Chunk Settings")]
    public float chunkHeight = 8f;
    public int spawnAheadChunks = 2;
    public float despawnBelowDistance = 20f;

    private float startY;
    private int highestChunkSpawned = -1;

    private List<GameObject> spawnedChunks = new List<GameObject>();

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (player == null) return;

        startY = player.position.y;

        highestChunkSpawned = -1;
        SpawnChunk(0);
    }

    void Update()
    {
        if (player == null || mainCamera == null) return;
        if (backgroundPrefabs == null || startScores == null) return;
        if (backgroundPrefabs.Length == 0 || backgroundPrefabs.Length != startScores.Length) return;

        float cameraTopY = mainCamera.transform.position.y + mainCamera.orthographicSize;
        float heightAboveStart = cameraTopY - startY;

        int targetChunk = Mathf.FloorToInt(heightAboveStart / chunkHeight) + spawnAheadChunks;

        while (highestChunkSpawned < targetChunk)
        {
            highestChunkSpawned++;
            SpawnChunk(highestChunkSpawned);
        }

        DespawnBelow();
    }

    void SpawnChunk(int chunkIndex)
    {
        float chunkWorldY = startY + chunkIndex * chunkHeight;

        int scoreAtChunk = Mathf.Max(0, Mathf.FloorToInt((chunkWorldY - startY) * unitsToPoints));
        int bgIndex = GetBackgroundIndexForScore(scoreAtChunk);

        GameObject prefab = backgroundPrefabs[bgIndex];
        if (prefab == null) return;

        Vector3 pos = new Vector3(0f, chunkWorldY, 0f);
        GameObject chunk = Instantiate(prefab, pos, Quaternion.identity);

        spawnedChunks.Add(chunk);
    }

    int GetBackgroundIndexForScore(int score)
    {
        int best = 0;
        for (int i = 0; i < startScores.Length; i++)
        {
            if (score >= startScores[i])
                best = i;
        }
        return best;
    }

    void DespawnBelow()
    {
        float cameraBottomY = mainCamera.transform.position.y - mainCamera.orthographicSize;
        float killY = cameraBottomY - despawnBelowDistance;

        for (int i = spawnedChunks.Count - 1; i >= 0; i--)
        {
            if (spawnedChunks[i] == null)
            {
                spawnedChunks.RemoveAt(i);
                continue;
            }

            if (spawnedChunks[i].transform.position.y + chunkHeight < killY)
            {
                Destroy(spawnedChunks[i]);
                spawnedChunks.RemoveAt(i);
            }
        }
    }
}
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public CoinPattern[] patterns; // 여러 패턴 배열
    public Transform playerTransform;        // 플레이어 위치 기준
    public float spawnOffsetZ = 20f;          // 최초 및 다음 생성 위치 오프셋
    public float fixedY = 1f;                  // 코인 높이 고정(필요 시 무시 가능)

    private float lastSpawnZ;
    private bool isInitialized = false;

    void Update()
    {
        if (patterns == null || patterns.Length == 0 || playerTransform == null) return;

        if (!isInitialized)
        {
            lastSpawnZ = playerTransform.position.z + spawnOffsetZ;
            SpawnRandomPattern(lastSpawnZ);
            isInitialized = true;
            return;
        }

        if (playerTransform.position.z > lastSpawnZ - spawnOffsetZ / 2f)
        {
            lastSpawnZ += spawnOffsetZ;
            SpawnRandomPattern(lastSpawnZ);
        }
    }

    void SpawnRandomPattern(float startZ)
    {
        int index = Random.Range(0, patterns.Length);
        CoinPattern pattern = patterns[index];

        if (pattern == null || pattern.coinPrefab == null || pattern.coinPoints.Length == 0) return;

        foreach (var point in pattern.coinPoints)
        {
            Vector3 spawnPos = new Vector3(point.position.x, fixedY, startZ + point.position.z);
            Instantiate(pattern.coinPrefab, spawnPos, pattern.coinPrefab.transform.rotation);
        }
    }
}

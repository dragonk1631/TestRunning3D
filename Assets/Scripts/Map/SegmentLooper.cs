using UnityEngine;

public class SegmentLooper : MonoBehaviour
{
    public GameObject[] sectors;
    public Transform player;
    public float sectorLength = 30.0f;
    //public GameObject[] obstaclePatterns;

    void Update()
    {
        foreach (var sector in sectors)
        {
            if (player.position.z - sector.transform.position.z > sectorLength)
            {
                float maxZ = FindMaxZOfSectors();

                sector.transform.position = new Vector3(0, 0, maxZ + sectorLength);

                //ResetObstacles(sector);
                //SpawnRandomObstacle(sector);
            }
        }
    }

    float FindMaxZOfSectors()
    {
        float max = float.MinValue;
        foreach (var s in sectors)
        {
            if (s.transform.position.z > max) 
            {
                max = s.transform.position.z;
            }
        }
        return max;
    }

    //void ResetObstacles(GameObject sector)
    //{
    //}

    //void SpawnRandomObstacle(GameObject sector)
    //{
    //    int r = Random.Range(0, obstaclePatterns.Length);
    //}
}

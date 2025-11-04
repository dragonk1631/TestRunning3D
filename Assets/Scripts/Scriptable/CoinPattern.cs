using UnityEngine;

[CreateAssetMenu(fileName = "CoinPattern", menuName = "Game/Coin Pattern With Points")]
public class CoinPattern : ScriptableObject
{
    [System.Serializable]
    public struct CoinPoint
    {
        public Vector3 position;  // 코인 위치 (local 좌표, x,y,z 모두 가능)
    }

    public GameObject coinPrefab;

    [Tooltip("패턴 내 코인 좌표 리스트")]
    public CoinPoint[] coinPoints;
}

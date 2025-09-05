//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class MapSpawner : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private GameObject[] mapPrefabs;
        [SerializeField] private int spawnMapCountAtStart;
        [SerializeField] private float distance;
        [SerializeField] private Transform playerTransform;

        private int mapIndex;

        private void Awake()
        {
            for(int i = 0; i < spawnMapCountAtStart; i++)
            {
                if(i==0)
                {
                    SpawnMap(false);
                }
                else
                {
                    SpawnMap();
                }
            }
        }

        //맵 오브젝트 소환
        public void SpawnMap(bool isRandom = true)
        {
            GameObject obj = null;

            if(isRandom == false)
            {
                obj = Instantiate(mapPrefabs[0]);
            }
            else
            {
                int index = Random.Range(0, mapPrefabs.Length);
                obj = Instantiate(mapPrefabs[index]);
            }

            obj.transform.position = new Vector3(0, 0, distance * mapIndex);
            obj.GetComponent<Map>().Initialize(this, playerTransform);

            mapIndex++;
        }
    }
}


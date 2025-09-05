//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class Map : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private float destroyDistance;
        private MapSpawner mapSpawner;
        private Transform playerTransform;

        //ÃÊ±âÈ­
        public void Initialize(MapSpawner mapSpawner, Transform playerTransform)
        {
            this.mapSpawner = mapSpawner;
            this.playerTransform = playerTransform;
        }

        private void Update()
        {
            if (playerTransform == null) return;
            if(playerTransform.position.z - transform.position.z >= destroyDistance)
            {
                mapSpawner.SpawnMap();
                Destroy(gameObject);
            }
        }
    }
}


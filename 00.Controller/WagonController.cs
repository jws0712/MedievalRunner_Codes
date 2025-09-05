//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class WagonController : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private float wagonSpeed;
        [SerializeField] private Wagon[] wagonObjects;

        public void SpawnWagon()
        {
            foreach (Wagon wagon in wagonObjects)
            {
                wagon.SetWagonSpeed(wagonSpeed);
            }
        }
    }
}


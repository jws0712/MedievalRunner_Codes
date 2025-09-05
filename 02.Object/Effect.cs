//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class Effect : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private float destroyTime;

        private void OnEnable()
        {
            Destroy(gameObject, destroyTime);
        }
    }

}

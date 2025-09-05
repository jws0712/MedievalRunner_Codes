//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class CameraController : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private Transform target;

        private float distacne;

        private void Awake()
        {
            if(target != null)
            {
                distacne = target.position.z - transform.position.z;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 pos = transform.position;
            pos.z = target.position.z - distacne;
            transform.position = pos;
        }
    }
}

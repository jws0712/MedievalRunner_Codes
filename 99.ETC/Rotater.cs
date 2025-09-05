//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class Rotater : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private float spinSpeed;
        [SerializeField] private Vector3 spinDir;

        private void Update()
        {
            transform.Rotate(spinDir * spinSpeed * Time.deltaTime, Space.World);
        }
    }
}


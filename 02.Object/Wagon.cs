//UnityEngine
using UnityEngine;

//FMOD
using FMODUnity;

namespace RunGame
{
    [RequireComponent(typeof(StudioEventEmitter))]
    public class Wagon : MonoBehaviour
    {
        private float speed;

        private StudioEventEmitter emitter;

        private void Start()
        {
            emitter = SoundManager.Instance.InitializeEventEmitter(FMODEvents.Instance.WagonIdle, this.gameObject);
            emitter.Play();
        }

        private void Update()
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);
        }

        public void SetWagonSpeed(float speed)
        {
            this.speed = speed;
        }

        private void OnDestroy()
        {
            emitter.Stop();
        }
    }

}

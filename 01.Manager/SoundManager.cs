//UnityEngine
using UnityEngine;
using UnityEngine.SceneManagement;

//System
using System.Collections.Generic;

//FMOD
using FMODUnity;
using FMOD.Studio;

namespace RunGame
{
    public class SoundManager : Singleton<SoundManager>
    {
        public Bus MusicBus { get; private set; }
        public Bus SFXBus { get; private set; }

        private List<StudioEventEmitter> eventEmitters = new();

        private EventInstance musicEventInstance;

        #region MonoBehaviour Callbacks
        public override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
            MusicBus = RuntimeManager.GetBus("bus:/Music");
            SFXBus = RuntimeManager.GetBus("bus:/SFX");
        }

        private void OnEnable()
        {
            SceneManager.sceneUnloaded += OnSceneClose;
        }

        private void OnDisable()
        {
            SceneManager.sceneUnloaded -= OnSceneClose;
        }

        private void Start()
        {
            InitializeMusic(FMODEvents.Instance.music);
        }
        #endregion

        //짧은 SFX 재생 (ex. 코인 먹는 소리, UI 버튼 클릭 소리)
        public void PlayOneShot(EventReference sound, Vector3 worldPos)
        {
            RuntimeManager.PlayOneShot(sound, worldPos);

        }

        //EventInstance를 생성
        public EventInstance CreateInstace(EventReference eventReference)
        {
            EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
            eventInstance.set3DAttributes(RuntimeUtils.To3DAttributes(Vector3.zero));

            return eventInstance;
        }

        //배경 음악 초기화 및 재생
        public void InitializeMusic(EventReference musicEventReference)
        {
            musicEventInstance = CreateInstace(musicEventReference);
            musicEventInstance.start();
        }

        //지속적인 SFX 재생 (ex. 마차가 달리는 소리)
        public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
        {
            StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
            emitter.EventReference = eventReference;
            eventEmitters.Add(emitter);
            return emitter;
        }


        //씬이 언로드 될때 실행되는 콜백
        private void OnSceneClose(Scene scene)
        {
            //emitter 재생 종료
            foreach (StudioEventEmitter emitter in eventEmitters)
            {
                emitter.Stop();
            }
        }
    }
}
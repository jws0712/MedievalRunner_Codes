//UnityEngine
using UnityEngine;

//FMOD
using FMODUnity;

namespace RunGame
{
    public class FMODEvents : Singleton<FMODEvents>
    {
        [field: Header("SFX")]
        [field: SerializeField] public EventReference CoinCollected { get; private set; }
        [field: SerializeField] public EventReference Siwpe { get; private set; }
        [field: SerializeField] public EventReference WagonIdle { get; private set; }
        [field: SerializeField] public EventReference ButtonClick { get; private set; }
        [field: SerializeField] public EventReference OpenDoor { get; private set; }
        [field: SerializeField] public EventReference Die { get; private set; }

        [field: Header("Music")]
        [field: SerializeField] public EventReference music { get; private set; }
    }
}


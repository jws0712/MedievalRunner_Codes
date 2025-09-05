//UnityEngine
using UnityEngine;


namespace RunGame
{
    //Project
    using static AnimatorParameter;

    public class Gate : MonoBehaviour
    {
        private Animator anim;

        private void Awake()
        {
            anim = GetComponent<Animator>();
        }

        private void Update()
        {
            anim.SetBool(Open, GameManager.Instance.IsGameStart);
        }
    }
}



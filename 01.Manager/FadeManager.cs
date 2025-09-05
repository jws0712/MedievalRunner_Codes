//System
using System;
using System.Collections;

//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class FadeManager : Singleton<FadeManager>
    {
        [Header("Info")]
        [SerializeField] private float fadeTime;

        private Animator anim;

        public override void Awake()
        {
            base.Awake();
            anim = GetComponent<Animator>();
        }

        public void FadeIn(Action action = null)
        {
            anim.CrossFade(AnimationClip.FadeIn, 0);
            StartCoroutine(Co_Fade(action));
        }

        public void FadeOut(Action action = null)
        {
            anim.CrossFade(AnimationClip.FadeOut, 0);
            StartCoroutine(Co_Fade(action));
        }

        private IEnumerator Co_Fade(Action action)
        {
            yield return new WaitForSeconds(fadeTime);
            action?.Invoke();
        }
    }
}

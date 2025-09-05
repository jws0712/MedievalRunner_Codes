//System
using System.Collections;
using Unity.Cinemachine;

//UnityEngine
using UnityEngine;


namespace RunGame
{
    public class PlayerController : MonoBehaviour
    {
        #region Variable
        [Header("Move")]
        [SerializeField] private float invincibleTime;
        [SerializeField] private float moveXSpeed;
        [SerializeField] private LayerMask excludeLayer;
        [Header("Jump")]
        [SerializeField] private float jumpPower;
        [SerializeField] private float gravity;
        [SerializeField] private float gravitymultiple;
        [Header("Sliding")]
        [SerializeField] private float slidingHeight;
        [SerializeField] private Vector3 slidingColliderCenter;
        [SerializeField] private float slidingDurationTime;
        [Header("Camera")]
        [SerializeField] private GameObject ingameCamera;

        private CharacterController charController;
        private Animator anim;
        private CinemachineImpulseSource impulseSource;
        private UIController ui;
        private PlayerInputController input;

        private Vector3 originslidingColliderCenter;

        private bool canJump;
        private bool isSlide;

        private float x;
        private float y;
        private float originHeight;
        #endregion

        #region MonoBehaviour CallBacks
        private void Awake()
        {
            charController = GetComponent<CharacterController>();
            anim = GetComponent<Animator>();
            impulseSource = GetComponent<CinemachineImpulseSource>();
            input = GetComponent<PlayerInputController>();
            ui = GetComponentInChildren<UIController>();
        }
        private void Start()
        {
            originHeight = charController.height;
            originslidingColliderCenter = charController.center;
        }
        private void Update()
        {
            if (GameManager.Instance.IsGameStart)
            {
                transform.rotation = Quaternion.identity;
                ingameCamera.SetActive(true);
            }

            Move();

            if (GameManager.Instance.IsPause) anim.SetBool(AnimatorParameter.IsFall, false);
            else anim.SetBool(AnimatorParameter.IsFall, !charController.isGrounded);

            anim.SetBool(AnimatorParameter.GameStart, GameManager.Instance.IsGameStart);
        }
        #endregion

        private void Move()
        {
            Vector3 moveDir = new Vector3(x - transform.position.x, y * Time.deltaTime, GameManager.Instance.GameSpeed * Time.deltaTime);

            //x 방향이동을 자연스럽게 보간함
            x = Mathf.Lerp(x, input.Dir, Time.deltaTime * moveXSpeed);

            charController.Move(moveDir);

            if (charController.isGrounded)
            {
                canJump = true;
            }
            else
            {
                canJump = false;
                y -= gravity * gravitymultiple * Time.deltaTime;
            }
        }

        public void Jump()
        {
            if(canJump)
            {
                SoundManager.Instance.PlayOneShot(FMODEvents.Instance.Siwpe, this.transform.position);
                anim.SetTrigger(AnimatorParameter.Jump);
                y = Mathf.Sqrt(gravitymultiple * gravity * jumpPower);
            }
        }

        public void Sliding()
        {
            if (isSlide) return;
            anim.SetTrigger(AnimatorParameter.Slide);
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.Siwpe, this.transform.position);
            StartCoroutine(Co_OnSliding());
        }

        private IEnumerator Co_OnSliding()
        {
            isSlide = true;
            charController.height = slidingHeight;
            charController.center = slidingColliderCenter;
            y = -gravity * gravitymultiple;

            yield return new WaitForSeconds(slidingDurationTime);

            isSlide = false;
            charController.height = originHeight;
            charController.center = originslidingColliderCenter;
        }

        private void Die()
        {
            anim.SetTrigger(AnimatorParameter.Die);
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.Die, this.transform.position);
            charController.excludeLayers = excludeLayer;
            impulseSource.GenerateImpulse();
            ui.OpenGameOverPanel();
            GameManager.Instance.GameOver();
        }

        //플레이어 부활
        public void Revive()
        {
            GameManager.Instance.RestartGame();
            ui.CloseGameOverPanel();
            anim.SetTrigger(AnimatorParameter.Revive);
            StartCoroutine(Co_Invincible());
        }

        //무적시간
        private IEnumerator Co_Invincible()
        {
            yield return new WaitForSeconds(invincibleTime);
            charController.excludeLayers = 0;
        }


        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (GameManager.Instance.IsGameOver) return;

            if (hit.gameObject.layer == LayerMask.NameToLayer(LayerName.Obstacle))
            {
                Die();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (GameManager.Instance.IsGameOver) return;

            if (other.gameObject.layer == LayerMask.NameToLayer(LayerName.Coin))
            {
                if (other.gameObject.TryGetComponent(out Coin target))
                {
                    target.GetCoin();
                }
            }

            if (other.gameObject.layer == LayerMask.NameToLayer(LayerName.Wagon))
            {
                if (other.gameObject.TryGetComponent(out WagonController target))
                {
                    target.SpawnWagon();
                }
            }
        }
    }
}


//UnityEngine
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RunGame
{
    public class PlayerInputController : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private float dragDistace;
        [SerializeField] private float moveXWidth;

        private bool canDrag;

        private PosType posType;

        private Vector3 touchStart;
        private Vector3 touchEnd;

        private PlayerController controller;

        public float Dir { get; private set; }

        #region MonoBehavior Callbacks
        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            EnhancedTouchSupport.Enable();
        }
        private void Start()
        {

            posType = PosType.Mid;
        }
        private void Update()
        {
            CheckInput();
        }
        #endregion

        private void CheckInput()
        {
            if (GameManager.Instance.IsGameOver) return;
            if (GameManager.Instance.IsPause) return;
            if (!GameManager.Instance.IsGameStart) return;

            //입력이 없는 경우
            if (Touch.activeTouches.Count == 0) return;

            //가장 첫번째 입력을 가져옴
            Touch touch = Touch.activeTouches[0];

            //터치 시작
            if (touch.phase == TouchPhase.Began)
            {
                touchStart = touch.screenPosition;
                canDrag = true;
            }
            //드레그 중
            else if (touch.phase == TouchPhase.Moved && canDrag)
            {
                touchEnd = touch.screenPosition;

                CheckDrag();
            }
            //터치 종료
            else if (touch.phase == TouchPhase.Ended)
            {
                canDrag = true;
            }
        }

        //드레그 방향 검사
        private void CheckDrag()
        {
            //드래그 거리 계산
            float dragX = touchEnd.x - touchStart.x;
            float dragY = touchEnd.y - touchStart.y;

            //X(가로) 방향으로 드래그 했을때
            if (Mathf.Abs(dragX) >= dragDistace)
            {
                canDrag = false;

                //오른쪽 드래그
                if (dragX > 0)
                {
                    SoundManager.Instance.PlayOneShot(FMODEvents.Instance.Siwpe, this.transform.position);

                    if (posType == PosType.Mid)
                    {
                        Dir = moveXWidth;
                        posType = PosType.Right;
                    }
                    else if (posType == PosType.Left)
                    {
                        Dir = 0;
                        posType = PosType.Mid;
                    }
                }
                //왼쪽 드래그
                else
                {
                    SoundManager.Instance.PlayOneShot(FMODEvents.Instance.Siwpe, this.transform.position);

                    if (posType == PosType.Mid)
                    {
                        Dir = -moveXWidth;
                        posType = PosType.Left;
                    }
                    else if (posType == PosType.Right)
                    {
                        Dir = 0;
                        posType = PosType.Mid;
                    }
                }

                return;
            }

            //Y(세로) 방향으로 드래그 했을때
            if (Mathf.Abs(dragY) >= dragDistace)
            {
                canDrag = false;
                if (dragY > 0)
                {
                    controller.Jump();
                }
                else
                {
                    controller.Sliding();
                }

                return;
            }
        }
    }
}


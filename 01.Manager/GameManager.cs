//UnityEngine
using Unity.Cinemachine;
using UnityEditor.Overlays;
using UnityEngine;

namespace RunGame
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Info")]
        [SerializeField] private float scorePerSecond;
        [SerializeField] private float speedUpScore;

        public int Coin { get; private set; }
        public int TotalCoin { get; private set; }
        public int Gem { get; private set; }
        public int TotalGem { get; private set; }
        public int CharacterIndex { get; private set; }

        public float Score { get; private set; }
        public float BestScore { get; private set; }
        [field: SerializeField] public float GameSpeed { get; private set; }

        public bool IsGameOver {  get; private set; }
        public bool IsGameStart { get; private set; }
        public bool IsPause { get; set; }

        private float originGameSpeed;

        #region MonoBehaviour CallBacks

        public override void Awake()
        {
            base.Awake();
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            SetGameData(JsonManager.Instance.gameData);

            originGameSpeed = GameSpeed;
            GameSpeed = 0;

            Time.timeScale = 1;

            FadeManager.Instance.FadeIn();
        }

        private void Update()
        {
            if (IsGameOver) return;
            if (!IsGameStart) return;

            //게임 속도를 speedUpScore 마다 1 씩 증가 시킴
            GameSpeed = originGameSpeed + (int)(Score / speedUpScore);

            //1초에 socrePerSecond 만큼 점수를 증가시킴
            AddScore(scorePerSecond * Time.deltaTime);

            if(Score > JsonManager.Instance.gameData.BestScore)
            {
                JsonManager.Instance.gameData.BestScore = Score;
            }
        }
        #endregion

        //게임 데이터 불러와 할당
        private void SetGameData(SaveData data)
        {
            BestScore = data.BestScore;
            TotalCoin = data.Coin;
            TotalGem = data.Gem;
            CharacterIndex = data.CharacterIndex;
        }

        public void AddScore(float score)
        {
            Score += score;
        }

        public void AddCoin(int coin)
        {
            Coin += coin;
        }

        //게임 속도 증가
        public void AddSpeed(int speed)
        {
            GameSpeed += speed;
        }

        public void GameOver()
        {
            IsGameOver = true;
            GameSpeed = 0;
        }

        //게임 상태를 게임오버 이전으로 셋팅
        public void RestartGame()
        {
            GameSpeed = originGameSpeed;
            IsGameOver = false;
        }

        public void GameStart()
        {
            IsGameStart = true;
            GameSpeed = originGameSpeed;
        }

        //게임 결과 계산 및 저장
        public void CalculationGameResult()
        {
            TotalCoin += Coin;
            TotalGem += Gem;

            if (Score > BestScore)
            {
                BestScore = Score;
            }

            JsonManager.Instance.gameData.Coin = TotalCoin;
            JsonManager.Instance.gameData.Gem = TotalGem;
            JsonManager.Instance.gameData.BestScore = BestScore;

            JsonManager.Instance.Save();
        }
    }
}


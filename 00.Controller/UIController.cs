//System
using System.Collections;

//UnityEngine
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//TMP
using TMPro;
using Unity.VisualScripting;

namespace RunGame
{
    public class UIController : MonoBehaviour
    {
        #region Variable
        [Header("Info")]
        [SerializeField] private int waitTime;
        [SerializeField] private int continueWaitTime;

        [Header("UI Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject ingamePanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject readyPanel;
        [SerializeField] private GameObject settingPanel;
        [SerializeField] private GameObject settingPanelBackGround;
        [SerializeField] private GameObject characterPanel;
        [SerializeField] private GameObject shopPanel;

        [Header("MainMenuPanel Button")]
        [SerializeField] private Button playGameButton;
        [SerializeField] private Button settingButton;
        [SerializeField] private Button characterButton;
        [SerializeField] private Button ShopButton;

        [Header("PausePanel Button")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button pauseHomeButton;
        [SerializeField] private Button pauseContinueButton;
        [SerializeField] private Button pauseSettingButton;

        [Header("GameOverPanel Button")]
        [SerializeField] private Button continueButton;

        [Header("SettingPanel Button")]
        [SerializeField] private Button settingPanelCloseButton;

        [Header("Slider")]
        [SerializeField] private Image continueSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        [Header("Text")]
        [SerializeField] private TextMeshProUGUI totalCoin;
        [SerializeField] private TextMeshProUGUI totalGem;
        [SerializeField] private TextMeshProUGUI bestScore;
        [SerializeField] private TextMeshProUGUI coin;
        [SerializeField] private TextMeshProUGUI score;
        [SerializeField] private TextMeshProUGUI wait;

        private PlayerController playerController;
        #endregion

        #region MonoBehaviour CallBacks
        private void Awake()
        {
            playerController = GetComponentInParent<PlayerController>();
        }

        private void Start()
        {
            //MainMenuPanel
            playGameButton.onClick.AddListener(Play);
            settingButton.onClick.AddListener(() => { OpenSettingPanel(); });

            //PausePanel
            pauseButton.onClick.AddListener(OpenPausePanel);
            pauseContinueButton.onClick.AddListener(ClosePausePanel);
            pauseHomeButton.onClick.AddListener(Home);
            pauseSettingButton.onClick.AddListener(() => { OpenSettingPanel(false); });

            //GameOverPanel
            continueButton.onClick.AddListener(Continue);

            //SettingPanel
            settingPanelCloseButton.onClick.AddListener(CloseSettingPanel);

            //Slider
            SetSoundSettingValue(JsonManager.Instance.gameData);

            musicSlider.onValueChanged.AddListener((float value) => { 
                SoundManager.Instance.MusicBus.setVolume(value);

                //바뀐 설정값 저장하기
                JsonManager.Instance.gameData.musicVolumeValue = value;
                JsonManager.Instance.Save();
            });

            sfxSlider.onValueChanged.AddListener((float value) => { 
                SoundManager.Instance.SFXBus.setVolume(value);

                //바뀐 설정값 저장하기
                JsonManager.Instance.gameData.sfxVolumeValue = value;
                JsonManager.Instance.Save();
            });
        }
        private void Update()
        {
            coin.text = GameManager.Instance.Coin.ToString("D6");
            totalCoin.text = GameManager.Instance.TotalCoin.ToString("N0");

            totalGem.text = GameManager.Instance.TotalGem.ToString("N0");

            score.text = ((int)GameManager.Instance.Score).ToString("D9");
            bestScore.text = ((int)GameManager.Instance.BestScore).ToString("D9");
        }
        #endregion

        #region Panel
        private void OpenPausePanel()
        {
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);
            GameManager.Instance.IsPause = true;
            pausePanel.SetActive(true);
            Time.timeScale = 0;
        }
        private void ClosePausePanel()
        {
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);
            pausePanel.SetActive(false);
            readyPanel.SetActive(true);
            StartCoroutine(Co_RestartGame());
        }

        //특정 시간동안 기다렸다가 게임을 시작함
        private IEnumerator Co_RestartGame()
        {
            for (int i = waitTime; i > 0; i--)
            {
                wait.text = i.ToString();
                yield return new WaitForSecondsRealtime(1f);
            }

            GameManager.Instance.IsPause = false;
            readyPanel.SetActive(false);
            Time.timeScale = 1;
        }

        public void OpenGameOverPanel()
        {
            gameOverPanel.SetActive(true);
            StartCoroutine(Co_GameEnd(continueWaitTime));
        }
        public void CloseGameOverPanel()
        {
            StopAllCoroutines();
            continueSlider.fillAmount = 1f;
            gameOverPanel.SetActive(false);
        }

        //특정 시간동안 기다렸다가 게임을 종료함
        private IEnumerator Co_GameEnd(float time)
        {
            float current = 0;
            float start = continueSlider.fillAmount;
            float end = 0;

            while(current <= time)
            {
                current += Time.deltaTime;
                float t = current / time;
                continueSlider.fillAmount = Mathf.Lerp(start, end, t);
                yield return null;
            }

            continueSlider.fillAmount = end;

            GameManager.Instance.CalculationGameResult();
            FadeManager.Instance.FadeOut(() => { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); });
        }

        private void OpenSettingPanel(bool enableBackGround = true)
        {
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);
            settingPanel.SetActive(true);
            settingPanelBackGround.SetActive(enableBackGround);
        }
        private void CloseSettingPanel()
        {
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);
            settingPanel.SetActive(false);
            settingPanelBackGround.SetActive(true);
        }
        #endregion

        #region Button
        //게임 시작
        private void Play()
        {
            GameManager.Instance.GameStart();
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);

            mainMenuPanel.SetActive(false);
            ingamePanel.SetActive(true);
        }

        //게임 계속하기
        private void Continue()
        {
            playerController.Revive();
        }

        //메인매뉴 돌아가기
        private void Home()
        {
            Time.timeScale = 1f;

            GameManager.Instance.CalculationGameResult();
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.ButtonClick, this.transform.position);
            FadeManager.Instance.FadeOut(() => { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); });
        }
        #endregion

        //저장된 소리 설정값을 가져와서 설정함
        private void SetSoundSettingValue(SaveData data)
        {
            musicSlider.value = data.musicVolumeValue;
            SoundManager.Instance.MusicBus.setVolume(data.musicVolumeValue);

            sfxSlider.value = data.sfxVolumeValue;
            SoundManager.Instance.SFXBus.setVolume(data.sfxVolumeValue);
        }

    }
}
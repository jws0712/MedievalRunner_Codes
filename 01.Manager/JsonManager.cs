//System
using System;
using System.IO;

//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class JsonManager : Singleton<JsonManager>
    {
        public SaveData gameData = new SaveData();
        private const string filename = "Saves";
        private string path;

        public override void Awake()
        {
            path = Application.persistentDataPath + "/";
            Load();
        }

        //데이터 저장
        public void Save()
        {
            Debug.Log("저장");
            string data = JsonUtility.ToJson(this.gameData, true);
            File.WriteAllText(path + filename, data);
        }
        
        //데이터 불러오기
        public void Load()
        {
            if(File.Exists(path + filename))
            {
                Debug.Log("불러오기");
                string data = File.ReadAllText(path + filename);
                this.gameData = JsonUtility.FromJson<SaveData>(data);

                Debug.Log(gameData.musicVolumeValue);
            }
            else
            {
                Save();
            }
        }
    }

    [Serializable]
    public class  SaveData
    {
        public int coin;
        public int gem;
        public float bestSocre;

        public int CharacterIndex;

        public float musicVolumeValue = 1f;
        public float sfxVolumeValue = 1f;

        public int Coin
        {
            set
            {
                //저장되는 최대값을 9,999,999 로 제한
                if(value > 9999999)
                {
                    coin = 9999999;
                }
                else
                {
                    coin = value;
                }
            }
            get
            {
                return coin;
            }
        }
        public int Gem
        {
            set
            {
                //저장되는 최대값을 9,999,999 로 제한
                if (value > 9999999)
                {
                    gem = 9999999;
                }
                else
                {
                    gem = value;
                }
            }
            get
            {
                return gem;
            }
        }
        public float BestScore
        {
            set
            {
                //저장되는 최대값을 999,999,999 로 제한
                if (value > 999999999)
                {
                    bestSocre = 999999999;
                }
                else
                {
                    bestSocre = value;
                }
            }
            get
            {
                return bestSocre;
            }
        }
    }
}

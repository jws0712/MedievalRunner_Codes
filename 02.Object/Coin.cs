//UnityEngine
using UnityEngine;

namespace RunGame
{
    public class Coin : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private int value;
        [SerializeField] private GameObject getEffect;

        //ÄÚÀÎ È¹µæ
        public void GetCoin()
        {
            GameObject obj = Instantiate(getEffect, transform.position + (Vector3.up * 0.6f), Quaternion.identity);
            GameManager.Instance.AddCoin(value);
            SoundManager.Instance.PlayOneShot(FMODEvents.Instance.CoinCollected, this.transform.position);
            Destroy(gameObject);
        }
    }

}

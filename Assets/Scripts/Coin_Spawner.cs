using UnityEngine;
using System.Collections;

public class Coin_Spawner : MonoBehaviour
{
    public GameObject coinPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CoinSpawner());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void CoinSpawn()
    {
        float rand = Random.Range(-1.6f, 1.6f);
        Instantiate(coinPrefab, new Vector3(rand, transform.position.y, transform.position.z), Quaternion.identity);
    }
    IEnumerator CoinSpawner()
    {
        while (true)
        {
            int time = Random.Range(5, 10);
            yield return new WaitForSeconds(time);
            CoinSpawn();
        }
    }
}

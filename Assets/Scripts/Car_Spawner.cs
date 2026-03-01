using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Car_Spawner : MonoBehaviour
{
    public GameObject[] car;

    private float[] lanes = new float[] { -1.6f, -0.533f, 0.533f, 1.6f };

    void Start()
    {
        StartCoroutine(SpawnCars());
    }

    void Cars()
    {
        List<int> availableLanes = new List<int> { 0, 1, 2, 3 };

        int carsToSpawn = Random.Range(1, 4);

        for (int i = 0; i < carsToSpawn; i++)
        {
            int laneIndex = availableLanes[Random.Range(0, availableLanes.Count)];
            availableLanes.Remove(laneIndex);

            float xPos = lanes[laneIndex];
            int carIndex = Random.Range(0, car.Length);

            Instantiate(
                car[carIndex],
                new Vector3(xPos, transform.position.y, transform.position.z),
                Quaternion.Euler(0, 0, 90)
            );
        }
    }

    IEnumerator SpawnCars()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            Cars();
        }
    }
}

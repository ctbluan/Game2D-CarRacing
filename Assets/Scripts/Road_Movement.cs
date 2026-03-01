using UnityEngine;

public class Road_Movement : MonoBehaviour
{
    public Renderer meshRenderer;
    public float baseSpeed = 1f;
    public float maxSpeed = 10f;
    public float speedMultiplier = 0.5f;

    private float timeElapsed = 0f;

    void Update()
    {
        timeElapsed += Time.deltaTime;

        float currentSpeed = baseSpeed + timeElapsed * speedMultiplier;
        currentSpeed = Mathf.Clamp(currentSpeed, baseSpeed, maxSpeed);

        meshRenderer.material.mainTextureOffset += new Vector2(0, currentSpeed * Time.deltaTime);
    }
}

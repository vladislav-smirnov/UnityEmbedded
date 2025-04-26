using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    public Vector3 rotateAmount = new Vector3(15, 30, 20);
    public Color startColor = Color.white;
    public Color endColor = Color.cyan;
    public float colorChangeSpeed = 1f;
    public float rotationSpeedMultiplier = 0.5f;

    private Renderer cubeRenderer;
    private float colorLerpTime;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        float rotationFactor = Mathf.Sin(Time.time * rotationSpeedMultiplier) * 0.5f + 0.5f;
        transform.Rotate(rotateAmount * rotationFactor * Time.deltaTime);

        colorLerpTime += Time.deltaTime * colorChangeSpeed;
        float lerpValue = (Mathf.Sin(colorLerpTime) + 1f) / 2f;
        cubeRenderer.material.color = Color.Lerp(startColor, endColor, lerpValue);
    }
}
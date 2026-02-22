using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 originalPos;
    float timeRemaining = 0;
    float strength = 0;

    void Awake()
    {
        // When game loads in store original position
        originalPos = transform.localPosition;
    }

    // This essentially sets the if statement in LateUpdate to true, making the shake occur
    public void Shake(float time, float intensity)
    {
        timeRemaining = time;
        strength = intensity;
    }

    // Is called constantly and will be else unless Shake is called with a nonzero timeRemaining value
    void LateUpdate()
    {
        if (timeRemaining > 0f)
        {
            // reduce time
            timeRemaining -= Time.deltaTime;

            // Since timeRemaining < 0, this will quadratically dampen the offset
            float damper = timeRemaining * timeRemaining;

            // calculate offset, with unit circle randomness offering randomness for both x and y coordinates (note: Vector2 vs. Vector3)
            Vector2 offset = Random.insideUnitCircle * strength * damper;
            transform.localPosition = originalPos + new Vector3(offset.x, offset.y, 0f);
        }
        else
        {
            transform.localPosition = originalPos;
            strength = 0f;
        }
    }
}

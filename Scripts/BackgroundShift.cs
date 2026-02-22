using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundShift : MonoBehaviour
{
    // Scores to change bg
    private int SCORE1 = 2500;
    private int SCORE2 = 5000;
    private int SCORE3 = 10000;

    // Creating background array
    private RawImage rawImage;
    public Texture[] background = new Texture[4];

    private CameraShake camShake;
    [Header("Shake Settings")]
        public float time = 1.0f;
        public float strength = 0.8f;


    void Start()
    {
        // Getting raw image to manipulate it and camera shake
        GameObject camGO = GameObject.Find("Main Camera");
        camShake = camGO.GetComponent<CameraShake>();
        rawImage = GetComponent<RawImage>();

        // Check that image exists
        if (rawImage != null )
        {
            rawImage.texture = background[0];
        } else
        {
            Debug.Log("RawImage does not exist.");
        }
    }

    private void crumbleEffect()
    {
        // Get asset from folder (probably not the cleanest way to do this...)
        var crumble1 = Resources.Load<GameObject>("crumble1");
        var crumble2 = Resources.Load<GameObject>("crumble2");

        // Set asset to true to make sure it's visible upon instantiation
        crumble1.SetActive(true);
        crumble2.SetActive(true);

        // Instantiate the animation and destroy instance after animation length
        var instance1 = Instantiate(crumble1);
        var instance2 = Instantiate(crumble2);

        Destroy(instance1, 0.533f);
        Destroy(instance2, 0.533f);
    }

    // Makes sure each branch is only entered once
    int counter = 0;

    public void tryChangeBg(int scoreToTry)
    {
        // If score is reached, change bg, activate camera shake, and add to counter
        if (scoreToTry >= SCORE1 && counter == 0)
        {
            rawImage.texture = background[1];
            camShake.Shake(time, strength);
            crumbleEffect();
            counter++;
        }
        else if (scoreToTry >= SCORE2 && counter == 1)
        {
            rawImage.texture = background[2];
            camShake.Shake(time, strength);
            crumbleEffect();
            counter++;
        }
        else if (scoreToTry >= SCORE3 && counter == 2)
        {
            rawImage.texture = background[3];
            camShake.Shake(time, strength);
            counter++;
        }
        return;
    }

}

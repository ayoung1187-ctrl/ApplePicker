using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    [Header("Dynamic")]
    public int score = 0;
    private TextMeshProUGUI gt;

    void Start()
    {
        gt = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        gt.text = score.ToString("#,0");
    }
}

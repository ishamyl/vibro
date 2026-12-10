using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class Scoreboard : MonoBehaviour
{

    private int numObjectsToSort = 20;
    private int numObjectsLeft = 20;

    public int correctScore = 0;

    public TMP_Text textForScore;
    public TMP_Text textForTime;

    public Camera[] cameras;

    public LayerMask normalMask;
    public LayerMask gameMask;

    private bool playingGame = false;

    private float timeStart = 0f;

    public ObjectGenerator objGen;

    public bool debugWithoutLightsout = false;

    public GameObject startPanel;

    // Start is called before the first frame update
    void Start()
    {
        textForScore.text = "Awaiting game start.";
        textForTime.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (playingGame) {
            textForScore.text = numObjectsLeft.ToString() + "/" + numObjectsToSort.ToString() + " objects left on table";
            float currTime = Time.time - timeStart;
            textForTime.text = "Time: " + currTime.ToString("0") + " seconds.";
        }

        if (playingGame && correctScore >= numObjectsToSort) {
            EndGame();
        }
    }

    public void StartGame() {
        if (playingGame) return;

        // Reset trial state so a second run starts cleanly.
        correctScore = 0;
        numObjectsLeft = numObjectsToSort;
        textForTime.color = Color.white;

        if (!debugWithoutLightsout) {
            foreach (Camera c in cameras) {
                c.cullingMask = gameMask;
            }
        }

        playingGame = true;

        timeStart = Time.time;

        startPanel.SetActive(false);

        objGen.AssignBins();
        objGen.InstantiateObjects();
    }

    public void EndGame() {
        if (!playingGame) return;

        textForTime.color = Color.green;
        
        if (!debugWithoutLightsout) {
            foreach (Camera c in cameras) {
                c.cullingMask = normalMask;
            }
        }

        startPanel.SetActive(true);

        playingGame = false;
    }

    public void SetNumObjectsToSort (int n) {
        numObjectsToSort = n;
        numObjectsLeft = numObjectsToSort;
    }

    public void DecreaseObjectsLeft() {
        numObjectsLeft -= 1;
    }

    public void IncreaseObjectsLeft() {
        numObjectsLeft += 1;
    }

    public void DecreaseCorrectScore() {
        correctScore -= 1;
    }
    
    public void IncreaseCorrectScore() {
        correctScore += 1;
    }
}

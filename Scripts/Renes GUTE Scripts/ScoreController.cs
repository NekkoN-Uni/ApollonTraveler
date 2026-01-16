using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;


public class ScoreController : MonoBehaviour
{
    public TextMeshProUGUI Score;
    private float timeScore;
    private float partsScore;   //+100P 
    private float partsDeductionScore;  //-100P
    //private int lastCheckTimeAdd;
    //private int lastCheckTimeMinus;
    private bool started, paused = false;

    private float timer;
    private string finalScore;
    List<string> data = new List<string>();
    public TextAsset ScoreFile;
    // Start is called before the first frame update

    void Start()
    {
        foreach (Maxi_Grabber g in FindObjectsByType<Maxi_Grabber>(FindObjectsSortMode.None))
            g.AddObjectPositionedCallback((isCorrect) => OnGrabbablePositioned(isCorrect));
        StartRun();
    }

    void StartRun()
    {
        timeScore = 0;
        timer = 0;
        partsScore = 0;
        partsDeductionScore = 0;
        //lastCheckTimeAdd = 0;
        //lastCheckTimeMinus = 0;
        started = false;
        UpdateScoreText();
    }

    // Update is called once per frame
    void Update()
    {
        if (started == true && paused == false)
        {
            timer = timer + Time.deltaTime;
            timeScore = 500f * Mathf.Exp(-0.01f * timer);

            // int currentTime = Mathf.FloorToInt(timer);
            // if(currentTime % 10 == 0 && currentTime != lastCheckTimeAdd){
            //     partsScore += 100;
            //     lastCheckTimeAdd = currentTime;
            // }
            // if(currentTime % 15 == 0 && currentTime != lastCheckTimeMinus){
            //     partsDeductionScore += 100;
            //     lastCheckTimeMinus = currentTime;
            // }
            UpdateScoreText();
        }

    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    //UpdateScoreText macht GuHte Sachen
    void UpdateScoreText()
    {
        string timeBonus = Mathf.FloorToInt(timeScore).ToString();
        string partsBonus = Mathf.FloorToInt(partsScore).ToString();
        string partsDeduction = Mathf.FloorToInt(partsDeductionScore).ToString();
        finalScore = Mathf.FloorToInt(timeScore + partsScore - partsDeductionScore).ToString();
        Score.text = timeBonus + "\n" + partsBonus + "\n" + partsDeduction + "\n\n" + finalScore;
    }

    public void StartInvoked()
    {
        if (started == false)
        {
            StartRun();
        }
        started = true;
    }
    public void EndeInvoked()
    {
        started = false;
        UpdateScoreText();
        writeCSV();
        foreach (var hsc in FindObjectsByType<HighScoreController>(FindObjectsSortMode.None))
            hsc.Start();
    }

    public void OnGrabbablePositioned(bool isCorrect)
    {
        //Debug.Log(isCorrect);
        if (isCorrect)
        {
            partsScore = partsScore + 100;
        }
        else
        {
            partsDeductionScore = partsDeductionScore + 100;
        }

    }

    void writeCSV()
    {
        HighScoreController.EnsureHighScoreFileExists();
        readCSV();
        Debug.Log("Score"+finalScore);
        data.Add(finalScore);

        StringBuilder csvContent = new StringBuilder();
        foreach (var line in data)
        {
            csvContent.AppendLine(string.Join(",", line));
        }

        using (StreamWriter writer = new StreamWriter(HighScoreController.highScorePath, false, Encoding.UTF8))
        {
            writer.Write(csvContent.ToString());
        }
    }

    void readCSV()
    {
        data.Clear();
        using (StreamReader reader = new StreamReader(HighScoreController.highScorePath))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                data.Add(line);
            }
        }
    }
}

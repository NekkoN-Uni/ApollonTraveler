using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;


public class HighScoreController : MonoBehaviour
{
    public TextMeshProUGUI HighScore;
    public TextMeshProUGUI BottomScore;
    List<int> data = new List<int>();
    List<int> sortedData = new List<int>();
    int highScore;

    //private static string highScorePath = "./Assets/Scripts/Renes GUTE Scripts/ScoreList.csv";
    internal static string highScorePath = "./Assets/HighScores/ScoreList.csv";

    // Start is called before the first frame update
    public void Start()
    {
        EnsureHighScoreFileExists();
        ReadMaxCSV();
        sortedData = data.OrderByDescending(n => n).ToList();
        HighScore.text = highScore.ToString();
        //wenn 2 dann 2

        BottomScore.text = sortedData.Count switch
        {
            0 or 1 => "0" + "\n" + "0" + "\n" + "0" + "\n" + "0",
            2 => sortedData[1].ToString() + "\n" + "0" + "\n" + "0" + "\n" + "0",
            3 => sortedData[1].ToString() + "\n" + sortedData[2].ToString() + "\n" + "0" + "\n" + "0",
            4 => sortedData[1].ToString() + "\n" + sortedData[2].ToString() + "\n" + sortedData[3].ToString() + "\n" + "0",
            _ => sortedData[1].ToString() + "\n" + sortedData[2].ToString() + "\n" + sortedData[3].ToString() + "\n" + sortedData[4].ToString(),
        };
    }

    public static void EnsureHighScoreFileExists()
    {
        string dir = Path.GetDirectoryName(highScorePath);

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(highScorePath))
            File.Create(highScorePath).Close();
    }

    void ReadMaxCSV()
    {
        data.Clear();
        using (StreamReader reader = new StreamReader(highScorePath))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                //Debug.Log(line);
                if (line.Trim().Length != 0)
                    data.Add(int.Parse(line));
            }
        }
        if (data.Count >= 1)
        {
            highScore = data.Max();
        }
        else
        {
            highScore = 0;
        }
    }
}

using System.Collections.Generic;

public class Maxi_DifficultyManager : UnityEngine.Object
{
    public static Maxi_Difficulty Difficulty { get; internal set; }

    public class DifficultyInformation
    {
        public float maxDistance, maxAngle;

        public DifficultyInformation(float maxDistance, float maxAngle = 360f)
        {
            this.maxDistance = maxDistance;
            this.maxAngle = maxAngle;
        }
    }

    public static readonly Dictionary<Maxi_Difficulty, DifficultyInformation> difficulties = new()
        {
            { Maxi_Difficulty.Easy, new DifficultyInformation(1f) },
            { Maxi_Difficulty.Medium, new DifficultyInformation(.75f, 135f) },
            { Maxi_Difficulty.Hard, new DifficultyInformation(.75f, 90f) },
        };

    public static DifficultyInformation GetActiveDifficultyInformation()
    {
        return difficulties[Difficulty];
    }
}

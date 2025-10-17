using System.Collections.Generic;
using UnityEngine;

public class LevelStageConfig : MonoBehaviour
{
    public class StageInfo
    {
        public int minHP;
        public int maxHP;
        public int minBlockCount;
        public int maxBlockCount;

        public StageInfo(int minHP, int maxHP, int minBlockCount, int maxBlockCount)
        {
            this.minHP = minHP;
            this.maxHP = maxHP;
            this.minBlockCount = minBlockCount;
            this.maxBlockCount = maxBlockCount;
        }
    }


    public static Dictionary<int, Dictionary<int, StageInfo>> levelData = new Dictionary<int, Dictionary<int, StageInfo>>()
    {
        { 1, new Dictionary<int, StageInfo>()
            {
                {1, new StageInfo(1, 5, 2, 4)},
                {2, new StageInfo(2, 8, 3, 5)},
                {3, new StageInfo(5, 10, 3, 6)}
            }
        },
        { 2, new Dictionary<int, StageInfo>()
            {
                {1, new StageInfo(6, 12, 3, 5)},
                {2, new StageInfo(8,15, 4, 6)},
                {3, new StageInfo(15, 25, 4, 7)}
            }
        },
        { 3, new Dictionary<int, StageInfo>()
            {
                {1, new StageInfo(10, 19, 3, 5)},
                {2, new StageInfo(14, 22, 4, 6)},
                {3, new StageInfo(22, 40, 4, 7)}
            }
        },
        { 4, new Dictionary<int, StageInfo>()
            {
                {1, new StageInfo(30, 45, 3, 7)},
                {2, new StageInfo(40, 50, 4, 7)},
                {3, new StageInfo(60, 90, 4, 8)}
            }
        },
        { 5, new Dictionary<int, StageInfo>()
            {
                {1, new StageInfo(50, 70, 4, 8)},
                {2, new StageInfo(55, 75, 4, 9)},
                {3, new StageInfo(75, 110, 5, 10)}
            }
        }
    };


    public static StageInfo GetStageInfo(int level, int stage)
    {
        if (levelData.ContainsKey(level) && levelData[level].ContainsKey(stage))
            return levelData[level][stage];
        else
            return null; 
    }
}

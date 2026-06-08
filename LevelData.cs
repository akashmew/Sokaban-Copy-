using Godot;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class LevelData : Node
{
      public static LevelData Instance { get; private set; }

    public override void _EnterTree()
    {
        Instance = this;
    }

    const string DATA_PATH = "res://Data/LevelData.json";
    public Dictionary<int, LevelLayout> levelDataDict = new();

    private int currentLevel = -1;

    public int CurrentLevel
    {
        get { return currentLevel; }
        private set { currentLevel = value; }
    }


    public override void _Ready()
    {
        string json = FileAccess.GetFileAsString(DATA_PATH);

        levelDataDict = JsonConvert.DeserializeObject<Dictionary<int, LevelLayout>>(json);
       foreach(var layout in levelDataDict.Values)
        {
            layout.Tiles.Convert();
        }
        GD.Print($"level data is {levelDataDict.Values}");
    }

    public static LevelLayout GetLayout(int level)
    {
        return Instance.levelDataDict[level];
    }
  
    public static int[] GetNumOfLevels()
    {
        return Instance.levelDataDict.Keys.ToArray();
    }
}

using Godot;
using System;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    PackedScene _levelScene=>GD.Load<PackedScene>("res://Scenes/Level.tscn");
    PackedScene _levelSelector=>GD.Load<PackedScene>("res://Scenes/level_selector.tscn");

    public static int SelectedLevel { get;  set; } = -1;
    public override void _EnterTree()
    {
        Instance = this;
    }

    private void LoadLevelSelectorScene()
    {
        GetTree().ChangeSceneToPacked(_levelSelector);
    }
    private void LoadLevelScene(int levelNumber)
    {
        SelectedLevel = levelNumber;
        GetTree().ChangeSceneToPacked(_levelScene);
    }

    public static void LoadLevelSelector()
    {
        Instance.LoadLevelSelectorScene();
    }

    public static void LoadLevel(int levelNumber)
    {
        Instance.LoadLevelScene(levelNumber);
    }
}

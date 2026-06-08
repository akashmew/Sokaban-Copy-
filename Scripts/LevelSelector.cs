using Godot;
using System;

public partial class LevelSelector : Control
{
    [Export] PackedScene _levelButton;

    [Export] GridContainer _gridContainer;

    public override void _Ready()
    {
        int[] levels = LevelData.GetNumOfLevels();
        foreach (int level in levels)
        {
            LevelButton button = _levelButton.Instantiate<LevelButton>();
            button.GetNode<Label>("LevelNo").Text = $"{level}";
            button.Name = level.ToString();
           button.SetupLevelButton(level);
         
            _gridContainer.AddChild(button);
        }
    }

   

}

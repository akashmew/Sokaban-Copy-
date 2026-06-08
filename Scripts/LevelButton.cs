using Godot;
using System;

public partial class LevelButton : NinePatchRect
{
    public event Action Pressed;
    
    private int _levelNumber;
    public void SetupLevelButton(int levelNumber)
    {
       _levelNumber = levelNumber;
    }
    
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
           GameManager.LoadLevel(_levelNumber);
        }
    }

}

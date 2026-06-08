using Godot;
using System;

public partial class GameUi : Control
{
    [Export] Label _levelLabel;
    [Export] Label _movesLabel; 
    [Export] Label _bestMovesLabel;

    private int _movesMade = 0;

    public override void _Ready()
    {
        _movesMade = 0;
        _movesLabel.Text = "0";
        _levelLabel.Text = $"{GameManager.SelectedLevel}";
    }

    public void IncrementMoves()
    {
        _movesMade++;
        _movesLabel.Text = _movesMade.ToString();
    }
}

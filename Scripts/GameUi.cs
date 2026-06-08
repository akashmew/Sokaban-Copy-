using Godot;
using System;

public partial class GameUi : Control
{
    [Export] Label _levelLabel;
    [Export] Label _movesLabel; 
    [Export] Label _bestMovesLabel;
    [Export] PanelContainer _gameOverPanel;

    private int _movesMade = 0;

    public override void _Ready()
    {
        _gameOverPanel.Hide();
        _movesMade = 0;
        _movesLabel.Text = "0";
        _levelLabel.Text = $"{GameManager.SelectedLevel}";
        _bestMovesLabel.Text = ScoreSync.GetLevelBestScore(GameManager.SelectedLevel.ToString()).ToString();
    }

    public void IncrementMoves()
    {
        _movesMade++;
        _movesLabel.Text = _movesMade.ToString();
    }

    public void ShowGameOver()
    {
        _gameOverPanel.Show();
        ScoreSync.LevelCompleted(GameManager.SelectedLevel.ToString(), _movesMade);
    }
}

using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node
{
    [Export] Node2D _layers;
    [Export] TileMapLayer _floor;
    [Export] TileMapLayer _walls;
    [Export] TileMapLayer _target;
    [Export] TileMapLayer _targetBoxes;
    [Export] TileMapLayer _boxes;
    [Export] AnimatedSprite2D _player;
  
    private Vector2I _playerTile=Vector2I.Zero;
    
    private Vector2I GetMoveInput(InputEvent @event)
    {
        Vector2I moveDirection = Vector2I.Zero;
        if (@event.IsActionPressed("ui_left"))
        {
            moveDirection = Vector2I.Left;
            _player.Play("left");
        }
        if (@event.IsActionPressed("ui_right"))
        {
            moveDirection = Vector2I.Right;
            _player.Play("right");
        }
        if (@event.IsActionPressed("ui_up"))
        {
            moveDirection = Vector2I.Up;
            _player.Play("up");
        }
        if (@event.IsActionPressed("ui_down"))
        {
            moveDirection = Vector2I.Down;
            _player.Play("down");
        }

        return moveDirection;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
       Vector2I moveInput = GetMoveInput(@event);
       MovePlayer(moveInput);
    }


    public override void _Ready()
    {
        SetupLevel();
       
    }

    private void MovePlayer(Vector2I move)
    {
        Vector2I destinationTile = _playerTile + move;
        PlacePlayer(destinationTile);
    }


    private void ClearAll()
    {
       
        foreach(var tileLayer in _layers.GetChildren())
        {
            if(tileLayer is TileMapLayer layer)
            {
                layer.Clear();
            }
        }
    }

    private void CentreTheMap()
    {
        Vector2I mapMiddle = _floor.GetUsedRect().GetCenter();
        Vector2 mapMiddlepx = _floor.ToGlobal (_floor.MapToLocal(mapMiddle));
        _layers.Position = _floor.GetViewportRect().GetCenter()-mapMiddlepx;
    }

    private void PlacePlayer(Vector2I tc)
    {
        _player.GlobalPosition = _floor.ToGlobal(_floor.MapToLocal(tc));
        _playerTile = tc;
    }

    public Vector2I GetAtlasCoord(TileType type)
    {
        switch (type)
        {
            case  TileType.walls:
                return new Vector2I(0,0);
            case TileType.floors:
                return new Vector2I(4,0);
            case TileType.targets:
                return new Vector2I(3,0);
            case TileType.targetBoxes:
                return new Vector2I(2,0);
            case TileType.boxes:
                return new Vector2I(1,0);
             default:
                return new Vector2I(0,0); 
            

        }
        
    }

    private void AddTile(TileType layerType,Vector2I tc, TileMapLayer tileMapLayer)
    {
        tileMapLayer.SetCell(tc,0,GetAtlasCoord(layerType));
    }

    private void SetupTileLayer(TileType layerType, TileMapLayer tileMapLayer, LevelLayout levelLayout)
    {
         foreach(var tilecoord in levelLayout.Tiles.GetTilesForLayer(layerType))
        {
             AddTile(layerType,tilecoord,tileMapLayer);
        }
       
    }

    private void SetupLevel()
    {
        LevelLayout levelData = LevelData.GetLayout(1);
        ClearAll();
        SetupTileLayer(TileType.floors,_floor,levelData);
        SetupTileLayer(TileType.walls,_walls,levelData);
        SetupTileLayer(TileType.targets,_target,levelData);
        SetupTileLayer(TileType.targetBoxes,_targetBoxes,levelData);
        SetupTileLayer(TileType.boxes,_boxes,levelData);
        CentreTheMap();
        
        PlacePlayer(levelData.PlayerStartPos.ToVector2I());
      
       
    }

   

    

}

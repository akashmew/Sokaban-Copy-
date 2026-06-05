using System.Collections.Generic;
using System.Linq;
using Godot;
using Newtonsoft.Json;


public enum TileType
{
    floors,walls,targets,targetBoxes,boxes
}
public class TileLayers
{
    [JsonProperty("Floor")]
    public List<TexCord> Floors { get; set; }

     [JsonProperty("Walls")]
    public List<TexCord>  Walls { get; set; }
    
     [JsonProperty("Targets")]
    public List<TexCord>  Targets { get; set; }
    
     [JsonProperty("TargetBoxes")]
    public List<TexCord>  TargetBoxes { get; set; }
    
     [JsonProperty("Boxes")]
    public List<TexCord> Boxes { get; set; }

    private Dictionary<TileType,List<Vector2I>> layers {get ; set;}=new();

    public void Convert()
    {
        layers = new Dictionary<TileType, List<Vector2I>>
        {
             {TileType.floors,Floors.Select(tc=>tc.ToVector2I()).ToList()},
             {TileType.walls,Walls.Select(tc=>tc.ToVector2I()).ToList()},
             {TileType.targets,Targets.Select(tc=>tc.ToVector2I()).ToList()},
             {TileType.targetBoxes,TargetBoxes.Select(tc=>tc.ToVector2I()).ToList()},
             {TileType.boxes,Boxes.Select(tc=>tc.ToVector2I()).ToList()},
             
        };
    }

    public List<Vector2I> GetTilesForLayer(TileType layerType)
    {
        return layers[layerType];
    }
}
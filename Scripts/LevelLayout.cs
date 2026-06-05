using Godot;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

public  class LevelLayout 
{
	[JsonProperty("tiles")]
	public TileLayers Tiles { get; set; }

	[JsonProperty("player_start")]
	public TexCord PlayerStartPos { get; set; }
}

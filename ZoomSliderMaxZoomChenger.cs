using Godot;
using System;

public partial class ZoomSliderMaxZoomChenger : HSlider
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public void ZoomMaxMinValueCheged(float val){
		this.MaxValue = val;
		this.MinValue = -val;
	}
}

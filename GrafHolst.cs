using Godot;
using System;
using System.Collections.Generic;

public partial class GrafHolst : Node2D
{	
	Polygon2D polygon;
	Camera2D camera;

	Node points;
	Node lines;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		polygon = GetNode<Polygon2D>("Polygon");
		camera = GetNode<Camera2D>("Camera");
		points = GetNode("Points");
		lines = GetNode("Lines");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void SetPolygon(List<(Drob x, Drob y)> newPol){
		Vector2 [] polVec = newPol.ConvertAll(( (Drob x, Drob y) p) => new Vector2(p.x.toFloat(), - p.y.toFloat()  )).ToArray();
		
		
		polygon.Polygon = polVec;
	}

	public void AddPoint((Drob x, Drob y) p, Color color){
		Polygon2D point = new Polygon2D();
		point.Polygon = new Vector2[] { new Vector2(0, -10), new Vector2(-10, 0), new Vector2(0, 10), new Vector2(10, 0) };
		point.Position = new Vector2(p.x.toFloat(), -p.y.toFloat());
		point.Color = color;

		points.AddChild(point);
		
	}

	public void AddLine(((Drob x, Drob y) f, (Drob x, Drob y) s ) l, Color color){
		Line2D line = new Line2D();
		line.DefaultColor = color;
		line.Width = 2;
		line.Points = new Vector2[] { new Vector2(l.f.x.toFloat(), -l.f.y.toFloat()), new Vector2(l.s.x.toFloat(), -l.s.y.toFloat()) };

		lines.AddChild(line);
	}

	public void Clear(){
		for(int i = 0; i< points.GetChildCount(); i++){
			points.GetChild(i).QueueFree();
		}

		for(int i = 0; i< lines.GetChildCount(); i++){
			lines.GetChild(i).QueueFree();
		}
	}

	public void ZoomValueChanged(float zoom){
		if(zoom > 0){
			camera.Zoom = new Vector2(zoom, zoom);
			
			for(int i = 0; i< points.GetChildCount(); i++){
				points.GetChild<Polygon2D>(i).Scale = new Vector2(1/zoom, 1/zoom);
			}

			for(int i = 0; i< lines.GetChildCount(); i++){
				lines.GetChild<Line2D>(i).Width = 2/zoom;
			}
		}
		else{
			camera.Zoom = new Vector2(-1/zoom, -1/zoom);

			for(int i = 0; i< points.GetChildCount(); i++){
				points.GetChild<Polygon2D>(i).Scale = new Vector2(-zoom, -zoom);
			}

			for(int i = 0; i< lines.GetChildCount(); i++){
				lines.GetChild<Line2D>(i).Width = -2*zoom;
			}
		}

	}
}

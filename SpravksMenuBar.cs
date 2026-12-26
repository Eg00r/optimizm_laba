using Godot;
using System;

public partial class SpravksMenuBar : PopupMenu
{
	AcceptDialog AboutProg;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AboutProg = GetNode<AcceptDialog>("AboutProg");
		AboutProg.Size = new Vector2I(355, 190);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void IndexPressed(int ind){
		switch(ind){
			case 0: // о программе 
			AboutProg.Visible =true;
			AboutProg.Size = new Vector2I(355, 190);
			break;
		}
	}
}

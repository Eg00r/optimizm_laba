using System;
using Godot;

public partial class TaskType : OptionButton {
	//SpinBox CountOgrLineEdit = null;
	VBoxContainer BazisInput;
	


	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		//CountOgrLineEdit = GetNode<SpinBox>("%CountOgrLineEdit");
		BazisInput = GetTree().CurrentScene.GetNode<VBoxContainer>("%BazisInput");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) {
	}

	public void TaskTypeSelected(int ind) {
	
		if (ind == 0) { //grap
			BazisInput.Visible = false;
		} 
		else {  //simpl
			BazisInput.Visible = true;
		}
		
	}
}

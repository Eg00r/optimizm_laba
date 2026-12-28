using Godot;
using MainNameSpace;
using System;
using System.ComponentModel.DataAnnotations.Schema;

public partial class StartButton : Button
{
	AnswerTabel answerTabelSimplex;
	GrafAnwser grafAnswer;
	OptionButton taskType;

	TabContainer TabCon;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		answerTabelSimplex = GetTree().CurrentScene.GetNode<AnswerTabel>("%AnswerTabel");
		grafAnswer = GetTree().CurrentScene.GetNode<GrafAnwser>("%GrafAnswer");
		taskType = GetTree().CurrentScene.GetNode<OptionButton>("%TaskType");
		TabCon = GetTree().CurrentScene.GetNode<TabContainer>("%TabCon");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void Start(){
		switch(taskType.Selected){
			case 0: //Graf
				TabCon.CurrentTab = 2;
				grafAnswer.Start();
			break;
			case 1: //simplex
				TabCon.CurrentTab = 1;
				answerTabelSimplex.Start();
			break;
		}
	}


}

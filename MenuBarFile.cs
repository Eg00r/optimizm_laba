using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Godot;
using MainNameSpace;

public partial class MenuBarFile : PopupMenu {
	FileDialog dialog;
	InputTables inputTables;

	OptionButton taskType;
	SpinBox countPermLineEdit;
	SpinBox countOgrLineEdit;
	OptionButton bazisOptionButton;
	OptionButton solverType;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		dialog = GetNodeOrNull<FileDialog>("FileDialog");
		if (dialog == null) {
			GD.Print("ERRROORRR!!! FileDialog wasnt faund!!!");
			OS.Alert("ERRROORRR!!! FileDialog wasnt faund!!!");
			GetTree().Quit(-1);
			return;
		}
		GD.Print(this.Name);
		CallDeferred(nameof(InitAtEndOfFrame));
	}

	private void InitAtEndOfFrame() {
		inputTables = GetTree().CurrentScene.GetNode<InputTables>("%InputTables");

		taskType = GetTree().CurrentScene.GetNode<OptionButton>("%TaskType");
		countPermLineEdit = GetTree().CurrentScene.GetNode<SpinBox>("%CountPermLineEdit");
		countOgrLineEdit = GetTree().CurrentScene.GetNode<SpinBox>("%CountOgrLineEdit");
		bazisOptionButton = GetTree().CurrentScene.GetNode<OptionButton>("%BazisOptionButton");
		solverType = GetTree().CurrentScene.GetNode<OptionButton>("%SolverType");

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) {
	}

	public void FileMenuSelected(int ind) {
		switch (ind) {
			case 0: //open	
				dialog.Visible = true;
				dialog.FileMode = FileDialog.FileModeEnum.OpenFile;
				break;

			case 2: //save
				dialog.Visible = true;
				dialog.FileMode = FileDialog.FileModeEnum.SaveFile;
				break;
		}
	}

	public void FileSelected(String filePath) {
		switch (dialog.FileMode) {
			case FileDialog.FileModeEnum.OpenFile:
				LoadFile(filePath);
				break;

			case FileDialog.FileModeEnum.SaveFile:
				SaveFile(filePath);
				break;
		}
	}

	/*
	colOgr colPerm
	func1 func2 ... func[colperm]
	tabl1_1 tabl_2 .. tabl1_[colPrem]
	...
	tabl[colOgr]_1 tab[colOgr]_2 .. tabl[colOgr]_[colPrem]
	taskTypeIndex
	bazisOptionButtonIndex
	solverTypeIndex
	bazis1 bazis2 bazis3 ... bazis[colPerm-1]
	*/

	public void SaveFile(String filePath) {
		try {
			using (StreamWriter file = new StreamWriter(filePath, false, System.Text.Encoding.UTF8)) {
				file.Write(inputTables.colOgr);
				file.Write(" ");
				file.WriteLine(inputTables.colPerm);

				for (int j = 0; j < inputTables.colPerm - 1; j++) {
					file.Write(inputTables.func[j]);
					file.Write(" ");
				}
				file.WriteLine();


				for (int i = 0; i < inputTables.colOgr; i++) {
					for (int j = 0; j < inputTables.colPerm - 1; j++) {
						file.Write(inputTables.drobsTabl[i, j]);
						file.Write(" ");
					}
					file.WriteLine(inputTables.drobsTabl[i, 16]);
				}

				file.WriteLine(taskType.Selected);
				file.WriteLine(bazisOptionButton.Selected);
				file.WriteLine(solverType.Selected);

				for(int i = 0; i < inputTables.colPerm -1; i++){
					file.Write(inputTables.bazis[i]);
					file.Write(" ");
				}
			}
		}
		catch {
			OS.Alert("не удалось записать в файл.");
		}
	}

	public void LoadFile(String filePath) {
		string file_str;
		try {
			StreamReader file = new StreamReader(filePath, System.Text.Encoding.UTF8);
			file_str = file.ReadToEnd();
			file.Close();
		}
		catch {
			OS.Alert("не удалось загрузить файл.");
			return;
		}

		//на словва по любому пробельному символу
		string[] words = file_str.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
		int words_ind = 2;
		try {
			int colOgr = words[0].ToInt();
			int colPerm = words[1].ToInt();


			for (int j = 0; j < colPerm - 1; j++) {
				inputTables.func[j].SetDrobUi( words[words_ind++]);
			}

			for(int i = 0; i < colOgr; i++){
				for(int j =0; j < colPerm - 1; j++){
					inputTables.drobsTabl[i, j].SetDrobUi(words[words_ind++]);
				}
				inputTables.drobsTabl[i, 16].SetDrobUi(words[words_ind++]);
			}
			
			taskType.Selected = words[words_ind++].ToInt();
			taskType.EmitSignal(OptionButton.SignalName.ItemSelected, taskType.Selected);

			bazisOptionButton.Selected = words[words_ind++].ToInt();
			bazisOptionButton.EmitSignal(OptionButton.SignalName.ItemSelected, bazisOptionButton.Selected);
			
			solverType.Selected = words[words_ind++].ToInt();
			solverType.EmitSignal(OptionButton.SignalName.ItemSelected, solverType.Selected);


			countOgrLineEdit.Value  = colOgr;
			countPermLineEdit.Value = colPerm - 1;


			for(int i = 0; i < colPerm - 1; i++){
				inputTables.bazis[i].SetDrobUi(words[words_ind++]);
			}

		}
		catch {
			OS.Alert("структура файла не коректна");
			return;
		}
	}
}

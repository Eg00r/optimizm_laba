using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using Godot;
using MainNameSpace;

public partial class AnswerTabel : VBoxContainer {
	List<SimpTabel> tabels;
	List<SolveState> solveStates;
	List<string> status_texts;

	delegate void Coloraizer();
	List<Coloraizer> coloraizers;

	int currentTabl = 0;
	SimpTabel currentSimpTabel = null;


	InputTables inputTables;
	RichTextLabel status;

	OptionButton tabelsListButton;

	DrobTable[,] drobTablesUI = new DrobTable[17, 17];

	RichTextLabel[] freePermUI = new RichTextLabel[17];
	RichTextLabel[] bazPermUI = new RichTextLabel[17];

	Label counterUI = new Label();
	GridContainer anserGrid;

	OptionButton solverType;
	OptionButton bazisOptionButton;

	enum SolveState {
		Vspomog,
		Holost,
		FunckCoafReCount,
		Osnov,

		Nesovmesm,
		Solved,
		Ansererd,
	}

	private string SolveStateToString(SolveState solveState){
		switch(solveState){
			case SolveState.Vspomog:
				return "Вспомогательная";
			
			case SolveState.Holost:
				return "Холостой шаг";

			case SolveState.FunckCoafReCount:
				return "Пересчёт ф. коаф.";
			
			case SolveState.Osnov:
				return "Основная";

			case SolveState.Nesovmesm:
				return "Несовместна/Вырожденна";

			case SolveState.Solved:
				return "Решена";

			case SolveState.Ansererd:
				return "Овет";

			default:
				return "~";
		}
	}

	public override void _Ready() {
		//GD.Print("\n\n\n0_0\n\n\n\n");

		tabelsListButton = GetTree().CurrentScene.GetNode<OptionButton>("%TabelsListButton");
		solverType = GetTree().CurrentScene.GetNode<OptionButton>("%SolverType");
		bazisOptionButton = GetTree().CurrentScene.GetNode<OptionButton>("%BazisOptionButton");

		anserGrid = GetNode<GridContainer>("AnswerGrid");
		anserGrid.Columns = 18;

		PackedScene drobTabel_scene = ResourceLoader.Load<PackedScene>("uid://o2qkaxddpbun");

		counterUI.Text = "0";
		anserGrid.AddChild(counterUI);

		GenXLine(1, 16, freePermUI);

		for (uint i = 0; i < 17; i++) {
			//HBoxContainer line = new HBoxContainer();
			for (uint j = 0; j < 17; j++) {
				DrobTable drobTable = drobTabel_scene.Instantiate<DrobTable>();
				drobTable.i = i;
				drobTable.j = j;
				//drobTable.Visible = false;
				//line.AddChild(drobTable);
				anserGrid.AddChild(drobTable);
				drobTablesUI[i, j] = drobTable;
			}
			//anserGrid.AddChild(line);
		}

		GenXLine(17, 32, bazPermUI, "1D40F");
		for (int i = 0; i < 17; i++) {
			anserGrid.MoveChild(bazPermUI[i], 18 + 18 * i);
		}

		inputTables = GetNode<InputTables>("%InputTables");
		status = GetNode<RichTextLabel>("Status");
		status.Text = "Статус: нету";
	}

	private static string GenTextXi(uint i) {
		string ret = "[i][char=1D4B3][char=";

		uint unicode_char = 2080;

		uint frst = i % 10 + unicode_char;

		uint scnd = (i / 10) % 10 + unicode_char;

		if (i >= 10) {
			ret += $"{scnd}][char={frst}][/i]";
		}
		else {
			ret += frst + "][/i]";
		}

		return ret;
	}

	private void GenXLine(int i_form, int i_to, RichTextLabel[] permsUI, string b_code = "1D6C3") {
		for (int i = i_form, permsUI_ind = 0; i <= i_to && permsUI_ind < permsUI.Length; i++, permsUI_ind++) {
			RichTextLabel x_i = new RichTextLabel();
			x_i.BbcodeEnabled = true;
			x_i.Text = GenTextXi((uint)i);

			x_i.CustomMinimumSize = new Vector2(30.0f, 25.0f);

			permsUI[permsUI_ind] = x_i;
			anserGrid.AddChild(x_i);
		}
		RichTextLabel b = new RichTextLabel();
		b.BbcodeEnabled = true;
		b.Text = $"[i][char={b_code}][/i]";
		b.CustomMinimumSize = new Vector2(30.0f, 25.0f);
		permsUI[permsUI.Length - 1] = b;
		anserGrid.AddChild(b);

		//	return xs_line;
	}

	private void AddNewTabel(SimpTabel tbl, SolveState solveState, String status_text, Coloraizer coloraizer) {
		if (tbl == null || status_text == null) {
			throw new NoNullAllowedException("tbl or status_text was null");
		}

		if (currentTabl < tabels.Count - 1) {
			for(int i = currentTabl + 1; i < coloraizers.Count; i++){
				tabelsListButton.RemoveItem(currentTabl + 1);
			}

			tabels.RemoveRange(currentTabl + 1, tabels.Count - currentTabl - 1);
			solveStates.RemoveRange(currentTabl + 1, solveStates.Count - currentTabl - 1);
			status_texts.RemoveRange(currentTabl + 1, status_texts.Count - currentTabl - 1);
			coloraizers.RemoveRange(currentTabl + 1, coloraizers.Count - currentTabl - 1);
		}

		tabels.Add(tbl);
		solveStates.Add(solveState);
		status_texts.Add(status_text);
		coloraizers.Add(coloraizer);

		currentTabl++;
		currentSimpTabel = tbl;

		tabelsListButton.AddItem(tbl.step.ToString() + " " + SolveStateToString( solveStates.Last() ));
		tabelsListButton.Select( tabelsListButton.ItemCount -1 );
	}

	public void BackOrForwordButtonPressed(int chenge) {
		GD.Print(chenge);

		if(currentTabl + chenge < 0 || currentTabl + chenge >= tabels.Count )
			return;

		currentTabl += chenge;
		if (currentTabl >= tabels.Count) currentTabl = tabels.Count - 1;
		if (currentTabl < 0) currentTabl = 0;

		currentSimpTabel = tabels[currentTabl];
		TableShow(currentSimpTabel);
		status.Text = status_texts[currentTabl];

		coloraizers[currentTabl]?.Invoke();
		tabelsListButton.Select( tabelsListButton.Selected + chenge );
	}

	public void TabelsListButtonItemSelected(int indSelc){
		GD.Print("выбран в TabelsListButtonItemSelected " + indSelc);

		if (indSelc  < 0 || indSelc >= tabels.Count){
			GD.PrintErr("ФИГНЯ ОНО НЕ ВПИСЫВАЕТЬСЯ!!!!");
			return;
		}

		currentTabl = indSelc;
		currentSimpTabel = tabels[currentTabl];
		TableShow(currentSimpTabel);
		status.Text = status_texts[currentTabl];

		coloraizers[currentTabl]?.Invoke();
	}

	public void Start() {
		if(inputTables.colOgr > inputTables.colPerm - 1){
			OS.Alert("Система выроженная");
			return;
		}

		tabels = new List<SimpTabel>();
		solveStates = new List<SolveState>();
		status_texts = new List<string>();
		coloraizers = new List<Coloraizer>();
		coloraizers.Add(null);
		tabelsListButton.Clear();
		tabelsListButton.AddItem("0");

		currentTabl = 0;
		currentSimpTabel = null;


		SimpTabel tabel;
		switch(bazisOptionButton.Selected){
			case 0: // искуственный
				tabel = StartVspomog();
				break;
			case 1: //заданный
				tabel = StartOsnove();
				break;
			default:
				OS.Alert("не возможный пункт выбран");
				return;
		}

		if(tabel == null){
			return;
		}

		tabels.Add(tabel);
		currentSimpTabel = tabel;
		TableShow(tabel);

		// Auto solver
		if(solverType.Selected == 1){
			bool go = true;
			while(go){
				go = false;
				foreach(DrobTable d in drobTablesUI){
					if(d.IsOpor){
						CellSelected(d.i, d.j);
						go = true;
					}
				}
			}
		}


	}

	private SimpTabel StartVspomog(){
		solveStates.Add(SolveState.Vspomog);

		status.Text = "Статус: решение вспомогательной задачи. Шаг 0";
		status_texts.Add("Статус: решение вспомогательной задачи. Шаг 0");

		SimpTabel vspomog = new SimpTabel(inputTables.colPerm, inputTables.colOgr + 1);

		try {
			for (int i = 0; i < inputTables.colOgr; i++) {
				for (int j = 0; j < inputTables.colPerm - 1; j++) {
					vspomog.tabl[i, j] = inputTables.drobsTabl[i, j].toDrob();
				}
			}

			for (int i = 0; i < inputTables.colOgr; i++) {
				vspomog.tabl[i, inputTables.colPerm - 1] = inputTables.drobsTabl[i, 16].toDrob();
			}

			for (int i = 0; i < inputTables.colPerm; i++) {
				vspomog.func[i] = inputTables.func[i].toDrob();
			}
			vspomog.func[vspomog.func.Length - 1] = 0;
		}
		catch (ArgumentException) {
			OS.Alert("Не правельный ввод!!");
			return null;
		}
		
		SimpTabel.InitVspomogLastLine(vspomog);

		return vspomog;
	}

	private SimpTabel StartOsnove(){
		solveStates.Add(SolveState.Osnov);

		status.Text = "Статус: решение основной задачи. Шаг 0";
		status_texts.Add("Статус: решение основной задачи. Шаг 0");

		Drob[,] mat = new Drob[inputTables.colOgr, inputTables.colPerm];
		Drob[] func = new Drob[inputTables.colPerm];
		List<uint> bazis = new List<uint>();
		SimpTabel osnov;

		try {
			for (int i = 0; i < inputTables.colOgr; i++) {
				for (int j = 0; j < inputTables.colPerm - 1; j++) {
					mat[i, j] = inputTables.drobsTabl[i, j].toDrob();
				}
			}

			for (int i = 0; i < inputTables.colOgr; i++) {
				mat[i, inputTables.colPerm - 1] = inputTables.drobsTabl[i, 16].toDrob();
			}

			for (int i = 0; i < inputTables.colPerm; i++) {
				func[i] = inputTables.func[i].toDrob();
			}
			func[func.Length - 1] = 0;

			for (uint i = 0; i < inputTables.colPerm-1; i++) {
				if(inputTables.bazis[i].toDrob() != 0){
					bazis.Add(i);
				}
			}

			osnov = new SimpTabel(mat, bazis.ToArray(), func);
		}
		catch (ArgumentException) {
			OS.Alert("Не правельный ввод!!");
			return null;
		}

		return osnov;
	}

	//True если нет опрных
	private bool TableShow(SimpTabel tbl, uint[] stolbsToDell = null) {
		counterUI.Text = tbl.step.ToString();

		anserGrid.Columns = (int)tbl.colPerm + 1;
		for (uint i = 0; i < 17; i++) {
			for (uint j = 0; j < 17; j++) {
				drobTablesUI[i, j].VisibleAll = false;
				drobTablesUI[i, j].IsOpor = false;
			}
		}


		for (uint i = 0, tabl_i = 0; i < tbl.colOgr; i++, tabl_i++) {
			for (uint j = 0, tabl_j = 0, ind_del = 0; j < tbl.colPerm; j++) {
				drobTablesUI[i, j].VisibleAll = true;

				GD.PrintRaw("( " + tabl_i, " ", tabl_j, ") ");

				if (stolbsToDell != null && ind_del < stolbsToDell.Length && j == stolbsToDell[ind_del]) {
					ind_del++;
					drobTablesUI[i, j].Set(tbl.tabl[i, j], tabl_i, tabl_j);
				}
				else {
					drobTablesUI[i, j].Set(tbl.tabl[i, j], tabl_i, tabl_j++);
				}
			}

			GD.Print();
		}

		(uint strk, uint stlb)[] oprs = SimpTabel.SimplOporns(tbl);
		foreach ((uint strk, uint stlb) in oprs) {
			drobTablesUI[strk, stlb].IsOpor = true;
		}


		for (int i = tbl.freePerm.Length - 1; i < freePermUI.Length - 1; i++) {
			freePermUI[i].Visible = false;
		}

		for (int i = tbl.bazPerm.Length - 1; i < bazPermUI.Length; i++) {
			bazPermUI[i].Visible = false;
		}

		for (uint i = 0; i < tbl.bazPerm.Length - 1; i++) {
			bazPermUI[i].Visible = true;
			bazPermUI[i].Text = GenTextXi(tbl.bazPerm[i]);
		}
		//P`шка
		bazPermUI[tbl.bazPerm.Length - 1].Visible = true;
		bazPermUI[tbl.bazPerm.Length - 1].Text = $"[i][char=1D40F][/i]";

		for (uint i = 0; i < tbl.freePerm.Length - 1; i++) {
			freePermUI[i].Visible = true;
			freePermUI[i].Text = GenTextXi(tbl.freePerm[i]);
		}

		return oprs.Length == 0;
	}

	public void CellSelected(uint i, uint j) {
		int curInd = currentTabl;
		switch ( solveStates[curInd] ) {
			case SolveState.Vspomog:
				VspomogSolver(i, j);
				break;

			case SolveState.Holost:
				HolostSolver(i, j);
				break;

			case SolveState.FunckCoafReCount:
				FuncCoofReCountSolver(i, j);
				break;

			case SolveState.Osnov:
				OsnovSolver(i, j);
				break;

			case SolveState.Solved:
				AnserPrintSolver(i, j);
				break;
		}
		
	}


	private void VspomogSolver(uint i, uint j) {
		SimpTabel sledTabel = SimpTabel.SimplStep(tabels[(int)currentTabl], i, j);
		SimpTabel sledDelled = null;
		uint[] stolbsToDell = SimpTabel.DelVspomogPerem(sledTabel, ref sledDelled);

		bool dontHaveOpors = false;
		dontHaveOpors = TableShow(sledDelled);

		bool haveDopPerm = CheckDopPerm(sledDelled);

		Drob P = sledDelled.tabl[sledDelled.colOgr - 1, sledDelled.colPerm - 1];

		if (dontHaveOpors && P < 0) {
			AddNewTabel(sledDelled, SolveState.Nesovmesm, $"Статус: Cистема не совместна.", null);
			status.Text = $"Статус: Cистема не совместна.";
			return;
		}
		else if (dontHaveOpors && P == 0 && haveDopPerm) {
			// () => HolostColorizer(); Это костыль чтоб забить на тип возрошаемого значения
			AddNewTabel(sledDelled, SolveState.Holost, $"Статус: Вспомогательная решена. Выполнение холостых шагов.", () => HolostColorizer());
			status.Text = $"Статус: Вспомогательная решена. Выполнение холостых шагов.";
			HolostColorizer();
			return;
		}
		else if (dontHaveOpors && P == 0) {
			AddNewTabel(sledDelled, SolveState.FunckCoafReCount, $"Статус: Вспомогательная решена", ColorizeAll);
			status.Text = $"Статус: Вспомогательная решена";
			ColorizeAll();
			return;
		}
		else {
			AddNewTabel(sledDelled, SolveState.Vspomog, $"Статус: решение вспомогательной задачи. Шаг {sledDelled.step}.", null);
			status.Text = $"Статус: решение вспомогательной задачи. Шаг {sledDelled.step}.";
		}
	}

	private bool CheckDopPerm(SimpTabel tbl) {
		bool haveDopPerm = false;
		for (int baz_i = 0; baz_i < tbl.bazPerm.Length; baz_i++) {
			if (tbl.bazPerm[baz_i] >= tbl.vspomogPermFrom) {
				haveDopPerm = true;
			}
		}

		return haveDopPerm;

	}

	private void HolostSolver(uint i, uint j) {
	//	SimpTabel curTbl = SimpTabel.SimplStep( currentSimpTabel, i,j);

		SimpTabel sledTabel = SimpTabel.SimplStep(tabels[(int)currentTabl], i, j);
		SimpTabel curTbl = null;
		uint[] stolbsToDell = SimpTabel.DelVspomogPerem(sledTabel, ref curTbl);

		TableShow(curTbl);
		// Если ни чего не покрасили
		if (!DoHaveHolostOpor(curTbl)) {
			if (CheckDopPerm(curTbl)) {
				AddNewTabel(curTbl, SolveState.Nesovmesm, $"Статус: Исходная система имеет лишние уавнения.", () => HolostColorizer());
				status.Text = $"Статус: Исходная система имеет лишние уавнения.";
				HolostColorizer();
				return;
			}
			else {
				AddNewTabel(curTbl, SolveState.FunckCoafReCount, $"Статус: Вспомогательные переменные удалены переход к основной задаче.", ColorizeAll);
				status.Text = $"Статус: Вспомогательные переменные удалены переход к основной задаче.";
				//TableShow(curTbl);
				ColorizeAll();
				return;
			}
		}else{		
			AddNewTabel(curTbl, SolveState.Holost, $"Статус: холостые шаги. Шаг {curTbl.step}.", () => HolostColorizer());
			status.Text = $"Статус: холостые шаги. Шаг {curTbl.step}.";
			HolostColorizer();
			//TableShow(curTbl);
		}
	}

	private bool HolostColorizer() {
		SimpTabel curTabelObj = tabels[(int)currentTabl];
		bool colorizedSomthing = false;

		for (int baz_i = 0; baz_i < curTabelObj.bazPerm.Length; baz_i++) {
			if (curTabelObj.bazPerm[baz_i] >= curTabelObj.vspomogPermFrom) {

				for (int free_j = 0; free_j < curTabelObj.freePerm.Length; free_j++) {
					if (curTabelObj.freePerm[free_j] < curTabelObj.vspomogPermFrom && curTabelObj.tabl[baz_i, free_j] != 0) {

						drobTablesUI[baz_i, free_j].IsOpor = true;
						colorizedSomthing = true;
					}else{
						drobTablesUI[baz_i, free_j].IsOpor = false;
					}
				}

			}
		}

		return colorizedSomthing;
	}

	private bool DoHaveHolostOpor(SimpTabel curTabelObj ){
		for (int baz_i = 0; baz_i < curTabelObj.bazPerm.Length; baz_i++) {
			if (curTabelObj.bazPerm[baz_i] >= curTabelObj.vspomogPermFrom) {

				for (int free_j = 0; free_j < curTabelObj.freePerm.Length; free_j++) {
					if (curTabelObj.freePerm[free_j] < curTabelObj.vspomogPermFrom && curTabelObj.tabl[baz_i, free_j] != 0) {				
						 return true;
					}
				}

			}
		}

		return false;
	}

	private void FuncCoofReCountSolver(uint i, uint j) {
		// call VspomogToOsnov () ;

		SimpTabel curTabelObj = tabels[(int)currentTabl];
		SimpTabel next = SimpTabel.VspomogToOsnov(curTabelObj);

		
		if (TableShow(next)){
			AddNewTabel(next, SolveState.Solved, "Статус: Коафиценты P`i перещитанны. Задча решена.", ColorizeAll);
			status.Text = "Статус: Коафиценты P`i перещитанны. Задча решена.";
			ColorizeAll();
			return;

		}else{
			AddNewTabel(next, SolveState.Osnov, "Статус: Коафиценты P`i перещитанны.", null);
			status.Text = "Статус: Коафиценты P`i перещитанны.";
			return;
		}
		//ColorizeAll();
	}

	private void OsnovSolver(uint i, uint j) {
		SimpTabel sledTabel = SimpTabel.SimplStep(tabels[(int)currentTabl], i, j);
		bool dontHaveOpors = false;

		//tabels.Add(sledTabel);
		dontHaveOpors = TableShow(sledTabel);
		//currentTabl++;

		if (SimpTabel.haveBadPi(sledTabel)) {
			AddNewTabel(sledTabel, SolveState.Nesovmesm, "Одно из рёбер уходит в бесконечность.", null);
			status.Text = "Одно из рёбер уходит в бесконечность.";
			return;
		}
		else if (dontHaveOpors) {
			AddNewTabel(sledTabel, SolveState.Solved, "Задача решена.", ColorizeAll);
			status.Text = "Задача решена.";
			ColorizeAll();
			return;
		}
		else{
			AddNewTabel(sledTabel, SolveState.Osnov, $"Статус: решение основной задачи. Шаг {sledTabel.step}.", null);
			status.Text = $"Статус: решение основной задачи. Шаг {sledTabel.step}.";
			return;
		}
	}

	public void AnserPrintSolver(uint input_i, uint input_j){
		SimpTabel simp = new SimpTabel(currentSimpTabel);

		string[] x_ans  = new string[simp.func.Length - 1];
		for(uint j = 0; j < x_ans.Length; j++)
			x_ans[j] = "0";

		for(uint j = 0; j < simp.colOgr-1; j++){
			 x_ans[ simp.bazPerm[j] -1 ] = simp[j, simp.colPerm-1 ].ToString();
		}

		string xx_ans = "";
		for(int i = 0; i < x_ans.Length; i++){
			xx_ans += x_ans[i];

			if(i != x_ans.Length-1)
				xx_ans += ",   ";
		}

		string anser = @$"Ответ min:
[i][char=2131] [char=20F0] ([char=1D4CD]) =[/i] {-simp.GetPi( simp.colPerm - 1 )};
[i][char=1D4B3][char=20F0] =[/i] ({xx_ans});
";

		TableShow(simp);
		status.Text = anser;
		AddNewTabel(simp, SolveState.Ansererd, anser, null);
		
	}

	private void ColorizeAll() {
		for (uint _i = 0; _i < 17; _i++) {
			for (uint _j = 0; _j < 17; _j++)
				drobTablesUI[_i, _j].IsOpor = true;
		}
	}
}



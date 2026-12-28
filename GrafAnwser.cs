using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Godot;
using MainNameSpace;

public partial class GrafAnwser : HSplitContainer {
	GrafHolst holst;
	InputTables inputTables;

	Drob[,] orgs;
	Drob[] func = new Drob[3];

	BigInteger max_float;
	RichTextLabel answerText;
	/*
	AnswerText
	
	*/
	//340282346638528859811704183484516925440

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		holst = GetNode<GrafHolst>("GrafhCont/SubViewportContainer/SubViewport/GrafHolst");
		inputTables = GetNode<InputTables>("%InputTables");
		answerText = GetNode<RichTextLabel>("PanelContainer/VBoxContainer/PanelContainer2/VBoxContainer/AnswerText");
	
		max_float = BigInteger.Parse("3402823466385288598117041834");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) {
	}

	public void Start() {
		holst.Clear();

		int osi_long = 10_000_000;
		holst.AddLine(((new Drob(osi_long, 1), new Drob(0,1)),(new Drob(-osi_long, 1), new Drob(0,1))), Colors.Black);
		holst.AddLine(((new Drob(0,1), new Drob(osi_long, 1)),(new Drob(0, 1), new Drob(-osi_long, 1))), Colors.Black);

		if (inputTables.colPerm - 1 == 2) {
			orgs = new Drob[inputTables.colOgr + 2, 3];
			orgs[inputTables.colOgr, 0] = 0;
			orgs[inputTables.colOgr, 1] = 0;
			orgs[inputTables.colOgr, 2] = 0;

			orgs[inputTables.colOgr + 1, 0] = 0;
			orgs[inputTables.colOgr + 1, 1] = 0;
			orgs[inputTables.colOgr + 1, 2] = 0;

			for (int i = 0; i < inputTables.colOgr; i++) {
				orgs[i, 0] = inputTables.drobsTabl[i, 0].toDrob();
				orgs[i, 1] = inputTables.drobsTabl[i, 1].toDrob();
				orgs[i, 2] = -inputTables.drobsTabl[i, 16].toDrob();
			}

			if (inputTables.c_graf_coaf[0].toDrob() != 0) {
				orgs[inputTables.colOgr, 0] = inputTables.c_graf_coaf[0].toDrob();
				orgs[inputTables.colOgr, 1] = 0;
				orgs[inputTables.colOgr, 2] = 0;
			}

			if (inputTables.c_graf_coaf[1].toDrob() != 0) {
				orgs[inputTables.colOgr + 1, 0] = 0;
				orgs[inputTables.colOgr + 1, 1] = inputTables.c_graf_coaf[1].toDrob();;
				orgs[inputTables.colOgr + 1, 2] = 0;
			}

			for (int j = 0; j < 3; j++) {
				func[j] = inputTables.func[j].toDrob();
			}

			Osnov();

		}
		else {
			if (inputTables.colPerm - 1 - inputTables.colOgr != 2) {
				OS.Alert("Это не двумерная задача");
				return;
			}

			Drob[,] mat = new Drob[inputTables.colOgr, inputTables.colPerm];
			Drob[] func = new Drob[inputTables.colPerm];
			uint[] bazis = new uint[0];
			int[] x_i;
			bool jordSolve = false;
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


				jordSolve = SimpTabel.Jord(mat, bazis, out x_i);
			}
			catch {
				OS.Alert("Матрица выроженная");
				return;
			}

			if (!jordSolve) {
				OS.Alert("Матрица выроженная");
				return;
			}

			/*
			int colDopOgr = 0;
			for (int i = 0; i < inputTables.colPerm - 1; i++) {
				if (inputTables.c_graf_coaf[i].toDrob() != 0) {
					colDopOgr++;
				}
			}
			*/
			
			int n = mat.GetLength(1);   // n столбцов
			int m = mat.GetLength(0);  // m строк

			orgs = new Drob[m + 2, 3];
			orgs[m,0] = 0;
			orgs[m,1] = 0;
			orgs[m,2] = 0;
			orgs[m+1,0] = 0;
			orgs[m+1,1] = 0;
			orgs[m+1,2] = 0;
			for (int i = 0; i < m; i++) {
				orgs[i, 2] = -mat[i, n - 1];
				orgs[i, 1] = mat[i, n - 2];
				orgs[i, 0] = mat[i, n - 3];
			}

			this.func[1] = func[x_i.Last()];
			this.func[0] = func[x_i[x_i.Count() - 2]];
			this.func[2] = 0;

			for (int i = 0; i < m; i++) {
				Drob coaf = func[x_i[i]];

				this.func[2] -= coaf * orgs[i, 2];
				this.func[1] -= coaf * orgs[i, 1];

				this.func[0] -= coaf * orgs[i, 0];
			}

			int dopY= x_i.Last();   
			int dopX = x_i[x_i.Count() - 2];   

			if(inputTables.c_graf_coaf[dopX].toDrob() != 0){
				orgs[ m , 0] = inputTables.c_graf_coaf[dopX].toDrob();
				orgs[ m , 1] = 0;
				orgs[ m , 2] = 0;
			}
			if(inputTables.c_graf_coaf[dopY].toDrob() != 0){
				orgs[ m +1, 0] = 0;
				orgs[ m +1, 1] = inputTables.c_graf_coaf[dopY].toDrob();
				orgs[ m +1, 2] = 0;
			}



			Osnov();
		}

	}

	public void Osnov() {


		List<(Drob x, Drob y)> polygon = MakePolygon();
		if (polygon.Count == 0) {
			answerText.Text = "Множество пусто";
			return;
		}
		holst.SetPolygon(polygon);

		Drob ans_val_min = func[0] * polygon[0].x + func[1] * polygon[0].y + func[2];
		List<(Drob x, Drob y)> ans_point_min = new List<(Drob x, Drob y)>();
		ans_point_min.Add(polygon[0]);

		Drob ans_val_max = func[0] * polygon[0].x + func[1] * polygon[0].y + func[2];
		List<(Drob x, Drob y)> ans_point_max = new List<(Drob x, Drob y)>();
		ans_point_max.Add(polygon[0]);


		List<((Drob x, Drob y) f, (Drob x, Drob y) s)> ans_line_max = new List<((Drob x, Drob y) f, (Drob x, Drob y) s)>();
		List<((Drob x, Drob y) f, (Drob x, Drob y) s)> ans_line_min = new List<((Drob x, Drob y) f, (Drob x, Drob y) s)>();

		polygon.Add(polygon[0]);

		for (int i = 1; i < polygon.Count; i++) {
			Drob f_val = func[0] * polygon[i].x + func[1] * polygon[i].y + func[2];
			if (f_val < ans_val_min) {
				ans_val_min = f_val;
				ans_point_min.Clear();
				ans_point_min.Add(polygon[i]);

				ans_line_min.Clear();
			}
			else if (f_val == ans_val_min) {
				if (polygon[i - 1] == ans_point_min.Last()) {
					ans_line_min.Add((polygon[i - 1], polygon[i]));
				}
				ans_point_min.Add(polygon[i]);
			}

			if (f_val > ans_val_max) {
				ans_val_max = f_val;
				ans_point_max.Clear();
				ans_point_max.Add(polygon[i]);

				ans_line_max.Clear();
			}
			else if (f_val == ans_val_max) {
				if (polygon[i - 1] == ans_point_max.Last()) {
					ans_line_max.Add((polygon[i - 1], polygon[i]));
				}

				ans_point_max.Add(polygon[i]);
			}
		}

		bool ans_point_min_neogr = false;
		foreach ((Drob x, Drob y) p in ans_point_min) {
			holst.AddPoint(p, Colors.BlueViolet);
			if(isDrobMaxFloat(p.x) || isDrobMaxFloat(p.y)){
				ans_point_min_neogr = true;
			}
		}
		
		bool ans_point_max_neogr = false;
		foreach ((Drob x, Drob y) p in ans_point_max) {
			holst.AddPoint(p, Colors.HotPink);
			if(isDrobMaxFloat(p.x) || isDrobMaxFloat(p.y)){
				ans_point_max_neogr = true;
			}
		}

		bool ans_line_min_neogr = false;
		foreach (var line in ans_line_min) {
			holst.AddLine(line, Colors.BlueViolet);
			if(isDrobMaxFloat(line.f.x) || isDrobMaxFloat(line.f.y) || isDrobMaxFloat(line.s.x) || isDrobMaxFloat(line.s.y)){
				ans_line_min_neogr = true;
			}
		}

		bool ans_line_max_neogr = false;
		foreach (var line in ans_line_max) {
			holst.AddLine(line, Colors.HotPink);
			if(isDrobMaxFloat(line.f.x) || isDrobMaxFloat(line.f.y) || isDrobMaxFloat(line.s.x) || isDrobMaxFloat(line.s.y)){
				ans_line_max_neogr = true;
			}
		}

		holst.AddLine(((func[0], func[1]), (0, 0)), Colors.Aqua);

		answerText.Text = @$"
		n=( {func[0]}, {func[1]} )
Ответ:
	min:
";
	if(!ans_point_min_neogr){
		answerText.Text += $"[i][char=2131] [char=20F0] ([char=1D4CD]) =[/i] {ans_val_min}\n[i][char=1D4B3][char=20F0] =[/i] {PointsToString(ans_point_min)}\n";

	}
	else {
		answerText.Text += "[i][char=2131] [char=20F0] ([char=1D4CD]) =[/i] не ограничено\n[i][char=1D4B3][char=20F0] =[/i] не ограничено\n";
	}
	
	if(!ans_line_min_neogr){
		answerText.Text += $"[i]Отрезки : [/i]{LinesToString(ans_line_min)}\n";
	}else{
		answerText.Text += $"[i]Отрезки : [/i] не ограничено\n";
	}

	answerText.Text += "	max:\n";
	if(!ans_point_max_neogr){
		answerText.Text += $"[i][char=2131] [char=20F0] ([char=1D4CD]) =[/i] {ans_val_max}\n";
		answerText.Text += $"[i][char=1D4B3][char=20F0] =[/i] {PointsToString(ans_point_max)}\n";
	}else{
		answerText.Text += $"[i][char=2131] [char=20F0] ([char=1D4CD]) = не ограничено\n";
		answerText.Text += $"[i][char=1D4B3][char=20F0] =[/i] не ограничено\n";
	}
	if(!ans_line_max_neogr){
		answerText.Text += $"[i]Отрезки : [/i]{LinesToString(ans_line_max)}";
	}else{
		answerText.Text += $"[i]Отрезки : [/i] не ограниченно";
	}



	}

	public List<(Drob x, Drob y)> MakePolygon() {
		List<(Drob x, Drob y)> next = new List<(Drob x, Drob y)>();
		List<(Drob x, Drob y)> current = new List<(Drob x, Drob y)>();

		current.Add((new Drob(-max_float, 1), new Drob(-max_float, 1)));
		current.Add((new Drob(+max_float, 1), new Drob(-max_float, 1)));
		current.Add((new Drob(+max_float, 1), new Drob(+max_float, 1)));
		current.Add((new Drob(-max_float, 1), new Drob(+max_float, 1)));

		for (int i = 0; i < orgs.GetLength(0); i++) {

			for (int j = 0; j < current.Count; j++) {
				(Drob x, Drob y) Pj = current[j];

				(Drob x, Drob y) Pj_1;
				if (j < current.Count - 1)
					Pj_1 = current[j + 1];
				else
					Pj_1 = current[0];

				bool Pj_where = CountWhere(Pj, i);
				bool Pj_1_where = CountWhere(Pj_1, i);

				//оба внутри
				if (Pj_where && Pj_1_where) {
					next.Add(Pj_1);
				}
				//Pj - внутри Pj_1 - снаружи
				else if (Pj_where && !Pj_1_where) {
					Drob[] coafP = GetCoaf(Pj, Pj_1);
					next.Add(DoesCross(coafP, new Drob[] { orgs[i, 0], orgs[i, 1], orgs[i, 2] }));

				}
				//Pj - снаружи Pj_1 - внутри
				else if (!Pj_where && Pj_1_where) {
					Drob[] coafP = GetCoaf(Pj, Pj_1);
					next.Add(DoesCross(coafP, new Drob[] { orgs[i, 0], orgs[i, 1], orgs[i, 2] }));
					next.Add(Pj_1);
				}

			}

			if (next.Count == 0) {
				current = next;
				break;
			}

			current = new List<(Drob x, Drob y)>();
			current.Add(next[0]);
			for (int n = 1; n < next.Count - 1; n++) {
				if (current.Last() != next[n])
					current.Add(next[n]);
			}
			if (current[0] != next.Last() && next.Last() != current.Last()) {
				current.Add(next.Last());
			}


			next = new List<(Drob x, Drob y)>();
		}

		return current;
	}

	private bool CountWhere((Drob x, Drob y) P, int i) {
		//Ax + By - C
		Drob res = orgs[i, 0] * P.x + orgs[i, 1] * P.y + orgs[i, 2];
		return res <= 0;
	}

	private (Drob x, Drob y) DoesCross(Drob[] coaf1, Drob[] coaf2) {
		// - C1*B2 - C2*B1 / A1*B2 - A2*B1
		Drob x = -(coaf1[2] * coaf2[1] - coaf2[2] * coaf1[1]) /
				(coaf1[0] * coaf2[1] - coaf2[0] * coaf1[1]);

		// -A1*C2 - A2*C1 / A1*B2 - A2*B1
		Drob y = -(coaf1[0] * coaf2[2] - coaf2[0] * coaf1[2]) /
				(coaf1[0] * coaf2[1] - coaf2[0] * coaf1[1]);

		return (x, y);
	}

	private Drob[] GetCoaf((Drob x, Drob y) P1, (Drob x, Drob y) P2) {
		Drob[] coaf = new Drob[3];
		coaf[0] = P1.y - P2.y;
		coaf[1] = P2.x - P1.x;
		coaf[2] = P1.x * P2.y - P2.x * P1.y;

		return coaf;
	}

	private string PointsToString(List<(Drob x, Drob y)> ps) {
		string ret = "";

		for (int i = 0; i < ps.Count; i++) {
			ret += $"({ps[i].x} / {ps[i].y})";
			if (i < ps.Count - 1)
				ret += ", ";
		}

		return ret;
	}

	private string LinesToString(List<((Drob x, Drob y) f, (Drob x, Drob y) s)> line) {
		string ret = "";

		for (int i = 0; i < line.Count; i++) {
			ret += $"[ ({line[i].f.x}, {line[i].f.y}), ({line[i].s.x}, {line[i].s.y}) ]";

			if (i < line.Count - 1)
				ret += ", ";
		}

		return ret;
	}

	private bool isDrobMaxFloat(Drob d){
		return (d.Top == max_float || d.Top == -max_float) && d.Down == 1;
	}
}

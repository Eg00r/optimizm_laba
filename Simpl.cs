using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;


class SimpTabel {
    public Drob[,] tabl;
    public uint[] freePerm;
    public uint[] bazPerm;
    public uint step = 0;

    public uint colPerm;  //n
    public uint colOgr;   //m

    public uint vspomogPermFrom = 1024;

    public Drob[] func;

    public Drob GetPi(uint ind) {
        return tabl[colOgr - 1, ind];
    }


    public void SetPi(uint ind, Drob val) {
        tabl[colOgr - 1, ind] = val;
    }


    public void AddPi(uint ind, Drob val) {
        tabl[colOgr - 1, ind] += val;
    }

    public SimpTabel(uint colPerm, uint colOgr, bool onlyTable = false) {
        this.colOgr = colOgr;
        this.colPerm = colPerm;
        this.vspomogPermFrom = colPerm;
        tabl = new Drob[colOgr, colPerm];

        if (!onlyTable) {
            freePerm = new uint[colPerm];
            for (uint i = 1; i < colPerm; i++) {
                freePerm[i - 1] = i;
            }

            bazPerm = new uint[colOgr];
            for (uint i = 1; i < colOgr; i++) {
                bazPerm[i - 1] = i + colPerm - 1;
            }

            func = new Drob[colPerm];
        }
    }

    public SimpTabel(SimpTabel tabl) {
        this.freePerm = tabl.freePerm.ToArray();
        this.bazPerm = tabl.bazPerm.ToArray();
        this.func = tabl.func;
        this.step = tabl.step + 1;

        this.colOgr = tabl.colOgr;
        this.colPerm = tabl.colPerm;

        this.vspomogPermFrom = tabl.vspomogPermFrom;

        this.tabl = new Drob[colOgr, colPerm];
        for (int i = 0; i < tabl.colOgr; i++) {
            for (int j = 0; j < tabl.colPerm; j++) {
                this.tabl[i, j] = new Drob(tabl.tabl[i, j]);
            }
        }
    }
    
    // throw  ArgumentExption - если не решен жардан
    // basis - номера столбцов базисных элеметов начинаеться с 0
    // mat m на n m строк n столбцов
    public SimpTabel(Drob[,] mat, uint[] basis, Drob[] func){
        int[] x_i;
        if(!Jord(mat, basis, out x_i)){
            throw new ArgumentException("mat не получилось решить");
        }

        
        this.colOgr = (uint)mat.GetLength(0) + 1;
        this.colPerm = (uint)mat.GetLength(1)  - colOgr + 1;
        
        this.func = func;

        this.bazPerm = new uint[colOgr];
        for(int i = 0; i < colOgr - 1; i++)
            bazPerm[i] = (uint)x_i[i] +1;
        bazPerm[bazPerm.Length - 1] = 0;

        this.freePerm = new uint[this.colPerm];
        for(uint i = 0; i < colPerm - 1; i++){
            freePerm[i] = (uint)x_i[ colOgr - 1 + (int)i  ] + 1;
        }
        freePerm[freePerm.Length - 1] = 0;

        this.tabl = new Drob[colOgr, colPerm];
        for (int i = 0; i < colOgr-1; i++) {
            for (int j = 0; j < colPerm; j++) {
                this.tabl[i, j] = mat[i,j + colOgr - 1];
            }
        }

        for (int j = 0; j < colPerm; j++) {
                this.tabl[colOgr - 1, j] = 0;
        }

        
        // call VspomogToOsnov(this);
        for (uint j = 0; j < colPerm - 1; j++) {
            Drob coaf = func[freePerm[j] - 1];
            SetPi(j, coaf);
        }

        for (uint j = 0; j < colPerm; j++) {
            for (uint i = 0; i < colOgr - 1; i++) {
                Drob coaf = -func[bazPerm[i] - 1];
                AddPi(j,
                    this[i, j] * coaf
                );
            }
        }
    }

    public Drob this[uint i, uint j] {
        set {
            tabl[i, j] = value;
        }
        get {
            return tabl[i, j];
        }
    }

    public static void InitVspomogLastLine(SimpTabel tabl) {
        for (int j = 0; j < tabl.colPerm; j++) {
            tabl.tabl[tabl.colOgr - 1, j] = new Drob(0, 1);
            for (int i = 0; i < tabl.colOgr - 1; i++) {
                tabl.tabl[tabl.colOgr - 1, j] += tabl.tabl[i, j];
            }
            tabl.tabl[tabl.colOgr - 1, j] = -tabl.tabl[tabl.colOgr - 1, j];
        }
    }

    //s - столбец r стока
    public static SimpTabel SimplStep(SimpTabel tabl, uint s, uint r) {
        SimpTabel ret = new SimpTabel(tabl);

        Drob razEl = 1 / tabl.tabl[s, r];

        for (int j = 0; j < ret.colPerm; j++) {
            ret.tabl[s, j] *= razEl;
        }

        for (int i = 0; i < ret.colOgr; i++) {
            ret.tabl[i, r] *= -razEl;
        }

        for (int i = 0; i < ret.colOgr; i++) {
            if (i == s)
                continue;
            for (int j = 0; j < ret.colPerm; j++) {
                if (j == r)
                    continue;

                ret.tabl[i, j] = tabl.tabl[i, j] - tabl.tabl[i, r] * ret.tabl[s, j];
            }
        }

        ret.tabl[s, r] = razEl;

        ret.bazPerm[s] = tabl.freePerm[r];
        ret.freePerm[r] = tabl.bazPerm[s];

        return ret;
    }

    public static (uint strk, uint stlb)[] SimplOporns(SimpTabel tabl) {
        List<(uint strk, uint stlb)> ret = new List<(uint strk, uint stlb)>();

        for (uint j = 0; j < tabl.colPerm - 1; j++) {
            if (tabl.tabl[tabl.colOgr - 1, j] < Drob.Zero) {
                Drob coaf = null;
                int sameOporsCounter = 0;
                //(uint strk, uint stlb) opor = (uint.MaxValue, uint.MaxValue);

                for (uint i = 0; i < tabl.colOgr - 1; i++) {
                    if (tabl.tabl[i, j] > Drob.Zero) {
                        Drob new_coaf = tabl.tabl[i, tabl.colPerm - 1] / tabl.tabl[i, j];
                        if (coaf == null || coaf > new_coaf) {
                            coaf = new_coaf;
                            // opor = (i, j);

                            ret.RemoveRange(ret.Count - sameOporsCounter, sameOporsCounter);

                            ret.Add((i, j));
                            sameOporsCounter = 1;
                        }
                        else if (coaf == new_coaf) {
                            ret.Add((i, j));
                            sameOporsCounter++;
                        }
                    }
                }

                if (coaf == null) {
                    throw new Exception("Нет опорных. Функция уходит в бесконечность.");
                }
            }
        }

        return ret.ToArray();
    }

    //True когда одно из рёбер видёт в минус бесконечность 
    public static bool haveBadPi(SimpTabel tabl) {
        for (uint j = 0; j < tabl.colPerm; j++) {
            if (tabl.GetPi(j) < 0) {
                for (uint i = 0; i < tabl.colOgr; i++) {
                    if (tabl[i, j] > 0) {
                        goto __FINE;
                    }
                }

                return true;

            __FINE: continue;
            }
        }

        return false;
    }

    public static SimpTabel VspomogToOsnov(SimpTabel tbl) {
        SimpTabel ret = new SimpTabel(tbl);

        for (uint j = 0; j < ret.freePerm.Length - 1; j++) {
            Drob coaf = ret.func[ret.freePerm[j] - 1];
            ret.SetPi(j, coaf);
        }

        for (uint j = 0; j < ret.colPerm; j++) {
            for (uint i = 0; i < ret.colOgr - 1; i++) {
                Drob coaf = -ret.func[ret.bazPerm[i] - 1];
                ret.AddPi(j,
                    ret[i, j] * coaf
                );
            }
        }

        return ret;
    }

    public static uint[] DelVspomogPerem(SimpTabel tbl, ref SimpTabel newTbl) {
        uint colToDell = 0;
        for (uint j = 0; j < tbl.colPerm; j++) {
            if (tbl.freePerm[j] >= tbl.vspomogPermFrom) { //tbl.colPerm) {
                colToDell++;
            }
        }
        if (colToDell == 0) {
            newTbl = tbl;
            return null;
        }

        newTbl = new SimpTabel(tbl.colPerm - colToDell, tbl.colOgr, true);
        newTbl.step = tbl.step + 1;
        newTbl.func = tbl.func;
        newTbl.bazPerm = tbl.bazPerm.ToArray();
        newTbl.freePerm = new uint[newTbl.colPerm];
        newTbl.vspomogPermFrom = tbl.vspomogPermFrom;

        uint[] indStlb = new uint[colToDell];
        for (uint j = 0, bell = 0, stay = 0; j < tbl.colPerm; j++) {
            if (tbl.freePerm[j] >= tbl.vspomogPermFrom) { // tbl.colPerm) {
                indStlb[bell++] = j;
            }
            else {
                newTbl.freePerm[stay++] = tbl.freePerm[j];
            }
        }

        for (uint i = 0, i_new = 0; i < tbl.colOgr; i++, i_new++) {
            for (uint j = 0, j_new = 0; j < tbl.colPerm; j++) {
                if (tbl.freePerm[j] >= tbl.vspomogPermFrom && j != tbl.colPerm - 1) {//tbl.colPerm) {
                    continue;
                }
                newTbl[i_new, j_new++] = tbl[i, j];
            }
        }


        return indStlb;
    }




    //_____________ Jordan _____________________

    static bool swapStolb(Drob[,] tbl, int el_i, int el_j, int m, int n, int[] x_i, int max_n_swap = 99999) {

        for (int j = el_j + 1; j < n && j < max_n_swap; j++) {
            if (tbl[el_i, j] != Drob.Zero) {
                //выбрали столбец j
                Drob swap = 0;
                int intSwap = 0;

                for (int i = 0; i < m; i++) {
                    swap = tbl[i, j];
                    tbl[i, j] = tbl[i, el_j];
                    tbl[i, el_j] = swap;
                }
                intSwap = x_i[j];
                x_i[j] = x_i[el_j];
                x_i[el_j] = intSwap;
                return true;
            }
        }

        return false;
    }

    static bool swapStrok(Drob[,] tbl, int el_i, int el_j, int m, int n) {
        for (int i = el_i + 1; i < m; i++) {
            if (tbl[i, el_j] != Drob.Zero) {
                // нашли ненулевую строку i  меняем её со строкой el_i
                for (int j = 0; j < n; j++) {
                    Drob swap = tbl[i, j];
                    tbl[i, j] = tbl[el_i, j];
                    tbl[el_i, j] = swap;
                }
                return true;
            }
        }

        return false;
    }

    // int[] x_i = new int[n - 1];  //какой x лежит в i столбце
    // ret true - если решено false - если нет
    // basis - номера столбцов базисных элеметов начинаеться с 0
    // tbl m на n m строк n столбцов
    public static bool Jord(Drob[,] tbl, uint[] basis, out int[] x_i) {
        int n = tbl.GetLength(1);
        int m = tbl.GetLength(0);
        
        x_i = new int[n-1];
        for(int i = 0; i < n-1; i++)
            x_i[i] = i;

        // меняем местами j и basic[j] столбцы
        for (int j = 0; j < basis.Length; j++) {
            uint el_j = basis[j];
            Drob swap = 0;
            int intSwap = 0;

            for (int i = 0; i < m; i++) {
                swap = tbl[i, j];
                tbl[i, j] = tbl[i, el_j];
                tbl[i, el_j] = swap;
            }
            intSwap = x_i[j];
            x_i[j] = x_i[el_j];
            x_i[el_j] = intSwap;
        }


        for (int i = 0; i < m; i++) {
            if (tbl[i, i] == Drob.Zero) {
                if (!swapStrok(tbl, i, i, m, n)) {
                    if (i >= basis.Length) {
                        if (!swapStolb(tbl, i, i, m, n - 1, x_i)) {
                            Console.WriteLine("Таблица плохая");
                            return false;
                        }
                    }else{
                        if (!swapStolb(tbl, i, i, m, n - 1, x_i, basis.Length)) {
                            Console.WriteLine("Таблица плохая");
                            return false;
                        }
                    }
                }
            }

            // дел ед в i i
            Drob del = tbl[i, i];
            for (int j = 0; j < n; j++)
                tbl[i, j] /= del;

            // зануляем столбец i 
            for (int i2 = 0; i2 < m; i2++) {
                if (i2 == i) continue;
                Drob mnoch = tbl[i2, i];
                for (int j = 0; j < n; j++)
                    tbl[i2, j] -= tbl[i, j] * mnoch;
            }
        }

        return true;
    }
}
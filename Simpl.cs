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

    public uint vspomogPermFrom= 1024;

    public Drob[] func;

    public Drob GetPi(uint ind) {
        return tabl[colOgr - 1, ind];
    }


    public void SetPi(uint ind, Drob val){
        tabl[colOgr - 1, ind] = val;
    }


    public void AddPi(uint ind, Drob val){
        tabl[colOgr - 1, ind] += val;
    }

    public SimpTabel(uint colPerm, uint colOgr, bool onlyTable = false) {
        this.colOgr = colOgr;
        this.colPerm = colPerm;
        this.vspomogPermFrom = colPerm ;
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
    public static bool haveBadPi(SimpTabel tabl){        
        for(uint j = 0; j < tabl.colPerm; j++){
			if(tabl.GetPi(j) < 0){
				for(uint i = 0; i < tabl.colOgr; i++){
                    if(tabl[i,j] > 0){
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

        for(uint j = 0; j < ret.freePerm.Length - 1; j++){
            Drob coaf = ret.func [ ret.freePerm[j] - 1];
            ret.SetPi(j, coaf);
        }

        for(uint j = 0; j < ret.colPerm; j++){
            for(uint i = 0 ; i < ret.colOgr-1; i++){
                Drob coaf = - ret.func [ ret.bazPerm[i] - 1];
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
            if (tbl.freePerm[j] >= tbl.vspomogPermFrom){ //tbl.colPerm) {
                colToDell++;
            }
        }
        if (colToDell == 0) {
            newTbl = tbl;
            return null;
        }

        newTbl = new SimpTabel(tbl.colPerm - colToDell, tbl.colOgr, true);
        newTbl.step = tbl.step+1;
        newTbl.func = tbl.func;
        newTbl.bazPerm = tbl.bazPerm.ToArray();
        newTbl.freePerm = new uint[ newTbl.colPerm ];
        newTbl.vspomogPermFrom = tbl.vspomogPermFrom;

        uint[] indStlb = new uint[colToDell];
        for (uint j = 0, bell = 0, stay=0; j < tbl.colPerm; j++) {
            if (tbl.freePerm[j] >= tbl.vspomogPermFrom){ // tbl.colPerm) {
                indStlb[bell++] = j;
            }else{
                newTbl.freePerm[stay++] =  tbl.freePerm[j]; 
            }
        }

        for (uint i = 0, i_new = 0; i < tbl.colOgr; i++, i_new++) {
            for (uint j = 0, j_new = 0; j < tbl.colPerm; j++) {
                if ( tbl.freePerm[j] >= tbl.vspomogPermFrom && j != tbl.colPerm-1 ){//tbl.colPerm) {
                    continue;
                }
                newTbl[i_new, j_new++] = tbl[i, j];
            }
        }


        return indStlb;
    }

}



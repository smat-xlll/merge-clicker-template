using SMAT.PointsSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;


[SerializeField]
public class GameProgress  
{
    public Points coins { get; private set; } = new Points();
    public Points diamonds { get; private set; } = new Points();
    public Points cups { get; private set; } = new Points();
}


using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Coinsettings", menuName = "Scripting / Coinsettings")]
public class Coinsettings : ScriptableObject
{
    public List<Coins> coinsList = new List<Coins>();
    
    
    [Serializable]
    public struct Coins
    {
        public Vector3 position;
        public bool isActive;
    }
}

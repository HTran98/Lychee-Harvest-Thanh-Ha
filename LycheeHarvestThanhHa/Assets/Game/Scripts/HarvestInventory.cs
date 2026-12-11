using System;
using UnityEngine;

namespace LycheeHarvest
{
    public sealed class HarvestInventory : MonoBehaviour
    {
        public int Branches { get; private set; }
        public int CleanBranches { get; private set; }
        public int Boxes { get; private set; }
        public int Money { get; private set; }
        public event Action Changed;
        public event Action<int> BoxSold;

        private void Awake()
        {
            Money = LocalSaveSystem.LoadMoney();
        }

        public void AddBranch() { Branches++; Changed?.Invoke(); }
        public bool DropBranch()
        {
            if (Branches <= 0) return false;
            Branches--; Changed?.Invoke(); return true;
        }
        public bool StripLeaves()
        {
            if (Branches <= 0) return false;
            Branches--; CleanBranches++; Changed?.Invoke(); return true;
        }
        public bool Pack()
        {
            if (CleanBranches <= 0) return false;
            CleanBranches--; Boxes++; Changed?.Invoke(); return true;
        }
        public bool Sell()
        {
            if (Boxes <= 0) return false;
            Boxes--; Money += 50; LocalSaveSystem.SaveMoney(Money); Changed?.Invoke(); BoxSold?.Invoke(50); return true;
        }
    }
}

using UnityEngine;

namespace LycheeHarvest
{
    public static class LocalSaveSystem
    {
        private const string MoneyKey = "LycheeHarvest.Money.v1";
        public static int LoadMoney() => PlayerPrefs.GetInt(MoneyKey, 0);
        public static void SaveMoney(int value)
        {
            PlayerPrefs.SetInt(MoneyKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }
        public static void ResetMoney()
        {
            PlayerPrefs.DeleteKey(MoneyKey);
            PlayerPrefs.Save();
        }
    }
}

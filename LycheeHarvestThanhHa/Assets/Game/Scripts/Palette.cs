using UnityEngine;

namespace LycheeHarvest
{
    public static class Palette
    {
        public static readonly Color WetGrass = Hex("#789361");
        public static readonly Color DeepLeaf = Hex("#294C35");
        public static readonly Color MidLeaf = Hex("#4F7346");
        public static readonly Color YoungLeaf = Hex("#8CA85B");
        public static readonly Color Lychee = Hex("#D65350");
        public static readonly Color WarmSoil = Hex("#A47A4D");
        public static readonly Color Terracotta = Hex("#9B4E36");
        public static readonly Color Bamboo = Hex("#C6A56B");
        public static readonly Color MossMetal = Hex("#49625A");
        public static readonly Color AgedCream = Hex("#D9D1B9");
        public static readonly Color CoolShadow = Hex("#506A73");
        public static readonly Color MorningSky = Hex("#AFC8CF");
        public static readonly Color Sunlight = Hex("#FFF0D0");

        private static Color Hex(string value)
        {
            ColorUtility.TryParseHtmlString(value, out var color);
            return color;
        }
    }
}

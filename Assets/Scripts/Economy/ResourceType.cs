using System;

namespace HexaRealms.Economy
{
    public enum ResourceType
    {
        Gold     = 0,  // Золото   — основна валюта
        Wood     = 1,  // Дерево   — для базових будівель
        Stone    = 2,  // Камінь   — для просунутих будівель
        Crystal  = 3,  // Кристали — для магічних юнітів та заклять
    }

    /// <summary>
    /// An amount of a single resource type (used in costs, production, etc.).
    /// </summary>
    [Serializable]
    public struct ResourceAmount
    {
        public ResourceType Type;
        public int          Amount;

        public ResourceAmount(ResourceType type, int amount)
        {
            Type   = type;
            Amount = amount;
        }

        public static ResourceAmount Gold(int v)    => new(ResourceType.Gold,    v);
        public static ResourceAmount Wood(int v)    => new(ResourceType.Wood,    v);
        public static ResourceAmount Stone(int v)   => new(ResourceType.Stone,   v);
        public static ResourceAmount Crystal(int v) => new(ResourceType.Crystal, v);

        public override string ToString() => $"{Amount} {Type}";
    }

    /// <summary>
    /// Snapshot of all four resources (used for saving/loading).
    /// </summary>
    [Serializable]
    public class ResourceSnapshot
    {
        public int Gold;
        public int Wood;
        public int Stone;
        public int Crystal;
    }
}

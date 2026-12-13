using System.Collections.Generic;

namespace SirIsaac.Core
{
    /// <summary>Godot Array helpers: shuffle(), pick_random() and pop_front().</summary>
    public static class ListExt
    {
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static T PickRandom<T>(this IList<T> list) => list[UnityEngine.Random.Range(0, list.Count)];

        public static T PopFront<T>(this List<T> list)
        {
            var first = list[0];
            list.RemoveAt(0);
            return first;
        }

        public static T Last<T>(this List<T> list) => list[list.Count - 1];
    }
}

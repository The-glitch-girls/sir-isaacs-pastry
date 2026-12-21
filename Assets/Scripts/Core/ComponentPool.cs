using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// Reuses components instead of destroying and creating them, for objects
    /// spawned many times per day such as the ingredients crossing the table.
    /// Released items wait inactive under a storage transform.
    /// </summary>
    public class ComponentPool<T> where T : Component
    {
        readonly Stack<T> free;
        readonly HashSet<T> freeSet;
        readonly Transform storage;
        readonly System.Func<Transform, T> create;

        /// <summary>Items created so far, in use or waiting.</summary>
        public int CreatedCount { get; private set; }

        /// <summary>Items waiting to be reused.</summary>
        public int FreeCount => free.Count;

        /// <param name="storage">Inactive parent for released items.</param>
        /// <param name="create">Builds a new item under the given parent.</param>
        public ComponentPool(Transform storage, System.Func<Transform, T> create, int initialCapacity = 8)
        {
            this.storage = storage;
            this.create = create;
            int cap = initialCapacity > 0 ? initialCapacity : 0;
            free = new Stack<T>(cap);
            freeSet = new HashSet<T>(cap);
        }

        /// <summary>Takes a waiting item, or creates one, and moves it under parent.</summary>
        public T Get(Transform parent)
        {
            while (free.Count > 0)
            {
                var item = free.Pop();
                freeSet.Remove(item);
                if (item == null) continue;
                item.transform.SetParent(parent, false);
                item.gameObject.SetActive(true);
                return item;
            }
            CreatedCount++;
            return create(parent);
        }

        /// <summary>Deactivates an item and keeps it for the next Get.</summary>
        public void Release(T item)
        {
            if (item == null || !freeSet.Add(item)) return;
            item.gameObject.SetActive(false);
            item.transform.SetParent(storage, false);
            free.Push(item);
        }
    }
}

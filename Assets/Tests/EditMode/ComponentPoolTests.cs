using NUnit.Framework;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class ComponentPoolTests
    {
        GameObject root;
        Transform storage;
        ComponentPool<BoxCollider> pool;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("PoolRoot");
            storage = new GameObject("Storage").transform;
            storage.SetParent(root.transform);
            pool = new ComponentPool<BoxCollider>(storage, parent =>
            {
                var go = new GameObject("Item");
                go.transform.SetParent(parent, false);
                return go.AddComponent<BoxCollider>();
            });
        }

        [TearDown] public void TearDown() => Object.DestroyImmediate(root);

        [Test]
        public void ReleasedItemsAreReused()
        {
            var first = pool.Get(root.transform);
            pool.Release(first);
            Assert.AreSame(first, pool.Get(root.transform));
            Assert.AreEqual(1, pool.CreatedCount);
        }

        [Test]
        public void ReleaseDeactivatesAndStores()
        {
            var item = pool.Get(root.transform);
            pool.Release(item);
            Assert.IsFalse(item.gameObject.activeSelf);
            Assert.AreSame(storage, item.transform.parent);
            Assert.AreEqual(1, pool.FreeCount);
        }

        [Test]
        public void GetActivatesUnderTheNewParent()
        {
            var item = pool.Get(root.transform);
            pool.Release(item);
            var again = pool.Get(root.transform);
            Assert.IsTrue(again.gameObject.activeSelf);
            Assert.AreSame(root.transform, again.transform.parent);
        }

        [Test]
        public void ReleasingTwiceStoresOnce()
        {
            var item = pool.Get(root.transform);
            pool.Release(item);
            pool.Release(item);
            Assert.AreEqual(1, pool.FreeCount);
        }

        [Test]
        public void DestroyedItemsAreSkipped()
        {
            var item = pool.Get(root.transform);
            pool.Release(item);
            Object.DestroyImmediate(item.gameObject);
            Assert.IsNotNull(pool.Get(root.transform));
            Assert.AreEqual(2, pool.CreatedCount);
        }
    }
}

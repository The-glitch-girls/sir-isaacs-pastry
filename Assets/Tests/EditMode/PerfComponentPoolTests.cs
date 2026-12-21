using NUnit.Framework;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class PerfComponentPoolTests
    {
        [Test]
        public void ReleaseIgnoresDuplicateEntriesInConstantTime()
        {
            var root = new GameObject("PoolRoot").transform;
            var storage = new GameObject("Storage").transform;
            try
            {
                var pool = new ComponentPool<Transform>(storage, parent =>
                {
                    var go = new GameObject("Item");
                    go.transform.SetParent(parent, false);
                    return go.transform;
                }, 16);

                var item = pool.Get(root);
                pool.Release(item);
                pool.Release(item);
                Assert.AreEqual(1, pool.FreeCount);
                Assert.AreEqual(1, pool.CreatedCount);

                var reused = pool.Get(root);
                Assert.AreSame(item, reused);
                Assert.AreEqual(0, pool.FreeCount);
            }
            finally
            {
                Object.DestroyImmediate(root.gameObject);
                Object.DestroyImmediate(storage.gameObject);
            }
        }
    }
}

using NUnit.Framework;
using UnityEngine;

namespace Dab.Tests.Editor
{
    public class DabAvatarTests
    {
        [Test]
        public void EnsureShortId_AssignsEightHexCharacters()
        {
            var go = new GameObject("avatar");
            try
            {
                var id = go.AddComponent<DabAvatar>().EnsureShortId();
                StringAssert.IsMatch("^[0-9a-f]{8}$", id);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void EnsureShortId_IsStable()
        {
            var go = new GameObject("avatar");
            try
            {
                var marker = go.AddComponent<DabAvatar>();
                Assert.AreEqual(marker.EnsureShortId(), marker.EnsureShortId());
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}

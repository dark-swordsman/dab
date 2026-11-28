using System;
using UnityEngine;
using VRC.SDKBase;

namespace Dab
{
    /// <summary>
    /// Marks an avatar as managed by DAB and links it to its data folder
    /// (Assets/DAB/&lt;AvatarName&gt;_&lt;ShortId&gt;/). Editor-only: the VRChat SDK
    /// strips it from uploads.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("DAB/DAB Avatar")]
    public sealed class DabAvatar : MonoBehaviour, IEditorOnly
    {
        [SerializeField] private string shortId = "";

        public string ShortId => shortId;

        /// <summary>Assigns a new short ID if none is set. Returns the ID.</summary>
        public string EnsureShortId()
        {
            if (string.IsNullOrEmpty(shortId))
                shortId = NewShortId();
            return shortId;
        }

        public static string NewShortId() => Guid.NewGuid().ToString("N").Substring(0, 8);

        private void Reset() => EnsureShortId();
    }
}

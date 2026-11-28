using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;
using VRC.SDKBase;

namespace Dab.Editor
{
    /// <summary>
    /// Scene view overlay shown while an avatar (a GameObject with an avatar
    /// descriptor, or a child of one) is selected.
    /// </summary>
    [Overlay(typeof(SceneView), Id, "DAB")]
    public sealed class AvatarOverlay : Overlay, ITransientOverlay
    {
        public const string Id = "dab-avatar-overlay";

        private Label avatarLabel;
        private Label statusLabel;

        public bool visible => SelectedAvatar() != null;

        public override void OnCreated() => Selection.selectionChanged += Refresh;

        public override void OnWillBeDestroyed() => Selection.selectionChanged -= Refresh;

        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement { style = { minWidth = 180 } };
            avatarLabel = new Label { style = { unityFontStyleAndWeight = FontStyle.Bold } };
            statusLabel = new Label();
            root.Add(avatarLabel);
            root.Add(statusLabel);
            Refresh();
            return root;
        }

        private void Refresh()
        {
            if (avatarLabel == null) return;
            var avatar = SelectedAvatar();
            if (avatar == null) return;
            avatarLabel.text = avatar.gameObject.name;
            statusLabel.text = avatar.GetComponent<DabAvatar>() != null ? "Managed by DAB" : "Not managed by DAB";
        }

        /// <summary>The avatar descriptor on or above the active selection, or null.</summary>
        public static VRC_AvatarDescriptor SelectedAvatar()
        {
            var go = Selection.activeGameObject;
            return go != null ? go.GetComponentInParent<VRC_AvatarDescriptor>(true) : null;
        }
    }
}

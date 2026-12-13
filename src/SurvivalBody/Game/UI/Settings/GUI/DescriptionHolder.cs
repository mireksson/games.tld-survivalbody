#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
using Il2Cpp;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SurvivalBody.Game.UI.Settings {
	internal class DescriptionHolder : MonoBehaviour {

		static DescriptionHolder() {
			ClassInjector.RegisterTypeInIl2Cpp<DescriptionHolder>();
		}
		public DescriptionHolder(System.IntPtr ptr) : base(ptr) { }

		[HideFromIl2Cpp]
		internal void SetDescription(string description, bool localize) {
			if (localize) {
				Text = description;
			} else {
				Text = Localization.Get(description);
			}
		}

		internal string Text { [HideFromIl2Cpp] get; [HideFromIl2Cpp] private set; } = "";
	}
}

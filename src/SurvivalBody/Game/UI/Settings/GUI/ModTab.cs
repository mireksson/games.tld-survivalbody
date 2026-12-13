#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
using Il2Cpp;
using UnityEngine;
using Il2CppCollections = Il2CppSystem.Collections.Generic;

namespace SurvivalBody.Game.UI.Settings {
	internal class ModTab {

		internal readonly UIGrid uiGrid;
		internal readonly Il2CppCollections.List<GameObject> menuItems;
		internal readonly List<ModSettingsBase> modSettings;

		internal float scrollBarHeight;
		internal bool requiresConfirmation;

		internal ModTab(UIGrid uiGrid, Il2CppCollections.List<GameObject> menuItems) {
			this.uiGrid = uiGrid;
			this.menuItems = menuItems;
			modSettings = new List<ModSettingsBase>();
		}
	}
}

#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
using Il2Cpp;
using Il2CppInterop.Runtime.Attributes;
using MelonLoader;
using UnityEngine;
using Il2CppCollections = Il2CppSystem.Collections.Generic;

namespace SurvivalBody.Game.UI.Settings {
	[RegisterTypeInIl2Cpp]
	internal class ModSettingsGUI : MonoBehaviour {

		public ModSettingsGUI(System.IntPtr ptr) : base(ptr) { }

		private readonly Dictionary<string, ModTab> modTabs = new();
		private ModTab? currentTab = null;
		private int selectedIndex = 0;
		private string? previousMod = null;

#nullable disable
		private ConsoleComboBox modSelector;
		private UIPanel scrollPanel;
		private Transform scrollPanelOffset;
		private GameObject scrollBar;
		private UISlider scrollBarSlider;
		private UILabel descriptionLabel;
#nullable enable annotations
#nullable disable warnings

		private void Awake() => Build();

		[HideFromIl2Cpp]
		internal void Build() {
			Transform contentArea = transform.Find("GameObject");

			DestroyOldSettings(contentArea);
			modSelector = CreateModSelector(contentArea);
			scrollPanel = CreateScrollPanel(contentArea);
			scrollPanelOffset = CreateOffsetTransform(scrollPanel);
			scrollBar = CreateScrollBar(scrollPanel);
			scrollBarSlider = scrollBar.GetComponentInChildren<UISlider>(true);
		}

		[HideFromIl2Cpp]
		private static void DestroyOldSettings(Transform contentArea) {
			int settingsCount = contentArea.childCount;
			for (int i = settingsCount - 1; i >= 2; --i) {
				Transform setting = contentArea.GetChild(i);
				setting.parent = null;
				Destroy(setting.gameObject);
			}
		}

		[HideFromIl2Cpp]
		private ConsoleComboBox CreateModSelector(Transform contentArea) {
			ConsoleComboBox modSelector = contentArea.Find("Quality").GetComponent<ConsoleComboBox>();
			modSelector.items.Clear();

			// Make the combobox a lot larger
			int xOffset = 200;
			Vector3 offset = new Vector3(xOffset, 0);

			Transform transform = modSelector.transform;
			transform.localPosition -= offset;
			transform.Find("Button_Increase").localPosition += offset;
			transform.Find("Label_Value").localPosition += offset / 2f;
			Transform background = transform.Find("Console_Background");
			background.localPosition += offset / 2f;
			background.GetComponent<UISprite>().width += xOffset;

			EventDelegate.Set(modSelector.onChange, new System.Action(() => SelectMod(modSelector.value)));
			return modSelector;
		}

		[HideFromIl2Cpp]
		private static UIPanel CreateScrollPanel(Transform contentArea) {
			UIPanel panel = NGUITools.AddChild<UIPanel>(contentArea.gameObject);
			panel.gameObject.name = "ScrollPanel";
			panel.baseClipRegion = new Vector4(0, 0, 2000, 520);
			panel.clipOffset = new Vector2(500, -260);
			panel.clipping = UIDrawCall.Clipping.SoftClip;
			panel.depth = 100;
			return panel;
		}

		[HideFromIl2Cpp]
		private static Transform CreateOffsetTransform(UIPanel scrollPanel) {
			GameObject offset = NGUITools.AddChild(scrollPanel.gameObject);
			offset.name = "Offset";
			return offset.transform;
		}

		[HideFromIl2Cpp]
		private GameObject CreateScrollBar(UIPanel scrollPanel) {
			Panel_CustomXPSetup xpModePanel = InterfaceManager.LoadPanel<Panel_CustomXPSetup>();
			GameObject scrollbarParent = xpModePanel.m_Scrollbar;
			GameObject scrollbarPrefab = scrollbarParent.transform.GetChild(0).gameObject;
			GameObject scrollbar = NGUITools.AddChild(gameObject, scrollbarPrefab);
			scrollbar.name = "Scrollbar";
			scrollbar.transform.localPosition = new Vector2(415, -40);

			int height = (int) scrollPanel.height;
			UISlider slider = scrollbar.GetComponentInChildren<UISlider>(true);
			slider.backgroundWidget.GetComponent<UISprite>().height = height;
			slider.foregroundWidget.GetComponent<UISprite>().height = height;
			scrollbar.transform.Find("glow").GetComponent<UISprite>().height = height + 44;

			EventDelegate.Set(slider.onChange, new System.Action(() => OnScroll(slider, true)));

			return scrollbar;
		}

		private void Update() {
			if (currentTab == null)
				return;
			if (InputManager.GetEscapePressed(InterfaceManager.GetPanel<Panel_OptionsMenu>())) {
				InterfaceManager.GetPanel<Panel_OptionsMenu>().OnCancel();
				return;
			}

			InterfaceManager.GetPanel<Panel_OptionsMenu>().UpdateMenuNavigationGeneric(ref selectedIndex, currentTab.menuItems);
			EnsureSelectedSettingVisible();
			UpdateDescriptionLabel();

			if (currentTab.scrollBarHeight > 0) {
				float scroll = InputManager.GetAxisScrollWheel(InterfaceManager.GetPanel<Panel_OptionsMenu>());
				float scrollAmount = 60f / currentTab.scrollBarHeight;
				if (scroll < 0) {
					scrollBarSlider.value += scrollAmount;
				} else if (scroll > 0) {
					scrollBarSlider.value -= scrollAmount;
				}
			}
		}

		[HideFromIl2Cpp]
		private void OnScroll(UISlider slider, bool playSound) {
			scrollPanelOffset.localPosition = new Vector2(0, slider.value * (currentTab?.scrollBarHeight ?? 0));
			if (playSound) {
				GameAudioManager.PlayGUIScroll();
			}
		}

		[HideFromIl2Cpp]
		private void SelectMod(string modName) {
			if (currentTab != null) {
				currentTab.uiGrid.gameObject.active = false;
			}

			selectedIndex = 0;
			currentTab = modTabs[modName];
			currentTab.uiGrid.gameObject.active = true;

			ResizeScrollBar(currentTab);
			EnsureSelectedSettingVisible();
		}

		[HideFromIl2Cpp]
		private void UpdateDescriptionLabel() {
			// The options panel is not registered with InterfaceManager during Awake.
			// Clone its tooltip only once the settings page is actually opened.
			if (!descriptionLabel) {
				var panel = InterfaceManager.GetPanel<Panel_OptionsMenu>();
				if (!panel || !panel.m_OptionDescriptionLabel) return;
				descriptionLabel = Instantiate(panel.m_OptionDescriptionLabel.gameObject, transform).GetComponent<UILabel>();
				descriptionLabel.name = "SurvivalBody setting description";
				descriptionLabel.leftAnchor.target = null;
				descriptionLabel.rightAnchor.target = null;
				descriptionLabel.topAnchor.target = null;
				descriptionLabel.bottomAnchor.target = null;
				descriptionLabel.pivot = UIWidget.Pivot.TopLeft;
				descriptionLabel.alignment = NGUIText.Alignment.Left;
				descriptionLabel.overflowMethod = UILabel.Overflow.ResizeHeight;
				descriptionLabel.gameObject.SetActive(false);
			}
			GameObject setting = currentTab!.menuItems[selectedIndex];
			DescriptionHolder description = setting.GetComponent<DescriptionHolder>();

			if (description == null) {
				descriptionLabel.gameObject.SetActive(false);
				return;
			}

			var camera = NGUITools.FindCameraForLayer(gameObject.layer);
			var controlEdge = modSelector.transform.Find("Button_Increase");
			var controlX = transform.InverseTransformPoint(controlEdge.position).x;
			// Measure NGUI units through its camera. Screen pixels and UI units differ
			// with resolution, UI scaling and aspect ratio.
			var origin = camera.WorldToScreenPoint(transform.position);
			var unit = camera.WorldToScreenPoint(transform.TransformPoint(Vector3.right));
			var pixelsPerUnit = Mathf.Max(0.001f, Mathf.Abs(unit.x - origin.x));
			var viewportRight = (camera.pixelRect.xMax - origin.x) / pixelsPerUnit;
			var columns = SettingsColumnLayout.Calculate(controlX, viewportRight);
			var barBounds = NGUIMath.CalculateRelativeWidgetBounds(transform, scrollBarSlider.backgroundWidget.transform);
			var barPosition = scrollBar.transform.localPosition;
			barPosition.x += columns.ScrollbarX - barBounds.center.x;
			scrollBar.transform.localPosition = barPosition;
			descriptionLabel.width = columns.DescriptionWidth;
			descriptionLabel.text = description.Text;
			var rowY = transform.InverseTransformPoint(setting.transform.position).y;
			var corners = scrollPanel.worldCorners;
			var bottom = transform.InverseTransformPoint(corners[0]).y;
			var top = transform.InverseTransformPoint(corners[1]).y;
			var textTop = Mathf.Clamp(rowY + descriptionLabel.height * 0.5f,
				Mathf.Min(top, bottom + descriptionLabel.height), top);
			descriptionLabel.transform.localPosition = new Vector3(columns.DescriptionX, textTop, 0);
			descriptionLabel.gameObject.SetActive(true);
		}

		[HideFromIl2Cpp]
		private void EnsureSelectedSettingVisible() {
			if (Il2Cpp.Utils.GetMenuMovementVertical(InterfaceManager.GetPanel<Panel_OptionsMenu>(), true, false) == 0f)
				return;

			if (selectedIndex == 0) {
				scrollBarSlider.value = 0;
				return;
			}

			GameObject setting = currentTab!.menuItems[selectedIndex];
			float settingY = -setting.transform.localPosition.y;
			float scrollPanelTop = scrollPanelOffset.localPosition.y + GUIBuilder.gridCellHeight;
			float scrollPanelBottom = scrollPanelOffset.localPosition.y + scrollPanel.height - GUIBuilder.gridCellHeight;

			if (settingY < scrollPanelTop) {
				scrollBarSlider.value += (settingY - scrollPanelTop) / currentTab.scrollBarHeight;
				GameAudioManager.PlayGUIScroll();
			} else if (settingY > scrollPanelBottom) {
				scrollBarSlider.value += (settingY - scrollPanelBottom) / currentTab.scrollBarHeight;
				GameAudioManager.PlayGUIScroll();
			}
		}

		[HideFromIl2Cpp]
		internal void Enable(Panel_OptionsMenu parentMenu) {
			GameAudioManager.PlayGUIButtonClick();
			parentMenu.SetTabActive(gameObject);
		}

		private void OnEnable() {
			ModSettingsMenu.SetSettingsVisible(isMainMenu: InterfaceManager.IsMainMenuEnabled(), visible: true);
			if (modSelector.items.Count > 0) {
				modSelector.items.Sort();

				string modToSelect = previousMod != null && modSelector.items.Contains(previousMod) ? previousMod : modSelector.items[0];
				modSelector.value = modToSelect;
				SelectMod(modToSelect);
			}
		}

		private void OnDisable() {
			ModSettingsMenu.SetSettingsVisible(isMainMenu: InterfaceManager.IsMainMenuEnabled(), visible: false);

			previousMod = modSelector?.value;
			foreach (ModTab tab in modTabs.Values) {
				tab.requiresConfirmation = false;
			}
			SetConfirmButtonVisible(false);
		}

		[HideFromIl2Cpp]
		internal void NotifySettingsNeedConfirmation() {
			currentTab.requiresConfirmation = true;
			SetConfirmButtonVisible(true);
		}

		[HideFromIl2Cpp]
		private void SetConfirmButtonVisible(bool value) {
			Panel_OptionsMenu? optionsMenuPanel = InterfaceManager.GetPanel<Panel_OptionsMenu>();
			if (optionsMenuPanel == null) {
				if (value == true) {
					throw new NullReferenceException($"Could not get {nameof(Panel_OptionsMenu)}");
				}
			} else {
				optionsMenuPanel.m_SettingsNeedConfirmation = value;
			}
		}

		[HideFromIl2Cpp]
		internal void CallOnConfirm() {
			foreach (ModTab tab in modTabs.Values) {
				if (!tab.requiresConfirmation)
					continue;

				tab.requiresConfirmation = false;
				foreach (ModSettingsBase modSettings in tab.modSettings) {
					modSettings.CallOnConfirm();
				}
			}

			SetConfirmButtonVisible(false);
		}

		[HideFromIl2Cpp]
		internal ModTab CreateModTab(string modName) {
			UIGrid grid = CreateUIGrid(modName);
			Il2CppCollections.List<GameObject> menuItems = new Il2CppCollections.List<GameObject>();
			menuItems.Add(modSelector.gameObject);
			ModTab modTab = new ModTab(grid, menuItems);

			grid.onReposition = new System.Action(() => ResizeScrollBar(modTab));

			modTabs.Add(modName, modTab);
			return modTab;
		}

		[HideFromIl2Cpp]
		internal void AddModSelector(string modName) {
			modSelector.items.Add(modName);
		}

		[HideFromIl2Cpp]
		internal void RemoveModSelector(string modName) {
			modSelector.items.Remove(modName);
		}

		[HideFromIl2Cpp]
		private UIGrid CreateUIGrid(string modName) {
			UIGrid uiGrid = NGUITools.AddChild<UIGrid>(scrollPanelOffset.gameObject);
			uiGrid.gameObject.name = "Mod settings grid (" + modName + ")";
			uiGrid.gameObject.SetActive(false);
			uiGrid.arrangement = UIGrid.Arrangement.Vertical;
			uiGrid.cellHeight = GUIBuilder.gridCellHeight;
			uiGrid.hideInactive = true;
			return uiGrid;
		}

		[HideFromIl2Cpp]
		private void ResizeScrollBar(ModTab modTab) {
			//int childCount = modTab.uiGrid.GetChildList().Count;
			int childCount = modTab.uiGrid.transform.childCount;

            if (modTab == currentTab) {
				float absoluteVal = scrollBarSlider.value * modTab.scrollBarHeight;

				float height = childCount * GUIBuilder.gridCellHeight;
				modTab.scrollBarHeight = height - scrollPanel.height;

				ScrollbarThumbResizer thumbResizer = scrollBarSlider.GetComponent<ScrollbarThumbResizer>();
				thumbResizer.SetNumSteps((int) scrollPanel.height, (int) height);

				scrollBarSlider.value = Mathf.Clamp01(absoluteVal / Mathf.Max(1, modTab.scrollBarHeight));
				OnScroll(scrollBarSlider, false);
			} else {
				modTab.scrollBarHeight = childCount * GUIBuilder.gridCellHeight - scrollPanel.height;
			}

			scrollBar.SetActive(currentTab?.scrollBarHeight > 0);
		}
	}
}

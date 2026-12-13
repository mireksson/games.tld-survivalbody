#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.

namespace SurvivalBody.Game.UI.Settings {
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class SectionAttribute : Attribute {
		private string title;
		private bool localize = false;

		public SectionAttribute(string title) {
			this.title = title;
		}

		public string Title {
			get => title;
		}

		public bool Localize {
			get => localize;
			set => localize = value;
		}
	}
}

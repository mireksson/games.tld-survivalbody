#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
namespace SurvivalBody.Game.UI.Settings {
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class DescriptionAttribute : Attribute {
		private string description;
		private bool localize = false;

		public DescriptionAttribute(string description) {
			this.description = description;
		}

		public string Description {
			get => description;
		}

		public bool Localize {
			get => localize;
			set => localize = value;
		}
	}
}

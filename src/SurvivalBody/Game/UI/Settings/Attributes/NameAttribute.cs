#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
namespace SurvivalBody.Game.UI.Settings {
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class NameAttribute : Attribute {
		private string name;
		private bool localize = false;

		public NameAttribute(string name) {
			this.name = name;
		}

		public string Name {
			get => name;
		}

		public bool Localize {
			get => localize;
			set => localize = value;
		}
	}
}

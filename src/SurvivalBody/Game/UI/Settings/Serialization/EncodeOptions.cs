#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
using System;

namespace SurvivalBody.Game.UI.Settings.Serialization
{
	[Flags]
	public enum EncodeOptions
	{
		None = 0,
		PrettyPrint = 1,
		NoTypeHints = 2,
		IncludePublicProperties = 4,
		EnforceHierarchyOrder = 8,

		[Obsolete( "Use EncodeOptions.EnforceHierarchyOrder instead." )]
		EnforceHeirarchyOrder = EnforceHierarchyOrder
	}
}

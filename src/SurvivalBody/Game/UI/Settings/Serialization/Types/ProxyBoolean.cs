#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModSettings (MIT); see THIRD_PARTY_NOTICES.md.
using System;

namespace SurvivalBody.Game.UI.Settings.Serialization
{
	public sealed class ProxyBoolean : Variant
	{
		readonly bool value;


		public ProxyBoolean( bool value )
		{
			this.value = value;
		}


		public override bool ToBoolean( IFormatProvider provider )
		{
			return value;
		}


		public override string ToString( IFormatProvider provider )
		{
			return value ? "true" : "false";
		}
	}
}

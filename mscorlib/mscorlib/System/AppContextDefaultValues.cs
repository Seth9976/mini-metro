using System;

namespace System
{
	// Token: 0x020001A3 RID: 419
	internal static class AppContextDefaultValues
	{
		// Token: 0x06000FA8 RID: 4008 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void PopulateDefaultValues()
		{
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0004302E File Offset: 0x0004122E
		public static bool TryGetSwitchOverride(string switchName, out bool overrideValue)
		{
			overrideValue = false;
			return false;
		}

		// Token: 0x040006D4 RID: 1748
		internal static readonly string SwitchEnforceJapaneseEraYearRanges = "Switch.System.Globalization.EnforceJapaneseEraYearRanges";

		// Token: 0x040006D5 RID: 1749
		internal static readonly string SwitchFormatJapaneseFirstYearAsANumber = "Switch.System.Globalization.FormatJapaneseFirstYearAsANumber";

		// Token: 0x040006D6 RID: 1750
		internal static readonly string SwitchEnforceLegacyJapaneseDateParsing = "Switch.System.Globalization.EnforceLegacyJapaneseDateParsing";
	}
}

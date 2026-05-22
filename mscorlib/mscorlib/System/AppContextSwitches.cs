using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200017C RID: 380
	internal static class AppContextSwitches
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0003ACD8 File Offset: 0x00038ED8
		public static bool NoAsyncCurrentCulture
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AppContextSwitches.GetCachedSwitchValue("Switch.System.Globalization.NoAsyncCurrentCulture", ref AppContextSwitches._noAsyncCurrentCulture);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0003ACE9 File Offset: 0x00038EE9
		public static bool EnforceJapaneseEraYearRanges
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AppContextSwitches.GetCachedSwitchValue(AppContextDefaultValues.SwitchEnforceJapaneseEraYearRanges, ref AppContextSwitches._enforceJapaneseEraYearRanges);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0003ACFA File Offset: 0x00038EFA
		public static bool FormatJapaneseFirstYearAsANumber
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AppContextSwitches.GetCachedSwitchValue(AppContextDefaultValues.SwitchFormatJapaneseFirstYearAsANumber, ref AppContextSwitches._formatJapaneseFirstYearAsANumber);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0003AD0B File Offset: 0x00038F0B
		public static bool EnforceLegacyJapaneseDateParsing
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AppContextSwitches.GetCachedSwitchValue(AppContextDefaultValues.SwitchEnforceLegacyJapaneseDateParsing, ref AppContextSwitches._enforceLegacyJapaneseDateParsing);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0003AD1C File Offset: 0x00038F1C
		public static bool SetActorAsReferenceWhenCopyingClaimsIdentity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AppContextSwitches.GetCachedSwitchValue("Switch.System.Security.ClaimsIdentity.SetActorAsReferenceWhenCopyingClaimsIdentity", ref AppContextSwitches._cloneActor);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003AD2D File Offset: 0x00038F2D
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0003AD34 File Offset: 0x00038F34
		private static bool DisableCaching { get; set; }

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003AD3C File Offset: 0x00038F3C
		static AppContextSwitches()
		{
			bool flag;
			if (AppContext.TryGetSwitch("TestSwitch.LocalAppContext.DisableCaching", out flag))
			{
				AppContextSwitches.DisableCaching = flag;
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003AD5D File Offset: 0x00038F5D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || AppContextSwitches.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0003AD74 File Offset: 0x00038F74
		private static bool GetCachedSwitchValueInternal(string switchName, ref int switchValue)
		{
			bool flag;
			AppContext.TryGetSwitch(switchName, out flag);
			if (AppContextSwitches.DisableCaching)
			{
				return flag;
			}
			switchValue = (flag ? 1 : (-1));
			return flag;
		}

		// Token: 0x040005D2 RID: 1490
		private static int _noAsyncCurrentCulture;

		// Token: 0x040005D3 RID: 1491
		private static int _enforceJapaneseEraYearRanges;

		// Token: 0x040005D4 RID: 1492
		private static int _formatJapaneseFirstYearAsANumber;

		// Token: 0x040005D5 RID: 1493
		private static int _enforceLegacyJapaneseDateParsing;

		// Token: 0x040005D6 RID: 1494
		private static int _cloneActor;
	}
}

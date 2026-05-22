using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A3 RID: 163
	[StaticAccessor("GetQualitySettings()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/Graphics/QualitySettings.h")]
	[NativeHeader("Runtime/Misc/PlayerSettings.h")]
	public sealed class QualitySettings : Object
	{
		// Token: 0x0600025B RID: 603 RVA: 0x000069EC File Offset: 0x00004BEC
		[RequiredByNativeCode]
		internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel)
		{
			Action<int, int> action = QualitySettings.activeQualityLevelChanged;
			if (action != null)
			{
				action(previousQualityLevel, currentQualityLevel);
			}
		}

		// Token: 0x1700007F RID: 127
		// (set) Token: 0x0600025C RID: 604
		public static extern int vSyncCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x0600025D RID: 605
		[NativeName("GetCurrentIndex")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int GetQualityLevel();

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600025E RID: 606
		[NativeProperty("QualitySettingsNames")]
		public static extern string[] names
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600025F RID: 607
		public static extern ColorSpace activeColorSpace
		{
			[StaticAccessor("GetPlayerSettings()", StaticAccessorType.Dot)]
			[NativeName("GetColorSpace")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x040001E0 RID: 480
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<int, int> activeQualityLevelChanged;
	}
}

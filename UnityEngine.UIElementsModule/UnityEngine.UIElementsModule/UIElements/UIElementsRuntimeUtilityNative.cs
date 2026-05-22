using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.UIElements
{
	// Token: 0x02000240 RID: 576
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/UIElementsRuntimeUtilityNative.h")]
	[VisibleToOtherModules(new string[] { "Unity.UIElements" })]
	internal static class UIElementsRuntimeUtilityNative
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x000398B7 File Offset: 0x00037AB7
		[RequiredByNativeCode]
		public static void RepaintOverlayPanels()
		{
			Action repaintOverlayPanelsCallback = UIElementsRuntimeUtilityNative.RepaintOverlayPanelsCallback;
			if (repaintOverlayPanelsCallback != null)
			{
				repaintOverlayPanelsCallback();
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000398CB File Offset: 0x00037ACB
		[RequiredByNativeCode]
		public static void UpdateRuntimePanels()
		{
			Action updateRuntimePanelsCallback = UIElementsRuntimeUtilityNative.UpdateRuntimePanelsCallback;
			if (updateRuntimePanelsCallback != null)
			{
				updateRuntimePanelsCallback();
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000398DF File Offset: 0x00037ADF
		[RequiredByNativeCode]
		public static void RepaintOffscreenPanels()
		{
			Action repaintOffscreenPanelsCallback = UIElementsRuntimeUtilityNative.RepaintOffscreenPanelsCallback;
			if (repaintOffscreenPanelsCallback != null)
			{
				repaintOffscreenPanelsCallback();
			}
		}

		// Token: 0x06000E3A RID: 3642
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void RegisterPlayerloopCallback();

		// Token: 0x06000E3B RID: 3643
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void UnregisterPlayerloopCallback();

		// Token: 0x06000E3C RID: 3644
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void VisualElementCreation();

		// Token: 0x0400073E RID: 1854
		internal static Action RepaintOverlayPanelsCallback;

		// Token: 0x0400073F RID: 1855
		internal static Action UpdateRuntimePanelsCallback;

		// Token: 0x04000740 RID: 1856
		internal static Action RepaintOffscreenPanelsCallback;
	}
}

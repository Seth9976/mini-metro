using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngineInternal.Input
{
	// Token: 0x02000005 RID: 5
	[NativeHeader("Modules/Input/Private/InputInternal.h")]
	[NativeHeader("Modules/Input/Private/InputModuleBindings.h")]
	internal class NativeInputSystem
	{
		// Token: 0x06000004 RID: 4 RVA: 0x0000205C File Offset: 0x0000025C
		[RequiredByNativeCode]
		internal static void NotifyBeforeUpdate(NativeInputUpdateType updateType)
		{
			Action<NativeInputUpdateType> action = NativeInputSystem.onBeforeUpdate;
			bool flag = action != null;
			if (flag)
			{
				action(updateType);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002080 File Offset: 0x00000280
		[RequiredByNativeCode]
		internal unsafe static void NotifyUpdate(NativeInputUpdateType updateType, IntPtr eventBuffer)
		{
			NativeUpdateCallback nativeUpdateCallback = NativeInputSystem.onUpdate;
			NativeInputEventBuffer* ptr = (NativeInputEventBuffer*)eventBuffer.ToPointer();
			bool flag = nativeUpdateCallback == null;
			if (flag)
			{
				ptr->eventCount = 0;
				ptr->sizeInBytes = 0;
			}
			else
			{
				nativeUpdateCallback(updateType, ptr);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020C4 File Offset: 0x000002C4
		[RequiredByNativeCode]
		internal static void NotifyDeviceDiscovered(int deviceId, string deviceDescriptor)
		{
			Action<int, string> action = NativeInputSystem.s_OnDeviceDiscoveredCallback;
			bool flag = action != null;
			if (flag)
			{
				action(deviceId, deviceDescriptor);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020EC File Offset: 0x000002EC
		[RequiredByNativeCode]
		internal static void ShouldRunUpdate(NativeInputUpdateType updateType, out bool retval)
		{
			Func<NativeInputUpdateType, bool> func = NativeInputSystem.onShouldRunUpdate;
			retval = func == null || func(updateType);
		}

		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000008 RID: 8
		internal static extern bool hasDeviceDiscoveredCallback
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		} = false;

		// Token: 0x0400000B RID: 11
		public static NativeUpdateCallback onUpdate;

		// Token: 0x0400000C RID: 12
		public static Action<NativeInputUpdateType> onBeforeUpdate;

		// Token: 0x0400000D RID: 13
		public static Func<NativeInputUpdateType, bool> onShouldRunUpdate;

		// Token: 0x0400000E RID: 14
		private static Action<int, string> s_OnDeviceDiscoveredCallback;
	}
}

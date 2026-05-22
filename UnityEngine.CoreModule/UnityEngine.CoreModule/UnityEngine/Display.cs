using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000096 RID: 150
	[NativeHeader("Runtime/Graphics/DisplayManager.h")]
	[UsedByNativeCode]
	public class Display
	{
		// Token: 0x06000205 RID: 517 RVA: 0x000062D0 File Offset: 0x000044D0
		internal Display()
		{
			this.nativeDisplay = new IntPtr(0);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000062E6 File Offset: 0x000044E6
		internal Display(IntPtr nativeDisplay)
		{
			this.nativeDisplay = nativeDisplay;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000062F8 File Offset: 0x000044F8
		public int renderingWidth
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetRenderingExtImpl(this.nativeDisplay, out num, out num2);
				return num;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00006320 File Offset: 0x00004520
		public int renderingHeight
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetRenderingExtImpl(this.nativeDisplay, out num, out num2);
				return num2;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00006348 File Offset: 0x00004548
		public int systemWidth
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetSystemExtImpl(this.nativeDisplay, out num, out num2);
				return num;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00006370 File Offset: 0x00004570
		public int systemHeight
		{
			get
			{
				int num = 0;
				int num2 = 0;
				Display.GetSystemExtImpl(this.nativeDisplay, out num, out num2);
				return num2;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00006398 File Offset: 0x00004598
		public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates)
		{
			int num = 0;
			int num2 = 0;
			int num3 = (int)inputMouseCoordinates.x;
			int num4 = (int)inputMouseCoordinates.y;
			Vector3 vector;
			vector.z = (float)Display.RelativeMouseAtImpl(num3, num4, out num, out num2);
			vector.x = (float)num;
			vector.y = (float)num2;
			return vector;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000063E8 File Offset: 0x000045E8
		public static Display main
		{
			get
			{
				return Display._mainDisplay;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00006400 File Offset: 0x00004600
		[RequiredByNativeCode]
		internal static void RecreateDisplayList(IntPtr[] nativeDisplay)
		{
			bool flag = nativeDisplay.Length == 0;
			if (!flag)
			{
				Display.displays = new Display[nativeDisplay.Length];
				for (int i = 0; i < nativeDisplay.Length; i++)
				{
					Display.displays[i] = new Display(nativeDisplay[i]);
				}
				Display._mainDisplay = Display.displays[0];
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00006454 File Offset: 0x00004654
		[RequiredByNativeCode]
		internal static void FireDisplaysUpdated()
		{
			bool flag = Display.onDisplaysUpdated != null;
			if (flag)
			{
				Display.onDisplaysUpdated();
			}
		}

		// Token: 0x0600020F RID: 527
		[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h);

		// Token: 0x06000210 RID: 528
		[FreeFunction("UnityDisplayManager_DisplayRenderingResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h);

		// Token: 0x06000211 RID: 529
		[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int RelativeMouseAtImpl(int x, int y, out int rx, out int ry);

		// Token: 0x040001B5 RID: 437
		internal IntPtr nativeDisplay;

		// Token: 0x040001B6 RID: 438
		public static Display[] displays = new Display[]
		{
			new Display()
		};

		// Token: 0x040001B7 RID: 439
		private static Display _mainDisplay = Display.displays[0];

		// Token: 0x040001B8 RID: 440
		private static int m_ActiveEditorGameViewTarget = -1;

		// Token: 0x040001B9 RID: 441
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Display.DisplaysUpdatedDelegate onDisplaysUpdated = null;

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x06000214 RID: 532
		public delegate void DisplaysUpdatedDelegate();
	}
}

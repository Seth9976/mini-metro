using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200014B RID: 331
	[StaticAccessor("GetTimeManager()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/Input/TimeManager.h")]
	public class Time
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060006E6 RID: 1766
		[NativeProperty("CurTime")]
		public static extern float time
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006E7 RID: 1767
		[NativeProperty("TimeSinceSceneLoad")]
		public static extern float timeSinceLevelLoad
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006E8 RID: 1768
		public static extern float deltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006E9 RID: 1769
		public static extern float unscaledTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006EA RID: 1770
		public static extern float unscaledDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006EB RID: 1771
		public static extern int frameCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060006EC RID: 1772
		[NativeProperty("Realtime")]
		public static extern float realtimeSinceStartup
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700014A RID: 330
		// (set) Token: 0x060006ED RID: 1773
		public static extern float captureDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700014B RID: 331
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00010D77 File Offset: 0x0000EF77
		public static int captureFramerate
		{
			set
			{
				Time.captureDeltaTime = ((value == 0) ? 0f : (1f / (float)value));
			}
		}
	}
}

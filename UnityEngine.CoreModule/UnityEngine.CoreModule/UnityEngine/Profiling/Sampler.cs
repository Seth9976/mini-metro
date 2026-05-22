using System;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x02000164 RID: 356
	[UsedByNativeCode]
	[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
	public class Sampler
	{
		// Token: 0x060007A3 RID: 1955 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		internal Sampler()
		{
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001206B File Offset: 0x0001026B
		internal Sampler(IntPtr ptr)
		{
			this.m_Ptr = ptr;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001207C File Offset: 0x0001027C
		public bool isValid
		{
			get
			{
				return this.m_Ptr != IntPtr.Zero;
			}
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000120A0 File Offset: 0x000102A0
		public Recorder GetRecorder()
		{
			ProfilerRecorderHandle profilerRecorderHandle = new ProfilerRecorderHandle((ulong)this.m_Ptr.ToInt64());
			return new Recorder(profilerRecorderHandle);
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000120CC File Offset: 0x000102CC
		public static Sampler Get(string name)
		{
			IntPtr marker = ProfilerUnsafeUtility.GetMarker(name);
			bool flag = marker == IntPtr.Zero;
			Sampler sampler;
			if (flag)
			{
				sampler = Sampler.s_InvalidSampler;
			}
			else
			{
				sampler = new Sampler(marker);
			}
			return sampler;
		}

		// Token: 0x0400055E RID: 1374
		internal IntPtr m_Ptr;

		// Token: 0x0400055F RID: 1375
		internal static Sampler s_InvalidSampler = new Sampler();
	}
}

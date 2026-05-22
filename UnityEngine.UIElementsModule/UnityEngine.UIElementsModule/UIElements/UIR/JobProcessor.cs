using System;
using System.Runtime.CompilerServices;
using Unity.Jobs;
using UnityEngine.Bindings;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003A4 RID: 932
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/Renderer/UIRendererJobProcessor.h")]
	internal static class JobProcessor
	{
		// Token: 0x06001907 RID: 6407 RVA: 0x00069260 File Offset: 0x00067460
		internal static JobHandle ScheduleNudgeJobs(IntPtr buffer, int jobCount)
		{
			JobHandle jobHandle;
			JobProcessor.ScheduleNudgeJobs_Injected(buffer, jobCount, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00069278 File Offset: 0x00067478
		internal static JobHandle ScheduleConvertMeshJobs(IntPtr buffer, int jobCount)
		{
			JobHandle jobHandle;
			JobProcessor.ScheduleConvertMeshJobs_Injected(buffer, jobCount, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00069290 File Offset: 0x00067490
		internal static JobHandle ScheduleCopyClosingMeshJobs(IntPtr buffer, int jobCount)
		{
			JobHandle jobHandle;
			JobProcessor.ScheduleCopyClosingMeshJobs_Injected(buffer, jobCount, out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600190A RID: 6410
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ScheduleNudgeJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret);

		// Token: 0x0600190B RID: 6411
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ScheduleConvertMeshJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret);

		// Token: 0x0600190C RID: 6412
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ScheduleCopyClosingMeshJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret);
	}
}

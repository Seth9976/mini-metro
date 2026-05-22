using System;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Scripting;

namespace Unity.Collections
{
	// Token: 0x02000045 RID: 69
	[NativeClass(null)]
	internal struct NativeArrayDisposeJob : IJob
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00002F69 File Offset: 0x00001169
		public void Execute()
		{
			this.Data.Dispose();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002F78 File Offset: 0x00001178
		[RequiredByNativeCode]
		internal static void RegisterNativeArrayDisposeJobReflectionData()
		{
			IJobExtensions.EarlyJobInit<NativeArrayDisposeJob>();
		}

		// Token: 0x040000C8 RID: 200
		internal NativeArrayDispose Data;
	}
}

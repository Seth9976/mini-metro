using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007D RID: 125
	[NativeHeader("Runtime/Export/Camera/CullingGroup.bindings.h")]
	[StructLayout(0)]
	public class CullingGroup
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00003BD8 File Offset: 0x00001DD8
		[RequiredByNativeCode]
		private unsafe static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count)
		{
			CullingGroupEvent* ptr = (CullingGroupEvent*)eventsPtr.ToPointer();
			bool flag = cullingGroup.m_OnStateChanged == null;
			if (!flag)
			{
				for (int i = 0; i < count; i++)
				{
					cullingGroup.m_OnStateChanged(ptr[i]);
				}
			}
		}

		// Token: 0x04000174 RID: 372
		internal IntPtr m_Ptr;

		// Token: 0x04000175 RID: 373
		private CullingGroup.StateChanged m_OnStateChanged;

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x0600014C RID: 332
		public delegate void StateChanged(CullingGroupEvent sphere);
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.Bindings;

namespace UnityEngine.Networking
{
	// Token: 0x02000007 RID: 7
	[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerBuffer.h")]
	[StructLayout(0)]
	public sealed class DownloadHandlerBuffer : DownloadHandler
	{
		// Token: 0x0600002D RID: 45
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create(DownloadHandlerBuffer obj);

		// Token: 0x0600002E RID: 46 RVA: 0x00002CC5 File Offset: 0x00000EC5
		private void InternalCreateBuffer()
		{
			this.m_Ptr = DownloadHandlerBuffer.Create(this);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public DownloadHandlerBuffer()
		{
			this.InternalCreateBuffer();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002CE8 File Offset: 0x00000EE8
		protected override NativeArray<byte> GetNativeData()
		{
			return DownloadHandler.InternalGetNativeArray(this, ref this.m_NativeData);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002D06 File Offset: 0x00000F06
		public override void Dispose()
		{
			DownloadHandler.DisposeNativeArray(ref this.m_NativeData);
			base.Dispose();
		}

		// Token: 0x04000015 RID: 21
		private NativeArray<byte> m_NativeData;
	}
}

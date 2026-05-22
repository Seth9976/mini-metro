using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200018A RID: 394
	public class ISteamMatchmakingPingResponse
	{
		// Token: 0x060008E9 RID: 2281 RVA: 0x0000D420 File Offset: 0x0000B620
		public ISteamMatchmakingPingResponse(ISteamMatchmakingPingResponse.ServerResponded onServerResponded, ISteamMatchmakingPingResponse.ServerFailedToRespond onServerFailedToRespond)
		{
			if (onServerResponded == null || onServerFailedToRespond == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ServerResponded = onServerResponded;
			this.m_ServerFailedToRespond = onServerFailedToRespond;
			this.m_VTable = new ISteamMatchmakingPingResponse.VTable
			{
				m_VTServerResponded = new ISteamMatchmakingPingResponse.InternalServerResponded(this.InternalOnServerResponded),
				m_VTServerFailedToRespond = new ISteamMatchmakingPingResponse.InternalServerFailedToRespond(this.InternalOnServerFailedToRespond)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingPingResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingPingResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		~ISteamMatchmakingPingResponse()
		{
			if (this.m_pVTable != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pVTable);
			}
			if (this.m_pGCHandle.IsAllocated)
			{
				this.m_pGCHandle.Free();
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0000D51C File Offset: 0x0000B71C
		private void InternalOnServerResponded(gameserveritem_t server)
		{
			this.m_ServerResponded(server);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0000D52A File Offset: 0x0000B72A
		private void InternalOnServerFailedToRespond()
		{
			this.m_ServerFailedToRespond();
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0000D537 File Offset: 0x0000B737
		public static explicit operator IntPtr(ISteamMatchmakingPingResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000AC0 RID: 2752
		private ISteamMatchmakingPingResponse.VTable m_VTable;

		// Token: 0x04000AC1 RID: 2753
		private IntPtr m_pVTable;

		// Token: 0x04000AC2 RID: 2754
		private GCHandle m_pGCHandle;

		// Token: 0x04000AC3 RID: 2755
		private ISteamMatchmakingPingResponse.ServerResponded m_ServerResponded;

		// Token: 0x04000AC4 RID: 2756
		private ISteamMatchmakingPingResponse.ServerFailedToRespond m_ServerFailedToRespond;

		// Token: 0x0200018B RID: 395
		// (Invoke) Token: 0x060008EF RID: 2287
		public delegate void ServerResponded(gameserveritem_t server);

		// Token: 0x0200018C RID: 396
		// (Invoke) Token: 0x060008F3 RID: 2291
		public delegate void ServerFailedToRespond();

		// Token: 0x0200018D RID: 397
		// (Invoke) Token: 0x060008F7 RID: 2295
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void InternalServerResponded(gameserveritem_t server);

		// Token: 0x0200018E RID: 398
		// (Invoke) Token: 0x060008FB RID: 2299
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void InternalServerFailedToRespond();

		// Token: 0x0200018F RID: 399
		[StructLayout(0)]
		private class VTable
		{
			// Token: 0x04000AC5 RID: 2757
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPingResponse.InternalServerResponded m_VTServerResponded;

			// Token: 0x04000AC6 RID: 2758
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPingResponse.InternalServerFailedToRespond m_VTServerFailedToRespond;
		}
	}
}

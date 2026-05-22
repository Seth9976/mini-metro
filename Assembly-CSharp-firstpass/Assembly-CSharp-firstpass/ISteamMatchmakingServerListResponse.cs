using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000182 RID: 386
	public class ISteamMatchmakingServerListResponse
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0000D25C File Offset: 0x0000B45C
		public ISteamMatchmakingServerListResponse(ISteamMatchmakingServerListResponse.ServerResponded onServerResponded, ISteamMatchmakingServerListResponse.ServerFailedToRespond onServerFailedToRespond, ISteamMatchmakingServerListResponse.RefreshComplete onRefreshComplete)
		{
			if (onServerResponded == null || onServerFailedToRespond == null || onRefreshComplete == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ServerResponded = onServerResponded;
			this.m_ServerFailedToRespond = onServerFailedToRespond;
			this.m_RefreshComplete = onRefreshComplete;
			this.m_VTable = new ISteamMatchmakingServerListResponse.VTable
			{
				m_VTServerResponded = new ISteamMatchmakingServerListResponse.InternalServerResponded(this.InternalOnServerResponded),
				m_VTServerFailedToRespond = new ISteamMatchmakingServerListResponse.InternalServerFailedToRespond(this.InternalOnServerFailedToRespond),
				m_VTRefreshComplete = new ISteamMatchmakingServerListResponse.InternalRefreshComplete(this.InternalOnRefreshComplete)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingServerListResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingServerListResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0000D318 File Offset: 0x0000B518
		~ISteamMatchmakingServerListResponse()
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

		// Token: 0x060008CC RID: 2252 RVA: 0x0000D374 File Offset: 0x0000B574
		private void InternalOnServerResponded(HServerListRequest hRequest, int iServer)
		{
			try
			{
				this.m_ServerResponded(hRequest, iServer);
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		private void InternalOnServerFailedToRespond(HServerListRequest hRequest, int iServer)
		{
			try
			{
				this.m_ServerFailedToRespond(hRequest, iServer);
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0000D3DC File Offset: 0x0000B5DC
		private void InternalOnRefreshComplete(HServerListRequest hRequest, EMatchMakingServerResponse response)
		{
			try
			{
				this.m_RefreshComplete(hRequest, response);
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0000D410 File Offset: 0x0000B610
		public static explicit operator IntPtr(ISteamMatchmakingServerListResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000AB7 RID: 2743
		private ISteamMatchmakingServerListResponse.VTable m_VTable;

		// Token: 0x04000AB8 RID: 2744
		private IntPtr m_pVTable;

		// Token: 0x04000AB9 RID: 2745
		private GCHandle m_pGCHandle;

		// Token: 0x04000ABA RID: 2746
		private ISteamMatchmakingServerListResponse.ServerResponded m_ServerResponded;

		// Token: 0x04000ABB RID: 2747
		private ISteamMatchmakingServerListResponse.ServerFailedToRespond m_ServerFailedToRespond;

		// Token: 0x04000ABC RID: 2748
		private ISteamMatchmakingServerListResponse.RefreshComplete m_RefreshComplete;

		// Token: 0x02000183 RID: 387
		// (Invoke) Token: 0x060008D1 RID: 2257
		public delegate void ServerResponded(HServerListRequest hRequest, int iServer);

		// Token: 0x02000184 RID: 388
		// (Invoke) Token: 0x060008D5 RID: 2261
		public delegate void ServerFailedToRespond(HServerListRequest hRequest, int iServer);

		// Token: 0x02000185 RID: 389
		// (Invoke) Token: 0x060008D9 RID: 2265
		public delegate void RefreshComplete(HServerListRequest hRequest, EMatchMakingServerResponse response);

		// Token: 0x02000186 RID: 390
		// (Invoke) Token: 0x060008DD RID: 2269
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void InternalServerResponded(HServerListRequest hRequest, int iServer);

		// Token: 0x02000187 RID: 391
		// (Invoke) Token: 0x060008E1 RID: 2273
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void InternalServerFailedToRespond(HServerListRequest hRequest, int iServer);

		// Token: 0x02000188 RID: 392
		// (Invoke) Token: 0x060008E5 RID: 2277
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate void InternalRefreshComplete(HServerListRequest hRequest, EMatchMakingServerResponse response);

		// Token: 0x02000189 RID: 393
		[StructLayout(0)]
		private class VTable
		{
			// Token: 0x04000ABD RID: 2749
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalServerResponded m_VTServerResponded;

			// Token: 0x04000ABE RID: 2750
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalServerFailedToRespond m_VTServerFailedToRespond;

			// Token: 0x04000ABF RID: 2751
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalRefreshComplete m_VTRefreshComplete;
		}
	}
}

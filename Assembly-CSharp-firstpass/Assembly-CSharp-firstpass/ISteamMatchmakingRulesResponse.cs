using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000198 RID: 408
	public class ISteamMatchmakingRulesResponse
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x0000D698 File Offset: 0x0000B898
		public ISteamMatchmakingRulesResponse(ISteamMatchmakingRulesResponse.RulesResponded onRulesResponded, ISteamMatchmakingRulesResponse.RulesFailedToRespond onRulesFailedToRespond, ISteamMatchmakingRulesResponse.RulesRefreshComplete onRulesRefreshComplete)
		{
			if (onRulesResponded == null || onRulesFailedToRespond == null || onRulesRefreshComplete == null)
			{
				throw new ArgumentNullException();
			}
			this.m_RulesResponded = onRulesResponded;
			this.m_RulesFailedToRespond = onRulesFailedToRespond;
			this.m_RulesRefreshComplete = onRulesRefreshComplete;
			this.m_VTable = new ISteamMatchmakingRulesResponse.VTable
			{
				m_VTRulesResponded = new ISteamMatchmakingRulesResponse.InternalRulesResponded(this.InternalOnRulesResponded),
				m_VTRulesFailedToRespond = new ISteamMatchmakingRulesResponse.InternalRulesFailedToRespond(this.InternalOnRulesFailedToRespond),
				m_VTRulesRefreshComplete = new ISteamMatchmakingRulesResponse.InternalRulesRefreshComplete(this.InternalOnRulesRefreshComplete)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingRulesResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingRulesResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0000D754 File Offset: 0x0000B954
		~ISteamMatchmakingRulesResponse()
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

		// Token: 0x06000920 RID: 2336 RVA: 0x0000D7B0 File Offset: 0x0000B9B0
		private void InternalOnRulesResponded(IntPtr pchRule, IntPtr pchValue)
		{
			this.m_RulesResponded(InteropHelp.PtrToStringUTF8(pchRule), InteropHelp.PtrToStringUTF8(pchValue));
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0000D7C9 File Offset: 0x0000B9C9
		private void InternalOnRulesFailedToRespond()
		{
			this.m_RulesFailedToRespond();
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0000D7D6 File Offset: 0x0000B9D6
		private void InternalOnRulesRefreshComplete()
		{
			this.m_RulesRefreshComplete();
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0000D7E3 File Offset: 0x0000B9E3
		public static explicit operator IntPtr(ISteamMatchmakingRulesResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000AD0 RID: 2768
		private ISteamMatchmakingRulesResponse.VTable m_VTable;

		// Token: 0x04000AD1 RID: 2769
		private IntPtr m_pVTable;

		// Token: 0x04000AD2 RID: 2770
		private GCHandle m_pGCHandle;

		// Token: 0x04000AD3 RID: 2771
		private ISteamMatchmakingRulesResponse.RulesResponded m_RulesResponded;

		// Token: 0x04000AD4 RID: 2772
		private ISteamMatchmakingRulesResponse.RulesFailedToRespond m_RulesFailedToRespond;

		// Token: 0x04000AD5 RID: 2773
		private ISteamMatchmakingRulesResponse.RulesRefreshComplete m_RulesRefreshComplete;

		// Token: 0x02000199 RID: 409
		// (Invoke) Token: 0x06000925 RID: 2341
		public delegate void RulesResponded(string pchRule, string pchValue);

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x06000929 RID: 2345
		public delegate void RulesFailedToRespond();

		// Token: 0x0200019B RID: 411
		// (Invoke) Token: 0x0600092D RID: 2349
		public delegate void RulesRefreshComplete();

		// Token: 0x0200019C RID: 412
		// (Invoke) Token: 0x06000931 RID: 2353
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate void InternalRulesResponded(IntPtr pchRule, IntPtr pchValue);

		// Token: 0x0200019D RID: 413
		// (Invoke) Token: 0x06000935 RID: 2357
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate void InternalRulesFailedToRespond();

		// Token: 0x0200019E RID: 414
		// (Invoke) Token: 0x06000939 RID: 2361
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate void InternalRulesRefreshComplete();

		// Token: 0x0200019F RID: 415
		[StructLayout(0)]
		private class VTable
		{
			// Token: 0x04000AD6 RID: 2774
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesResponded m_VTRulesResponded;

			// Token: 0x04000AD7 RID: 2775
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesFailedToRespond m_VTRulesFailedToRespond;

			// Token: 0x04000AD8 RID: 2776
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesRefreshComplete m_VTRulesRefreshComplete;
		}
	}
}

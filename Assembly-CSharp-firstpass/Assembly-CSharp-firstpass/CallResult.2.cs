using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000179 RID: 377
	public sealed class CallResult<T> : CallResult, IDisposable
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060008A3 RID: 2211 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		// (remove) Token: 0x060008A4 RID: 2212 RVA: 0x0000CC04 File Offset: 0x0000AE04
		private event CallResult<T>.APIDispatchDelegate m_Func;

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0000CC39 File Offset: 0x0000AE39
		public SteamAPICall_t Handle
		{
			get
			{
				return this.m_hAPICall;
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0000CC41 File Offset: 0x0000AE41
		public static CallResult<T> Create(CallResult<T>.APIDispatchDelegate func = null)
		{
			return new CallResult<T>(func);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0000CC49 File Offset: 0x0000AE49
		public CallResult(CallResult<T>.APIDispatchDelegate func = null)
		{
			this.m_Func = func;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0000CC64 File Offset: 0x0000AE64
		~CallResult()
		{
			this.Dispose();
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0000CC90 File Offset: 0x0000AE90
		public void Dispose()
		{
			if (this.m_bDisposed)
			{
				return;
			}
			GC.SuppressFinalize(this);
			this.Cancel();
			this.m_bDisposed = true;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		public void Set(SteamAPICall_t hAPICall, CallResult<T>.APIDispatchDelegate func = null)
		{
			if (func != null)
			{
				this.m_Func = func;
			}
			if (this.m_Func == null)
			{
				throw new Exception("CallResult function was null, you must either set it in the CallResult Constructor or via Set()");
			}
			if (this.m_hAPICall != SteamAPICall_t.Invalid)
			{
				CallbackDispatcher.Unregister(this.m_hAPICall, this);
			}
			this.m_hAPICall = hAPICall;
			if (hAPICall != SteamAPICall_t.Invalid)
			{
				CallbackDispatcher.Register(hAPICall, this);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0000CD13 File Offset: 0x0000AF13
		public bool IsActive()
		{
			return this.m_hAPICall != SteamAPICall_t.Invalid;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0000CD25 File Offset: 0x0000AF25
		public void Cancel()
		{
			if (this.IsActive())
			{
				CallbackDispatcher.Unregister(this.m_hAPICall, this);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0000CB6B File Offset: 0x0000AD6B
		internal override Type GetCallbackType()
		{
			return typeof(T);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		internal override void OnRunCallResult(IntPtr pvParam, bool bFailed, ulong hSteamAPICall_)
		{
			if ((SteamAPICall_t)hSteamAPICall_ == this.m_hAPICall)
			{
				try
				{
					this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))), bFailed);
				}
				catch (Exception ex)
				{
					CallbackDispatcher.ExceptionHandler(ex);
				}
			}
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0000CD98 File Offset: 0x0000AF98
		internal override void SetUnregistered()
		{
			this.m_hAPICall = SteamAPICall_t.Invalid;
		}

		// Token: 0x04000AAF RID: 2735
		private SteamAPICall_t m_hAPICall = SteamAPICall_t.Invalid;

		// Token: 0x04000AB0 RID: 2736
		private bool m_bDisposed;

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x060008B1 RID: 2225
		public delegate void APIDispatchDelegate(T param, bool bIOFailure);
	}
}

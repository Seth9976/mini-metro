using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000176 RID: 374
	public sealed class Callback<T> : Callback, IDisposable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600088E RID: 2190 RVA: 0x0000CA38 File Offset: 0x0000AC38
		// (remove) Token: 0x0600088F RID: 2191 RVA: 0x0000CA70 File Offset: 0x0000AC70
		private event Callback<T>.DispatchDelegate m_Func;

		// Token: 0x06000890 RID: 2192 RVA: 0x0000CAA5 File Offset: 0x0000ACA5
		public static Callback<T> Create(Callback<T>.DispatchDelegate func)
		{
			return new Callback<T>(func, false);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0000CAAE File Offset: 0x0000ACAE
		public static Callback<T> CreateGameServer(Callback<T>.DispatchDelegate func)
		{
			return new Callback<T>(func, true);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0000CAB7 File Offset: 0x0000ACB7
		public Callback(Callback<T>.DispatchDelegate func, bool bGameServer = false)
		{
			this.m_bGameServer = bGameServer;
			this.Register(func);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		~Callback()
		{
			this.Dispose();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		public void Dispose()
		{
			if (this.m_bDisposed)
			{
				return;
			}
			GC.SuppressFinalize(this);
			if (this.m_bIsRegistered)
			{
				this.Unregister();
			}
			this.m_bDisposed = true;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0000CB22 File Offset: 0x0000AD22
		public void Register(Callback<T>.DispatchDelegate func)
		{
			if (func == null)
			{
				throw new Exception("Callback function must not be null.");
			}
			if (this.m_bIsRegistered)
			{
				this.Unregister();
			}
			this.m_Func = func;
			CallbackDispatcher.Register(this);
			this.m_bIsRegistered = true;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0000CB54 File Offset: 0x0000AD54
		public void Unregister()
		{
			CallbackDispatcher.Unregister(this);
			this.m_bIsRegistered = false;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0000CB63 File Offset: 0x0000AD63
		public override bool IsGameServer
		{
			get
			{
				return this.m_bGameServer;
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0000CB6B File Offset: 0x0000AD6B
		internal override Type GetCallbackType()
		{
			return typeof(T);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0000CB78 File Offset: 0x0000AD78
		internal override void OnRunCallback(IntPtr pvParam)
		{
			try
			{
				this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))));
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		internal override void SetUnregistered()
		{
			this.m_bIsRegistered = false;
		}

		// Token: 0x04000AAB RID: 2731
		private bool m_bGameServer;

		// Token: 0x04000AAC RID: 2732
		private bool m_bIsRegistered;

		// Token: 0x04000AAD RID: 2733
		private bool m_bDisposed;

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x0600089C RID: 2204
		public delegate void DispatchDelegate(T param);
	}
}

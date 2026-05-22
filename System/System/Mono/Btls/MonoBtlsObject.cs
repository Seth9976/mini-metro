using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Threading;

namespace Mono.Btls
{
	// Token: 0x020000B6 RID: 182
	internal abstract class MonoBtlsObject : IDisposable
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000AE8E File Offset: 0x0000908E
		internal MonoBtlsObject(MonoBtlsObject.MonoBtlsHandle handle)
		{
			this.handle = handle;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000AE9D File Offset: 0x0000909D
		internal MonoBtlsObject.MonoBtlsHandle Handle
		{
			get
			{
				this.CheckThrow();
				return this.handle;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000AEAB File Offset: 0x000090AB
		public bool IsValid
		{
			get
			{
				return this.handle != null && !this.handle.IsInvalid;
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000AEC5 File Offset: 0x000090C5
		protected void CheckThrow()
		{
			if (this.lastError != null)
			{
				throw this.lastError;
			}
			if (this.handle == null || this.handle.IsInvalid)
			{
				throw new ObjectDisposedException("MonoBtlsSsl");
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000AEF6 File Offset: 0x000090F6
		protected Exception SetException(Exception ex)
		{
			if (this.lastError == null)
			{
				this.lastError = ex;
			}
			return ex;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000AF08 File Offset: 0x00009108
		protected void CheckError(bool ok, [CallerMemberName] string callerName = null)
		{
			if (ok)
			{
				return;
			}
			if (callerName != null)
			{
				throw new CryptographicException(string.Concat(new string[]
				{
					"`",
					base.GetType().Name,
					".",
					callerName,
					"` failed."
				}));
			}
			throw new CryptographicException();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000AF5C File Offset: 0x0000915C
		protected void CheckError(int ret, [CallerMemberName] string callerName = null)
		{
			this.CheckError(ret == 1, callerName);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000AF6C File Offset: 0x0000916C
		protected internal void CheckLastError([CallerMemberName] string callerName = null)
		{
			Exception ex = Interlocked.Exchange<Exception>(ref this.lastError, null);
			if (ex == null)
			{
				return;
			}
			if (ex is AuthenticationException || ex is NotSupportedException)
			{
				throw ex;
			}
			string text;
			if (callerName != null)
			{
				text = string.Concat(new string[]
				{
					"Caught unhandled exception in `",
					base.GetType().Name,
					".",
					callerName,
					"`."
				});
			}
			else
			{
				text = "Caught unhandled exception.";
			}
			throw new CryptographicException(text, ex);
		}

		// Token: 0x060002E8 RID: 744
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_free(IntPtr data);

		// Token: 0x060002E9 RID: 745 RVA: 0x0000AFE4 File Offset: 0x000091E4
		protected void FreeDataPtr(IntPtr data)
		{
			MonoBtlsObject.mono_btls_free(data);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void Close()
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000AFEC File Offset: 0x000091EC
		protected void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					if (this.handle != null)
					{
						this.Close();
						this.handle.Dispose();
						this.handle = null;
					}
				}
				finally
				{
					ObjectDisposedException ex = new ObjectDisposedException(base.GetType().Name);
					Interlocked.CompareExchange<Exception>(ref this.lastError, ex, null);
				}
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000B050 File Offset: 0x00009250
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000B060 File Offset: 0x00009260
		~MonoBtlsObject()
		{
			this.Dispose(false);
		}

		// Token: 0x040002F8 RID: 760
		private MonoBtlsObject.MonoBtlsHandle handle;

		// Token: 0x040002F9 RID: 761
		private Exception lastError;

		// Token: 0x020000B7 RID: 183
		protected internal abstract class MonoBtlsHandle : SafeHandle
		{
			// Token: 0x060002EE RID: 750 RVA: 0x0000B090 File Offset: 0x00009290
			internal MonoBtlsHandle(IntPtr handle, bool ownsHandle)
				: base(handle, ownsHandle)
			{
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060002EF RID: 751 RVA: 0x0000B09A File Offset: 0x0000929A
			public override bool IsInvalid
			{
				get
				{
					return this.handle == IntPtr.Zero;
				}
			}
		}
	}
}

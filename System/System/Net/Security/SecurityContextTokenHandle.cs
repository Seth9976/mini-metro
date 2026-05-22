using System;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net.Security
{
	// Token: 0x020005FE RID: 1534
	internal sealed class SecurityContextTokenHandle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060028CD RID: 10445 RVA: 0x000A18B8 File Offset: 0x0009FAB8
		private SecurityContextTokenHandle()
		{
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000A18C0 File Offset: 0x0009FAC0
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this._disposed) != 1 || global::Interop.Kernel32.CloseHandle(this.handle);
		}

		// Token: 0x04001AF8 RID: 6904
		private int _disposed;
	}
}

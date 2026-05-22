using System;
using Microsoft.Win32.SafeHandles;

namespace System.Net.Security
{
	// Token: 0x020005F3 RID: 1523
	internal sealed class SafeFreeCertContext : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060028A3 RID: 10403 RVA: 0x0009E5BE File Offset: 0x0009C7BE
		internal SafeFreeCertContext()
			: base(true)
		{
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000A0EEF File Offset: 0x0009F0EF
		internal void Set(IntPtr value)
		{
			this.handle = value;
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000A1000 File Offset: 0x0009F200
		protected override bool ReleaseHandle()
		{
			global::Interop.Crypt32.CertFreeCertificateContext(this.handle);
			return true;
		}
	}
}

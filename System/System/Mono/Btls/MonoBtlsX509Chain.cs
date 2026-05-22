using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000CC RID: 204
	internal class MonoBtlsX509Chain : MonoBtlsObject
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000CB0B File Offset: 0x0000AD0B
		internal new MonoBtlsX509Chain.BoringX509ChainHandle Handle
		{
			get
			{
				return (MonoBtlsX509Chain.BoringX509ChainHandle)base.Handle;
			}
		}

		// Token: 0x0600039B RID: 923
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_chain_new();

		// Token: 0x0600039C RID: 924
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_chain_get_count(IntPtr handle);

		// Token: 0x0600039D RID: 925
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_chain_get_cert(IntPtr Handle, int index);

		// Token: 0x0600039E RID: 926
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_chain_add_cert(IntPtr chain, IntPtr x509);

		// Token: 0x0600039F RID: 927
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_chain_up_ref(IntPtr handle);

		// Token: 0x060003A0 RID: 928
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_chain_free(IntPtr handle);

		// Token: 0x060003A1 RID: 929 RVA: 0x0000CB18 File Offset: 0x0000AD18
		public MonoBtlsX509Chain()
			: base(new MonoBtlsX509Chain.BoringX509ChainHandle(MonoBtlsX509Chain.mono_btls_x509_chain_new()))
		{
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00009ED2 File Offset: 0x000080D2
		internal MonoBtlsX509Chain(MonoBtlsX509Chain.BoringX509ChainHandle handle)
			: base(handle)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000CB2A File Offset: 0x0000AD2A
		public int Count
		{
			get
			{
				return MonoBtlsX509Chain.mono_btls_x509_chain_get_count(this.Handle.DangerousGetHandle());
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		public MonoBtlsX509 GetCertificate(int index)
		{
			if (index >= this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			IntPtr intPtr = MonoBtlsX509Chain.mono_btls_x509_chain_get_cert(this.Handle.DangerousGetHandle(), index);
			base.CheckError(intPtr != IntPtr.Zero, "GetCertificate");
			return new MonoBtlsX509(new MonoBtlsX509.BoringX509Handle(intPtr));
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000CB8B File Offset: 0x0000AD8B
		public void AddCertificate(MonoBtlsX509 x509)
		{
			MonoBtlsX509Chain.mono_btls_x509_chain_add_cert(this.Handle.DangerousGetHandle(), x509.Handle.DangerousGetHandle());
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000CBAC File Offset: 0x0000ADAC
		internal MonoBtlsX509Chain Copy()
		{
			IntPtr intPtr = MonoBtlsX509Chain.mono_btls_x509_chain_up_ref(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "Copy");
			return new MonoBtlsX509Chain(new MonoBtlsX509Chain.BoringX509ChainHandle(intPtr));
		}

		// Token: 0x020000CD RID: 205
		internal class BoringX509ChainHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060003A7 RID: 935 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509ChainHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060003A8 RID: 936 RVA: 0x0000CBEB File Offset: 0x0000ADEB
			protected override bool ReleaseHandle()
			{
				MonoBtlsX509Chain.mono_btls_x509_chain_free(this.handle);
				return true;
			}
		}
	}
}

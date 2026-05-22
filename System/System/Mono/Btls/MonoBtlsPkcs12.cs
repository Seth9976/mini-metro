using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Mono.Btls
{
	// Token: 0x020000B8 RID: 184
	internal class MonoBtlsPkcs12 : MonoBtlsObject
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000B0AC File Offset: 0x000092AC
		internal new MonoBtlsPkcs12.BoringPkcs12Handle Handle
		{
			get
			{
				return (MonoBtlsPkcs12.BoringPkcs12Handle)base.Handle;
			}
		}

		// Token: 0x060002F1 RID: 753
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_pkcs12_free(IntPtr handle);

		// Token: 0x060002F2 RID: 754
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_pkcs12_new();

		// Token: 0x060002F3 RID: 755
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_pkcs12_get_count(IntPtr handle);

		// Token: 0x060002F4 RID: 756
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_pkcs12_get_cert(IntPtr Handle, int index);

		// Token: 0x060002F5 RID: 757
		[DllImport("libmono-btls-shared")]
		private unsafe static extern int mono_btls_pkcs12_import(IntPtr chain, void* data, int len, SafePasswordHandle password);

		// Token: 0x060002F6 RID: 758
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_pkcs12_has_private_key(IntPtr pkcs12);

		// Token: 0x060002F7 RID: 759
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_pkcs12_get_private_key(IntPtr pkcs12);

		// Token: 0x060002F8 RID: 760 RVA: 0x0000B0B9 File Offset: 0x000092B9
		internal MonoBtlsPkcs12()
			: base(new MonoBtlsPkcs12.BoringPkcs12Handle(MonoBtlsPkcs12.mono_btls_pkcs12_new()))
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000B0CB File Offset: 0x000092CB
		public int Count
		{
			get
			{
				return MonoBtlsPkcs12.mono_btls_pkcs12_get_count(this.Handle.DangerousGetHandle());
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000B0E0 File Offset: 0x000092E0
		public MonoBtlsX509 GetCertificate(int index)
		{
			if (index >= this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			IntPtr intPtr = MonoBtlsPkcs12.mono_btls_pkcs12_get_cert(this.Handle.DangerousGetHandle(), index);
			base.CheckError(intPtr != IntPtr.Zero, "GetCertificate");
			return new MonoBtlsX509(new MonoBtlsX509.BoringX509Handle(intPtr));
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000B130 File Offset: 0x00009330
		public unsafe void Import(byte[] buffer, SafePasswordHandle password)
		{
			fixed (byte[] array = buffer)
			{
				void* ptr;
				if (buffer == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = (void*)(&array[0]);
				}
				int num = MonoBtlsPkcs12.mono_btls_pkcs12_import(this.Handle.DangerousGetHandle(), ptr, buffer.Length, password);
				base.CheckError(num, "Import");
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000B179 File Offset: 0x00009379
		public bool HasPrivateKey
		{
			get
			{
				return MonoBtlsPkcs12.mono_btls_pkcs12_has_private_key(this.Handle.DangerousGetHandle()) != 0;
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000B190 File Offset: 0x00009390
		public MonoBtlsKey GetPrivateKey()
		{
			if (!this.HasPrivateKey)
			{
				throw new InvalidOperationException();
			}
			if (this.privateKey == null)
			{
				IntPtr intPtr = MonoBtlsPkcs12.mono_btls_pkcs12_get_private_key(this.Handle.DangerousGetHandle());
				base.CheckError(intPtr != IntPtr.Zero, "GetPrivateKey");
				this.privateKey = new MonoBtlsKey(new MonoBtlsKey.BoringKeyHandle(intPtr));
			}
			return this.privateKey;
		}

		// Token: 0x040002FA RID: 762
		private MonoBtlsKey privateKey;

		// Token: 0x020000B9 RID: 185
		internal class BoringPkcs12Handle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060002FE RID: 766 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringPkcs12Handle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060002FF RID: 767 RVA: 0x0000B1F1 File Offset: 0x000093F1
			protected override bool ReleaseHandle()
			{
				MonoBtlsPkcs12.mono_btls_pkcs12_free(this.handle);
				return true;
			}
		}
	}
}

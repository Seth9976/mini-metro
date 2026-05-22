using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000D1 RID: 209
	internal class MonoBtlsX509Lookup : MonoBtlsObject
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000CBF9 File Offset: 0x0000ADF9
		internal new MonoBtlsX509Lookup.BoringX509LookupHandle Handle
		{
			get
			{
				return (MonoBtlsX509Lookup.BoringX509LookupHandle)base.Handle;
			}
		}

		// Token: 0x060003AA RID: 938
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_lookup_new(IntPtr store, MonoBtlsX509LookupType type);

		// Token: 0x060003AB RID: 939
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_lookup_add_dir(IntPtr handle, IntPtr dir, MonoBtlsX509FileType type);

		// Token: 0x060003AC RID: 940
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_lookup_add_mono(IntPtr handle, IntPtr monoLookup);

		// Token: 0x060003AD RID: 941
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_lookup_free(IntPtr handle);

		// Token: 0x060003AE RID: 942
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_lookup_peek_lookup(IntPtr handle);

		// Token: 0x060003AF RID: 943 RVA: 0x0000CC06 File Offset: 0x0000AE06
		private static MonoBtlsX509Lookup.BoringX509LookupHandle Create_internal(MonoBtlsX509Store store, MonoBtlsX509LookupType type)
		{
			IntPtr intPtr = MonoBtlsX509Lookup.mono_btls_x509_lookup_new(store.Handle.DangerousGetHandle(), type);
			if (intPtr == IntPtr.Zero)
			{
				throw new MonoBtlsException();
			}
			return new MonoBtlsX509Lookup.BoringX509LookupHandle(intPtr);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000CC31 File Offset: 0x0000AE31
		internal MonoBtlsX509Lookup(MonoBtlsX509Store store, MonoBtlsX509LookupType type)
			: base(MonoBtlsX509Lookup.Create_internal(store, type))
		{
			this.store = store;
			this.type = type;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000CC4E File Offset: 0x0000AE4E
		internal IntPtr GetNativeLookup()
		{
			return MonoBtlsX509Lookup.mono_btls_x509_lookup_peek_lookup(this.Handle.DangerousGetHandle());
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000CC60 File Offset: 0x0000AE60
		public void AddDirectory(string dir, MonoBtlsX509FileType type)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				if (dir != null)
				{
					intPtr = Marshal.StringToHGlobalAnsi(dir);
				}
				int num = MonoBtlsX509Lookup.mono_btls_x509_lookup_add_dir(this.Handle.DangerousGetHandle(), intPtr, type);
				base.CheckError(num, "AddDirectory");
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		internal void AddMono(MonoBtlsX509LookupMono monoLookup)
		{
			if (this.type != MonoBtlsX509LookupType.MONO)
			{
				throw new NotSupportedException();
			}
			int num = MonoBtlsX509Lookup.mono_btls_x509_lookup_add_mono(this.Handle.DangerousGetHandle(), monoLookup.Handle.DangerousGetHandle());
			base.CheckError(num, "AddMono");
			monoLookup.Install(this);
			if (this.monoLookups == null)
			{
				this.monoLookups = new List<MonoBtlsX509LookupMono>();
			}
			this.monoLookups.Add(monoLookup);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000CD2E File Offset: 0x0000AF2E
		internal void AddCertificate(MonoBtlsX509 certificate)
		{
			this.store.AddCertificate(certificate);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		protected override void Close()
		{
			try
			{
				if (this.monoLookups != null)
				{
					foreach (MonoBtlsX509LookupMono monoBtlsX509LookupMono in this.monoLookups)
					{
						monoBtlsX509LookupMono.Dispose();
					}
					this.monoLookups = null;
				}
			}
			finally
			{
				base.Close();
			}
		}

		// Token: 0x04000365 RID: 869
		private MonoBtlsX509Store store;

		// Token: 0x04000366 RID: 870
		private MonoBtlsX509LookupType type;

		// Token: 0x04000367 RID: 871
		private List<MonoBtlsX509LookupMono> monoLookups;

		// Token: 0x020000D2 RID: 210
		internal class BoringX509LookupHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060003B6 RID: 950 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509LookupHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060003B7 RID: 951 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
			protected override bool ReleaseHandle()
			{
				MonoBtlsX509Lookup.mono_btls_x509_lookup_free(this.handle);
				return true;
			}
		}
	}
}

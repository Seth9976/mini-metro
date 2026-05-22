using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Btls
{
	// Token: 0x020000DB RID: 219
	internal class MonoBtlsX509Store : MonoBtlsObject
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000D2EA File Offset: 0x0000B4EA
		internal new MonoBtlsX509Store.BoringX509StoreHandle Handle
		{
			get
			{
				return (MonoBtlsX509Store.BoringX509StoreHandle)base.Handle;
			}
		}

		// Token: 0x060003DE RID: 990
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_new();

		// Token: 0x060003DF RID: 991
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_from_ssl_ctx(IntPtr handle);

		// Token: 0x060003E0 RID: 992
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_store_add_cert(IntPtr handle, IntPtr x509);

		// Token: 0x060003E1 RID: 993
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_store_free(IntPtr handle);

		// Token: 0x060003E2 RID: 994 RVA: 0x0000D2F7 File Offset: 0x0000B4F7
		private static MonoBtlsX509Store.BoringX509StoreHandle Create_internal()
		{
			IntPtr intPtr = MonoBtlsX509Store.mono_btls_x509_store_new();
			if (intPtr == IntPtr.Zero)
			{
				throw new MonoBtlsException();
			}
			return new MonoBtlsX509Store.BoringX509StoreHandle(intPtr);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000D316 File Offset: 0x0000B516
		private static MonoBtlsX509Store.BoringX509StoreHandle Create_internal(MonoBtlsSslCtx.BoringSslCtxHandle ctx)
		{
			IntPtr intPtr = MonoBtlsX509Store.mono_btls_x509_store_from_ssl_ctx(ctx.DangerousGetHandle());
			if (intPtr == IntPtr.Zero)
			{
				throw new MonoBtlsException();
			}
			return new MonoBtlsX509Store.BoringX509StoreHandle(intPtr);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000D33B File Offset: 0x0000B53B
		internal MonoBtlsX509Store()
			: base(MonoBtlsX509Store.Create_internal())
		{
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000D348 File Offset: 0x0000B548
		internal MonoBtlsX509Store(MonoBtlsSslCtx.BoringSslCtxHandle ctx)
			: base(MonoBtlsX509Store.Create_internal(ctx))
		{
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000D358 File Offset: 0x0000B558
		public void AddCertificate(MonoBtlsX509 x509)
		{
			int num = MonoBtlsX509Store.mono_btls_x509_store_add_cert(this.Handle.DangerousGetHandle(), x509.Handle.DangerousGetHandle());
			base.CheckError(num, "AddCertificate");
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000D390 File Offset: 0x0000B590
		public MonoBtlsX509Lookup AddLookup(MonoBtlsX509LookupType type)
		{
			if (this.lookupHash == null)
			{
				this.lookupHash = new Dictionary<IntPtr, MonoBtlsX509Lookup>();
			}
			MonoBtlsX509Lookup monoBtlsX509Lookup = new MonoBtlsX509Lookup(this, type);
			IntPtr nativeLookup = monoBtlsX509Lookup.GetNativeLookup();
			if (this.lookupHash.ContainsKey(nativeLookup))
			{
				monoBtlsX509Lookup.Dispose();
				monoBtlsX509Lookup = this.lookupHash[nativeLookup];
			}
			else
			{
				this.lookupHash.Add(nativeLookup, monoBtlsX509Lookup);
			}
			return monoBtlsX509Lookup;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public void AddDirectoryLookup(string dir, MonoBtlsX509FileType type)
		{
			this.AddLookup(MonoBtlsX509LookupType.HASH_DIR).AddDirectory(dir, type);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000D400 File Offset: 0x0000B600
		public void AddCollection(X509CertificateCollection collection, MonoBtlsX509TrustKind trust)
		{
			MonoBtlsX509LookupMonoCollection monoBtlsX509LookupMonoCollection = new MonoBtlsX509LookupMonoCollection(collection, trust);
			new MonoBtlsX509Lookup(this, MonoBtlsX509LookupType.MONO).AddMono(monoBtlsX509LookupMonoCollection);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000D424 File Offset: 0x0000B624
		protected override void Close()
		{
			try
			{
				if (this.lookupHash != null)
				{
					foreach (MonoBtlsX509Lookup monoBtlsX509Lookup in this.lookupHash.Values)
					{
						monoBtlsX509Lookup.Dispose();
					}
					this.lookupHash = null;
				}
			}
			finally
			{
				base.Close();
			}
		}

		// Token: 0x04000389 RID: 905
		private Dictionary<IntPtr, MonoBtlsX509Lookup> lookupHash;

		// Token: 0x020000DC RID: 220
		internal class BoringX509StoreHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060003EB RID: 1003 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509StoreHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
			protected override bool ReleaseHandle()
			{
				MonoBtlsX509Store.mono_btls_x509_store_free(this.handle);
				return true;
			}
		}
	}
}

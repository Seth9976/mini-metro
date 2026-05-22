using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000DD RID: 221
	internal class MonoBtlsX509StoreCtx : MonoBtlsObject
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000D4AE File Offset: 0x0000B6AE
		internal new MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle Handle
		{
			get
			{
				return (MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle)base.Handle;
			}
		}

		// Token: 0x060003EE RID: 1006
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_ctx_new();

		// Token: 0x060003EF RID: 1007
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_ctx_from_ptr(IntPtr ctx);

		// Token: 0x060003F0 RID: 1008
		[DllImport("libmono-btls-shared")]
		private static extern MonoBtlsX509Error mono_btls_x509_store_ctx_get_error(IntPtr handle, out IntPtr error_string);

		// Token: 0x060003F1 RID: 1009
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_ctx_get_chain(IntPtr handle);

		// Token: 0x060003F2 RID: 1010
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_store_ctx_init(IntPtr handle, IntPtr store, IntPtr chain);

		// Token: 0x060003F3 RID: 1011
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_store_ctx_set_param(IntPtr handle, IntPtr param);

		// Token: 0x060003F4 RID: 1012
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_store_ctx_verify_cert(IntPtr handle);

		// Token: 0x060003F5 RID: 1013
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_ctx_get_untrusted(IntPtr handle);

		// Token: 0x060003F6 RID: 1014
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_store_ctx_up_ref(IntPtr handle);

		// Token: 0x060003F7 RID: 1015
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_store_ctx_free(IntPtr handle);

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000D4BB File Offset: 0x0000B6BB
		internal MonoBtlsX509StoreCtx()
			: base(new MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle(MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_new(), true))
		{
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000D4CE File Offset: 0x0000B6CE
		private static MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle Create_internal(IntPtr store_ctx)
		{
			IntPtr intPtr = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_from_ptr(store_ctx);
			if (intPtr == IntPtr.Zero)
			{
				throw new MonoBtlsException();
			}
			return new MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle(intPtr, true);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000D4EF File Offset: 0x0000B6EF
		internal MonoBtlsX509StoreCtx(int preverify_ok, IntPtr store_ctx)
			: base(MonoBtlsX509StoreCtx.Create_internal(store_ctx))
		{
			this.verifyResult = new int?(preverify_ok);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000D509 File Offset: 0x0000B709
		internal MonoBtlsX509StoreCtx(MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle ptr, int? verifyResult)
			: base(ptr)
		{
			this.verifyResult = verifyResult;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000D51C File Offset: 0x0000B71C
		public MonoBtlsX509Error GetError()
		{
			IntPtr intPtr;
			return MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_get_error(this.Handle.DangerousGetHandle(), out intPtr);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000D53C File Offset: 0x0000B73C
		public MonoBtlsX509Chain GetChain()
		{
			IntPtr intPtr = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_get_chain(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "GetChain");
			return new MonoBtlsX509Chain(new MonoBtlsX509Chain.BoringX509ChainHandle(intPtr));
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000D57C File Offset: 0x0000B77C
		public MonoBtlsX509Chain GetUntrusted()
		{
			IntPtr intPtr = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_get_untrusted(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "GetUntrusted");
			return new MonoBtlsX509Chain(new MonoBtlsX509Chain.BoringX509ChainHandle(intPtr));
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		public void Initialize(MonoBtlsX509Store store, MonoBtlsX509Chain chain)
		{
			int num = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_init(this.Handle.DangerousGetHandle(), store.Handle.DangerousGetHandle(), chain.Handle.DangerousGetHandle());
			base.CheckError(num, "Initialize");
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		public void SetVerifyParam(MonoBtlsX509VerifyParam param)
		{
			int num = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_set_param(this.Handle.DangerousGetHandle(), param.Handle.DangerousGetHandle());
			base.CheckError(num, "SetVerifyParam");
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000D631 File Offset: 0x0000B831
		public int VerifyResult
		{
			get
			{
				if (this.verifyResult == null)
				{
					throw new InvalidOperationException();
				}
				return this.verifyResult.Value;
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000D651 File Offset: 0x0000B851
		public int Verify()
		{
			this.verifyResult = new int?(MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_verify_cert(this.Handle.DangerousGetHandle()));
			return this.verifyResult.Value;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000D67C File Offset: 0x0000B87C
		public MonoBtlsX509StoreCtx Copy()
		{
			IntPtr intPtr = MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_up_ref(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "Copy");
			return new MonoBtlsX509StoreCtx(new MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle(intPtr, true), this.verifyResult);
		}

		// Token: 0x0400038A RID: 906
		private int? verifyResult;

		// Token: 0x020000DE RID: 222
		internal class BoringX509StoreCtxHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000404 RID: 1028 RVA: 0x0000D6C2 File Offset: 0x0000B8C2
			internal BoringX509StoreCtxHandle(IntPtr handle, bool ownsHandle = true)
				: base(handle, ownsHandle)
			{
				this.dontFree = !ownsHandle;
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x0000D6D6 File Offset: 0x0000B8D6
			protected override bool ReleaseHandle()
			{
				if (!this.dontFree)
				{
					MonoBtlsX509StoreCtx.mono_btls_x509_store_ctx_free(this.handle);
				}
				return true;
			}

			// Token: 0x0400038B RID: 907
			private bool dontFree;
		}
	}
}

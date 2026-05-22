using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Mono.Util;

namespace Mono.Btls
{
	// Token: 0x020000C1 RID: 193
	internal class MonoBtlsSslCtx : MonoBtlsObject
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000BF17 File Offset: 0x0000A117
		internal new MonoBtlsSslCtx.BoringSslCtxHandle Handle
		{
			get
			{
				return (MonoBtlsSslCtx.BoringSslCtxHandle)base.Handle;
			}
		}

		// Token: 0x06000357 RID: 855
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_ssl_ctx_new();

		// Token: 0x06000358 RID: 856
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_ssl_ctx_free(IntPtr handle);

		// Token: 0x06000359 RID: 857
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_initialize(IntPtr handle, IntPtr instance);

		// Token: 0x0600035A RID: 858
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_set_cert_verify_callback(IntPtr handle, IntPtr func, int cert_required);

		// Token: 0x0600035B RID: 859
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_set_cert_select_callback(IntPtr handle, IntPtr func);

		// Token: 0x0600035C RID: 860
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_set_min_version(IntPtr handle, int version);

		// Token: 0x0600035D RID: 861
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_set_max_version(IntPtr handle, int version);

		// Token: 0x0600035E RID: 862
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_ssl_ctx_set_ciphers(IntPtr handle, int count, IntPtr data, int allow_unsupported);

		// Token: 0x0600035F RID: 863
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_ssl_ctx_set_verify_param(IntPtr handle, IntPtr param);

		// Token: 0x06000360 RID: 864
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_ssl_ctx_set_client_ca_list(IntPtr handle, int count, IntPtr sizes, IntPtr data);

		// Token: 0x06000361 RID: 865
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_ssl_ctx_set_server_name_callback(IntPtr handle, IntPtr func);

		// Token: 0x06000362 RID: 866 RVA: 0x0000BF24 File Offset: 0x0000A124
		public MonoBtlsSslCtx()
			: this(new MonoBtlsSslCtx.BoringSslCtxHandle(MonoBtlsSslCtx.mono_btls_ssl_ctx_new()))
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000BF38 File Offset: 0x0000A138
		internal MonoBtlsSslCtx(MonoBtlsSslCtx.BoringSslCtxHandle handle)
			: base(handle)
		{
			this.instance = GCHandle.Alloc(this);
			this.instancePtr = GCHandle.ToIntPtr(this.instance);
			MonoBtlsSslCtx.mono_btls_ssl_ctx_initialize(handle.DangerousGetHandle(), this.instancePtr);
			this.verifyFunc = new MonoBtlsSslCtx.NativeVerifyFunc(MonoBtlsSslCtx.NativeVerifyCallback);
			this.selectFunc = new MonoBtlsSslCtx.NativeSelectFunc(MonoBtlsSslCtx.NativeSelectCallback);
			this.serverNameFunc = new MonoBtlsSslCtx.NativeServerNameFunc(MonoBtlsSslCtx.NativeServerNameCallback);
			this.verifyFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsSslCtx.NativeVerifyFunc>(this.verifyFunc);
			this.selectFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsSslCtx.NativeSelectFunc>(this.selectFunc);
			this.serverNameFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsSslCtx.NativeServerNameFunc>(this.serverNameFunc);
			this.store = new MonoBtlsX509Store(this.Handle);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		public MonoBtlsX509Store CertificateStore
		{
			get
			{
				return this.store;
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		private int VerifyCallback(bool preverify_ok, MonoBtlsX509StoreCtx ctx)
		{
			if (this.verifyCallback != null)
			{
				return this.verifyCallback(ctx);
			}
			return 0;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000C014 File Offset: 0x0000A214
		[MonoPInvokeCallback(typeof(MonoBtlsSslCtx.NativeVerifyFunc))]
		private static int NativeVerifyCallback(IntPtr instance, int preverify_ok, IntPtr store_ctx)
		{
			MonoBtlsSslCtx monoBtlsSslCtx = (MonoBtlsSslCtx)GCHandle.FromIntPtr(instance).Target;
			using (MonoBtlsX509StoreCtx monoBtlsX509StoreCtx = new MonoBtlsX509StoreCtx(preverify_ok, store_ctx))
			{
				try
				{
					return monoBtlsSslCtx.VerifyCallback(preverify_ok != 0, monoBtlsX509StoreCtx);
				}
				catch (Exception ex)
				{
					monoBtlsSslCtx.SetException(ex);
				}
			}
			return 0;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000C084 File Offset: 0x0000A284
		[MonoPInvokeCallback(typeof(MonoBtlsSslCtx.NativeSelectFunc))]
		private static int NativeSelectCallback(IntPtr instance, int count, IntPtr sizes, IntPtr data)
		{
			MonoBtlsSslCtx monoBtlsSslCtx = (MonoBtlsSslCtx)GCHandle.FromIntPtr(instance).Target;
			int num;
			try
			{
				string[] array = MonoBtlsSslCtx.CopyIssuers(count, sizes, data);
				if (monoBtlsSslCtx.selectCallback != null)
				{
					num = monoBtlsSslCtx.selectCallback(array);
				}
				else
				{
					num = 1;
				}
			}
			catch (Exception ex)
			{
				monoBtlsSslCtx.SetException(ex);
				num = 0;
			}
			return num;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000C0EC File Offset: 0x0000A2EC
		private static string[] CopyIssuers(int count, IntPtr sizesPtr, IntPtr dataPtr)
		{
			if (count == 0 || sizesPtr == IntPtr.Zero || dataPtr == IntPtr.Zero)
			{
				return null;
			}
			int[] array = new int[count];
			Marshal.Copy(sizesPtr, array, 0, count);
			IntPtr[] array2 = new IntPtr[count];
			Marshal.Copy(dataPtr, array2, 0, count);
			string[] array3 = new string[count];
			for (int i = 0; i < count; i++)
			{
				byte[] array4 = new byte[array[i]];
				Marshal.Copy(array2[i], array4, 0, array4.Length);
				using (MonoBtlsX509Name monoBtlsX509Name = MonoBtlsX509Name.CreateFromData(array4, false))
				{
					array3[i] = MonoBtlsUtils.FormatName(monoBtlsX509Name, true, ", ", true);
				}
			}
			return array3;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000C1A0 File Offset: 0x0000A3A0
		public void SetVerifyCallback(MonoBtlsVerifyCallback callback, bool client_cert_required)
		{
			base.CheckThrow();
			this.verifyCallback = callback;
			MonoBtlsSslCtx.mono_btls_ssl_ctx_set_cert_verify_callback(this.Handle.DangerousGetHandle(), this.verifyFuncPtr, client_cert_required ? 1 : 0);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		public void SetSelectCallback(MonoBtlsSelectCallback callback)
		{
			base.CheckThrow();
			this.selectCallback = callback;
			MonoBtlsSslCtx.mono_btls_ssl_ctx_set_cert_select_callback(this.Handle.DangerousGetHandle(), this.selectFuncPtr);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000C1F1 File Offset: 0x0000A3F1
		public void SetMinVersion(int version)
		{
			base.CheckThrow();
			MonoBtlsSslCtx.mono_btls_ssl_ctx_set_min_version(this.Handle.DangerousGetHandle(), version);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000C20A File Offset: 0x0000A40A
		public void SetMaxVersion(int version)
		{
			base.CheckThrow();
			MonoBtlsSslCtx.mono_btls_ssl_ctx_set_max_version(this.Handle.DangerousGetHandle(), version);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000C224 File Offset: 0x0000A424
		public void SetCiphers(short[] ciphers, bool allow_unsupported)
		{
			base.CheckThrow();
			IntPtr intPtr = Marshal.AllocHGlobal(ciphers.Length * 2);
			try
			{
				Marshal.Copy(ciphers, 0, intPtr, ciphers.Length);
				int num = MonoBtlsSslCtx.mono_btls_ssl_ctx_set_ciphers(this.Handle.DangerousGetHandle(), ciphers.Length, intPtr, allow_unsupported ? 1 : 0);
				base.CheckError(num > 0, "SetCiphers");
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000C294 File Offset: 0x0000A494
		public void SetVerifyParam(MonoBtlsX509VerifyParam param)
		{
			base.CheckThrow();
			int num = MonoBtlsSslCtx.mono_btls_ssl_ctx_set_verify_param(this.Handle.DangerousGetHandle(), param.Handle.DangerousGetHandle());
			base.CheckError(num, "SetVerifyParam");
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		public void SetClientCertificateIssuers(string[] acceptableIssuers)
		{
			base.CheckThrow();
			if (acceptableIssuers == null || acceptableIssuers.Length == 0)
			{
				return;
			}
			int num = acceptableIssuers.Length;
			new byte[num][];
			int[] array = new int[num];
			IntPtr[] array2 = new IntPtr[num];
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				for (int i = 0; i < num; i++)
				{
					byte[] rawData = new X500DistinguishedName(acceptableIssuers[i]).RawData;
					array[i] = rawData.Length;
					array2[i] = Marshal.AllocHGlobal(rawData.Length);
					Marshal.Copy(rawData, 0, array2[i], rawData.Length);
				}
				intPtr = Marshal.AllocHGlobal(num * 4);
				Marshal.Copy(array, 0, intPtr, num);
				intPtr2 = Marshal.AllocHGlobal(num * 8);
				Marshal.Copy(array2, 0, intPtr2, num);
				int num2 = MonoBtlsSslCtx.mono_btls_ssl_ctx_set_client_ca_list(this.Handle.DangerousGetHandle(), num, intPtr, intPtr2);
				base.CheckError(num2, "SetClientCertificateIssuers");
			}
			finally
			{
				for (int j = 0; j < num; j++)
				{
					if (array2[j] != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(array2[j]);
					}
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000C404 File Offset: 0x0000A604
		public void SetServerNameCallback(MonoBtlsServerNameCallback callback)
		{
			base.CheckThrow();
			this.serverNameCallback = callback;
			MonoBtlsSslCtx.mono_btls_ssl_ctx_set_server_name_callback(this.Handle.DangerousGetHandle(), this.serverNameFuncPtr);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000C42C File Offset: 0x0000A62C
		[MonoPInvokeCallback(typeof(MonoBtlsSslCtx.NativeServerNameFunc))]
		private static int NativeServerNameCallback(IntPtr instance)
		{
			MonoBtlsSslCtx monoBtlsSslCtx = (MonoBtlsSslCtx)GCHandle.FromIntPtr(instance).Target;
			int num;
			try
			{
				num = monoBtlsSslCtx.serverNameCallback();
			}
			catch (Exception ex)
			{
				monoBtlsSslCtx.SetException(ex);
				num = 0;
			}
			return num;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000C47C File Offset: 0x0000A67C
		protected override void Close()
		{
			if (this.store != null)
			{
				this.store.Dispose();
				this.store = null;
			}
			if (this.instance.IsAllocated)
			{
				this.instance.Free();
			}
			base.Close();
		}

		// Token: 0x040002FE RID: 766
		private MonoBtlsSslCtx.NativeVerifyFunc verifyFunc;

		// Token: 0x040002FF RID: 767
		private MonoBtlsSslCtx.NativeSelectFunc selectFunc;

		// Token: 0x04000300 RID: 768
		private MonoBtlsSslCtx.NativeServerNameFunc serverNameFunc;

		// Token: 0x04000301 RID: 769
		private IntPtr verifyFuncPtr;

		// Token: 0x04000302 RID: 770
		private IntPtr selectFuncPtr;

		// Token: 0x04000303 RID: 771
		private IntPtr serverNameFuncPtr;

		// Token: 0x04000304 RID: 772
		private MonoBtlsVerifyCallback verifyCallback;

		// Token: 0x04000305 RID: 773
		private MonoBtlsSelectCallback selectCallback;

		// Token: 0x04000306 RID: 774
		private MonoBtlsServerNameCallback serverNameCallback;

		// Token: 0x04000307 RID: 775
		private MonoBtlsX509Store store;

		// Token: 0x04000308 RID: 776
		private GCHandle instance;

		// Token: 0x04000309 RID: 777
		private IntPtr instancePtr;

		// Token: 0x020000C2 RID: 194
		internal class BoringSslCtxHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000373 RID: 883 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringSslCtxHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x06000374 RID: 884 RVA: 0x0000C4B6 File Offset: 0x0000A6B6
			protected override bool ReleaseHandle()
			{
				MonoBtlsSslCtx.mono_btls_ssl_ctx_free(this.handle);
				return true;
			}
		}

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x06000376 RID: 886
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int NativeVerifyFunc(IntPtr instance, int preverify_ok, IntPtr ctx);

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x06000378 RID: 888
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int NativeSelectFunc(IntPtr instance, int count, IntPtr sizes, IntPtr data);

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x0600037A RID: 890
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int NativeServerNameFunc(IntPtr instance);
	}
}

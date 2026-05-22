using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000E2 RID: 226
	internal class MonoBtlsX509VerifyParam : MonoBtlsObject
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000D815 File Offset: 0x0000BA15
		internal new MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle Handle
		{
			get
			{
				return (MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle)base.Handle;
			}
		}

		// Token: 0x0600040A RID: 1034
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_verify_param_copy(IntPtr handle);

		// Token: 0x0600040B RID: 1035
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_verify_param_lookup(IntPtr name);

		// Token: 0x0600040C RID: 1036
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_verify_param_can_modify(IntPtr param);

		// Token: 0x0600040D RID: 1037
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_verify_param_set_host(IntPtr handle, IntPtr name, int namelen);

		// Token: 0x0600040E RID: 1038
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_verify_param_set_time(IntPtr handle, long time);

		// Token: 0x0600040F RID: 1039
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_verify_param_free(IntPtr handle);

		// Token: 0x06000410 RID: 1040 RVA: 0x00009ED2 File Offset: 0x000080D2
		internal MonoBtlsX509VerifyParam(MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle handle)
			: base(handle)
		{
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000D824 File Offset: 0x0000BA24
		public MonoBtlsX509VerifyParam Copy()
		{
			IntPtr intPtr = MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_copy(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "Copy");
			return new MonoBtlsX509VerifyParam(new MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle(intPtr));
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000D863 File Offset: 0x0000BA63
		public static MonoBtlsX509VerifyParam GetSslClient()
		{
			return MonoBtlsX509VerifyParam.Lookup("ssl_client", true);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000D870 File Offset: 0x0000BA70
		public static MonoBtlsX509VerifyParam GetSslServer()
		{
			return MonoBtlsX509VerifyParam.Lookup("ssl_server", true);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000D880 File Offset: 0x0000BA80
		public static MonoBtlsX509VerifyParam Lookup(string name, bool fail = false)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			MonoBtlsX509VerifyParam monoBtlsX509VerifyParam;
			try
			{
				intPtr = Marshal.StringToHGlobalAnsi(name);
				intPtr2 = MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_lookup(intPtr);
				if (intPtr2 == IntPtr.Zero)
				{
					if (fail)
					{
						throw new MonoBtlsException("X509_VERIFY_PARAM_lookup() could not find '{0}'.", new object[] { name });
					}
					monoBtlsX509VerifyParam = null;
				}
				else
				{
					monoBtlsX509VerifyParam = new MonoBtlsX509VerifyParam(new MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle(intPtr2));
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return monoBtlsX509VerifyParam;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000D904 File Offset: 0x0000BB04
		public bool CanModify
		{
			get
			{
				return MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_can_modify(this.Handle.DangerousGetHandle()) != 0;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000D919 File Offset: 0x0000BB19
		private void WantToModify()
		{
			if (!this.CanModify)
			{
				throw new MonoBtlsException("Attempting to modify read-only MonoBtlsX509VerifyParam instance.");
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000D930 File Offset: 0x0000BB30
		public void SetHost(string name)
		{
			this.WantToModify();
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = Marshal.StringToHGlobalAnsi(name);
				int num = MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_set_host(this.Handle.DangerousGetHandle(), intPtr, name.Length);
				base.CheckError(num, "SetHost");
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000D99C File Offset: 0x0000BB9C
		public void SetTime(DateTime time)
		{
			this.WantToModify();
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			long num = (long)time.Subtract(dateTime).TotalSeconds;
			int num2 = MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_set_time(this.Handle.DangerousGetHandle(), num);
			base.CheckError(num2, "SetTime");
		}

		// Token: 0x020000E3 RID: 227
		internal class BoringX509VerifyParamHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000419 RID: 1049 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509VerifyParamHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x0600041A RID: 1050 RVA: 0x0000D9F1 File Offset: 0x0000BBF1
			protected override bool ReleaseHandle()
			{
				MonoBtlsX509VerifyParam.mono_btls_x509_verify_param_free(this.handle);
				return true;
			}
		}
	}
}

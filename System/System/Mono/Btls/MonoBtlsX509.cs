using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Mono.Btls
{
	// Token: 0x020000CA RID: 202
	internal class MonoBtlsX509 : MonoBtlsObject
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000C79A File Offset: 0x0000A99A
		internal new MonoBtlsX509.BoringX509Handle Handle
		{
			get
			{
				return (MonoBtlsX509.BoringX509Handle)base.Handle;
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00009ED2 File Offset: 0x000080D2
		internal MonoBtlsX509(MonoBtlsX509.BoringX509Handle handle)
			: base(handle)
		{
		}

		// Token: 0x06000383 RID: 899
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_up_ref(IntPtr handle);

		// Token: 0x06000384 RID: 900
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_from_data(IntPtr data, int len, MonoBtlsX509Format format);

		// Token: 0x06000385 RID: 901
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_get_subject_name(IntPtr handle);

		// Token: 0x06000386 RID: 902
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_get_raw_data(IntPtr handle, IntPtr bio, MonoBtlsX509Format format);

		// Token: 0x06000387 RID: 903
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_cmp(IntPtr a, IntPtr b);

		// Token: 0x06000388 RID: 904
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_get_hash(IntPtr handle, out IntPtr data);

		// Token: 0x06000389 RID: 905
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_print(IntPtr handle, IntPtr bio);

		// Token: 0x0600038A RID: 906
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_free(IntPtr handle);

		// Token: 0x0600038B RID: 907
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_add_explicit_trust(IntPtr handle, MonoBtlsX509TrustKind kind);

		// Token: 0x0600038C RID: 908 RVA: 0x0000C7A8 File Offset: 0x0000A9A8
		internal MonoBtlsX509 Copy()
		{
			IntPtr intPtr = MonoBtlsX509.mono_btls_x509_up_ref(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "Copy");
			return new MonoBtlsX509(new MonoBtlsX509.BoringX509Handle(intPtr));
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		public static MonoBtlsX509 LoadFromData(byte[] buffer, MonoBtlsX509Format format)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(buffer.Length);
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			MonoBtlsX509 monoBtlsX;
			try
			{
				Marshal.Copy(buffer, 0, intPtr, buffer.Length);
				IntPtr intPtr2 = MonoBtlsX509.mono_btls_x509_from_data(intPtr, buffer.Length, format);
				if (intPtr2 == IntPtr.Zero)
				{
					throw new MonoBtlsException("Failed to read certificate from data.");
				}
				monoBtlsX = new MonoBtlsX509(new MonoBtlsX509.BoringX509Handle(intPtr2));
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return monoBtlsX;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000C864 File Offset: 0x0000AA64
		public MonoBtlsX509Name GetSubjectName()
		{
			IntPtr intPtr = MonoBtlsX509.mono_btls_x509_get_subject_name(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "GetSubjectName");
			return new MonoBtlsX509Name(new MonoBtlsX509Name.BoringX509NameHandle(intPtr, false));
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		public long GetSubjectNameHash()
		{
			base.CheckThrow();
			long hash;
			using (MonoBtlsX509Name subjectName = this.GetSubjectName())
			{
				hash = subjectName.GetHash();
			}
			return hash;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public byte[] GetRawData(MonoBtlsX509Format format)
		{
			byte[] data;
			using (MonoBtlsBioMemory monoBtlsBioMemory = new MonoBtlsBioMemory())
			{
				int num = MonoBtlsX509.mono_btls_x509_get_raw_data(this.Handle.DangerousGetHandle(), monoBtlsBioMemory.Handle.DangerousGetHandle(), format);
				base.CheckError(num, "GetRawData");
				data = monoBtlsBioMemory.GetData();
			}
			return data;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000C944 File Offset: 0x0000AB44
		public void GetRawData(MonoBtlsBio bio, MonoBtlsX509Format format)
		{
			base.CheckThrow();
			int num = MonoBtlsX509.mono_btls_x509_get_raw_data(this.Handle.DangerousGetHandle(), bio.Handle.DangerousGetHandle(), format);
			base.CheckError(num, "GetRawData");
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000C980 File Offset: 0x0000AB80
		public static int Compare(MonoBtlsX509 a, MonoBtlsX509 b)
		{
			return MonoBtlsX509.mono_btls_x509_cmp(a.Handle.DangerousGetHandle(), b.Handle.DangerousGetHandle());
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000C9A0 File Offset: 0x0000ABA0
		public byte[] GetCertHash()
		{
			IntPtr intPtr;
			int num = MonoBtlsX509.mono_btls_x509_get_hash(this.Handle.DangerousGetHandle(), out intPtr);
			base.CheckError(num > 0, "GetCertHash");
			byte[] array = new byte[num];
			Marshal.Copy(intPtr, array, 0, num);
			return array;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		public void Print(MonoBtlsBio bio)
		{
			int num = MonoBtlsX509.mono_btls_x509_print(this.Handle.DangerousGetHandle(), bio.Handle.DangerousGetHandle());
			base.CheckError(num, "Print");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000CA18 File Offset: 0x0000AC18
		public void ExportAsPEM(MonoBtlsBio bio, bool includeHumanReadableForm)
		{
			this.GetRawData(bio, MonoBtlsX509Format.PEM);
			if (!includeHumanReadableForm)
			{
				return;
			}
			this.Print(bio);
			byte[] certHash = this.GetCertHash();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SHA1 Fingerprint=");
			for (int i = 0; i < certHash.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(":");
				}
				stringBuilder.AppendFormat("{0:X2}", certHash[i]);
			}
			stringBuilder.AppendLine();
			byte[] bytes = Encoding.ASCII.GetBytes(stringBuilder.ToString());
			bio.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		public void AddExplicitTrust(MonoBtlsX509TrustKind kind)
		{
			base.CheckThrow();
			int num = MonoBtlsX509.mono_btls_x509_add_explicit_trust(this.Handle.DangerousGetHandle(), kind);
			base.CheckError(num, "AddExplicitTrust");
		}

		// Token: 0x020000CB RID: 203
		internal class BoringX509Handle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000397 RID: 919 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509Handle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x06000398 RID: 920 RVA: 0x0000CAD9 File Offset: 0x0000ACD9
			protected override bool ReleaseHandle()
			{
				if (this.handle != IntPtr.Zero)
				{
					MonoBtlsX509.mono_btls_x509_free(this.handle);
				}
				return true;
			}

			// Token: 0x06000399 RID: 921 RVA: 0x0000CAF9 File Offset: 0x0000ACF9
			public IntPtr StealHandle()
			{
				return Interlocked.Exchange(ref this.handle, IntPtr.Zero);
			}
		}
	}
}

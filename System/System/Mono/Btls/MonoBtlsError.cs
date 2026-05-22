using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000B2 RID: 178
	internal static class MonoBtlsError
	{
		// Token: 0x060002C8 RID: 712
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_error_clear_error();

		// Token: 0x060002C9 RID: 713
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_error_get_error_line(out IntPtr file, out int line);

		// Token: 0x060002CA RID: 714
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_error_get_error_string_n(int error, IntPtr buf, int len);

		// Token: 0x060002CB RID: 715
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_error_get_reason(int error);

		// Token: 0x060002CC RID: 716 RVA: 0x0000ACCA File Offset: 0x00008ECA
		public static void ClearError()
		{
			MonoBtlsError.mono_btls_error_clear_error();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000ACD4 File Offset: 0x00008ED4
		public static string GetErrorString(int error)
		{
			int num = 1024;
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			string text;
			try
			{
				MonoBtlsError.mono_btls_error_get_error_string_n(error, intPtr, num);
				text = Marshal.PtrToStringAnsi(intPtr);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return text;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000AD2C File Offset: 0x00008F2C
		public static int GetError(out string file, out int line)
		{
			IntPtr intPtr;
			int num = MonoBtlsError.mono_btls_error_get_error_line(out intPtr, out line);
			if (intPtr != IntPtr.Zero)
			{
				file = Marshal.PtrToStringAnsi(intPtr);
				return num;
			}
			file = null;
			return num;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000AD5A File Offset: 0x00008F5A
		public static int GetErrorReason(int error)
		{
			return MonoBtlsError.mono_btls_error_get_reason(error);
		}
	}
}

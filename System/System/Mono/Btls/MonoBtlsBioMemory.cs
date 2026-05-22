using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000A9 RID: 169
	internal class MonoBtlsBioMemory : MonoBtlsBio
	{
		// Token: 0x0600028C RID: 652
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_bio_mem_new();

		// Token: 0x0600028D RID: 653
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_bio_mem_get_data(IntPtr handle, out IntPtr data);

		// Token: 0x0600028E RID: 654 RVA: 0x00009FA9 File Offset: 0x000081A9
		public MonoBtlsBioMemory()
			: base(new MonoBtlsBio.BoringBioHandle(MonoBtlsBioMemory.mono_btls_bio_mem_new()))
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00009FBC File Offset: 0x000081BC
		public byte[] GetData()
		{
			bool flag = false;
			byte[] array2;
			try
			{
				base.Handle.DangerousAddRef(ref flag);
				IntPtr intPtr;
				int num = MonoBtlsBioMemory.mono_btls_bio_mem_get_data(base.Handle.DangerousGetHandle(), out intPtr);
				base.CheckError(num > 0, "GetData");
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				array2 = array;
			}
			finally
			{
				if (flag)
				{
					base.Handle.DangerousRelease();
				}
			}
			return array2;
		}
	}
}

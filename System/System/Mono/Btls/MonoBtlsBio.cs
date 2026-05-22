using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000A7 RID: 167
	internal class MonoBtlsBio : MonoBtlsObject
	{
		// Token: 0x06000284 RID: 644 RVA: 0x00009ED2 File Offset: 0x000080D2
		internal MonoBtlsBio(MonoBtlsBio.BoringBioHandle handle)
			: base(handle)
		{
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00009EDB File Offset: 0x000080DB
		protected internal new MonoBtlsBio.BoringBioHandle Handle
		{
			get
			{
				return (MonoBtlsBio.BoringBioHandle)base.Handle;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00009EE8 File Offset: 0x000080E8
		public static MonoBtlsBio CreateMonoStream(Stream stream)
		{
			return MonoBtlsBioMono.CreateStream(stream, false);
		}

		// Token: 0x06000287 RID: 647
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_bio_write(IntPtr bio, IntPtr data, int len);

		// Token: 0x06000288 RID: 648
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_bio_free(IntPtr handle);

		// Token: 0x06000289 RID: 649 RVA: 0x00009EF4 File Offset: 0x000080F4
		public int Write(byte[] buffer, int offset, int size)
		{
			base.CheckThrow();
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			bool flag = false;
			int num;
			try
			{
				this.Handle.DangerousAddRef(ref flag);
				Marshal.Copy(buffer, offset, intPtr, size);
				num = MonoBtlsBio.mono_btls_bio_write(this.Handle.DangerousGetHandle(), intPtr, size);
			}
			finally
			{
				if (flag)
				{
					this.Handle.DangerousRelease();
				}
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		// Token: 0x020000A8 RID: 168
		protected internal class BoringBioHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600028A RID: 650 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringBioHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x0600028B RID: 651 RVA: 0x00009F7E File Offset: 0x0000817E
			protected override bool ReleaseHandle()
			{
				if (this.handle != IntPtr.Zero)
				{
					MonoBtlsBio.mono_btls_bio_free(this.handle);
					this.handle = IntPtr.Zero;
				}
				return true;
			}
		}
	}
}

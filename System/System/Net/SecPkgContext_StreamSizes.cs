using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003DC RID: 988
	[StructLayout(0)]
	internal class SecPkgContext_StreamSizes
	{
		// Token: 0x06001984 RID: 6532 RVA: 0x000663BC File Offset: 0x000645BC
		internal unsafe SecPkgContext_StreamSizes(byte[] memory)
		{
			fixed (byte[] array = memory)
			{
				void* ptr;
				if (memory == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = (void*)(&array[0]);
				}
				IntPtr intPtr = new IntPtr(ptr);
				checked
				{
					try
					{
						this.cbHeader = (int)((uint)Marshal.ReadInt32(intPtr));
						this.cbTrailer = (int)((uint)Marshal.ReadInt32(intPtr, 4));
						this.cbMaximumMessage = (int)((uint)Marshal.ReadInt32(intPtr, 8));
						this.cBuffers = (int)((uint)Marshal.ReadInt32(intPtr, 12));
						this.cbBlockSize = (int)((uint)Marshal.ReadInt32(intPtr, 16));
					}
					catch (OverflowException)
					{
						NetEventSource.Fail(this, "Negative size.", ".ctor");
						throw;
					}
				}
			}
		}

		// Token: 0x04000E6F RID: 3695
		public int cbHeader;

		// Token: 0x04000E70 RID: 3696
		public int cbTrailer;

		// Token: 0x04000E71 RID: 3697
		public int cbMaximumMessage;

		// Token: 0x04000E72 RID: 3698
		public int cBuffers;

		// Token: 0x04000E73 RID: 3699
		public int cbBlockSize;

		// Token: 0x04000E74 RID: 3700
		public static readonly int SizeOf = Marshal.SizeOf<SecPkgContext_StreamSizes>();
	}
}

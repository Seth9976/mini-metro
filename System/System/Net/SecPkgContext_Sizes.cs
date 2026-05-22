using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003DB RID: 987
	[StructLayout(0)]
	internal class SecPkgContext_Sizes
	{
		// Token: 0x06001982 RID: 6530 RVA: 0x0006631C File Offset: 0x0006451C
		internal unsafe SecPkgContext_Sizes(byte[] memory)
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
						this.cbMaxToken = (int)((uint)Marshal.ReadInt32(intPtr));
						this.cbMaxSignature = (int)((uint)Marshal.ReadInt32(intPtr, 4));
						this.cbBlockSize = (int)((uint)Marshal.ReadInt32(intPtr, 8));
						this.cbSecurityTrailer = (int)((uint)Marshal.ReadInt32(intPtr, 12));
					}
					catch (OverflowException)
					{
						NetEventSource.Fail(this, "Negative size.", ".ctor");
						throw;
					}
				}
			}
		}

		// Token: 0x04000E6A RID: 3690
		public readonly int cbMaxToken;

		// Token: 0x04000E6B RID: 3691
		public readonly int cbMaxSignature;

		// Token: 0x04000E6C RID: 3692
		public readonly int cbBlockSize;

		// Token: 0x04000E6D RID: 3693
		public readonly int cbSecurityTrailer;

		// Token: 0x04000E6E RID: 3694
		public static readonly int SizeOf = Marshal.SizeOf<SecPkgContext_Sizes>();
	}
}

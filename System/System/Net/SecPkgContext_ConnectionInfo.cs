using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003D1 RID: 977
	[StructLayout(0)]
	internal class SecPkgContext_ConnectionInfo
	{
		// Token: 0x06001926 RID: 6438 RVA: 0x00064E0C File Offset: 0x0006300C
		internal unsafe SecPkgContext_ConnectionInfo(byte[] nativeBuffer)
		{
			fixed (byte[] array = nativeBuffer)
			{
				void* ptr;
				if (nativeBuffer == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = (void*)(&array[0]);
				}
				try
				{
					IntPtr intPtr = new IntPtr(ptr);
					this.Protocol = Marshal.ReadInt32(intPtr);
					this.DataCipherAlg = Marshal.ReadInt32(intPtr, 4);
					this.DataKeySize = Marshal.ReadInt32(intPtr, 8);
					this.DataHashAlg = Marshal.ReadInt32(intPtr, 12);
					this.DataHashKeySize = Marshal.ReadInt32(intPtr, 16);
					this.KeyExchangeAlg = Marshal.ReadInt32(intPtr, 20);
					this.KeyExchKeySize = Marshal.ReadInt32(intPtr, 24);
				}
				catch (OverflowException)
				{
					NetEventSource.Fail(this, "Negative size", ".ctor");
					throw;
				}
			}
		}

		// Token: 0x04000E51 RID: 3665
		public readonly int Protocol;

		// Token: 0x04000E52 RID: 3666
		public readonly int DataCipherAlg;

		// Token: 0x04000E53 RID: 3667
		public readonly int DataKeySize;

		// Token: 0x04000E54 RID: 3668
		public readonly int DataHashAlg;

		// Token: 0x04000E55 RID: 3669
		public readonly int DataHashKeySize;

		// Token: 0x04000E56 RID: 3670
		public readonly int KeyExchangeAlg;

		// Token: 0x04000E57 RID: 3671
		public readonly int KeyExchKeySize;
	}
}

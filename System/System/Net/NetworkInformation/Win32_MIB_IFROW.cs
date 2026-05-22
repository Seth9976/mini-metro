using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200057E RID: 1406
	internal struct Win32_MIB_IFROW
	{
		// Token: 0x0400185A RID: 6234
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public char[] Name;

		// Token: 0x0400185B RID: 6235
		public int Index;

		// Token: 0x0400185C RID: 6236
		public NetworkInterfaceType Type;

		// Token: 0x0400185D RID: 6237
		public int Mtu;

		// Token: 0x0400185E RID: 6238
		public uint Speed;

		// Token: 0x0400185F RID: 6239
		public int PhysAddrLen;

		// Token: 0x04001860 RID: 6240
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] PhysAddr;

		// Token: 0x04001861 RID: 6241
		public uint AdminStatus;

		// Token: 0x04001862 RID: 6242
		public uint OperStatus;

		// Token: 0x04001863 RID: 6243
		public uint LastChange;

		// Token: 0x04001864 RID: 6244
		public int InOctets;

		// Token: 0x04001865 RID: 6245
		public int InUcastPkts;

		// Token: 0x04001866 RID: 6246
		public int InNUcastPkts;

		// Token: 0x04001867 RID: 6247
		public int InDiscards;

		// Token: 0x04001868 RID: 6248
		public int InErrors;

		// Token: 0x04001869 RID: 6249
		public int InUnknownProtos;

		// Token: 0x0400186A RID: 6250
		public int OutOctets;

		// Token: 0x0400186B RID: 6251
		public int OutUcastPkts;

		// Token: 0x0400186C RID: 6252
		public int OutNUcastPkts;

		// Token: 0x0400186D RID: 6253
		public int OutDiscards;

		// Token: 0x0400186E RID: 6254
		public int OutErrors;

		// Token: 0x0400186F RID: 6255
		public int OutQLen;

		// Token: 0x04001870 RID: 6256
		public int DescrLen;

		// Token: 0x04001871 RID: 6257
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] Descr;
	}
}

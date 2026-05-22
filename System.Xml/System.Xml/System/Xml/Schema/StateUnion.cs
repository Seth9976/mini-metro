using System;
using System.Runtime.InteropServices;

namespace System.Xml.Schema
{
	// Token: 0x02000245 RID: 581
	[StructLayout(2)]
	internal struct StateUnion
	{
		// Token: 0x04000BCD RID: 3021
		[FieldOffset(0)]
		public int State;

		// Token: 0x04000BCE RID: 3022
		[FieldOffset(0)]
		public int AllElementsRequired;

		// Token: 0x04000BCF RID: 3023
		[FieldOffset(0)]
		public int CurPosIndex;

		// Token: 0x04000BD0 RID: 3024
		[FieldOffset(0)]
		public int NumberOfRunningPos;
	}
}

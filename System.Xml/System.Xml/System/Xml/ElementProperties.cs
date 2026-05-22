using System;

namespace System.Xml
{
	// Token: 0x0200002D RID: 45
	internal enum ElementProperties : uint
	{
		// Token: 0x0400007B RID: 123
		DEFAULT,
		// Token: 0x0400007C RID: 124
		URI_PARENT,
		// Token: 0x0400007D RID: 125
		BOOL_PARENT,
		// Token: 0x0400007E RID: 126
		NAME_PARENT = 4U,
		// Token: 0x0400007F RID: 127
		EMPTY = 8U,
		// Token: 0x04000080 RID: 128
		NO_ENTITIES = 16U,
		// Token: 0x04000081 RID: 129
		HEAD = 32U,
		// Token: 0x04000082 RID: 130
		BLOCK_WS = 64U,
		// Token: 0x04000083 RID: 131
		HAS_NS = 128U
	}
}

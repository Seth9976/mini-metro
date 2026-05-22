using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002C1 RID: 705
	internal enum CausalityRelation
	{
		// Token: 0x04000C66 RID: 3174
		AssignDelegate,
		// Token: 0x04000C67 RID: 3175
		Join,
		// Token: 0x04000C68 RID: 3176
		Choice,
		// Token: 0x04000C69 RID: 3177
		Cancel,
		// Token: 0x04000C6A RID: 3178
		Error
	}
}

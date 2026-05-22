using System;

namespace GAudio
{
	// Token: 0x02000441 RID: 1089
	public enum LoadOperationFailReason
	{
		// Token: 0x04001DB6 RID: 7606
		Unknown,
		// Token: 0x04001DB7 RID: 7607
		CannotOpenFile,
		// Token: 0x04001DB8 RID: 7608
		NoLargeEnoughChunkInAllocator,
		// Token: 0x04001DB9 RID: 7609
		OutOfPreAllocatedMemory
	}
}

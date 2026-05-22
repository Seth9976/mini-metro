using System;

namespace GAudio
{
	// Token: 0x02000427 RID: 1063
	public interface IGATDataAllocatorOwner
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002B21 RID: 11041
		GATDataAllocator DataAllocator { get; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002B22 RID: 11042
		GATDataAllocator.InitializationSettings AllocatorInitSettings { get; }
	}
}

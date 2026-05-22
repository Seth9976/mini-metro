using System;

namespace GAudio
{
	// Token: 0x02000432 RID: 1074
	public interface IRetainable
	{
		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002B80 RID: 11136
		int RetainCount { get; }

		// Token: 0x06002B81 RID: 11137
		void Retain();

		// Token: 0x06002B82 RID: 11138
		void Release();
	}
}

using System;

namespace GAudio
{
	// Token: 0x02000451 RID: 1105
	public interface IGATAudioThreadStream
	{
		// Token: 0x06002C4B RID: 11339
		void AddAudioThreadStreamClient(IGATAudioThreadStreamClient client);

		// Token: 0x06002C4C RID: 11340
		void RemoveAudioThreadStreamClient(IGATAudioThreadStreamClient client);

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002C4D RID: 11341
		int NbOfChannels { get; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002C4E RID: 11342
		int BufferSizePerChannel { get; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002C4F RID: 11343
		IntPtr BufferPointer { get; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002C50 RID: 11344
		int BufferOffset { get; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002C51 RID: 11345
		string StreamName { get; }
	}
}

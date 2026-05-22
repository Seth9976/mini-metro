using System;

namespace GAudio
{
	// Token: 0x0200045F RID: 1119
	public interface IGATBufferedSample
	{
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002CC5 RID: 11461
		bool IsFirstChunk { get; }

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06002CC6 RID: 11462
		// (set) Token: 0x06002CC7 RID: 11463
		bool IsLastChunk { get; set; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06002CC8 RID: 11464
		AGATPanInfo PanInfo { get; }

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002CC9 RID: 11465
		GATData AudioData { get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002CCA RID: 11466
		// (set) Token: 0x06002CCB RID: 11467
		int NextIndex { get; set; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002CCC RID: 11468
		int OffsetInBuffer { get; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002CCD RID: 11469
		GATData ProcessingBuffer { get; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002CCE RID: 11470
		GATTrack Track { get; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002CCF RID: 11471
		float PlayingGain { get; }

		// Token: 0x06002CD0 RID: 11472
		void CacheToProcessingBuffer(int length);
	}
}

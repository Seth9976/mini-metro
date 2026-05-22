using System;

namespace NVorbis
{
	// Token: 0x02000498 RID: 1176
	public interface IVorbisStreamStatus
	{
		// Token: 0x06002ECE RID: 11982
		void ResetStats();

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002ECF RID: 11983
		int EffectiveBitRate { get; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002ED0 RID: 11984
		int InstantBitRate { get; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002ED1 RID: 11985
		TimeSpan PageLatency { get; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002ED2 RID: 11986
		TimeSpan PacketLatency { get; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002ED3 RID: 11987
		TimeSpan SecondLatency { get; }

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002ED4 RID: 11988
		long OverheadBits { get; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002ED5 RID: 11989
		long AudioBits { get; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002ED6 RID: 11990
		int PagesRead { get; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002ED7 RID: 11991
		int TotalPages { get; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002ED8 RID: 11992
		bool Clipped { get; }
	}
}

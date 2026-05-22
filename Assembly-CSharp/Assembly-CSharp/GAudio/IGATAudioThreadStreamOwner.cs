using System;

namespace GAudio
{
	// Token: 0x02000453 RID: 1107
	public interface IGATAudioThreadStreamOwner
	{
		// Token: 0x06002C53 RID: 11347
		IGATAudioThreadStream GetAudioThreadStream(int streamIndex);

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002C54 RID: 11348
		int NbOfStreams { get; }
	}
}

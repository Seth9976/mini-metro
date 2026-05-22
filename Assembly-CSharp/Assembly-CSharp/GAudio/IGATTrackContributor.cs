using System;

namespace GAudio
{
	// Token: 0x02000455 RID: 1109
	public interface IGATTrackContributor
	{
		// Token: 0x06002C56 RID: 11350
		bool MixToTrack(GATData trackMonoBuffer, int trackNb);
	}
}

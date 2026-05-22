using System;

namespace GAudio
{
	// Token: 0x02000473 RID: 1139
	public interface IGATPulseController
	{
		// Token: 0x06002D6C RID: 11628
		void OnPulseControl(IGATPulseInfo prevPulseInfo);
	}
}

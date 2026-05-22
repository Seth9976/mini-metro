using System;

namespace GAudio
{
	// Token: 0x02000452 RID: 1106
	public interface IGATAudioThreadStreamClient
	{
		// Token: 0x06002C52 RID: 11346
		void HandleAudioThreadStream(float[] data, int offset, bool emptyData, IGATAudioThreadStream stream);
	}
}

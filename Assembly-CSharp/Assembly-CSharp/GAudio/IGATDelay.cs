using System;

namespace GAudio
{
	// Token: 0x02000418 RID: 1048
	public interface IGATDelay
	{
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002A79 RID: 10873
		// (set) Token: 0x06002A7A RID: 10874
		[FloatPropertyRange(0.001f, 1f)]
		float Delay { get; set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002A7B RID: 10875
		// (set) Token: 0x06002A7C RID: 10876
		[FloatPropertyRange(0f, 1f)]
		float Feedback { get; set; }
	}
}

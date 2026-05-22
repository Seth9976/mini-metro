using System;

namespace GAudio
{
	// Token: 0x0200041D RID: 1053
	public interface IGATGainFilter
	{
		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002AA3 RID: 10915
		// (set) Token: 0x06002AA4 RID: 10916
		[FloatPropertyRange(0f, 5f)]
		float Gain { get; set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002AA5 RID: 10917
		// (set) Token: 0x06002AA6 RID: 10918
		[ToggleGroupProperty(1)]
		bool Clip { get; set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002AA7 RID: 10919
		// (set) Token: 0x06002AA8 RID: 10920
		[FloatPropertyRange(0f, 1f)]
		float Threshold { get; set; }
	}
}

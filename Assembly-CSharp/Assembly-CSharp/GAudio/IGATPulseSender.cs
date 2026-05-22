using System;

namespace GAudio
{
	// Token: 0x02000471 RID: 1137
	public interface IGATPulseSender
	{
		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002D68 RID: 11624
		IGATPulseInfo PulseInfo { get; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002D69 RID: 11625
		IGATPulseInfo MasterPulseInfo { get; }
	}
}

using System;

namespace GAudio
{
	// Token: 0x02000408 RID: 1032
	public interface IGATAudialSaturator
	{
		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060029F7 RID: 10743
		// (set) Token: 0x060029F8 RID: 10744
		[FloatPropertyRange(0f, 3f)]
		float InGain { get; set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060029F9 RID: 10745
		// (set) Token: 0x060029FA RID: 10746
		[FloatPropertyRange(0f, 1f)]
		float Thresh { get; set; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060029FB RID: 10747
		// (set) Token: 0x060029FC RID: 10748
		[FloatPropertyRange(0f, 1f)]
		float Amount { get; set; }
	}
}

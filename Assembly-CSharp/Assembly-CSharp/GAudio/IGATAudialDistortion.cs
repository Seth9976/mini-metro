using System;

namespace GAudio
{
	// Token: 0x02000406 RID: 1030
	public interface IGATAudialDistortion
	{
		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060029DF RID: 10719
		// (set) Token: 0x060029E0 RID: 10720
		[FloatPropertyRange(0f, 3f)]
		float InGain { get; set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060029E1 RID: 10721
		// (set) Token: 0x060029E2 RID: 10722
		[FloatPropertyRange(1E-05f, 1f)]
		float Thresh { get; set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x060029E3 RID: 10723
		// (set) Token: 0x060029E4 RID: 10724
		[FloatPropertyRange(0f, 1f)]
		float DryWet { get; set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060029E5 RID: 10725
		// (set) Token: 0x060029E6 RID: 10726
		[FloatPropertyRange(0f, 5f)]
		float OutGain { get; set; }
	}
}

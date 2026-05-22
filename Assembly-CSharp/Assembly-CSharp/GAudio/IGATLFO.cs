using System;

namespace GAudio
{
	// Token: 0x0200041F RID: 1055
	public interface IGATLFO
	{
		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002AB9 RID: 10937
		// (set) Token: 0x06002ABA RID: 10938
		[FloatPropertyRange(0.25f, 20f)]
		float Frequency { get; set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002ABB RID: 10939
		// (set) Token: 0x06002ABC RID: 10940
		[FloatPropertyRange(0f, 1f)]
		float Strength { get; set; }

		// Token: 0x06002ABD RID: 10941
		void SetInitParams(float frequency, float strength);
	}
}

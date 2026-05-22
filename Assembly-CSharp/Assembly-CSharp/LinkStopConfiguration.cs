using System;

// Token: 0x02000127 RID: 295
public struct LinkStopConfiguration
{
	// Token: 0x06000C6B RID: 3179 RVA: 0x0004A0FF File Offset: 0x000482FF
	public LinkStopConfiguration(CardinalDirection direction, int platform)
	{
		this = default(LinkStopConfiguration);
		this.Direction = direction;
		this.Platform = platform;
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0004A116 File Offset: 0x00048316
	// (set) Token: 0x06000C6D RID: 3181 RVA: 0x0004A11E File Offset: 0x0004831E
	public CardinalDirection Direction { readonly get; set; }

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0004A127 File Offset: 0x00048327
	// (set) Token: 0x06000C6F RID: 3183 RVA: 0x0004A12F File Offset: 0x0004832F
	public int Platform { readonly get; set; }

	// Token: 0x06000C70 RID: 3184 RVA: 0x0004A138 File Offset: 0x00048338
	public override string ToString()
	{
		return string.Format("[LinkStopConfiguration: Direction={0}, Platform={1}]", this.Direction, this.Platform);
	}
}

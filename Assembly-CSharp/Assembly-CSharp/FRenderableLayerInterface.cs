using System;

// Token: 0x0200001F RID: 31
public interface FRenderableLayerInterface
{
	// Token: 0x060000D6 RID: 214
	void Update(FRenderPartition partition, int depth);

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x060000D7 RID: 215
	int SortOrder { get; }
}

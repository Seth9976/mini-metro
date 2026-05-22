using System;

// Token: 0x020001C3 RID: 451
public interface GifCapturer
{
	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x060014E4 RID: 5348
	bool IsSaving { get; }

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x060014E5 RID: 5349
	float GifDuration { get; }

	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x060014E6 RID: 5350
	int FrameCount { get; }

	// Token: 0x060014E7 RID: 5351
	bool SaveGIF(Game game, string tag);

	// Token: 0x060014E8 RID: 5352
	void SetFrame(Game game, int frame);

	// Token: 0x060014E9 RID: 5353
	float ProcessSave(Game game);
}

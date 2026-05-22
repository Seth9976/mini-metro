using System;

namespace UnityEngine.UI
{
	// Token: 0x0200003B RID: 59
	public interface ILayoutElement
	{
		// Token: 0x06000280 RID: 640
		void CalculateLayoutInputHorizontal();

		// Token: 0x06000281 RID: 641
		void CalculateLayoutInputVertical();

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000282 RID: 642
		float minWidth { get; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000283 RID: 643
		float preferredWidth { get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000284 RID: 644
		float flexibleWidth { get; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000285 RID: 645
		float minHeight { get; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000286 RID: 646
		float preferredHeight { get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000287 RID: 647
		float flexibleHeight { get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000288 RID: 648
		int layoutPriority { get; }
	}
}

using System;

namespace UnityEngine.UI
{
	// Token: 0x0200000D RID: 13
	public interface IClippable
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000044 RID: 68
		GameObject gameObject { get; }

		// Token: 0x06000045 RID: 69
		void RecalculateClipping();

		// Token: 0x06000046 RID: 70
		void SetClipRect(Rect value, bool validRect);

		// Token: 0x06000047 RID: 71
		void SetClipSoftness(Vector2 clipSoftness);
	}
}

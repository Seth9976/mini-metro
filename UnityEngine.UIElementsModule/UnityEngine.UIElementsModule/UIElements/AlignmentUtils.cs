using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000018 RID: 24
	internal static class AlignmentUtils
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00002EBC File Offset: 0x000010BC
		internal static float RoundToPixelGrid(float v, float pixelsPerPoint, float offset = 0.02f)
		{
			return Mathf.Floor(v * pixelsPerPoint + 0.5f + offset) / pixelsPerPoint;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002EE0 File Offset: 0x000010E0
		internal static float CeilToPixelGrid(float v, float pixelsPerPoint, float offset = -0.02f)
		{
			return Mathf.Ceil(v * pixelsPerPoint + offset) / pixelsPerPoint;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002F00 File Offset: 0x00001100
		internal static float RoundToPanelPixelSize(this VisualElement ve, float v)
		{
			return AlignmentUtils.RoundToPixelGrid(v, ve.scaledPixelsPerPoint, 0.02f);
		}
	}
}

using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C7 RID: 711
	internal interface IStylePainter
	{
		// Token: 0x06001424 RID: 5156
		void DrawText(TextElement te);

		// Token: 0x06001425 RID: 5157
		void DrawRectangle(MeshGenerationContextUtils.RectangleParams rectParams);

		// Token: 0x06001426 RID: 5158
		void DrawImmediate(Action callback, bool cullingEnabled);
	}
}

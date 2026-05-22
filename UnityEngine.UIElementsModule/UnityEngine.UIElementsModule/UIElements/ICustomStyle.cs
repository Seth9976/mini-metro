using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027D RID: 637
	public interface ICustomStyle
	{
		// Token: 0x060010A9 RID: 4265
		bool TryGetValue(CustomStyleProperty<float> property, out float value);

		// Token: 0x060010AA RID: 4266
		bool TryGetValue(CustomStyleProperty<int> property, out int value);

		// Token: 0x060010AB RID: 4267
		bool TryGetValue(CustomStyleProperty<Color> property, out Color value);

		// Token: 0x060010AC RID: 4268
		bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value);

		// Token: 0x060010AD RID: 4269
		bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value);

		// Token: 0x060010AE RID: 4270
		bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value);

		// Token: 0x060010AF RID: 4271
		bool TryGetValue(CustomStyleProperty<string> property, out string value);
	}
}

using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003DF RID: 991
	internal class ShaderInfoStorageRGBAFloat : ShaderInfoStorage<Color>
	{
		// Token: 0x06001A25 RID: 6693 RVA: 0x00071180 File Offset: 0x0006F380
		public ShaderInfoStorageRGBAFloat(int initialSize = 64, int maxSize = 4096)
			: base(TextureFormat.RGBAFloat, ShaderInfoStorageRGBAFloat.s_Convert, initialSize, maxSize)
		{
		}

		// Token: 0x04000E51 RID: 3665
		private static readonly Func<Color, Color> s_Convert = (Color c) => c;
	}
}

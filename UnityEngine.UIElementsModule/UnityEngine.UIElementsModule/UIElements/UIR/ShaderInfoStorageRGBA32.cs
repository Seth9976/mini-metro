using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003DD RID: 989
	internal class ShaderInfoStorageRGBA32 : ShaderInfoStorage<Color32>
	{
		// Token: 0x06001A20 RID: 6688 RVA: 0x00071143 File Offset: 0x0006F343
		public ShaderInfoStorageRGBA32(int initialSize = 64, int maxSize = 4096)
			: base(TextureFormat.RGBA32, ShaderInfoStorageRGBA32.s_Convert, initialSize, maxSize)
		{
		}

		// Token: 0x04000E4F RID: 3663
		private static readonly Func<Color, Color32> s_Convert = (Color c) => c;
	}
}

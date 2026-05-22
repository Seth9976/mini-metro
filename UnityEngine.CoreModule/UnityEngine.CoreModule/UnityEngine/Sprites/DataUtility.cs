using System;

namespace UnityEngine.Sprites
{
	// Token: 0x0200015E RID: 350
	public sealed class DataUtility
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		public static Vector4 GetInnerUV(Sprite sprite)
		{
			return sprite.GetInnerUVs();
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00011DD8 File Offset: 0x0000FFD8
		public static Vector4 GetOuterUV(Sprite sprite)
		{
			return sprite.GetOuterUVs();
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00011DF0 File Offset: 0x0000FFF0
		public static Vector4 GetPadding(Sprite sprite)
		{
			return sprite.GetPadding();
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00011E08 File Offset: 0x00010008
		public static Vector2 GetMinSize(Sprite sprite)
		{
			Vector2 vector;
			vector.x = sprite.border.x + sprite.border.z;
			vector.y = sprite.border.y + sprite.border.w;
			return vector;
		}
	}
}

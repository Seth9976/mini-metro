using System;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x02000009 RID: 9
	public readonly struct TerrainTileCoord
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002175 File Offset: 0x00000375
		public TerrainTileCoord(int tileX, int tileZ)
		{
			this.tileX = tileX;
			this.tileZ = tileZ;
		}

		// Token: 0x0400001A RID: 26
		public readonly int tileX;

		// Token: 0x0400001B RID: 27
		public readonly int tileZ;
	}
}

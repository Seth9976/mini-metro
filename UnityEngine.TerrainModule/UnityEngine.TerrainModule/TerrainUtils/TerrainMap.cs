using System;
using System.Collections.Generic;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x0200000A RID: 10
	public class TerrainMap
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002188 File Offset: 0x00000388
		public Terrain GetTerrain(int tileX, int tileZ)
		{
			Terrain terrain = null;
			this.m_terrainTiles.TryGetValue(new TerrainTileCoord(tileX, tileZ), out terrain);
			return terrain;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000021B4 File Offset: 0x000003B4
		public static TerrainMap CreateFromPlacement(Terrain originTerrain, Predicate<Terrain> filter = null, bool fullValidation = true)
		{
			bool flag = Terrain.activeTerrains == null || Terrain.activeTerrains.Length == 0 || originTerrain == null;
			TerrainMap terrainMap;
			if (flag)
			{
				terrainMap = null;
			}
			else
			{
				bool flag2 = originTerrain.terrainData == null;
				if (flag2)
				{
					terrainMap = null;
				}
				else
				{
					int groupID = originTerrain.groupingID;
					float x3 = originTerrain.transform.position.x;
					float z = originTerrain.transform.position.z;
					float x2 = originTerrain.terrainData.size.x;
					float z2 = originTerrain.terrainData.size.z;
					bool flag3 = filter == null;
					if (flag3)
					{
						filter = (Terrain x) => x.groupingID == groupID;
					}
					terrainMap = TerrainMap.CreateFromPlacement(new Vector2(x3, z), new Vector2(x2, z2), filter, fullValidation);
				}
			}
			return terrainMap;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002290 File Offset: 0x00000490
		public static TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, Predicate<Terrain> filter = null, bool fullValidation = true)
		{
			bool flag = Terrain.activeTerrains == null || Terrain.activeTerrains.Length == 0;
			TerrainMap terrainMap;
			if (flag)
			{
				terrainMap = null;
			}
			else
			{
				TerrainMap terrainMap2 = new TerrainMap();
				float num = 1f / gridSize.x;
				float num2 = 1f / gridSize.y;
				foreach (Terrain terrain in Terrain.activeTerrains)
				{
					bool flag2 = terrain.terrainData == null;
					if (!flag2)
					{
						bool flag3 = filter == null || filter(terrain);
						if (flag3)
						{
							Vector3 position = terrain.transform.position;
							int num3 = Mathf.RoundToInt((position.x - gridOrigin.x) * num);
							int num4 = Mathf.RoundToInt((position.z - gridOrigin.y) * num2);
							terrainMap2.TryToAddTerrain(num3, num4, terrain);
						}
					}
				}
				if (fullValidation)
				{
					terrainMap2.Validate();
				}
				terrainMap = ((terrainMap2.m_terrainTiles.Count > 0) ? terrainMap2 : null);
			}
			return terrainMap;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000023A1 File Offset: 0x000005A1
		public Dictionary<TerrainTileCoord, Terrain> terrainTiles
		{
			get
			{
				return this.m_terrainTiles;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000023A9 File Offset: 0x000005A9
		public TerrainMap()
		{
			this.m_errorCode = TerrainMapStatusCode.OK;
			this.m_terrainTiles = new Dictionary<TerrainTileCoord, Terrain>();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023C8 File Offset: 0x000005C8
		private void AddTerrainInternal(int x, int z, Terrain terrain)
		{
			bool flag = this.m_terrainTiles.Count == 0;
			if (flag)
			{
				this.m_patchSize = terrain.terrainData.size;
			}
			else
			{
				bool flag2 = terrain.terrainData.size != this.m_patchSize;
				if (flag2)
				{
					this.m_errorCode |= TerrainMapStatusCode.SizeMismatch;
				}
			}
			this.m_terrainTiles.Add(new TerrainTileCoord(x, z), terrain);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000243C File Offset: 0x0000063C
		private bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain)
		{
			bool flag = false;
			bool flag2 = terrain != null;
			if (flag2)
			{
				Terrain terrain2 = this.GetTerrain(tileX, tileZ);
				bool flag3 = terrain2 != null;
				if (flag3)
				{
					bool flag4 = terrain2 != terrain;
					if (flag4)
					{
						this.m_errorCode |= TerrainMapStatusCode.Overlapping;
					}
				}
				else
				{
					this.AddTerrainInternal(tileX, tileZ, terrain);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000024A4 File Offset: 0x000006A4
		private void ValidateTerrain(int tileX, int tileZ)
		{
			Terrain terrain = this.GetTerrain(tileX, tileZ);
			bool flag = terrain != null;
			if (flag)
			{
				Terrain terrain2 = this.GetTerrain(tileX - 1, tileZ);
				Terrain terrain3 = this.GetTerrain(tileX + 1, tileZ);
				Terrain terrain4 = this.GetTerrain(tileX, tileZ + 1);
				Terrain terrain5 = this.GetTerrain(tileX, tileZ - 1);
				bool flag2 = terrain2;
				if (flag2)
				{
					bool flag3 = !Mathf.Approximately(terrain.transform.position.x, terrain2.transform.position.x + terrain2.terrainData.size.x) || !Mathf.Approximately(terrain.transform.position.z, terrain2.transform.position.z);
					if (flag3)
					{
						this.m_errorCode |= TerrainMapStatusCode.EdgeAlignmentMismatch;
					}
				}
				bool flag4 = terrain3;
				if (flag4)
				{
					bool flag5 = !Mathf.Approximately(terrain.transform.position.x + terrain.terrainData.size.x, terrain3.transform.position.x) || !Mathf.Approximately(terrain.transform.position.z, terrain3.transform.position.z);
					if (flag5)
					{
						this.m_errorCode |= TerrainMapStatusCode.EdgeAlignmentMismatch;
					}
				}
				bool flag6 = terrain4;
				if (flag6)
				{
					bool flag7 = !Mathf.Approximately(terrain.transform.position.x, terrain4.transform.position.x) || !Mathf.Approximately(terrain.transform.position.z + terrain.terrainData.size.z, terrain4.transform.position.z);
					if (flag7)
					{
						this.m_errorCode |= TerrainMapStatusCode.EdgeAlignmentMismatch;
					}
				}
				bool flag8 = terrain5;
				if (flag8)
				{
					bool flag9 = !Mathf.Approximately(terrain.transform.position.x, terrain5.transform.position.x) || !Mathf.Approximately(terrain.transform.position.z, terrain5.transform.position.z + terrain5.terrainData.size.z);
					if (flag9)
					{
						this.m_errorCode |= TerrainMapStatusCode.EdgeAlignmentMismatch;
					}
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002720 File Offset: 0x00000920
		private TerrainMapStatusCode Validate()
		{
			foreach (TerrainTileCoord terrainTileCoord in this.m_terrainTiles.Keys)
			{
				this.ValidateTerrain(terrainTileCoord.tileX, terrainTileCoord.tileZ);
			}
			return this.m_errorCode;
		}

		// Token: 0x0400001C RID: 28
		private Vector3 m_patchSize;

		// Token: 0x0400001D RID: 29
		private TerrainMapStatusCode m_errorCode;

		// Token: 0x0400001E RID: 30
		private Dictionary<TerrainTileCoord, Terrain> m_terrainTiles;
	}
}

using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x0200000C RID: 12
	[RequiredByNativeCode]
	[NativeType(Header = "Modules/Tilemap/TilemapScripting.h")]
	public struct TileData
	{
		// Token: 0x17000008 RID: 8
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000026BC File Offset: 0x000008BC
		public Sprite sprite
		{
			set
			{
				this.m_Sprite = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000026D7 File Offset: 0x000008D7
		public Color color
		{
			set
			{
				this.m_Color = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000026E1 File Offset: 0x000008E1
		public Matrix4x4 transform
		{
			set
			{
				this.m_Transform = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000026EB File Offset: 0x000008EB
		public GameObject gameObject
		{
			set
			{
				this.m_GameObject = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002707 File Offset: 0x00000907
		public TileFlags flags
		{
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002711 File Offset: 0x00000911
		public Tile.ColliderType colliderType
		{
			set
			{
				this.m_ColliderType = value;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000271C File Offset: 0x0000091C
		private static TileData CreateDefault()
		{
			return new TileData
			{
				color = Color.white,
				transform = Matrix4x4.identity,
				flags = TileFlags.None,
				colliderType = Tile.ColliderType.None
			};
		}

		// Token: 0x04000025 RID: 37
		private int m_Sprite;

		// Token: 0x04000026 RID: 38
		private Color m_Color;

		// Token: 0x04000027 RID: 39
		private Matrix4x4 m_Transform;

		// Token: 0x04000028 RID: 40
		private int m_GameObject;

		// Token: 0x04000029 RID: 41
		private TileFlags m_Flags;

		// Token: 0x0400002A RID: 42
		private Tile.ColliderType m_ColliderType;

		// Token: 0x0400002B RID: 43
		internal static readonly TileData Default = TileData.CreateDefault();
	}
}

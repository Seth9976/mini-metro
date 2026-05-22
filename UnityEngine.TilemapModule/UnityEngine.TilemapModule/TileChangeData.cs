using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x0200000E RID: 14
	[RequiredByNativeCode]
	[NativeType(Header = "Modules/Tilemap/TilemapScripting.h")]
	public struct TileChangeData
	{
		// Token: 0x04000032 RID: 50
		private Vector3Int m_Position;

		// Token: 0x04000033 RID: 51
		private Object m_TileAsset;

		// Token: 0x04000034 RID: 52
		private Color m_Color;

		// Token: 0x04000035 RID: 53
		private Matrix4x4 m_Transform;
	}
}

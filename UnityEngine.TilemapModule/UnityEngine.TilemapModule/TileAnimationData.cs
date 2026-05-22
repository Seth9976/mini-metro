using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x0200000F RID: 15
	[RequiredByNativeCode]
	[NativeType(Header = "Modules/Tilemap/TilemapScripting.h")]
	public struct TileAnimationData
	{
		// Token: 0x04000036 RID: 54
		private Sprite[] m_AnimatedSprites;

		// Token: 0x04000037 RID: 55
		private float m_AnimationSpeed;

		// Token: 0x04000038 RID: 56
		private float m_AnimationStartTime;

		// Token: 0x04000039 RID: 57
		private TileAnimationFlags m_Flags;
	}
}

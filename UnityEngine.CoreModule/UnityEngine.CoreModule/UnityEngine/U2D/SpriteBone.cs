using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.U2D
{
	// Token: 0x0200015F RID: 351
	[NativeType(CodegenOptions.Custom, "ScriptingSpriteBone")]
	[MovedFrom("UnityEngine.Experimental.U2D")]
	[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
	[NativeHeader("Runtime/2D/Common/SpriteDataMarshalling.h")]
	[RequiredByNativeCode]
	[Serializable]
	public struct SpriteBone
	{
		// Token: 0x04000552 RID: 1362
		[NativeName("name")]
		[SerializeField]
		private string m_Name;

		// Token: 0x04000553 RID: 1363
		[NativeName("guid")]
		[SerializeField]
		private string m_Guid;

		// Token: 0x04000554 RID: 1364
		[NativeName("position")]
		[SerializeField]
		private Vector3 m_Position;

		// Token: 0x04000555 RID: 1365
		[NativeName("rotation")]
		[SerializeField]
		private Quaternion m_Rotation;

		// Token: 0x04000556 RID: 1366
		[SerializeField]
		[NativeName("length")]
		private float m_Length;

		// Token: 0x04000557 RID: 1367
		[NativeName("parentId")]
		[SerializeField]
		private int m_ParentId;

		// Token: 0x04000558 RID: 1368
		[SerializeField]
		[NativeName("color")]
		private Color32 m_Color;
	}
}

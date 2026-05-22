using System;

namespace UnityEngine.UI
{
	// Token: 0x02000076 RID: 118
	public interface IMeshModifier
	{
		// Token: 0x060004EA RID: 1258
		[Obsolete("use IMeshModifier.ModifyMesh (VertexHelper verts) instead", false)]
		void ModifyMesh(Mesh mesh);

		// Token: 0x060004EB RID: 1259
		void ModifyMesh(VertexHelper verts);
	}
}

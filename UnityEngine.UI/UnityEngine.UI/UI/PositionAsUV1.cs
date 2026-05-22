using System;

namespace UnityEngine.UI
{
	// Token: 0x02000078 RID: 120
	[AddComponentMenu("UI/Effects/Position As UV1", 82)]
	public class PositionAsUV1 : BaseMeshEffect
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00015AB5 File Offset: 0x00013CB5
		protected PositionAsUV1()
		{
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00015AC0 File Offset: 0x00013CC0
		public override void ModifyMesh(VertexHelper vh)
		{
			UIVertex uivertex = default(UIVertex);
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref uivertex, i);
				uivertex.uv1 = new Vector2(uivertex.position.x, uivertex.position.y);
				vh.SetUIVertex(uivertex, i);
			}
		}
	}
}

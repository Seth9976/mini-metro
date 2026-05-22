using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UI
{
	// Token: 0x02000079 RID: 121
	[AddComponentMenu("UI/Effects/Shadow", 80)]
	public class Shadow : BaseMeshEffect
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x00015B20 File Offset: 0x00013D20
		protected Shadow()
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00015B6E File Offset: 0x00013D6E
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00015B76 File Offset: 0x00013D76
		public Color effectColor
		{
			get
			{
				return this.m_EffectColor;
			}
			set
			{
				this.m_EffectColor = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00015B98 File Offset: 0x00013D98
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00015BA0 File Offset: 0x00013DA0
		public Vector2 effectDistance
		{
			get
			{
				return this.m_EffectDistance;
			}
			set
			{
				if (value.x > 600f)
				{
					value.x = 600f;
				}
				if (value.x < -600f)
				{
					value.x = -600f;
				}
				if (value.y > 600f)
				{
					value.y = 600f;
				}
				if (value.y < -600f)
				{
					value.y = -600f;
				}
				if (this.m_EffectDistance == value)
				{
					return;
				}
				this.m_EffectDistance = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00015C40 File Offset: 0x00013E40
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00015C48 File Offset: 0x00013E48
		public bool useGraphicAlpha
		{
			get
			{
				return this.m_UseGraphicAlpha;
			}
			set
			{
				this.m_UseGraphicAlpha = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00015C6C File Offset: 0x00013E6C
		protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
			int num = verts.Count + end - start;
			if (verts.Capacity < num)
			{
				verts.Capacity = num;
			}
			for (int i = start; i < end; i++)
			{
				UIVertex uivertex = verts[i];
				verts.Add(uivertex);
				Vector3 position = uivertex.position;
				position.x += x;
				position.y += y;
				uivertex.position = position;
				Color32 color2 = color;
				if (this.m_UseGraphicAlpha)
				{
					color2.a = color2.a * verts[i].color.a / byte.MaxValue;
				}
				uivertex.color = color2;
				verts[i] = uivertex;
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00015D20 File Offset: 0x00013F20
		protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
			this.ApplyShadowZeroAlloc(verts, color, start, end, x, y);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00015D34 File Offset: 0x00013F34
		public override void ModifyMesh(VertexHelper vh)
		{
			if (!this.IsActive())
			{
				return;
			}
			List<UIVertex> list = CollectionPool<List<UIVertex>, UIVertex>.Get();
			vh.GetUIVertexStream(list);
			this.ApplyShadow(list, this.effectColor, 0, list.Count, this.effectDistance.x, this.effectDistance.y);
			vh.Clear();
			vh.AddUIVertexTriangleStream(list);
			CollectionPool<List<UIVertex>, UIVertex>.Release(list);
		}

		// Token: 0x04000242 RID: 578
		[SerializeField]
		private Color m_EffectColor = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x04000243 RID: 579
		[SerializeField]
		private Vector2 m_EffectDistance = new Vector2(1f, -1f);

		// Token: 0x04000244 RID: 580
		[SerializeField]
		private bool m_UseGraphicAlpha = true;

		// Token: 0x04000245 RID: 581
		private const float kMaxEffectDistance = 600f;
	}
}

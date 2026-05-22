using System;

namespace UnityEngine.UI
{
	// Token: 0x0200000E RID: 14
	internal class RectangularVertexClipper
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public Rect GetCanvasRect(RectTransform t, Canvas c)
		{
			if (c == null)
			{
				return default(Rect);
			}
			t.GetWorldCorners(this.m_WorldCorners);
			Transform component = c.GetComponent<Transform>();
			for (int i = 0; i < 4; i++)
			{
				this.m_CanvasCorners[i] = component.InverseTransformPoint(this.m_WorldCorners[i]);
			}
			return new Rect(this.m_CanvasCorners[0].x, this.m_CanvasCorners[0].y, this.m_CanvasCorners[2].x - this.m_CanvasCorners[0].x, this.m_CanvasCorners[2].y - this.m_CanvasCorners[0].y);
		}

		// Token: 0x04000029 RID: 41
		private readonly Vector3[] m_WorldCorners = new Vector3[4];

		// Token: 0x0400002A RID: 42
		private readonly Vector3[] m_CanvasCorners = new Vector3[4];
	}
}

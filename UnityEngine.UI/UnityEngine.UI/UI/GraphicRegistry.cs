using System;
using System.Collections.Generic;
using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	// Token: 0x0200001C RID: 28
	public class GraphicRegistry
	{
		// Token: 0x06000108 RID: 264 RVA: 0x000053D5 File Offset: 0x000035D5
		protected GraphicRegistry()
		{
			GC.KeepAlive(new Dictionary<Graphic, int>());
			GC.KeepAlive(new Dictionary<ICanvasElement, int>());
			GC.KeepAlive(new Dictionary<IClipper, int>());
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00005411 File Offset: 0x00003611
		public static GraphicRegistry instance
		{
			get
			{
				if (GraphicRegistry.s_Instance == null)
				{
					GraphicRegistry.s_Instance = new GraphicRegistry();
				}
				return GraphicRegistry.s_Instance;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000542C File Offset: 0x0000362C
		public static void RegisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null || graphic == null)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			GraphicRegistry.instance.m_Graphics.TryGetValue(c, out indexedSet);
			if (indexedSet != null)
			{
				indexedSet.AddUnique(graphic, true);
				GraphicRegistry.RegisterRaycastGraphicForCanvas(c, graphic);
				return;
			}
			indexedSet = new IndexedSet<Graphic>();
			indexedSet.Add(graphic);
			GraphicRegistry.instance.m_Graphics.Add(c, indexedSet);
			GraphicRegistry.RegisterRaycastGraphicForCanvas(c, graphic);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005498 File Offset: 0x00003698
		public static void RegisterRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null || graphic == null || !graphic.raycastTarget)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			GraphicRegistry.instance.m_RaycastableGraphics.TryGetValue(c, out indexedSet);
			if (indexedSet != null)
			{
				indexedSet.AddUnique(graphic, true);
				return;
			}
			indexedSet = new IndexedSet<Graphic>();
			indexedSet.Add(graphic);
			GraphicRegistry.instance.m_RaycastableGraphics.Add(c, indexedSet);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005500 File Offset: 0x00003700
		public static void UnregisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null || graphic == null)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			if (GraphicRegistry.instance.m_Graphics.TryGetValue(c, out indexedSet))
			{
				indexedSet.Remove(graphic);
				if (indexedSet.Capacity == 0)
				{
					GraphicRegistry.instance.m_Graphics.Remove(c);
				}
				GraphicRegistry.UnregisterRaycastGraphicForCanvas(c, graphic);
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000555C File Offset: 0x0000375C
		public static void UnregisterRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null || graphic == null)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			if (GraphicRegistry.instance.m_RaycastableGraphics.TryGetValue(c, out indexedSet))
			{
				indexedSet.Remove(graphic);
				if (indexedSet.Count == 0)
				{
					GraphicRegistry.instance.m_RaycastableGraphics.Remove(c);
				}
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000055B4 File Offset: 0x000037B4
		public static void DisableGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			if (GraphicRegistry.instance.m_Graphics.TryGetValue(c, out indexedSet))
			{
				indexedSet.DisableItem(graphic);
				if (indexedSet.Capacity == 0)
				{
					GraphicRegistry.instance.m_Graphics.Remove(c);
				}
				GraphicRegistry.DisableRaycastGraphicForCanvas(c, graphic);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005608 File Offset: 0x00003808
		public static void DisableRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			if (c == null || !graphic.raycastTarget)
			{
				return;
			}
			IndexedSet<Graphic> indexedSet;
			if (GraphicRegistry.instance.m_RaycastableGraphics.TryGetValue(c, out indexedSet))
			{
				indexedSet.DisableItem(graphic);
				if (indexedSet.Capacity == 0)
				{
					GraphicRegistry.instance.m_RaycastableGraphics.Remove(c);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000565C File Offset: 0x0000385C
		public static IList<Graphic> GetRaycastableGraphicsForCanvas(Canvas canvas)
		{
			IndexedSet<Graphic> indexedSet;
			if (GraphicRegistry.instance.m_RaycastableGraphics.TryGetValue(canvas, out indexedSet))
			{
				return indexedSet;
			}
			return GraphicRegistry.s_EmptyList;
		}

		// Token: 0x0400007A RID: 122
		private static GraphicRegistry s_Instance;

		// Token: 0x0400007B RID: 123
		private readonly Dictionary<Canvas, IndexedSet<Graphic>> m_Graphics = new Dictionary<Canvas, IndexedSet<Graphic>>();

		// Token: 0x0400007C RID: 124
		private readonly Dictionary<Canvas, IndexedSet<Graphic>> m_RaycastableGraphics = new Dictionary<Canvas, IndexedSet<Graphic>>();

		// Token: 0x0400007D RID: 125
		private static readonly List<Graphic> s_EmptyList = new List<Graphic>();
	}
}

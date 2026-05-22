using System;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000266 RID: 614
	public class MeshGenerationContext
	{
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0003DD3C File Offset: 0x0003BF3C
		public Painter2D painter2D
		{
			get
			{
				bool flag = this.m_Painter2D == null;
				if (flag)
				{
					this.m_Painter2D = new Painter2D(this);
				}
				return this.m_Painter2D;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0003DD6D File Offset: 0x0003BF6D
		internal bool hasPainter2D
		{
			get
			{
				return this.m_Painter2D != null;
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0003DD78 File Offset: 0x0003BF78
		internal MeshGenerationContext(IStylePainter painter)
		{
			this.painter = painter;
		}

		// Token: 0x04000827 RID: 2087
		private Painter2D m_Painter2D;

		// Token: 0x04000828 RID: 2088
		private static readonly ProfilerMarker s_AllocateMarker = new ProfilerMarker("UIR.MeshGenerationContext.Allocate");

		// Token: 0x04000829 RID: 2089
		private static readonly ProfilerMarker s_DrawVectorImageMarker = new ProfilerMarker("UIR.MeshGenerationContext.DrawVectorImage");

		// Token: 0x0400082A RID: 2090
		internal IStylePainter painter;

		// Token: 0x02000267 RID: 615
		[Flags]
		internal enum MeshFlags
		{
			// Token: 0x0400082C RID: 2092
			None = 0,
			// Token: 0x0400082D RID: 2093
			UVisDisplacement = 1,
			// Token: 0x0400082E RID: 2094
			SkipDynamicAtlas = 2
		}
	}
}

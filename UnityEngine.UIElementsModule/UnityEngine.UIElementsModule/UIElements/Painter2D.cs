using System;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000268 RID: 616
	public class Painter2D : IDisposable
	{
		// Token: 0x06000F7F RID: 3967 RVA: 0x0003DDA9 File Offset: 0x0003BFA9
		internal Painter2D(MeshGenerationContext ctx)
		{
			this.m_Handle = new SafeHandleAccess(UIPainter2D.Create(false));
			this.m_Ctx = ctx;
			this.Reset();
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0003DDD2 File Offset: 0x0003BFD2
		public Painter2D()
		{
			this.m_Handle = new SafeHandleAccess(UIPainter2D.Create(true));
			this.m_DetachedAllocator = new DetachedAllocator();
			Painter2D.isPainterActive = true;
			this.Reset();
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0003DE06 File Offset: 0x0003C006
		internal void Reset()
		{
			UIPainter2D.Reset(this.m_Handle);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0003DE1A File Offset: 0x0003C01A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0003DE2C File Offset: 0x0003C02C
		private void Dispose(bool disposing)
		{
			bool disposed = this.m_Disposed;
			if (!disposed)
			{
				if (disposing)
				{
					bool flag = !this.m_Handle.IsNull();
					if (flag)
					{
						UIPainter2D.Destroy(this.m_Handle);
						this.m_Handle = new SafeHandleAccess(IntPtr.Zero);
					}
					bool flag2 = this.m_DetachedAllocator != null;
					if (flag2)
					{
						this.m_DetachedAllocator.Dispose();
					}
				}
				this.m_Disposed = true;
			}
		}

		// Token: 0x17000339 RID: 825
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0003DEA4 File Offset: 0x0003C0A4
		internal static bool isPainterActive
		{
			[CompilerGenerated]
			set
			{
				Painter2D.<isPainterActive>k__BackingField = value;
			}
		}

		// Token: 0x0400082F RID: 2095
		private MeshGenerationContext m_Ctx;

		// Token: 0x04000830 RID: 2096
		internal DetachedAllocator m_DetachedAllocator;

		// Token: 0x04000831 RID: 2097
		internal SafeHandleAccess m_Handle;

		// Token: 0x04000832 RID: 2098
		private bool m_Disposed;

		// Token: 0x04000834 RID: 2100
		private static float s_MaxArcRadius = -1f;

		// Token: 0x04000835 RID: 2101
		private static readonly ProfilerMarker s_StrokeMarker = new ProfilerMarker("Painter2D.Stroke");

		// Token: 0x04000836 RID: 2102
		private static readonly ProfilerMarker s_FillMarker = new ProfilerMarker("Painter2D.Fill");
	}
}

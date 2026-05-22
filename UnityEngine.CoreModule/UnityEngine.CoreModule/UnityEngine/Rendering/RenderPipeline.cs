using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000271 RID: 625
	public abstract class RenderPipeline
	{
		// Token: 0x060008F9 RID: 2297
		protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

		// Token: 0x060008FA RID: 2298 RVA: 0x00002D65 File Offset: 0x00000F65
		protected virtual void ProcessRenderRequests<RequestData>(ScriptableRenderContext context, Camera camera, RequestData renderRequest)
		{
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00015184 File Offset: 0x00013384
		protected virtual void Render(ScriptableRenderContext context, List<Camera> cameras)
		{
			this.Render(context, cameras.ToArray());
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00015198 File Offset: 0x00013398
		internal void InternalRender(ScriptableRenderContext context, List<Camera> cameras)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				throw new ObjectDisposedException(string.Format("{0} has been disposed. Do not call Render on disposed a RenderPipeline.", this));
			}
			this.Render(context, cameras);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000151CC File Offset: 0x000133CC
		internal void InternalProcessRenderRequests<RequestData>(ScriptableRenderContext context, Camera camera, RequestData renderRequest)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				throw new ObjectDisposedException(string.Format("{0} has been disposed. Do not call Render on disposed a RenderPipeline.", this));
			}
			this.ProcessRenderRequests<RequestData>(context, camera, renderRequest);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x000151FF File Offset: 0x000133FF
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x00015207 File Offset: 0x00013407
		public bool disposed { get; private set; }

		// Token: 0x06000900 RID: 2304 RVA: 0x00015210 File Offset: 0x00013410
		internal void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
			this.disposed = true;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00002D65 File Offset: 0x00000F65
		protected virtual void Dispose(bool disposing)
		{
		}
	}
}

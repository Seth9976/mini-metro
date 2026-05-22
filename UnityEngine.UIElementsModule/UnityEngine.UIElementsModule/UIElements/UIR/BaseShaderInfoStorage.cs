using System;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003DB RID: 987
	internal abstract class BaseShaderInfoStorage : IDisposable
	{
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001A0E RID: 6670
		public abstract Texture2D texture { get; }

		// Token: 0x06001A0F RID: 6671
		public abstract bool AllocateRect(int width, int height, out RectInt uvs);

		// Token: 0x06001A10 RID: 6672
		public abstract void SetTexel(int x, int y, Color color);

		// Token: 0x06001A11 RID: 6673
		public abstract void UpdateTexture();

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001A12 RID: 6674 RVA: 0x00070CB5 File Offset: 0x0006EEB5
		// (set) Token: 0x06001A13 RID: 6675 RVA: 0x00070CBD File Offset: 0x0006EEBD
		private protected bool disposed { protected get; private set; }

		// Token: 0x06001A14 RID: 6676 RVA: 0x00070CC6 File Offset: 0x0006EEC6
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00070CD8 File Offset: 0x0006EED8
		protected virtual void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				bool flag = !disposing;
				if (flag)
				{
				}
				this.disposed = true;
			}
		}

		// Token: 0x04000E43 RID: 3651
		protected static int s_TextureCounter;

		// Token: 0x04000E44 RID: 3652
		internal static ProfilerMarker s_MarkerCopyTexture = new ProfilerMarker("UIR.ShaderInfoStorage.CopyTexture");

		// Token: 0x04000E45 RID: 3653
		internal static ProfilerMarker s_MarkerGetTextureData = new ProfilerMarker("UIR.ShaderInfoStorage.GetTextureData");

		// Token: 0x04000E46 RID: 3654
		internal static ProfilerMarker s_MarkerUpdateTexture = new ProfilerMarker("UIR.ShaderInfoStorage.UpdateTexture");
	}
}

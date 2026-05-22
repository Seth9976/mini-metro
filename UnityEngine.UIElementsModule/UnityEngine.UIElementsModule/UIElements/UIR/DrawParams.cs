using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003BD RID: 957
	internal class DrawParams
	{
		// Token: 0x06001971 RID: 6513 RVA: 0x0006CF5C File Offset: 0x0006B15C
		public void Reset()
		{
			this.view.Clear();
			this.view.Push(Matrix4x4.identity);
			this.scissor.Clear();
			this.scissor.Push(DrawParams.k_UnlimitedRect);
			this.renderTexture.Clear();
			this.defaultMaterial.Clear();
		}

		// Token: 0x04000D47 RID: 3399
		internal static readonly Rect k_UnlimitedRect = new Rect(-100000f, -100000f, 200000f, 200000f);

		// Token: 0x04000D48 RID: 3400
		internal static readonly Rect k_FullNormalizedRect = new Rect(-1f, -1f, 2f, 2f);

		// Token: 0x04000D49 RID: 3401
		internal readonly Stack<Matrix4x4> view = new Stack<Matrix4x4>(8);

		// Token: 0x04000D4A RID: 3402
		internal readonly Stack<Rect> scissor = new Stack<Rect>(8);

		// Token: 0x04000D4B RID: 3403
		internal readonly List<RenderTexture> renderTexture = new List<RenderTexture>(8);

		// Token: 0x04000D4C RID: 3404
		internal readonly List<Material> defaultMaterial = new List<Material>(8);
	}
}

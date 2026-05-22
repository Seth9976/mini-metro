using System;
using UnityEngine;

// Token: 0x02000039 RID: 57
public abstract class FPostEffect
{
	// Token: 0x060001D3 RID: 467
	public abstract void Render(RenderTexture source, RenderTexture destination);

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060001D4 RID: 468
	public abstract bool UsesRenderTarget { get; }
}

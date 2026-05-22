using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class FPostEffectRenderer : MonoBehaviour
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000AB43 File Offset: 0x00008D43
	// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000AB4B File Offset: 0x00008D4B
	public RenderTexture srcTexture
	{
		get
		{
			return this._srcTexture;
		}
		set
		{
			this._srcTexture = value;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000AB54 File Offset: 0x00008D54
	// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000AB5C File Offset: 0x00008D5C
	public FPostEffect effect
	{
		get
		{
			return this._effect;
		}
		set
		{
			this._effect = value;
		}
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000AB65 File Offset: 0x00008D65
	public void OnPreRender()
	{
		if (this._effect != null)
		{
			this._effect.Render(this._srcTexture, null);
		}
	}

	// Token: 0x0400013F RID: 319
	private RenderTexture _srcTexture;

	// Token: 0x04000140 RID: 320
	private FPostEffect _effect;
}

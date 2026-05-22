using System;
using UnityEngine;

// Token: 0x02000330 RID: 816
public class DropShadow : FContainer
{
	// Token: 0x06002284 RID: 8836 RVA: 0x000DC3C8 File Offset: 0x000DA5C8
	public DropShadow(Theme theme, float size, int layer)
	{
		if (DropShadow.shadowMesh == null)
		{
			DropShadow.shadowMesh = new FSpriteMesh("dropShadow");
		}
		this.shadowSprite = new FInstancedSprite(DropShadow.shadowMesh, Main.Instance.Scene.MenuShadowPartitionId, layer, null);
		this.shadowSprite.scale = 2.6f / this.shadowSprite.width * size;
		this.shadowSprite.SetPosition(new Vector2(0f, -0.2f * size));
		this.UpdateColor(theme);
		this.AddChild(this.shadowSprite);
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x000DC45F File Offset: 0x000DA65F
	public void Release()
	{
		Go.to(this.shadowSprite, 0.45f, new GoTweenConfig().intProp("alpha", 0, false));
		this.isReleased = true;
	}

	// Token: 0x170008B2 RID: 2226
	// (get) Token: 0x06002286 RID: 8838 RVA: 0x000DC48A File Offset: 0x000DA68A
	public bool IsVisible
	{
		get
		{
			return this.shadowSprite.alpha == 0;
		}
	}

	// Token: 0x170008B3 RID: 2227
	// (get) Token: 0x06002287 RID: 8839 RVA: 0x000DC49A File Offset: 0x000DA69A
	public bool IsReleased
	{
		get
		{
			return this.isReleased;
		}
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x000DC4A2 File Offset: 0x000DA6A2
	public void HandleThemeChanged(Theme theme)
	{
		this.UpdateColor(theme);
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x000DC4AB File Offset: 0x000DA6AB
	private void UpdateColor(Theme theme)
	{
		this.shadowSprite.color = new Color32(0, 0, 0, (byte)this.shadowSprite.alpha);
	}

	// Token: 0x0400176C RID: 5996
	private FInstancedSprite shadowSprite;

	// Token: 0x0400176D RID: 5997
	private bool isReleased;

	// Token: 0x0400176E RID: 5998
	private const float SPRITE_OFFSET = -0.2f;

	// Token: 0x0400176F RID: 5999
	private const float SPRITE_WIDTH = 2.6f;

	// Token: 0x04001770 RID: 6000
	private static FSpriteMesh shadowMesh;
}

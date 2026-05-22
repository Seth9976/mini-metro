using System;
using Metro;

// Token: 0x02000199 RID: 409
public class FStationSprite : FContainer
{
	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x06001209 RID: 4617 RVA: 0x00068178 File Offset: 0x00066378
	// (set) Token: 0x0600120A RID: 4618 RVA: 0x00068180 File Offset: 0x00066380
	public FInstancedGeoSprite InternalSprite { get; private set; }

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x0600120B RID: 4619 RVA: 0x00068189 File Offset: 0x00066389
	// (set) Token: 0x0600120C RID: 4620 RVA: 0x00068191 File Offset: 0x00066391
	public FInstancedGeoSprite OutlineSprite { get; private set; }

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x0600120D RID: 4621 RVA: 0x0006819A File Offset: 0x0006639A
	// (set) Token: 0x0600120E RID: 4622 RVA: 0x000681A2 File Offset: 0x000663A2
	public FInstancedGeoSprite Sprite { get; private set; }

	// Token: 0x0600120F RID: 4623 RVA: 0x000681AB File Offset: 0x000663AB
	public FStationSprite(FInstancedGeoSprite sprite)
	{
		this.Sprite = sprite;
		this.AddChild(sprite);
		Debug.Assert(sprite.ShaderType == FInstancedGeoShader.SecondaryColor);
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x06001210 RID: 4624 RVA: 0x000681CF File Offset: 0x000663CF
	// (set) Token: 0x06001211 RID: 4625 RVA: 0x000681ED File Offset: 0x000663ED
	public bool IsTipTarget
	{
		get
		{
			return this.Sprite.partitionId == Main.Instance.Scene.TipTargetPartitionId;
		}
		set
		{
			this.Sprite.partitionId = (value ? Main.Instance.Scene.TipTargetPartitionId : Main.Instance.Scene.StationPartitionId);
		}
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0006821D File Offset: 0x0006641D
	public FStationSprite(FInstancedGeoSprite internalSprite, FInstancedGeoSprite outlineSprite)
	{
		this.InternalSprite = internalSprite;
		this.OutlineSprite = outlineSprite;
		this.AddChild(internalSprite);
		this.AddChild(outlineSprite);
	}
}

using System;
using Metro;
using UnityEngine;

// Token: 0x02000185 RID: 389
public class FBatchedGeoSprite : FNode
{
	// Token: 0x06001170 RID: 4464 RVA: 0x00063DC2 File Offset: 0x00061FC2
	public FBatchedGeoSprite(StationType stationType)
	{
		this._color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.stationType = stationType;
		this.atlasMapping = new PeepAtlasMapping();
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x06001171 RID: 4465 RVA: 0x00063DFB File Offset: 0x00061FFB
	public static bool IsSupported
	{
		get
		{
			if (FBatchedGeoSprite.hasCheckedForSupport)
			{
				return FBatchedGeoSprite.isSupported;
			}
			FBatchedGeoSprite.isSupported = true;
			FBatchedGeoSprite.hasCheckedForSupport = true;
			return FBatchedGeoSprite.isSupported;
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00063E1C File Offset: 0x0006201C
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		base.Redraw(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		this.AllocateHandleIfValid();
		if (this.handle != null)
		{
			this.handle.SetColor(new Color32(this.color.r, this.color.g, this.color.b, (byte)((int)this.color.a * this._concatenatedAlpha / 255)));
			this.handle.SetMatrix(this.matrix);
			this.handle.SetCustomParams((float)this.stationAtlasType);
		}
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x00063EB6 File Offset: 0x000620B6
	public override void HandleAddedToStage()
	{
		if (!this._isOnStage)
		{
			base.HandleAddedToStage();
			global::Metro.Debug.Assert(this.handle == null);
			this.AllocateHandleIfValid();
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00063EE1 File Offset: 0x000620E1
	public override void HandleRemovedFromStage()
	{
		if (this._isOnStage)
		{
			base.HandleRemovedFromStage();
		}
		this.DeallocateHandle();
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x00063EF8 File Offset: 0x000620F8
	protected void DeallocateHandle()
	{
		if (this.geoLayer != null)
		{
			if (this.handle != null)
			{
				this.handle.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			}
			this.geoLayer.DeallocateBatchSlot(this.handle);
			this.handle = null;
		}
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x00063F54 File Offset: 0x00062154
	protected void AllocateHandleIfValid()
	{
		if ((float)this._color.a <= 0f || this.handle != null)
		{
			return;
		}
		if (this.geoLayer != null)
		{
			this.handle = this.geoLayer.AllocateBatchSlot();
			this.stationAtlasType = this.atlasMapping.GetIndexFromType(this.stationType);
			if (this.stationAtlasType == -1)
			{
				throw new Exception("No Atlas Mapping found when searching for " + this.stationType.ToString());
			}
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x06001177 RID: 4471 RVA: 0x00063FD7 File Offset: 0x000621D7
	// (set) Token: 0x06001178 RID: 4472 RVA: 0x00063FDF File Offset: 0x000621DF
	public FBatchedGeoLayer Layer
	{
		get
		{
			return this.geoLayer;
		}
		set
		{
			this.geoLayer = value;
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06001179 RID: 4473 RVA: 0x00063FE8 File Offset: 0x000621E8
	// (set) Token: 0x0600117A RID: 4474 RVA: 0x00063FF0 File Offset: 0x000621F0
	public Color32 color
	{
		get
		{
			return this._color;
		}
		set
		{
			if (this._color.r == value.r && this._color.g == value.g && this._color.b == value.b && this._color.a == value.a)
			{
				return;
			}
			this._color = value;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x04000A09 RID: 2569
	private PeepAtlasMapping atlasMapping;

	// Token: 0x04000A0A RID: 2570
	private FGeo geo;

	// Token: 0x04000A0B RID: 2571
	private FBatchedGeoHandle handle;

	// Token: 0x04000A0C RID: 2572
	private FBatchedGeoLayer geoLayer;

	// Token: 0x04000A0D RID: 2573
	private Color32 _color;

	// Token: 0x04000A0E RID: 2574
	private StationType stationType;

	// Token: 0x04000A0F RID: 2575
	private int stationAtlasType;

	// Token: 0x04000A10 RID: 2576
	private static bool hasCheckedForSupport;

	// Token: 0x04000A11 RID: 2577
	private static bool isSupported;
}

using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000124 RID: 292
public class LinkSprite : FContainer
{
	// Token: 0x06000C36 RID: 3126 RVA: 0x000495B4 File Offset: 0x000477B4
	public LinkSprite(FContainer container, Theme theme, int partitionId, int subPartitionId, int layer)
	{
		this.width = Line.LineWidth;
		this.theme = theme;
		container.AddChild(this);
		this.partitionId = partitionId;
		this.subPartitionId = subPartitionId;
		this.layer = layer;
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00049610 File Offset: 0x00047810
	public FGeo CollatedGeo
	{
		get
		{
			FGeo fgeo = null;
			for (int i = 0; i < this.sprites.Count; i++)
			{
				FGeo fgeo2 = this.sprites[i].geo.Duplicate(Vector2.zero, 1f, this.color, 0f);
				if (fgeo == null)
				{
					fgeo = fgeo2;
				}
				else
				{
					fgeo.AddGeo(fgeo2);
				}
			}
			return fgeo;
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00049670 File Offset: 0x00047870
	public void Remove(bool tween = true)
	{
		if (tween)
		{
			this.ScaleOut(0.45f);
			this.PartitionId = Main.Instance.Scene.DynamicLinePartitionId;
			return;
		}
		base.RemoveFromContainer();
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0004969C File Offset: 0x0004789C
	public void AddPath(FPath path, bool isValid = true, bool isCrossing = false, bool isAmbiguous = false)
	{
		this.sections.Add(new LinkSprite.Section(path, isValid, isCrossing, isAmbiguous));
		this.GenerateSprite(this.sections[this.sections.Count - 1]);
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x000496D1 File Offset: 0x000478D1
	public void Clear()
	{
		base.RemoveAllChildren();
		this.sprites.Clear();
		this.sections.Clear();
		this.invalidLength = 0f;
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x000496FC File Offset: 0x000478FC
	public void ScaleIn(float duration)
	{
		if (duration > 0f)
		{
			this.width = 0f;
			Go.to(this, duration, new GoTweenConfig().floatProp("Width", Line.LineWidth, false).setEaseType(GoEaseType.ElasticOut));
			return;
		}
		this.Width = 12f;
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0004974C File Offset: 0x0004794C
	public void ScaleOut(float duration)
	{
		if (duration > 0f)
		{
			Go.to(this, duration, new GoTweenConfig().floatProp("Width", 0f, false).setEaseType(GoEaseType.BackIn).removeWhenComplete());
			return;
		}
		this.Width = 0f;
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0004978B File Offset: 0x0004798B
	// (set) Token: 0x06000C3E RID: 3134 RVA: 0x00049794 File Offset: 0x00047994
	public int PartitionId
	{
		get
		{
			return this.partitionId;
		}
		set
		{
			if (this.partitionId == value)
			{
				return;
			}
			this.partitionId = value;
			for (int i = 0; i < this.sprites.Count; i++)
			{
				this.sprites[i].partitionId = this.partitionId;
			}
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06000C3F RID: 3135 RVA: 0x000497DF File Offset: 0x000479DF
	// (set) Token: 0x06000C40 RID: 3136 RVA: 0x000497E8 File Offset: 0x000479E8
	public Color32 Color
	{
		get
		{
			return this.color;
		}
		set
		{
			this.color = value;
			for (int i = 0; i < this.sprites.Count; i++)
			{
				this.sprites[i].color = value;
			}
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00049824 File Offset: 0x00047A24
	// (set) Token: 0x06000C42 RID: 3138 RVA: 0x0004982C File Offset: 0x00047A2C
	public float Width
	{
		get
		{
			return this.width;
		}
		set
		{
			if (this.width != value)
			{
				this.width = value;
				this.GenerateSprites();
			}
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00049844 File Offset: 0x00047A44
	// (set) Token: 0x06000C44 RID: 3140 RVA: 0x0004984C File Offset: 0x00047A4C
	public FContainer Layer
	{
		get
		{
			return base.container;
		}
		set
		{
			if (base.container == value)
			{
				return;
			}
			base.RemoveFromContainer();
			value.AddChild(this);
		}
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00049868 File Offset: 0x00047A68
	private void GenerateSprites()
	{
		base.RemoveAllChildren();
		this.sprites.Clear();
		this.invalidLength = 0f;
		for (int i = 0; i < this.sections.Count; i++)
		{
			this.GenerateSprite(this.sections[i]);
		}
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x000498BC File Offset: 0x00047ABC
	private void GenerateSprite(LinkSprite.Section section)
	{
		if (this.width <= 0f)
		{
			return;
		}
		float num = -1f;
		float num2 = -1f;
		if (this.invalidLength > 0f || !section.isValid)
		{
			num = 100f;
			num2 = 75f;
		}
		FStrokeAlphaFringeGeneration fstrokeAlphaFringeGeneration = FStrokeAlphaFringeGeneration.All;
		FBrush fbrush;
		if (!section.isCrossing && !section.isAmbiguous)
		{
			fbrush = new FSolidBrush(this.width, num, num2);
		}
		else if (section.isCrossing)
		{
			float lineWidth = Line.LineWidth;
			fbrush = new FDashedBorderBrush(this.width, this.width, lineWidth, lineWidth, num, num2);
		}
		else
		{
			fbrush = new FDashedBorderBrush(this.width, this.width * 0.3f, 1f, 0f, -1f, -1f);
		}
		if (!section.isValid)
		{
			fstrokeAlphaFringeGeneration = FStrokeAlphaFringeGeneration.Sides;
		}
		FPath path = section.path;
		FBrush fbrush2 = fbrush;
		FStrokePosition fstrokePosition = FStrokePosition.CENTER;
		bool flag = true;
		float num3 = this.invalidLength;
		FStrokeAlphaFringeGeneration fstrokeAlphaFringeGeneration2 = fstrokeAlphaFringeGeneration;
		FGeo fgeo = path.Stroke(fbrush2, fstrokePosition, flag, num3, null, fstrokeAlphaFringeGeneration2);
		if (fgeo == null)
		{
			return;
		}
		FGeoSprite fgeoSprite = new FGeoSprite(fgeo, this.partitionId, this.layer, null, this.subPartitionId, null);
		if (section.isValid)
		{
			fgeoSprite.color = this.color;
		}
		else
		{
			Color32 color = global::UI.Constants.BLACK.GetColor(this.theme);
			color.a = 96;
			fgeoSprite.color = color;
		}
		if (!section.isValid || this.invalidLength > 0f)
		{
			this.invalidLength += section.path.length;
		}
		this.AddChild(fgeoSprite);
		this.sprites.Add(fgeoSprite);
	}

	// Token: 0x04000699 RID: 1689
	private int partitionId;

	// Token: 0x0400069A RID: 1690
	private int subPartitionId;

	// Token: 0x0400069B RID: 1691
	private int layer;

	// Token: 0x0400069C RID: 1692
	private Theme theme;

	// Token: 0x0400069D RID: 1693
	private List<FGeoSprite> sprites = new List<FGeoSprite>();

	// Token: 0x0400069E RID: 1694
	private List<LinkSprite.Section> sections = new List<LinkSprite.Section>();

	// Token: 0x0400069F RID: 1695
	private float width;

	// Token: 0x040006A0 RID: 1696
	private Color32 color;

	// Token: 0x040006A1 RID: 1697
	private float invalidLength;

	// Token: 0x02000125 RID: 293
	private struct Section
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x00049A4B File Offset: 0x00047C4B
		public Section(FPath path, bool isValid, bool isCrossing, bool isAmbiguous)
		{
			this.path = path;
			this.isValid = isValid;
			this.isCrossing = isCrossing;
			this.isAmbiguous = isAmbiguous;
		}

		// Token: 0x040006A2 RID: 1698
		public FPath path;

		// Token: 0x040006A3 RID: 1699
		public bool isValid;

		// Token: 0x040006A4 RID: 1700
		public bool isCrossing;

		// Token: 0x040006A5 RID: 1701
		public bool isAmbiguous;
	}
}

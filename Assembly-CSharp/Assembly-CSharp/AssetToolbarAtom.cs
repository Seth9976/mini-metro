using System;
using UnityEngine;

// Token: 0x020001B7 RID: 439
public class AssetToolbarAtom
{
	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x06001439 RID: 5177 RVA: 0x00078A6C File Offset: 0x00076C6C
	// (set) Token: 0x0600143A RID: 5178 RVA: 0x00078A74 File Offset: 0x00076C74
	public int Index { get; private set; }

	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x0600143B RID: 5179 RVA: 0x00078A7D File Offset: 0x00076C7D
	// (set) Token: 0x0600143C RID: 5180 RVA: 0x00078A85 File Offset: 0x00076C85
	public AssetToolbarButton Button { get; private set; }

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x0600143D RID: 5181 RVA: 0x00078A8E File Offset: 0x00076C8E
	public bool IsSpace
	{
		get
		{
			return this.Button == null;
		}
	}

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x0600143E RID: 5182 RVA: 0x00078A99 File Offset: 0x00076C99
	// (set) Token: 0x0600143F RID: 5183 RVA: 0x00078AA1 File Offset: 0x00076CA1
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
		}
	}

	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x06001440 RID: 5184 RVA: 0x00078AB4 File Offset: 0x00076CB4
	public bool RequiresUpdate
	{
		get
		{
			return this.forceUpdate || this.animationTime > 0f;
		}
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x00078AD0 File Offset: 0x00076CD0
	public AssetToolbarAtom(AssetToolbar panel, int index, AssetToolbarButton button = null, float width = -1f)
	{
		this.panel = panel;
		this.Index = index;
		this.Button = button;
		this.width = width;
		if (this.Button != null)
		{
			this.Button.Atom = this;
		}
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x00078B28 File Offset: 0x00076D28
	public void SetVisibility(FContainer container, bool isVisible, bool tween = true, float delay = 0f)
	{
		if (this.isVisible == isVisible)
		{
			return;
		}
		this.isVisible = isVisible;
		if (tween)
		{
			this.SetScale(isVisible ? 1f : 0f, delay);
			if (!this.IsSpace)
			{
				this.Button.isVisible = true;
				if (this.isVisible)
				{
					this.Button.scale = 0f;
				}
			}
		}
		else
		{
			this.forceUpdate = true;
			if (!this.IsSpace)
			{
				this.Button.isVisible = isVisible;
			}
			this.widthScale = (isVisible ? 1f : 0f);
		}
		if (this.isVisible)
		{
			if (this.Button.container == null)
			{
				container.AddChild(this.Button);
				return;
			}
		}
		else if (this.Button.container != null)
		{
			this.Button.RemoveFromContainer();
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x00078BF8 File Offset: 0x00076DF8
	public void SetScale(float scale, float delay = 0f)
	{
		this.startScale = (this.Button.isVisible ? this.Button.scale : 0f);
		this.targetScale = scale;
		this.animationDelay = delay;
		if (this.startScale == 0f || this.targetScale == 0f)
		{
			this.animationDuration = 1.25f;
		}
		else
		{
			this.animationDuration = 0.6125f;
		}
		this.animationTime = this.animationDuration;
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x00078C78 File Offset: 0x00076E78
	public void Update(TimeInterval time)
	{
		float num = time.UnsyncedDelta;
		if (this.animationDelay > 0f)
		{
			if (this.animationDelay >= num)
			{
				this.animationDelay -= num;
				return;
			}
			num -= this.animationDelay;
			this.animationDelay = 0f;
		}
		if (this.animationTime > 0f)
		{
			this.animationTime = Mathf.Max(0f, this.animationTime - num);
			if (!this.IsSpace)
			{
				float num2 = 1f - this.animationTime / this.animationDuration;
				float num3;
				if (this.targetScale > this.startScale)
				{
					num3 = GoEaseElastic.EaseOut(num2, this.startScale, this.targetScale - this.startScale, 1f);
					this.widthScale = num3;
				}
				else if (this.targetScale > 0f)
				{
					num3 = GoEaseBack.EaseInOut(num2, this.startScale, this.targetScale - this.startScale, 1f);
					this.widthScale = num3;
				}
				else
				{
					num3 = GoEaseBack.EaseIn(num2, this.startScale, this.targetScale - this.startScale, 1f);
					this.widthScale = num3;
				}
				this.Button.scale = num3;
				if (num3 > 1f)
				{
					this.Button.HeightOffset = (num3 - 1f) * this.Button.Radius;
				}
				else
				{
					this.Button.HeightOffset = 0f;
				}
			}
		}
		this.forceUpdate = false;
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x00078DEC File Offset: 0x00076FEC
	public void Snap()
	{
		if (this.animationTime > 0f)
		{
			this.animationTime = 0f;
			this.animationDelay = 0f;
			this.forceUpdate = true;
			if (!this.IsSpace)
			{
				if (!this.isVisible)
				{
					this.Button.isVisible = false;
				}
				else
				{
					this.Button.scale = this.targetScale;
				}
			}
			this.widthScale = (float)(this.isVisible ? 1 : 0);
		}
	}

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x06001446 RID: 5190 RVA: 0x00078E65 File Offset: 0x00077065
	// (set) Token: 0x06001447 RID: 5191 RVA: 0x00078E99 File Offset: 0x00077099
	public float Position
	{
		get
		{
			if (this.IsSpace)
			{
				return 0f;
			}
			if (!this.panel.IsHorizontal)
			{
				return this.Button.y;
			}
			return this.Button.x;
		}
		set
		{
			if (!this.IsSpace)
			{
				if (this.panel.IsHorizontal)
				{
					this.Button.x = value;
					return;
				}
				this.Button.y = value;
			}
		}
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x06001448 RID: 5192 RVA: 0x00078ECC File Offset: 0x000770CC
	public float Width
	{
		get
		{
			if (!this.isVisible && this.widthScale == 0f && !this.IsSpace)
			{
				this.Button.isVisible = false;
			}
			if (this.IsSpace)
			{
				float num = this.widthScale;
				float spaceScale = this.SpaceScale;
				if (spaceScale != this.widthScale)
				{
					float num2 = -1f;
					int num3 = -1;
					for (int i = 0; i < 2; i++)
					{
						int num4 = this.Index + num3;
						AssetToolbarAtom assetToolbarAtom = this.panel.GetAtom(num4);
						while (assetToolbarAtom != null && !assetToolbarAtom.IsVisible && !assetToolbarAtom.IsSpace)
						{
							num4 += num3;
							assetToolbarAtom = this.panel.GetAtom(num4);
						}
						if (assetToolbarAtom != null && !assetToolbarAtom.IsSpace && assetToolbarAtom.IsVisible && assetToolbarAtom.widthScale < 1f)
						{
							num2 = Mathf.Max(num2, assetToolbarAtom.widthScale);
						}
						num3 = 1;
					}
					if (num2 == -1f || num2 == 1f)
					{
						this.widthScale = spaceScale;
						num = spaceScale;
					}
					else
					{
						num = this.widthScale * (1f - num2) + spaceScale * num2;
					}
				}
				return 26f * num;
			}
			return this.width * this.widthScale;
		}
	}

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06001449 RID: 5193 RVA: 0x00079004 File Offset: 0x00077204
	private float SpaceScale
	{
		get
		{
			if (!this.IsSpace)
			{
				return 0f;
			}
			int num = 0;
			int num2 = -1;
			for (int i = 0; i < 2; i++)
			{
				int num3 = this.Index + num2;
				AssetToolbarAtom assetToolbarAtom = this.panel.GetAtom(num3);
				while (assetToolbarAtom != null && !assetToolbarAtom.IsSpace)
				{
					if (assetToolbarAtom.IsVisible)
					{
						num++;
						break;
					}
					num3 += num2;
					assetToolbarAtom = this.panel.GetAtom(num3);
				}
				if (assetToolbarAtom == null)
				{
					return 0f;
				}
				num2 = 1;
			}
			return (float)num * 0.5f;
		}
	}

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x0600144A RID: 5194 RVA: 0x0007908C File Offset: 0x0007728C
	private AssetToolbarAtom PreviousVisibleAtom
	{
		get
		{
			int num = this.Index - 1;
			for (AssetToolbarAtom assetToolbarAtom = this.panel.GetAtom(num); assetToolbarAtom != null; assetToolbarAtom = this.panel.GetAtom(num))
			{
				if (assetToolbarAtom.IsVisible)
				{
					return assetToolbarAtom;
				}
				num++;
			}
			return null;
		}
	}

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x0600144B RID: 5195 RVA: 0x000790D0 File Offset: 0x000772D0
	private AssetToolbarAtom NextVisibleAtom
	{
		get
		{
			int num = this.Index + 1;
			for (AssetToolbarAtom assetToolbarAtom = this.panel.GetAtom(num); assetToolbarAtom != null; assetToolbarAtom = this.panel.GetAtom(num))
			{
				if (assetToolbarAtom.IsVisible)
				{
					return assetToolbarAtom;
				}
				num++;
			}
			return null;
		}
	}

	// Token: 0x04000BF1 RID: 3057
	private const float SPACE_WIDTH = 26f;

	// Token: 0x04000BF2 RID: 3058
	private const float ANIMATION_DURATION_SLOW = 1.25f;

	// Token: 0x04000BF3 RID: 3059
	private const float ANIMATION_DURATION_FAST = 0.6125f;

	// Token: 0x04000BF4 RID: 3060
	private AssetToolbar panel;

	// Token: 0x04000BF5 RID: 3061
	private bool isVisible = true;

	// Token: 0x04000BF6 RID: 3062
	private float width;

	// Token: 0x04000BF7 RID: 3063
	private float widthScale = 1f;

	// Token: 0x04000BF8 RID: 3064
	private float startScale;

	// Token: 0x04000BF9 RID: 3065
	private float targetScale;

	// Token: 0x04000BFA RID: 3066
	private float animationDelay;

	// Token: 0x04000BFB RID: 3067
	private float animationTime;

	// Token: 0x04000BFC RID: 3068
	private float animationDuration;

	// Token: 0x04000BFD RID: 3069
	private bool forceUpdate;
}

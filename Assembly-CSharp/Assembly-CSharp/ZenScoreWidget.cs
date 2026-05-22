using System;
using UI;
using UnityEngine;

// Token: 0x02000222 RID: 546
public class ZenScoreWidget : FContainer
{
	// Token: 0x060017DF RID: 6111 RVA: 0x00090298 File Offset: 0x0008E498
	public ZenScoreWidget(Theme theme, bool isCondensed, float rightMargin, float deviceScale)
	{
		this.INNER_RADIUS = 19.2f * deviceScale - 3f;
		this.OUTER_RADIUS = this.INNER_RADIUS + 3f;
		this.isCondensed = isCondensed;
		global::Font font = (((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone) ? FontDatabase.HelveticaNeue22Bold : FontDatabase.HelveticaNeue18Bold);
		this.scoreLabel = new FLabel(font.GetFFont(LocaleDatabase.Instance.CurrentLocale), "", TextDirection.LEFT_TO_RIGHT, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.scoreLabel.x = -this.OUTER_RADIUS - 8f;
		this.scoreLabel.y = (isCondensed ? 0f : 2f);
		this.scoreLabel.scale = Main.AspectRatioDelta;
		this.scoreLabel.anchorX = 1f;
		this.scoreLabel.anchorY = (isCondensed ? 1f : 0.6f);
		this.AddChild(this.scoreLabel);
		this.scoreContainer = new FContainer();
		this.AddChild(this.scoreContainer);
		if (!isCondensed)
		{
			this.backgroundSprite = new FGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.StaticMenuGeoPartitionId, 0, null, -1, null);
			this.backgroundSprite.scale = this.OUTER_RADIUS;
			this.scoreContainer.AddChild(this.backgroundSprite);
		}
		this.scoreSprite = null;
		this.height = Mathf.Max(this.OUTER_RADIUS * 2f, this.scoreLabel.textRect.height);
		base.x = Futile.screen.halfWidth - (rightMargin + 20f);
		this.offsetY = this.height * 0.5f + 19f;
		if (isCondensed)
		{
			this.offsetY = AssetToolbar.SideOffset;
			this.scoreContainer.x = -125f;
		}
		base.isVisible = false;
		this.HandleThemeChanged(theme);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x0009049A File Offset: 0x0008E69A
	public void Reset()
	{
		base.isVisible = false;
		this.scoreCompletion = -1f;
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000904B0 File Offset: 0x0008E6B0
	public void Show(bool snap = false)
	{
		if (!base.isVisible)
		{
			base.isVisible = true;
			float num = Futile.screen.halfHeight - this.offsetY;
			if (snap)
			{
				base.y = num;
				return;
			}
			base.y = num + ClockWidget.OffscreenTranslation;
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("y", num, false).setEaseType(GoEaseType.BackOut));
		}
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x0009051C File Offset: 0x0008E71C
	public void Hide()
	{
		if (base.isVisible)
		{
			Go.killAllTweensWithTarget(this);
			Go.to(this, 0.45f, new GoTweenConfig().floatProp("y", Futile.screen.height + 43f, false).setEaseType(GoEaseType.SineIn));
		}
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x00090569 File Offset: 0x0008E769
	public void OverridePosition(float x, float labelX)
	{
		base.x = x;
		this.scoreLabel.x = labelX;
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x00090580 File Offset: 0x0008E780
	public void Update(float score, int milestone, int lastMilestone)
	{
		if (this.isCondensed)
		{
			string text = Mathf.CeilToInt(score).ToString();
			if (milestone > 0)
			{
				text = text + " / " + milestone.ToString();
			}
			this.scoreLabel.SetText(text, TextDirection.LEFT_TO_RIGHT);
		}
		else
		{
			this.scoreLabel.SetText(Mathf.CeilToInt(score).ToString(), TextDirection.LEFT_TO_RIGHT);
			float num = 1f;
			if (milestone > 0)
			{
				lastMilestone = ((lastMilestone > 0) ? (lastMilestone - 1) : 0);
				milestone--;
				num = (score - (float)lastMilestone) / (float)(milestone - lastMilestone);
				num = Mathf.Clamp(num, 0f, 1f);
			}
			if (this.scoreCompletion != num)
			{
				this.scoreCompletion = num;
				if (this.scoreSprite != null)
				{
					this.scoreSprite.RemoveFromContainer();
					this.scoreSprite = null;
				}
				if (num > 0f)
				{
					FPath fpath = new FPath(true);
					fpath.AddPoint(Vector2.zero);
					fpath.AddArc(Vector2.zero, this.INNER_RADIUS, 1.5707964f, -num * 3.1415927f * 2f, false, 1f);
					this.scoreSprite = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuDetailPartitionId, 0, null, -1, null);
					this.scoreSprite.color = this.theme.UiGreyColor;
					this.scoreContainer.AddChild(this.scoreSprite);
				}
			}
		}
		if (!base.isVisible && score > 0f)
		{
			this.Show(false);
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x00090704 File Offset: 0x0008E904
	public void HandleThemeChanged(Theme theme)
	{
		this.theme = theme;
		this.scoreLabel.color = global::UI.Constants.BLACK.GetColor(theme);
		if (this.backgroundSprite != null)
		{
			this.backgroundSprite.color = global::UI.Constants.BLACK.GetColor(theme);
		}
		if (this.scoreSprite != null)
		{
			this.scoreSprite.color = theme.UiGreyColor;
		}
	}

	// Token: 0x04000E3E RID: 3646
	private Theme theme;

	// Token: 0x04000E3F RID: 3647
	private float height;

	// Token: 0x04000E40 RID: 3648
	private float offsetY;

	// Token: 0x04000E41 RID: 3649
	private bool isCondensed;

	// Token: 0x04000E42 RID: 3650
	private FLabel scoreLabel;

	// Token: 0x04000E43 RID: 3651
	private FContainer scoreContainer;

	// Token: 0x04000E44 RID: 3652
	private FGeoSprite backgroundSprite;

	// Token: 0x04000E45 RID: 3653
	private FGeoSprite scoreSprite;

	// Token: 0x04000E46 RID: 3654
	private float scoreCompletion = -1f;

	// Token: 0x04000E47 RID: 3655
	private float INNER_RADIUS;

	// Token: 0x04000E48 RID: 3656
	private float OUTER_RADIUS;
}

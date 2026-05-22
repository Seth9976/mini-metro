using System;
using UI;

// Token: 0x020001AB RID: 427
public class ScoreWidget : FContainer
{
	// Token: 0x06001377 RID: 4983 RVA: 0x00073F48 File Offset: 0x00072148
	public ScoreWidget(Theme theme, bool isCondensed, float rightMargin, float deviceScale, int highScore = -1)
	{
		this.isCondensed = isCondensed;
		float num = -26f;
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			this.offsetX = 153f;
			num = -45f;
		}
		if (isCondensed)
		{
			this.offsetX = 0f;
			num = 0f;
		}
		else
		{
			this.offsetX = rightMargin;
		}
		Font font = (((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone) ? FontDatabase.HelveticaNeue22Bold : FontDatabase.HelveticaNeue18Bold);
		this.scoreLabel = new FLabel(font.GetFFont(LocaleDatabase.Instance.CurrentLocale), "0", LocaleDatabase.Instance.CurrentLocale.TextDirection, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.scoreLabel.alignToPixel = true;
		this.scoreLabel.color = global::UI.Constants.BLACK.GetColor(theme);
		this.scoreLabel.alignment = FLabelAlignment.Right;
		this.scoreLabel.x = num;
		this.scoreLabel.scale = Main.AspectRatioDelta;
		this.scoreLabel.anchorX = 1f;
		this.scoreLabel.anchorY = (isCondensed ? 1f : 0.5f);
		this.AddChild(this.scoreLabel);
		if (!isCondensed)
		{
			this.scoreIcon = GeoFactory.Instance.GetPassenger(37f * deviceScale, theme, -1, 0);
			this.AddChild(this.scoreIcon);
		}
		this.Reset();
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x000740BC File Offset: 0x000722BC
	public void Show(bool snap = false)
	{
		if (!base.isVisible)
		{
			base.isVisible = true;
			float num = Futile.screen.halfHeight - ScoreWidget.offsetY * Main.AspectRatioDelta;
			if (snap)
			{
				base.y = num;
				return;
			}
			base.y = num + ClockWidget.OffscreenTranslation;
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("y", num, false).setEaseType(GoEaseType.BackOut));
		}
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x0007412C File Offset: 0x0007232C
	public void Hide()
	{
		if (base.isVisible)
		{
			Go.killAllTweensWithTarget(this);
			Go.to(this, 0.45f, new GoTweenConfig().floatProp("y", Futile.screen.height + 43f, false).setEaseType(GoEaseType.SineIn));
		}
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x00074179 File Offset: 0x00072379
	public void OverridePosition(float x, float labelX)
	{
		base.x = x;
		this.scoreLabel.x = labelX;
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x0007418E File Offset: 0x0007238E
	public void SetXPosition(float x)
	{
		if (!this.isCondensed)
		{
			base.x = Futile.screen.halfWidth - x;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x000741AA File Offset: 0x000723AA
	public void Reset()
	{
		base.isVisible = false;
		if (!this.isCondensed)
		{
			base.x = Futile.screen.halfWidth - this.offsetX;
		}
		this.scoreLabel.SetText("0", TextDirection.LEFT_TO_RIGHT);
	}

	// Token: 0x17000594 RID: 1428
	// (set) Token: 0x0600137D RID: 4989 RVA: 0x000741E3 File Offset: 0x000723E3
	public int Score
	{
		set
		{
			this.score = value;
			this.Update();
		}
	}

	// Token: 0x17000595 RID: 1429
	// (set) Token: 0x0600137E RID: 4990 RVA: 0x000741F2 File Offset: 0x000723F2
	public int Milestone
	{
		set
		{
			this.milestone = value;
			this.Update();
		}
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x00074204 File Offset: 0x00072404
	public void SlideTo()
	{
		base.isVisible = true;
		if (!this.isCondensed)
		{
			float num = Futile.screen.halfWidth - this.offsetX;
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("x", num, false).setEaseType(GoEaseType.BackOut));
		}
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x00074256 File Offset: 0x00072456
	public void HandleThemeChanged(Theme theme)
	{
		this.scoreLabel.color = global::UI.Constants.BLACK.GetColor(theme);
		if (this.scoreIcon != null)
		{
			this.scoreIcon.color = global::UI.Constants.BLACK.GetColor(theme);
		}
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x0007428C File Offset: 0x0007248C
	private void Update()
	{
		if (!base.isVisible && !this.isCondensed && this.score > 0)
		{
			this.Show(false);
		}
		string text = LocaleDatabase.Instance.CurrentLocale.FormatNumber(this.score);
		if (this.milestone > 0)
		{
			text = text + " / " + string.Format("{0:n0}", this.milestone);
		}
		this.scoreLabel.SetText(text, TextDirection.LEFT_TO_RIGHT);
	}

	// Token: 0x04000B74 RID: 2932
	private FInstancedGeoSprite scoreIcon;

	// Token: 0x04000B75 RID: 2933
	private FLabel scoreLabel;

	// Token: 0x04000B76 RID: 2934
	private int score;

	// Token: 0x04000B77 RID: 2935
	private int milestone;

	// Token: 0x04000B78 RID: 2936
	private float offsetX = 140f;

	// Token: 0x04000B79 RID: 2937
	private static float offsetY = 38.2f;

	// Token: 0x04000B7A RID: 2938
	private bool isCondensed;
}

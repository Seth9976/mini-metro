using System;
using UI;
using UnityEngine;

// Token: 0x020001BC RID: 444
public class CountAssetButton : AssetButton
{
	// Token: 0x0600147F RID: 5247 RVA: 0x00079E78 File Offset: 0x00078078
	public CountAssetButton(AssetToolbar toolbar, Game game, AssetType type, ButtonContext context, bool showCount = false)
		: base(toolbar, game, type, context, showCount)
	{
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		this.countLabel = new FLabel(FontDatabase.HelveticaNeue24.GetFFont(currentLocale), currentLocale.FormatNumber(base.Count), TextDirection.LEFT_TO_RIGHT, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.countLabel.color = this.Color;
		this.countLabel.SetPosition(new Vector2(28f, 10f) / base.ActiveRadius);
		this.countLabel.scale = 0.75f;
		this.visualCount = base.Count;
		this.circleContainer.AddChild(this.countLabel);
		this.countLabel.scale /= base.ActiveRadius;
		if (!this.showCount)
		{
			this.countLabel.SetText("", TextDirection.LEFT_TO_RIGHT);
		}
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x00079F65 File Offset: 0x00078165
	public override void HideCount()
	{
		this.showCount = false;
		this.countLabel.SetText("", TextDirection.LEFT_TO_RIGHT);
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x00079F7F File Offset: 0x0007817F
	public override void ShowCount()
	{
		this.showCount = true;
		this.UpdateLabel();
	}

	// Token: 0x06001482 RID: 5250 RVA: 0x00079F90 File Offset: 0x00078190
	protected override void UpdateCount()
	{
		if (this.showCount && this.logicalCount > this.visualCount && base.IsUp)
		{
			base.Thump();
			return;
		}
		if (this.alertOnNextUse)
		{
			new AnimatedAssetCircle(this.toolbar.Game, this, this.alertPosition);
			this.alertOnNextUse = false;
		}
		this.UpdateLabel();
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x00079FF0 File Offset: 0x000781F0
	private void UpdateLabel()
	{
		this.visualCount = base.Count;
		if (this.showCount)
		{
			this.countLabel.SetText(LocaleDatabase.Instance.CurrentLocale.FormatNumber(base.Count), TextDirection.LEFT_TO_RIGHT);
		}
		base.IsActive = base.Count > 0 && !Asset.IsPassive(this.type);
		this.UpdateColor();
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x0007A058 File Offset: 0x00078258
	protected override void HandleColorChanged()
	{
		base.HandleColorChanged();
		if (this.countLabel != null)
		{
			this.countLabel.color = this.Color;
		}
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x0007A07C File Offset: 0x0007827C
	protected override void UpdateColor()
	{
		Color color = ((Asset.IsPassive(this.type) || base.Count == 0) ? this.theme.UiGreyColor : global::UI.Constants.BLACK.GetColor(this.theme));
		Color color2 = global::UI.Constants.WHITE.GetColor(this.theme);
		this.Color = color;
		if (this.icon != null)
		{
			this.icon.color = color2;
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x0007A101 File Offset: 0x00078301
	protected override void OnThump()
	{
		this.UpdateLabel();
	}

	// Token: 0x04000C18 RID: 3096
	private FLabel countLabel;
}

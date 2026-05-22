using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E9 RID: 1001
	public class UgcHelpButton : CityScreenButton
	{
		// Token: 0x06002929 RID: 10537 RVA: 0x000FBBD4 File Offset: 0x000F9DD4
		public UgcHelpButton(Theme theme, ButtonContext buttonContext)
			: base(buttonContext)
		{
			StringId stringId = StringId.UGC_COMMUNITY_TITLE;
			StringId stringId2 = StringId.UGC_STEAM_WORKSHOP_BLURB;
			Icon.Type type = Icon.Type.STEAM;
			this.textColor = new CircadianColor(Constants.BLACK.DayColor, Constants.BLACK.NightColor);
			this.backgroundColor = new CircadianColor(Constants.CITY_BACKGROUND.DayColor, Constants.CITY_BACKGROUND.NightColor);
			this.title = new Label(theme, stringId, CityButtonSkin.LocalizedCityNameFont, this.textColor, TextJustification.Left, CityButtonSkin.LocalizedCityNameWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			this.title.BackgroundColor = this.backgroundColor;
			this.title.anchorY = 0f;
			this.AddChild(this.title);
			this.description = new Label(theme, stringId2, CityButtonSkin.LockedTextFont, this.textColor, TextJustification.Left, CityButtonSkin.DescriptionWidth + CityButtonSkin.DescriptionBuffer, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			this.description.BackgroundColor = this.backgroundColor;
			this.description.anchorY = 1f;
			this.AddChild(this.description);
			this.icon = new IconCircleButton(theme, type, Constants.WHITE, buttonContext, false, 1, 1f, 2.2f);
			this.icon.SetPosition(new Vector2(CityButtonSkin.PreviewPosition.x, UgcHelpButton.IconY));
			this.icon.scale = UgcHelpButton.IconSize;
			this.icon.Color = Constants.BLACK;
			this.icon.SignalRelease += this.OnHelp;
			this.AddChild(this.icon);
			this.PositionElements();
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000FBDB0 File Offset: 0x000F9FB0
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.title.HandleThemeChanged(theme);
			this.description.HandleThemeChanged(theme);
			this.icon.HandleThemeChanged(theme);
			this.icon.Color = Constants.BLACK.GetColor(theme);
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000FBDFE File Offset: 0x000F9FFE
		public override void HandleLocaleChanged(Locale newLocale)
		{
			base.HandleLocaleChanged(newLocale);
			this.PositionElements();
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000FBE10 File Offset: 0x000FA010
		private void PositionElements()
		{
			if (this.title.GetDirection() == TextDirection.LEFT_TO_RIGHT)
			{
				this.title.anchorX = 0f;
				this.title.SetPosition(CityButtonSkin.LocalizedCityNamePosition);
			}
			else
			{
				this.title.anchorX = 1f;
				this.title.SetPosition(CityButtonSkin.LocalizedCityNamePosition + new Vector2(CityButtonSkin.LocalizedCityNameWidth + CityButtonSkin.LocalizedCityNameRightOffset, 0f));
			}
			if (this.description.GetDirection() == TextDirection.LEFT_TO_RIGHT)
			{
				this.description.alignment = FLabelAlignment.Left;
				this.description.SetPosition(UgcHelpButton.HelpTextPosition);
				return;
			}
			this.description.alignment = FLabelAlignment.Right;
			this.description.SetPosition(UgcHelpButton.HelpTextPosition + new Vector2(CityButtonSkin.DescriptionWidth, 0f));
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000FBF03 File Offset: 0x000FA103
		private void OnHelp(Button button, FTouch touch)
		{
			base.Click();
		}

		// Token: 0x04001C40 RID: 7232
		private Label title;

		// Token: 0x04001C41 RID: 7233
		private Label description;

		// Token: 0x04001C42 RID: 7234
		private IconCircleButton icon;

		// Token: 0x04001C43 RID: 7235
		private CircadianColor textColor;

		// Token: 0x04001C44 RID: 7236
		private CircadianColor backgroundColor;

		// Token: 0x04001C45 RID: 7237
		public static DeviceVariable<Vector2> HelpTextPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(10f, -175f),
			new Vector2(-14f, -215f)
		});

		// Token: 0x04001C46 RID: 7238
		private static float IconY = -82f;

		// Token: 0x04001C47 RID: 7239
		private static float IconSize = 3.25f;
	}
}

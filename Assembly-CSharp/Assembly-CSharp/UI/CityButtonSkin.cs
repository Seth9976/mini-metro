using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A0 RID: 928
	public class CityButtonSkin : FContainer, ILocalized
	{
		// Token: 0x06002659 RID: 9817 RVA: 0x000E97B4 File Offset: 0x000E79B4
		public CityButtonSkin(Theme theme, CityDefinition city, bool isAlternate = false)
		{
			this.Initialize(theme, city, isAlternate, 1);
			if (!this.city.IsUgc)
			{
				this.description = new Label(theme, city.DescriptionId, CityButtonSkin.DescriptionFont, this.textColor, TextJustification.Left, CityButtonSkin.DescriptionWidth + CityButtonSkin.DescriptionBuffer, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			}
			else
			{
				this.description = new Label(theme, city.CustomDescription, CityButtonSkin.DescriptionFont, this.textColor, TextJustification.Left, CityButtonSkin.DescriptionWidth + CityButtonSkin.DescriptionBuffer, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			}
			if (this.description.textRect.height > 110f)
			{
				this.description.Font = CityButtonSkin.DescriptionFontSmall;
			}
			this.description.BackgroundColor = this.backgroundColor;
			this.description.anchorY = 1f;
			this.AddChild(this.description);
			this.PositionElements();
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x000E98F0 File Offset: 0x000E7AF0
		public CityButtonSkin(Theme theme, GameArchive archive, bool isAlternate = false)
		{
			CityDefinition cityDefinition = archive.City.Definition;
			if (cityDefinition.Id == "tutorial")
			{
				cityDefinition = CityDatabase.Instance["london"];
			}
			this.archive = archive;
			this.Initialize(theme, cityDefinition, isAlternate, 0);
			this.BuildSavedGameMetadata(theme);
			this.PositionElements();
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x000E9968 File Offset: 0x000E7B68
		private void BuildSavedGameMetadata(Theme theme)
		{
			Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
			int menuDetailPartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			this.modeHeading = new Label(theme, StringId.MODE, CityButtonSkin.MetadataLabelFont, this.textColor, TextJustification.Left, -1f, menuDetailPartitionId, 0, null);
			this.modeHeading.BackgroundColor = this.backgroundColor;
			this.modeHeading.anchorY = 1f;
			this.AddChild(this.modeHeading);
			StringId stringId;
			switch (this.archive.Mode)
			{
			case GameMode.ZEN:
				stringId = StringId.ZEN;
				break;
			case GameMode.EXTREME:
				stringId = StringId.EXTREME;
				break;
			case GameMode.SANDBOX:
				stringId = StringId.SANDBOX;
				break;
			default:
				stringId = StringId.CLASSIC;
				break;
			}
			this.modeValue = new Label(theme, stringId, CityButtonSkin.MetadataValueFont, this.textColor, TextJustification.Left, -1f, menuDetailPartitionId, 0, null);
			this.modeValue.BackgroundColor = this.backgroundColor;
			this.modeValue.anchorY = 1f;
			this.AddChild(this.modeValue);
			if (this.archive.Mode != GameMode.SANDBOX)
			{
				this.scoreHeading = new Label(theme, StringId.DAILY_CHALLENGE_SCORE, CityButtonSkin.MetadataLabelFont, this.textColor, TextJustification.Left, -1f, menuDetailPartitionId, 0, null);
				this.scoreHeading.BackgroundColor = this.backgroundColor;
				this.scoreHeading.anchorY = 1f;
				this.AddChild(this.scoreHeading);
				int num = ((this.archive.Mode == GameMode.ZEN) ? this.archive.PeakRollingScore : this.archive.Score);
				this.scoreValue = new Label(theme, new LocalizedString(currentLocale, currentLocale.FormatNumber(num)), CityButtonSkin.MetadataValueFont, this.textColor, TextJustification.Left, -1f, menuDetailPartitionId, 0, null);
				this.scoreValue.BackgroundColor = this.backgroundColor;
				this.scoreValue.anchorY = 1f;
				this.AddChild(this.scoreValue);
			}
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x000E9B7C File Offset: 0x000E7D7C
		private void Initialize(Theme theme, CityDefinition city, bool isAlternate, int defaultLayer)
		{
			this.city = city;
			this.isAlternate = isAlternate;
			this.textColor = new CircadianColor(Constants.BLACK.DayColor, Constants.BLACK.NightColor);
			this.backgroundColor = new CircadianColor(Constants.CITY_BACKGROUND.DayColor, Constants.CITY_BACKGROUND.NightColor);
			this.localizedCityName = new Label(theme, this.LocalizedCityName, CityButtonSkin.LocalizedCityNameFont, this.textColor, TextJustification.Left, CityButtonSkin.LocalizedCityNameWidth, Main.Instance.Scene.MenuDetailPartitionId, defaultLayer, null);
			this.localizedCityName.BackgroundColor = this.backgroundColor;
			this.localizedCityName.anchorY = 0f;
			this.AddChild(this.localizedCityName);
			if (!Main.IsMobile)
			{
				this.cityName = new Label(theme, city.LocalName, CityButtonSkin.CityNameFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, defaultLayer, null);
				this.cityName.BackgroundColor = this.backgroundColor;
				this.cityName.anchorX = 0f;
				this.cityName.anchorY = 0f;
				this.cityName.SetPosition(new Vector2(10f, -10f));
				this.AddChild(this.cityName);
				this.cityName.isVisible = city.HasLocalizedName;
			}
			this.lockedIcon = new IconCircleButton(theme, Icon.Type.PADLOCK, Constants.WHITE, null, true, 1, 1f, 2.2f);
			this.lockedIcon.scale = CityButtonSkin.LockSize;
			this.lockedIcon.Color = Constants.BLACK;
			this.lockedIcon.IsEnabled = false;
			this.lockedText = new Label(theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), CityButtonSkin.LockedTextFont, this.textColor, TextJustification.Left, CityButtonSkin.DescriptionWidth + CityButtonSkin.DescriptionBuffer, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			this.lockedText.BackgroundColor = this.backgroundColor;
			this.lockedText.anchorY = 1f;
			for (int i = 0; i < city.LineCount; i++)
			{
				if (city.IsUgc && city.HidePermanentLines)
				{
					if (city.CanEditTrains == null || i >= city.CanEditTrains.Count || city.CanEditTrains[i])
					{
						FGeoSprite fgeoSprite = new FGeoSprite(GeoFactory.Instance.UnitCircleTiny, Main.Instance.Scene.MenuDetailPartitionId, defaultLayer, null, -1, null);
						this.lineIcons.Add(fgeoSprite);
						this.playerLineColors.Add(i);
					}
				}
				else
				{
					FGeoSprite fgeoSprite2 = new FGeoSprite(GeoFactory.Instance.UnitCircleTiny, Main.Instance.Scene.MenuDetailPartitionId, defaultLayer, null, -1, null);
					this.lineIcons.Add(fgeoSprite2);
				}
			}
			this.newIndicator = new FGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuDetailPartitionId, 1, null, -1, null);
			this.newIndicator.color = Constants.BLACK;
			this.newIndicator.scale = CityButtonSkin.NewIndicatorScale;
			this.newIndicator.SetPosition((this.localizedCityName.GetDirection() == TextDirection.LEFT_TO_RIGHT) ? CityButtonSkin.NewIndicatorPosition : CityButtonSkin.RightNewIndicatorPosition);
			this.previewPanel = new Panel(theme, -1f, false, null);
			this.preview = new CityPreview(this.City, CityButtonSkin.PreviewDimensions, defaultLayer);
			this.previewPanel.RemoveAllChildren();
			this.previewPanel.AddChild(this.preview);
			this.previewPanel.SetPosition(CityButtonSkin.PreviewPosition);
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x000E9F4F File Offset: 0x000E814F
		public CityDefinition City
		{
			get
			{
				return this.city;
			}
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x000E9F58 File Offset: 0x000E8158
		public void HandleThemeChanged(Theme theme)
		{
			this.preview.HandleThemeChanged();
			if (this.cityName != null)
			{
				this.cityName.HandleThemeChanged(theme);
			}
			this.localizedCityName.HandleThemeChanged(theme);
			if (this.description != null)
			{
				this.description.HandleThemeChanged(theme);
			}
			if (this.lockedIcon != null)
			{
				this.lockedIcon.HandleThemeChanged(theme);
				this.lockedIcon.Color = Constants.BLACK.GetColor(theme);
			}
			if (this.lockedText != null)
			{
				this.lockedText.HandleThemeChanged(theme);
			}
			Label label = this.modeHeading;
			if (label != null)
			{
				label.HandleThemeChanged(theme);
			}
			Label label2 = this.modeValue;
			if (label2 != null)
			{
				label2.HandleThemeChanged(theme);
			}
			Label label3 = this.scoreHeading;
			if (label3 != null)
			{
				label3.HandleThemeChanged(theme);
			}
			Label label4 = this.scoreValue;
			if (label4 != null)
			{
				label4.HandleThemeChanged(theme);
			}
			this.newIndicator.color = Constants.BLACK.GetColor(theme);
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x000EA040 File Offset: 0x000E8240
		public void HandleLocaleChanged(Locale newLocale)
		{
			this.localizedCityName.SetText(this.LocalizedCityName);
			if (this.cityName != null)
			{
				if (this.city.HasLocalizedName)
				{
					this.cityName.isVisible = true;
					this.cityName.SetText(this.City.LocalName);
				}
				else
				{
					this.cityName.isVisible = false;
				}
			}
			if (this.lockedText.isVisible)
			{
				this.lockedText.SetText(this.City.UnlockRequirements(Profile.Instance.GameMode));
			}
			this.localizedCityName.HandleLocaleChanged(newLocale);
			Label label = this.description;
			if (label != null)
			{
				label.HandleLocaleChanged(newLocale);
			}
			if (this.description != null)
			{
				this.description.Font = CityButtonSkin.DescriptionFont;
				if (this.description.textRect.height > 110f)
				{
					this.description.Font = CityButtonSkin.DescriptionFontSmall;
				}
			}
			Label label2 = this.modeHeading;
			if (label2 != null)
			{
				label2.HandleLocaleChanged(newLocale);
			}
			Label label3 = this.modeValue;
			if (label3 != null)
			{
				label3.HandleLocaleChanged(newLocale);
			}
			Label label4 = this.scoreHeading;
			if (label4 != null)
			{
				label4.HandleLocaleChanged(newLocale);
			}
			Label label5 = this.scoreValue;
			if (label5 != null)
			{
				label5.HandleLocaleChanged(newLocale);
			}
			this.lockedText.HandleLocaleChanged(newLocale);
			this.PositionElements();
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x000EA194 File Offset: 0x000E8394
		public void HandleTransitionedIn()
		{
			if (this.lockedText != null)
			{
				this.lockedText.alignToPixel = true;
			}
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x000EA1AA File Offset: 0x000E83AA
		public void HandleTransitionOut()
		{
			if (this.lockedText != null)
			{
				this.lockedText.alignToPixel = false;
			}
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x000EA1C0 File Offset: 0x000E83C0
		public void OnDockTweenComplete()
		{
			this.newIndicator.isVisible = false;
			this.newIndicator.RemoveFromContainer();
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x000EA1DC File Offset: 0x000E83DC
		public void UpdateLockState(GameMode gameMode)
		{
			if (this.archive != null || this.city.IsUnlocked(gameMode))
			{
				this.lockedIcon.isVisible = false;
				this.lockedText.isVisible = false;
				if (this.description != null)
				{
					this.description.isVisible = true;
				}
				this.AddChild(this.previewPanel);
				this.lockedIcon.RemoveFromContainer();
				this.lockedText.RemoveFromContainer();
			}
			else
			{
				this.lockedIcon.isVisible = true;
				this.lockedText.isVisible = true;
				this.lockedText.SetText(this.City.UnlockRequirements(gameMode));
				if (this.description != null)
				{
					this.description.isVisible = false;
				}
				this.previewPanel.RemoveFromContainer();
				this.AddChild(this.lockedIcon);
				this.AddChild(this.lockedText);
			}
			if (this.archive == null && Profile.Instance.GetCityProfile(this.City.Id).IsNewlyUnlocked(gameMode))
			{
				this.newIndicator.isVisible = true;
				this.AddChild(this.newIndicator);
				return;
			}
			this.newIndicator.isVisible = false;
			this.newIndicator.RemoveFromContainer();
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x000EA30C File Offset: 0x000E850C
		public void UpdateFocus(float textScale, float alphaScale, float focalScale, float dockProgress)
		{
			if (this.isAlternate)
			{
				CircadianColor.LerpInto(this.backgroundColor, Constants.CITY_BACKGROUND, Constants.ALTERNATE_CITY_BACKGROUND, alphaScale);
				CircadianColor.LerpInto(this.textColor, Constants.BLACK, Constants.WHITE, alphaScale);
			}
			if (dockProgress >= 1f)
			{
				this.newIndicator.isVisible = false;
				this.newIndicator.RemoveFromContainer();
			}
			float num = 1f + 0.05f * focalScale + 0.05f * dockProgress;
			num = Mathf.Max(num, textScale);
			this.localizedCityName.scale = num;
			float num2 = 1f + 0.05f * dockProgress;
			if (this.cityName != null)
			{
				this.cityName.scale = num2;
			}
			int num3 = (int)(255f * alphaScale);
			int num4 = (int)(255f * (0.5f + alphaScale * 0.5f));
			this.localizedCityName.Opacity = num4;
			if (this.cityName != null)
			{
				this.cityName.alpha = num3;
				this.cityName.UpdateColor();
			}
			this.UpdateTextOpacity(this.description, num3);
			this.UpdateTextOpacity(this.modeHeading, num3);
			this.UpdateTextOpacity(this.modeValue, num3);
			this.UpdateTextOpacity(this.scoreHeading, num3);
			this.UpdateTextOpacity(this.scoreValue, num3);
			bool flag = this.localizedCityName.GetDirection() == TextDirection.RIGHT_TO_LEFT;
			Vector2 vector = (flag ? CityButtonSkin.LineOffsetRight : CityButtonSkin.LineOffsetLeft);
			float num5 = 0f;
			float num6 = 1f;
			float num7;
			float num8;
			if (this.archive != null || this.City.IsUnlocked(Profile.Instance.GameMode))
			{
				num7 = 0.85f + alphaScale * 0.12f * (1f + dockProgress * 0.25f);
				num8 = alphaScale * 0.75f * (1f + dockProgress * 0.33333337f);
			}
			else
			{
				float num9 = this.lockedText.y - this.lockedText.textRect.height - 20f;
				if (!Main.IsMobile)
				{
					vector.y = Math.Min(vector.y, num9);
				}
				num6 = 0.8f;
				num7 = 0.85f + alphaScale * 0.15f;
				num8 = alphaScale * 0.75f;
			}
			int num10 = 0;
			int num11 = 0;
			float num12 = CityButtonSkin.LineSize * (1f - num7);
			int num13 = (int)(255f * (num5 + num8 * (num6 - num5)));
			for (int i = 0; i < this.lineIcons.Count; i++)
			{
				Color32 color = this.city.Theme.GetLineColor(i, false);
				if (this.city.IsUgc && this.city.HidePermanentLines)
				{
					color = this.city.Theme.GetLineColor(this.playerLineColors[i], false);
				}
				this.lineIcons[i].color = Color32.Lerp(color.GetGrayscale(), color, num8);
				this.lineIcons[i].alpha = num13;
				float num14 = 1f;
				if (this.city.IsUgc && this.lineIcons.Count > 9)
				{
					num14 = 8f / (float)(this.lineIcons.Count - 1);
				}
				this.lineIcons[i].scale = CityButtonSkin.LineSize * num7;
				this.lineIcons[i].x = vector.x - num12 + (CityButtonSkin.LineSize * num14 * num7 * 2f + CityButtonSkin.LineMargin * num14) * (float)num10 * (float)(flag ? (-1) : 1);
				this.lineIcons[i].y = vector.y + num12 - (CityButtonSkin.LineSize * num7 * 2f + CityButtonSkin.LineMargin) * (float)num11;
				num10++;
			}
			if (num13 > 0)
			{
				if (this.lineIcons.Count > 0 && this.lineIcons[0].container == null)
				{
					for (int j = 0; j < this.lineIcons.Count; j++)
					{
						this.AddChild(this.lineIcons[j]);
					}
				}
			}
			else if (this.lineIcons.Count > 0 && this.lineIcons[0].container != null)
			{
				for (int k = 0; k < this.lineIcons.Count; k++)
				{
					this.lineIcons[k].RemoveFromContainer();
				}
			}
			if (this.lockedIcon != null)
			{
				this.lockedIcon.CircleAlpha = (int)((float)num4 * 0.8f);
				float num15 = 0.85f + alphaScale * 0.12f * (1f + dockProgress * 0.25f);
				this.lockedIcon.scale = CityButtonSkin.LockSize * num15;
				this.lockedIcon.x = this.LockPosition.x - (1f - num15) * CityButtonSkin.LockSize * 20f;
				this.lockedIcon.y = this.LockPosition.y + (1f - num15) * CityButtonSkin.LockSize * 20f;
			}
			if (this.lockedText != null)
			{
				this.lockedText.Opacity = num3;
				this.lockedText.alpha = ((num3 == 0) ? 0 : 255);
			}
			if (this.preview != null)
			{
				this.preview.TopographyAlpha = alphaScale;
				this.preview.LineAlpha = 0.25f + alphaScale * 0.75f;
			}
			this.newIndicator.alpha = num4;
			this.newIndicator.scale = CityButtonSkin.NewIndicatorScale * (1f - dockProgress);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x000EA8D0 File Offset: 0x000E8AD0
		private void UpdateTextOpacity(Label label, int opacity)
		{
			if (label != null)
			{
				label.Opacity = opacity;
				if (opacity == 0)
				{
					label.alpha = 0;
					return;
				}
				label.alpha = 255;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x000EA8F2 File Offset: 0x000E8AF2
		private LocalizedString LocalizedCityName
		{
			get
			{
				return this.city.LocalizedName;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x000EA8FF File Offset: 0x000E8AFF
		private Vector2 LockPosition
		{
			get
			{
				return (this.lockedText.GetDirection() == TextDirection.LEFT_TO_RIGHT) ? CityButtonSkin.LockPositionLeft : CityButtonSkin.LockPositionRight;
			}
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x000EA920 File Offset: 0x000E8B20
		private void PositionElements()
		{
			if (this.localizedCityName.GetDirection() == TextDirection.LEFT_TO_RIGHT)
			{
				this.localizedCityName.anchorX = 0f;
				this.localizedCityName.SetPosition(CityButtonSkin.LocalizedCityNamePosition);
				this.newIndicator.SetPosition(CityButtonSkin.NewIndicatorPosition);
			}
			else
			{
				this.localizedCityName.anchorX = 1f;
				this.localizedCityName.SetPosition(CityButtonSkin.LocalizedCityNamePosition + new Vector2(CityButtonSkin.LocalizedCityNameWidth + CityButtonSkin.LocalizedCityNameRightOffset, 0f));
				this.newIndicator.SetPosition(CityButtonSkin.RightNewIndicatorPosition);
			}
			if (this.archive == null)
			{
				if (this.description.GetDirection() == TextDirection.LEFT_TO_RIGHT)
				{
					this.description.anchorX = 0f;
					this.description.SetPosition(CityButtonSkin.DescriptionPosition);
				}
				else
				{
					this.description.anchorX = 1f;
					this.description.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(CityButtonSkin.DescriptionWidth, 0f));
				}
			}
			else
			{
				float num = -10f;
				float num2 = this.modeHeading.font.lineHeight * this.modeHeading.font.LineHeightScale;
				float num3 = num2 * 0.3f;
				if (this.modeHeading.GetDirection() == TextDirection.LEFT_TO_RIGHT)
				{
					this.modeHeading.anchorX = 0f;
					this.modeHeading.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(0f, num));
					this.modeValue.anchorX = 0f;
					this.modeValue.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(this.modeHeading.textRect.width + num3, num));
				}
				else
				{
					this.modeHeading.anchorX = 1f;
					this.modeHeading.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(CityButtonSkin.DescriptionWidth, num));
					this.modeValue.anchorX = 1f;
					this.modeValue.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(CityButtonSkin.DescriptionWidth - (this.modeHeading.textRect.width + num3), num));
				}
				num -= num2;
				if (this.scoreHeading != null)
				{
					if (this.scoreHeading.GetDirection() == TextDirection.LEFT_TO_RIGHT)
					{
						this.scoreHeading.anchorX = 0f;
						this.scoreHeading.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(0f, num));
						this.scoreValue.anchorX = 0f;
						this.scoreValue.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(this.scoreHeading.textRect.width + num3, num));
					}
					else
					{
						this.scoreHeading.anchorX = 1f;
						this.scoreHeading.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(CityButtonSkin.DescriptionWidth, num));
						this.scoreValue.anchorX = 1f;
						this.scoreValue.SetPosition(CityButtonSkin.DescriptionPosition + new Vector2(CityButtonSkin.DescriptionWidth - (this.scoreHeading.textRect.width + num3), num));
					}
					num -= num2;
				}
			}
			if (this.lockedText.GetDirection() == TextDirection.LEFT_TO_RIGHT)
			{
				this.lockedIcon.SetPosition(CityButtonSkin.LockPositionLeft);
				this.lockedText.alignment = FLabelAlignment.Left;
				this.lockedText.SetPosition(CityButtonSkin.LockedTextPosition);
				return;
			}
			this.lockedIcon.SetPosition(CityButtonSkin.LockPositionRight);
			this.lockedText.alignment = FLabelAlignment.Right;
			this.lockedText.SetPosition(CityButtonSkin.LockedTextPosition + new Vector2(CityButtonSkin.DescriptionWidth, 0f));
		}

		// Token: 0x040019BB RID: 6587
		private Label cityName;

		// Token: 0x040019BC RID: 6588
		private Label localizedCityName;

		// Token: 0x040019BD RID: 6589
		private Label description;

		// Token: 0x040019BE RID: 6590
		private CircadianColor textColor;

		// Token: 0x040019BF RID: 6591
		private CircadianColor backgroundColor;

		// Token: 0x040019C0 RID: 6592
		private CityPreview preview;

		// Token: 0x040019C1 RID: 6593
		private Panel previewPanel;

		// Token: 0x040019C2 RID: 6594
		private IconCircleButton lockedIcon;

		// Token: 0x040019C3 RID: 6595
		private Label lockedText;

		// Token: 0x040019C4 RID: 6596
		private GameArchive archive;

		// Token: 0x040019C5 RID: 6597
		private CityDefinition city;

		// Token: 0x040019C6 RID: 6598
		private bool isAlternate;

		// Token: 0x040019C7 RID: 6599
		private List<FGeoSprite> lineIcons = new List<FGeoSprite>();

		// Token: 0x040019C8 RID: 6600
		private List<int> playerLineColors = new List<int>();

		// Token: 0x040019C9 RID: 6601
		private FGeoSprite newIndicator;

		// Token: 0x040019CA RID: 6602
		private static DeviceVariable<Vector2> LockPositionLeft = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(39f, -60f),
			new Vector2(30f, -85f)
		});

		// Token: 0x040019CB RID: 6603
		private static DeviceVariable<Vector2> LockPositionRight = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(39f, -60f),
			new Vector2(180f, -85f)
		});

		// Token: 0x040019CC RID: 6604
		private static DeviceVariable<float> LockSize = new DeviceVariable<float>(new float[] { 1.58f, 2.26f });

		// Token: 0x040019CD RID: 6605
		private static DeviceVariable<Vector2> LineOffsetLeft = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(14f, -245f),
			new Vector2(-2f, -4f)
		});

		// Token: 0x040019CE RID: 6606
		private static DeviceVariable<Vector2> LineOffsetRight = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(204f, -245f),
			new Vector2(213f, -4f)
		});

		// Token: 0x040019CF RID: 6607
		private static DeviceVariable<float> LineSize = new DeviceVariable<float>(new float[] { 9.8f, 11.5f });

		// Token: 0x040019D0 RID: 6608
		private static DeviceVariable<float> LineMargin = new DeviceVariable<float>(new float[] { 4f, 4.75f });

		// Token: 0x040019D1 RID: 6609
		private static DeviceVariable<float> NewIndicatorScale = new DeviceVariable<float>(new float[] { 7f, 14f });

		// Token: 0x040019D2 RID: 6610
		private static DeviceVariable<Vector2> NewIndicatorPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(0f, 27f),
			new Vector2(-35f, 38f)
		});

		// Token: 0x040019D3 RID: 6611
		private static DeviceVariable<Vector2> RightNewIndicatorPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(220f, 27f),
			new Vector2(247f, 38f)
		});

		// Token: 0x040019D4 RID: 6612
		public static DeviceVariable<Vector2> PreviewDimensions = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(208f, 208f),
			new Vector2(233f, 233f)
		});

		// Token: 0x040019D5 RID: 6613
		public static DeviceVariable<Vector2> PreviewPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, -125f),
			new Vector2(109f, -153f)
		});

		// Token: 0x040019D6 RID: 6614
		public static DeviceVariable<global::Font> LocalizedCityNameFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica30Bold,
			FontDatabase.Helvetica38Bold
		});

		// Token: 0x040019D7 RID: 6615
		public static DeviceVariable<Vector2> LocalizedCityNamePosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(10f, 10f),
			new Vector2(-14f, 14f)
		});

		// Token: 0x040019D8 RID: 6616
		public static DeviceVariable<float> LocalizedCityNameWidth = new DeviceVariable<float>(new float[] { 180f, 215f });

		// Token: 0x040019D9 RID: 6617
		public static DeviceVariable<float> LocalizedCityNameRightOffset = new DeviceVariable<float>(new float[] { 20f, 22f });

		// Token: 0x040019DA RID: 6618
		private static DeviceVariable<global::Font> CityNameFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica18,
			FontDatabase.Helvetica19
		});

		// Token: 0x040019DB RID: 6619
		public static DeviceVariable<global::Font> DescriptionFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica15,
			FontDatabase.Helvetica22
		});

		// Token: 0x040019DC RID: 6620
		public static DeviceVariable<global::Font> DescriptionFontSmall = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica14,
			FontDatabase.Helvetica18
		});

		// Token: 0x040019DD RID: 6621
		public static DeviceVariable<Vector2> DescriptionPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(5f, -265f),
			new Vector2(-10f, -286f)
		});

		// Token: 0x040019DE RID: 6622
		public static DeviceVariable<float> DescriptionWidth = new DeviceVariable<float>(new float[] { 205f, 233f });

		// Token: 0x040019DF RID: 6623
		public static DeviceVariable<float> DescriptionBuffer = new DeviceVariable<float>(new float[] { -20f, 12f });

		// Token: 0x040019E0 RID: 6624
		private static DeviceVariable<global::Font> MetadataLabelFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica18,
			FontDatabase.Helvetica22
		});

		// Token: 0x040019E1 RID: 6625
		private static DeviceVariable<global::Font> MetadataValueFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica18Bold,
			FontDatabase.Helvetica22Bold
		});

		// Token: 0x040019E2 RID: 6626
		public static DeviceVariable<global::Font> LockedTextFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica22,
			FontDatabase.Helvetica22
		});

		// Token: 0x040019E3 RID: 6627
		public static DeviceVariable<Vector2> LockedTextPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(10f, -115f),
			new Vector2(-14f, -155f)
		});

		// Token: 0x040019E4 RID: 6628
		private const float MaxDescriptionHeight = 110f;

		// Token: 0x040019E5 RID: 6629
		private Label modeHeading;

		// Token: 0x040019E6 RID: 6630
		private Label modeValue;

		// Token: 0x040019E7 RID: 6631
		private Label scoreHeading;

		// Token: 0x040019E8 RID: 6632
		private Label scoreValue;
	}
}

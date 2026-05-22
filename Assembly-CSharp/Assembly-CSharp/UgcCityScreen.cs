using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000280 RID: 640
public class UgcCityScreen : MenuScreen, ILocalized, IGameModeListener
{
	// Token: 0x06001C11 RID: 7185 RVA: 0x000C1D20 File Offset: 0x000BFF20
	private Vector2 GetCityDetailButtonPosition(int buttonsToOffset)
	{
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		Vector2 vector = (flag ? UgcCityScreen.UgcButtonPositionRight : UgcCityScreen.UgcButtonPosition);
		Vector2 vector2 = UgcCityScreen.AchievementButtonOffset;
		return vector - vector2 * (float)(buttonsToOffset * (flag ? (-1) : 1));
	}

	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000C1D74 File Offset: 0x000BFF74
	private Vector2 AchievementButtonPosition
	{
		get
		{
			int num = 0;
			if (this.uploadButton != null && this.uploadButton.isVisible)
			{
				num++;
			}
			if (this.leaderboardButton != null && this.leaderboardButton.isVisible)
			{
				num++;
			}
			return this.GetCityDetailButtonPosition(num);
		}
	}

	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06001C13 RID: 7187 RVA: 0x000C1DBC File Offset: 0x000BFFBC
	private Vector2 LeaderboardButtonPosition
	{
		get
		{
			int num = 0;
			if (this.uploadButton != null && this.uploadButton.isVisible)
			{
				num++;
			}
			return this.GetCityDetailButtonPosition(num);
		}
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x000C1DEC File Offset: 0x000BFFEC
	public UgcCityScreen(Menu menu)
		: base(menu)
	{
		this.textColor = new CircadianColor(global::UI.Constants.BLACK.DayColor, global::UI.Constants.BLACK.NightColor);
		this.backgroundColor = new CircadianColor(global::UI.Constants.CITY_BACKGROUND.DayColor, global::UI.Constants.CITY_BACKGROUND.NightColor);
		this.iconColor = new CircadianColor(global::UI.Constants.WHITE.DayColor, global::UI.Constants.WHITE.NightColor);
		base.Scale = 0.65f;
		base.Rotation = 45f;
		base.SetBackOption(MenuOption.Home, CardinalDirection.WEST, KeyCode.Escape);
		this.hostStation = base.Menu.City.GetHostStation(MenuOption.UgcCity);
		this.highlightRectangle = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 1, FInstancedGeoShader.Standard);
		this.highlightRectangle.color = global::UI.Constants.CITY_BACKGROUND;
		this.highlightRectangle.scaleX = UgcCityScreen.HighlightDimensions.x;
		this.highlightRectangle.scaleY = UgcCityScreen.HighlightDimensions.y;
		this.highlightRectangle.x = UgcCityScreen.HighlightPosition.x;
		this.highlightRectangle.y = UgcCityScreen.HighlightPosition.y;
		base.LocalFrame.AddChild(this.highlightRectangle);
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		this.infoPanel = new FContainer();
		this.infoPanel.SetPosition(UgcCityScreen.InfoPanelPosition);
		this.statisticsLabelFont = UgcCityScreen.StatisticsLabelFontRegular;
		this.statisticsValueFont = UgcCityScreen.StatisticsValueFontRegular;
		this.scoreLabel = new Label(this.theme, StringId.BEST_SCORE, this.statisticsLabelFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.scoreLabel.BackgroundColor = this.backgroundColor;
		this.scoreLabel.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.scoreLabel.SetPosition(flag ? UgcCityScreen.ScoreLabelRightPosition : UgcCityScreen.ScoreLabelPosition);
		this.infoPanel.AddChild(this.scoreLabel);
		this.scoreValue = new Label(this.theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), this.statisticsValueFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.scoreValue.BackgroundColor = this.backgroundColor;
		this.scoreValue.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.scoreValue.SetPosition(this.GetScoreValuePosition());
		this.infoPanel.AddChild(this.scoreValue);
		this.UpdateStatisticsLabels();
		this.uploadButton = new IconCircleButton(this.theme, Icon.Type.UPLOAD_UGC, global::UI.Constants.PERSISTENT_WHITE, this.buttonContext, true, 1, 1f, 2.2f);
		this.uploadButton.SetPosition(flag ? UgcCityScreen.UgcButtonPositionRight : UgcCityScreen.UgcButtonPosition);
		this.uploadButton.scale = UgcCityScreen.LeaderboardButtonScale;
		this.uploadButton.Color = global::UI.Constants.UGC_LOCAL_RED;
		this.uploadButton.SignalPress += this.OnUploadUgc;
		this.infoPanel.AddChild(this.uploadButton);
		this.leaderboardButton = new IconCircleButton(this.theme, Icon.Type.LEADERBOARD, this.iconColor, this.buttonContext, true, 1, 1f, 2.2f);
		this.leaderboardButton.ShortcutKey = KeyCode.UpArrow;
		this.leaderboardButton.SetPosition(this.LeaderboardButtonPosition);
		this.leaderboardButton.scale = UgcCityScreen.LeaderboardButtonScale;
		this.leaderboardButton.Color = global::UI.Constants.BLACK;
		this.leaderboardButton.SignalPress += this.OnLeaderboard;
		this.infoPanel.AddChild(this.leaderboardButton);
		this.achievementButton = new IconCircleButton(this.theme, Icon.Type.ACHIEVEMENT, this.iconColor, this.buttonContext, true, 1, 1f, 2.2f);
		this.achievementButton.ShortcutKey = KeyCode.A;
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
		this.achievementButton.scale = UgcCityScreen.LeaderboardButtonScale;
		this.achievementButton.Color = global::UI.Constants.BLACK;
		this.achievementButton.SignalPress += this.OnAchievement;
		this.infoPanel.AddChild(this.achievementButton);
		this.achievementButtonBounceTimer = (float)(Profile.Instance.IsTipRequired(AchievementModeIconTip.Type) ? 3 : (-1));
		base.LocalFrame.AddChild(this.infoPanel);
		this.playPanel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = this.GetButtonFlags(ButtonFlags.MEDIUMLARGE);
		this.playButton = this.playPanel.AddButton(StringId.PLAY, buttonFlags, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnPlay), 1f, KeyCode.Return, 1, true);
		this.playButton.AudioProfile = UIAudioProfile.StartGame;
		this.playButton.SignalMouseIn += this.OnButtonOver;
		this.playButton.SignalMouseOut += this.OnButtonOut;
		this.playButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		if (!Main.IsExpo && !Main.IsRetailDemo)
		{
			this.modeButton = this.playPanel.AddButton(StringId.MODE, buttonFlags, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnMode), 1f, KeyCode.DownArrow, 1, true);
			this.modeButton.SignalMouseIn += this.OnButtonOver;
			this.modeButton.SignalMouseOut += this.OnButtonOut;
			this.modeButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		}
		this.ugcPanel = new Panel(this.theme, -1f, false, null);
		this.cityScreenButton = this.ugcPanel.AddButton(StringId.UGC_TO_VANILLA_MENU, buttonFlags, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnCityScreen), 1f, KeyCode.None, 1, true);
		this.cityScreenButton.SignalMouseIn += this.OnButtonOver;
		this.cityScreenButton.SignalMouseOut += this.OnButtonOut;
		this.cityScreenButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		if (this.backPanel.GetChildCount() > 0)
		{
			FContainer fcontainer = this.backPanel.GetChildAt(0) as FContainer;
			if (fcontainer != null)
			{
				for (int i = 0; i < fcontainer.GetChildCount(); i++)
				{
					Button button = fcontainer.GetChildAt(i) as Button;
					if (button != null)
					{
						button.SignalMouseIn += this.OnButtonOver;
						button.SignalMouseOut += this.OnButtonOut;
					}
				}
			}
		}
		List<Vector2> ugcCityButtonLocations = base.Menu.City.GetUgcCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(ugcCityButtonLocations[0], UgcCityScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(ugcCityButtonLocations[ugcCityButtonLocations.Count - 1], UgcCityScreen.stationOffset);
		this.scrollPanel = this.playPanel.AddScrollPanel(localPosition, localPosition2);
		this.scrollPanel.SignalPosition += this.UpdatePosition;
		this.scrollPanel.SignalDocking += this.OnDock;
		this.scrollPanel.SignalScrollStart += this.OnScrollStart;
		this.scrollPanel.SignalScrollEnd += this.OnScrollEnd;
		this.playPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.playPanel);
		this.ugcPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.ugcPanel);
		this.RepositionPanels();
		base.SetPosition(this.hostStation, UgcCityScreen.stationOffset);
		this.origin = base.Position;
		LocaleDatabase.Instance.AddLocalizedObject(this);
		Profile.Instance.AddGameModeListener(this);
		this.HandleGameModeChanged(Profile.Instance.GameMode);
		this.bottomLeftContext = new ButtonContext();
		this.openFolderButton = new IconCircleButton(this.theme, Icon.Type.FOLDER, global::UI.Constants.WHITE, this.bottomLeftContext, true, 1, 1f, 2.2f);
		this.openFolderButton.scale = UgcCityScreen.LeaderboardButtonScale;
		this.openFolderButton.Color = global::UI.Constants.BLACK;
		this.openFolderButton.SignalPress += this.OnModFolder;
		this.openFolderButton.SetPosition(new Vector2(-(Futile.screen.halfWidth - global::UI.Screen.MARGIN) / Main.Instance.AspectScale + this.uploadButton.Radius * UgcCityScreen.LeaderboardButtonScale, -(Futile.screen.halfHeight - global::UI.Screen.MARGIN) / Main.Instance.AspectScale + this.uploadButton.Radius * UgcCityScreen.LeaderboardButtonScale));
		base.LocalFrame.AddChild(this.openFolderButton);
		if (Platform.Instance.CanUploadUgc)
		{
			this.steamButton = new IconCircleButton(this.theme, Icon.Type.STEAM, global::UI.Constants.WHITE, this.bottomLeftContext, true, 1, 1f, 2.2f);
			this.steamButton.scale = UgcCityScreen.LeaderboardButtonScale;
			this.steamButton.Color = global::UI.Constants.BLACK;
			this.steamButton.SignalPress += this.OnVisitUgc;
			this.steamButton.SetPosition(this.openFolderButton.GetPosition() + new Vector2(this.steamButton.Radius * UgcCityScreen.LeaderboardButtonScale * 2f + global::UI.Screen.MARGIN, 0f));
			base.LocalFrame.AddChild(this.steamButton);
		}
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x000C286C File Offset: 0x000C0A6C
	private Vector2 GetScoreValuePosition()
	{
		return this.scoreLabel.GetPosition() - new Vector2(0f, this.scoreLabel.textRect.height);
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x000C28A8 File Offset: 0x000C0AA8
	private ButtonFlags GetButtonFlags(ButtonFlags defaultFlags)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			return ButtonFlags.SMALL;
		}
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.playPanel.GetButtonFont(defaultFlags);
		float num = Mathf.Max(currentLocale.GetString(StringId.PLAY).GetWidth(buttonFont), currentLocale.GetString(StringId.MODE).GetWidth(buttonFont));
		float num2 = Futile.screen.halfWidth / Main.Instance.AspectScale - UgcCityScreen.HighlightDimensions.x / Main.Instance.AspectScale;
		if (num <= num2 * 0.5f)
		{
			return defaultFlags;
		}
		return ButtonFlags.SMALL;
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x000C2954 File Offset: 0x000C0B54
	private void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		base.Menu.SetLocalPosition(position, false);
		if (overThreshold)
		{
			base.GlobalFrame.CancelButtonTouches();
			base.LocalFrame.CancelButtonTouches();
		}
		float num = 0f;
		CityScreenButton cityScreenButton = null;
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			float num2 = Math.Abs(base.GetLocalPosition(this.ButtonPositionToLocal(this.cityButtons[i].GetPosition()), UgcCityScreen.stationScrollOffset).x - position.x);
			if (cityScreenButton == null || num2 < num)
			{
				cityScreenButton = this.cityButtons[i];
				num = num2;
			}
		}
		if (cityScreenButton != null)
		{
			this.FocusCity(cityScreenButton, true);
		}
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x000C29FB File Offset: 0x000C0BFB
	private void OnDock(int city)
	{
		this.cityButtons[city].Dock(true);
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x000C2A10 File Offset: 0x000C0C10
	private void OnScrollStart()
	{
		this.backPanel.IsLocked = true;
		if (this.modeButton != null)
		{
			this.modeButton.IsLocked = true;
		}
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsLocked = true;
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.IsLocked = true;
		}
	}

	// Token: 0x06001C1A RID: 7194 RVA: 0x000C2A68 File Offset: 0x000C0C68
	private void OnScrollEnd(bool organic)
	{
		this.backPanel.IsLocked = false;
		if (this.modeButton != null)
		{
			this.modeButton.IsLocked = false;
		}
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsLocked = false;
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.IsLocked = false;
		}
		if (organic)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.selection, null, -1f, GameScreen.None, false));
		}
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x000C2AE4 File Offset: 0x000C0CE4
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		this.buttonContext.Update();
		this.bottomLeftContext.Update();
		if (this.selection == null && this.cityButtons.Count > 0 && this.selection == null)
		{
			this.SelectCity(this.cityButtons[0], false);
		}
		if (this.achievementButtonBounceTimer > 0f)
		{
			this.achievementButtonBounceTimer -= time.Delta;
			if (this.achievementButtonBounceTimer <= 0f)
			{
				this.achievementButton.Pulse();
				this.achievementButtonBounceTimer = 3f;
			}
		}
		if (this.selection != null && this.selection.City != null)
		{
			Color32 color = ((Platform.Instance.CanUploadUgc && !this.selection.City.FromSteam) ? global::UI.Constants.UGC_LOCAL_RED : this.backgroundColor);
			this.localCityStripe.color = Color32.Lerp(this.backgroundColor, color, this.selection.DockProgress);
		}
		else
		{
			this.localCityStripe.color = this.backgroundColor;
		}
		this.UpdateInfoPanel();
		if (this.cityButtons.Count <= 0)
		{
			return;
		}
		CityScreenButton cityScreenButton = null;
		float num = -1f;
		Vector2 vector = this.origin - this.ButtonPositionToLocal(this.cityButtons[0].GetPosition());
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			CityScreenButton cityScreenButton2 = this.cityButtons[i];
			Vector2 vector2 = this.ButtonPositionToLocal(cityScreenButton2.GetPosition());
			float num2 = 1000f;
			if (this.scrollPanel.TargetSnapPoint == -1 || this.scrollPanel.TargetSnapPoint == i || cityScreenButton2.WasFocus)
			{
				num2 = (vector2 - base.Menu.City.Position + vector).magnitude;
			}
			if (this.lockFocusToSelection && this.selection == cityScreenButton2)
			{
				num2 = 0f;
			}
			cityScreenButton2.FocalDistance = num2;
			if (cityScreenButton == null || num > num2)
			{
				cityScreenButton = cityScreenButton2;
				num = num2;
			}
		}
		float num3 = 0f;
		float num4 = 0f;
		if (cityScreenButton != null)
		{
			if (cityScreenButton.IsAlternate)
			{
				num4 = cityScreenButton.AlphaScale;
			}
			if (cityScreenButton.HasAlternate)
			{
				num3 = cityScreenButton.AlphaScale;
			}
		}
		CircadianColor.LerpInto(this.textColor, global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4);
		CircadianColor.LerpInto(this.backgroundColor, global::UI.Constants.CITY_BACKGROUND, global::UI.Constants.ALTERNATE_CITY_BACKGROUND, num4);
		CircadianColor.LerpInto(this.iconColor, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4);
		this.alternateCityButton.Size = num3 * 30f;
		this.alternateCityButton.AlternateColorT = num4;
		this.highlightRectangle.color = this.backgroundColor;
		if (Platform.Instance.CanUploadUgc && this.selection != null && this.selection.City != null)
		{
			bool flag = !this.selection.City.FromSteam;
		}
		CircadianColor black = global::UI.Constants.BLACK;
		this.leaderboardButton.SetColor(Color32.Lerp(black, global::UI.Constants.ALTERNATE_CITY_WHITE, num4), false);
		this.leaderboardButton.UpdateIconColor();
		this.achievementButton.SetColor(Color32.Lerp(black, global::UI.Constants.ALTERNATE_CITY_WHITE, num4), false);
		this.achievementButton.UpdateIconColor();
		if (this.selection != null && !this.selection.IsLocked)
		{
			int num5 = 0;
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				num5 = -1;
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				num5 = 1;
			}
			if (num5 != 0)
			{
				num5 += this.cityButtons.IndexOf(this.selection);
				if (num5 >= 0 && num5 < this.cityButtons.Count)
				{
					this.SelectCity(this.cityButtons[num5], true);
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.cityButtons[num5], null, -1f, GameScreen.None, false));
				}
			}
		}
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetLocalPosition(base.Menu.City.Position);
		}
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x000C2F21 File Offset: 0x000C1121
	public override void FixedUpdate(TimeInterval time)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x000C2F38 File Offset: 0x000C1138
	public void SelectCity(CityDefinition cityDefinition, bool tween = false)
	{
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			if (this.cityButtons[i].HasCity(cityDefinition))
			{
				this.SelectCity(this.cityButtons[i], tween);
				this.cityButtons[i].SelectCity(cityDefinition);
				this.UpdateCityStatistics();
				return;
			}
		}
		if (this.cityButtons.Count > 0)
		{
			this.SelectCity(this.cityButtons[0], tween);
		}
	}

	// Token: 0x06001C1E RID: 7198 RVA: 0x000C2FC0 File Offset: 0x000C11C0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		if (this.cityPanel == null)
		{
			CityDatabase instance = CityDatabase.Instance;
			List<Vector2> ugcCityButtonLocations = base.Menu.City.GetUgcCityButtonLocations();
			this.cityPanel = new Panel(this.theme, -1f, false, this.buttonContext);
			for (int i = 0; i < instance.UgcCount; i++)
			{
				CityDefinition ugcCity = instance.GetUgcCity(i);
				if (!ugcCity.IsDisabled)
				{
					CityButton cityButton = this.cityPanel.AddCityButton(ugcCity, new Button.TouchEventDelegate(this.OnCity));
					cityButton.SetPosition(this.LocalToButtonPosition(ugcCityButtonLocations[i]));
					cityButton.IsEnabled = false;
					this.cityButtons.Add(cityButton);
				}
			}
			if (this.cityButtons.Count == 0)
			{
				UgcHelpButton ugcHelpButton = this.cityPanel.AddUgcHelpButton(new Button.TouchEventDelegate(this.OnUgcHelp));
				ugcHelpButton.SetPosition(this.LocalToButtonPosition(ugcCityButtonLocations[0]));
				ugcHelpButton.IsEnabled = false;
				this.cityButtons.Add(ugcHelpButton);
				this.modeButton.IsEnabled = false;
			}
			this.cityPanel.Build(0f, 0f);
			base.GlobalFrame.AddPanel(this.cityPanel, Vector2.zero);
			this.alternateCityButton = new DogEarButton(this.cityPanel.ButtonContext);
			this.alternateCityButton.SetPosition(UgcCityScreen.HighlightPosition + UgcCityScreen.HighlightDimensions + new Vector2(0.5f, 1f));
			this.alternateCityButton.SignalMouseIn += this.OnButtonOver;
			this.alternateCityButton.SignalMouseOut += this.OnButtonOut;
			this.alternateCityButton.SignalRelease += this.OnAlternateCity;
			this.alternateCityButton.IsLocked = true;
			base.LocalFrame.AddChild(this.alternateCityButton);
			this.localCityStripe = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
			this.localCityStripe.scaleX = UgcCityScreen.HighlightDimensions.x;
			this.localCityStripe.scaleY = UgcCityScreen.LocalCityStripeHeight;
			this.localCityStripe.y = -UgcCityScreen.HighlightDimensions.y + UgcCityScreen.HighlightPosition.y + UgcCityScreen.LocalCityStripeHeight * 0.5f;
			this.localCityStripe.color = global::UI.Constants.UGC_LOCAL_RED.GetColor(this.theme);
			base.LocalFrame.AddChild(this.localCityStripe);
		}
		else
		{
			for (int j = 0; j < this.cityButtons.Count; j++)
			{
				this.cityButtons[j].HandleTransitionIn(Profile.Instance.GameMode);
			}
		}
		base.LocalFrame.IsLocked = true;
		base.HandleTransitionIn(previousScreen);
		this.UpdatePlayButtons(Profile.Instance.GameMode);
		this.modeButton.IsNewIndicatorVisible = false;
		if (!Main.IsExpo && Platform.Instance.LeaderboardState > PlatformLeaderboardState.NotSupported)
		{
			if (this.leaderboardButton.container == null)
			{
				this.infoPanel.AddChild(this.leaderboardButton);
				this.leaderboardButton.IsEnabled = true;
			}
		}
		else
		{
			this.leaderboardButton.RemoveFromContainer();
			this.leaderboardButton.IsEnabled = false;
		}
		CityScreenButton cityScreenButton = this.selection;
		if (((cityScreenButton != null) ? cityScreenButton.City : null) != null)
		{
			CityStatistics statistics = Profile.Instance.GetCityProfile(this.selection.City.Id).GetStatistics(Profile.Instance.GameMode);
			this.scoreValue.SetText(LocaleDatabase.Instance.CurrentLocale.FormatNumber((Profile.Instance.GameMode == GameMode.ZEN) ? statistics.MaxAverageTrips : statistics.MaxTrips), TextDirection.LEFT_TO_RIGHT);
		}
		this.lockFocusToSelection = true;
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
	}

	// Token: 0x06001C1F RID: 7199 RVA: 0x000C33AC File Offset: 0x000C15AC
	public override void HandleTransitionedIn()
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetTouchCoordinates(this.cityButtons[0].LocalToGlobal(new Vector2(0f, 0f)), this.cityButtons[this.cityButtons.Count - 1].LocalToGlobal(new Vector2(0f, 0f)));
			this.scrollPanel.SetNumSnapPoints(this.cityButtons.Count);
		}
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			this.cityButtons[i].IsEnabled = true;
			this.cityButtons[i].HandleTransitionedIn();
		}
		base.LocalFrame.IsLocked = false;
		this.alternateCityButton.IsLocked = false;
		this.lockFocusToSelection = false;
	}

	// Token: 0x06001C20 RID: 7200 RVA: 0x000C3488 File Offset: 0x000C1688
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			this.cityButtons[i].IsEnabled = false;
			this.cityButtons[i].HandleTransitionOut();
		}
		base.LocalFrame.IsLocked = true;
		this.alternateCityButton.IsLocked = true;
		this.lockFocusToSelection = true;
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x000C34F4 File Offset: 0x000C16F4
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x000C3504 File Offset: 0x000C1704
	public override void HandleProfileChanged()
	{
		this.UpdateCityStatistics();
		this.UpdateInfoPanel();
		this.UpdatePlayButtons(Profile.Instance.GameMode);
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			this.cityButtons[i].HandleProfileChanged();
		}
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x000C3554 File Offset: 0x000C1754
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		this.scoreLabel.HandleLocaleChanged(newLocale);
		Vector2 vector = ((LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT) ? UgcCityScreen.UgcButtonPositionRight : UgcCityScreen.UgcButtonPosition);
		IconCircleButton iconCircleButton = this.uploadButton;
		if (iconCircleButton != null)
		{
			iconCircleButton.SetPosition(vector);
		}
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.SetPosition(this.LeaderboardButtonPosition);
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.SetPosition(this.AchievementButtonPosition);
		}
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			this.cityButtons[i].HandleLocaleChanged(newLocale);
		}
		this.UpdateStatisticsLabels();
		this.UpdateCityStatistics();
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x000C3612 File Offset: 0x000C1812
	public void HandleGameModeChanged(GameMode newGameMode)
	{
		this.UpdateCityStatistics();
		this.UpdateStatisticsLabels();
		this.UpdatePlayButtons(newGameMode);
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x000C3627 File Offset: 0x000C1827
	public override void HandleApplicationLostFocus()
	{
		this.scrollPanel.CancelPress();
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x000C3634 File Offset: 0x000C1834
	private void UpdateInfoPanel()
	{
		if (this.selection != null && this.selection.City != null && this.selection.City.IsUnlocked(Profile.Instance.GameMode))
		{
			if (this.infoPanel.alpha == 0)
			{
				this.UpdateCityStatistics();
			}
			if (this.selection.DockProgress > 0f)
			{
				int num = (int)(this.selection.DockProgress * 255f);
				this.scoreLabel.Opacity = num;
				this.scoreValue.Opacity = num;
				this.infoPanel.alpha = num;
			}
			else
			{
				this.infoPanel.alpha = 0;
			}
		}
		else
		{
			this.infoPanel.alpha = 0;
			this.leaderboardButton.IsEnabled = false;
		}
		this.achievementButton.IsEnabled = this.DoesCityHaveAchievements;
		this.achievementButton.isVisible = this.DoesCityHaveAchievements;
		bool flag = this.selection != null && this.selection.City != null && !this.selection.City.FromSteam && Platform.Instance.CanUploadUgc;
		this.uploadButton.IsEnabled = flag;
		this.uploadButton.isVisible = flag;
		this.leaderboardButton.SetPosition(this.LeaderboardButtonPosition);
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x000C3790 File Offset: 0x000C1990
	private void UpdatePlayButtons(GameMode newGameMode)
	{
		this.playButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, true);
		if (this.modeButton != null)
		{
			this.modeButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, true);
		}
		if (this.selection != null)
		{
			this.playButton.IsEnabled = this.selection.City != null && !this.selection.City.IsDisabled && this.selection.City.IsUnlocked(newGameMode);
			if (this.selection.City != null)
			{
				Profile.Instance.GetCityProfile(this.selection.City.Id).SetNewlyUnlocked(Profile.Instance.GameMode, false);
			}
		}
		if (this.cityScreenButton != null)
		{
			this.cityScreenButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, true);
		}
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x000B3088 File Offset: 0x000B1288
	private Vector2 LocalToButtonPosition(Vector2 localPosition)
	{
		return (localPosition - base.Position).GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x000C3872 File Offset: 0x000C1A72
	private Vector2 ButtonPositionToLocal(Vector2 buttonPosition)
	{
		return (buttonPosition * base.Scale).GetRotatedVector(base.Rotation * -1f) + this.origin;
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x000C389C File Offset: 0x000C1A9C
	private void RepositionPanels()
	{
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
		Vector2 vector2 = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, Futile.screen.halfHeight - this.ugcPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN) - Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.ugcPanel.SetPosition(vector2);
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000C39E0 File Offset: 0x000C1BE0
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.highlightRectangle.color = global::UI.Constants.LIGHT_BEIGE.GetColor(this.theme);
		this.scoreLabel.HandleThemeChanged(theme);
		this.scoreValue.HandleThemeChanged(theme);
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.HandleThemeChanged(theme);
			this.leaderboardButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.HandleThemeChanged(theme);
			this.achievementButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		if (this.uploadButton != null)
		{
			this.uploadButton.HandleThemeChanged(theme);
			this.uploadButton.Color = global::UI.Constants.UGC_LOCAL_RED.GetColor(this.theme);
		}
		if (this.openFolderButton != null)
		{
			this.openFolderButton.HandleThemeChanged(theme);
			this.openFolderButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		if (this.steamButton != null)
		{
			this.steamButton.HandleThemeChanged(theme);
			this.steamButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		this.HandleGameModeChanged(Profile.Instance.GameMode);
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000B32D1 File Offset: 0x000B14D1
	protected void AddCityDetailsPanel(Panel cityDetailsPanel)
	{
		cityDetailsPanel.Build(0f, 0f);
		base.LocalFrame.AddPanel(cityDetailsPanel, new Vector2(-40f, -45f));
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000C3B24 File Offset: 0x000C1D24
	private void UpdateStatisticsLabels()
	{
		if (Profile.Instance.GameMode == GameMode.SANDBOX)
		{
			this.scoreLabel.isVisible = false;
			return;
		}
		this.scoreLabel.isVisible = true;
		if (this.achievementButton != null)
		{
			this.achievementButton.isVisible = this.DoesCityHaveAchievements;
		}
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		FFont ffont = UgcCityScreen.StatisticsLabelFontRegular.GetFFont(currentLocale);
		FFont ffont2 = UgcCityScreen.StatisticsValueFontRegular.GetFFont(currentLocale);
		float num = Mathf.Max(ffont.GetQuadInfoForText(currentLocale.GetString(StringId.BEST_SCORE), ffont.textParams)[0].bounds.width + UgcCityScreen.StatisticsValueMargin, ffont2.GetQuadInfoForText(currentLocale.FormatNumber(9999), ffont2.textParams, TextDirection.LEFT_TO_RIGHT)[0].bounds.width);
		bool flag = currentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT;
		this.statisticsLabelFont = UgcCityScreen.StatisticsLabelFontRegular;
		this.statisticsValueFont = UgcCityScreen.StatisticsValueFontRegular;
		if (num > UgcCityScreen.StatisticsValueWidthThreshold)
		{
			this.statisticsLabelFont = UgcCityScreen.StatisticsLabelFontSmall;
			this.statisticsValueFont = UgcCityScreen.StatisticsValueFontSmall;
			if (flag)
			{
				this.scoreLabel.SetPosition(UgcCityScreen.ScoreLabelSmallPosition);
			}
			else
			{
				this.scoreLabel.SetPosition(UgcCityScreen.ScoreLabelSmallRightPosition);
			}
		}
		else if (flag)
		{
			this.scoreLabel.SetPosition(UgcCityScreen.ScoreLabelPosition);
		}
		else
		{
			this.scoreLabel.SetPosition(UgcCityScreen.ScoreLabelRightPosition);
		}
		FLabelAlignment flabelAlignment = (flag ? FLabelAlignment.Left : FLabelAlignment.Right);
		this.scoreLabel.alignment = flabelAlignment;
		this.scoreLabel.Font = this.statisticsLabelFont;
		this.scoreValue.alignment = flabelAlignment;
		this.scoreValue.SetPosition(this.GetScoreValuePosition());
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x000C3CF8 File Offset: 0x000C1EF8
	private void UpdateCityStatistics()
	{
		CityScreenButton cityScreenButton = this.selection;
		if (((cityScreenButton != null) ? cityScreenButton.City : null) != null)
		{
			if (Profile.Instance.GameMode == GameMode.SANDBOX)
			{
				this.scoreValue.isVisible = false;
				if (this.leaderboardButton != null)
				{
					this.leaderboardButton.isVisible = false;
				}
				return;
			}
			this.scoreValue.isVisible = true;
			if (this.achievementButton != null)
			{
				this.achievementButton.isVisible = this.DoesCityHaveAchievements;
			}
			CityStatistics statistics = Profile.Instance.GetCityProfile(this.selection.City.Id).GetStatistics(Profile.Instance.GameMode);
			this.scoreValue.Font = this.statisticsValueFont;
			if (Profile.Instance.GameMode == GameMode.ZEN)
			{
				this.scoreValue.SetText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, LocaleDatabase.Instance.CurrentLocale.FormatNumber(statistics.MaxAverageTrips)));
				if (this.leaderboardButton != null)
				{
					this.leaderboardButton.isVisible = false;
				}
			}
			else
			{
				this.scoreValue.SetText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, LocaleDatabase.Instance.CurrentLocale.FormatNumber(statistics.MaxTrips)));
				if (this.leaderboardButton != null)
				{
					this.leaderboardButton.isVisible = true;
					this.leaderboardButton.IsEnabled = this.selection.City.IsUnlocked(Profile.Instance.GameMode);
				}
			}
			if (this.selection.City.IsUgc && this.leaderboardButton != null && !this.selection.City.FromSteam)
			{
				if (this.selection.City.FromSteam)
				{
					this.leaderboardButton.isVisible = true;
					this.leaderboardButton.IsEnabled = true;
				}
				else
				{
					this.leaderboardButton.isVisible = false;
					this.leaderboardButton.IsEnabled = false;
				}
			}
		}
		this.leaderboardButton.SetPosition(this.LeaderboardButtonPosition);
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
	}

	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x06001C2F RID: 7215 RVA: 0x000C3EF8 File Offset: 0x000C20F8
	private bool DoesCityHaveAchievements
	{
		get
		{
			if (Profile.Instance.GameMode != GameMode.CLASSIC || this.selection == null || this.selection.City == null)
			{
				return false;
			}
			for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
			{
				AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
				if (this.selection.City.IsUgc)
				{
					if (achievementDefinition.CityId == this.selection.City.Id)
					{
						return true;
					}
				}
				else if (achievementDefinition.CityId == this.selection.City.Id || achievementDefinition.CityId == this.selection.City.BaseCityId)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000C3FBC File Offset: 0x000C21BC
	private bool FocusCity(CityScreenButton button, bool tween = true)
	{
		if (this.selection == button)
		{
			return false;
		}
		if (this.selection != null)
		{
			this.selection.IsFocus = false;
		}
		button.IsFocus = true;
		this.selection = button;
		this.playButton.IsEnabled = button.City != null && !button.City.IsDisabled && button.City.IsUnlocked(Profile.Instance.GameMode);
		this.alternateCityButton.IsEnabled = button.HasAlternate;
		return true;
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x000C4044 File Offset: 0x000C2244
	private void SelectCity(CityScreenButton button, bool tween = true)
	{
		int num = 0;
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			if (this.cityButtons[i] == button)
			{
				num = i;
				break;
			}
		}
		if (tween && this.scrollPanel.GetNumSnapPoints() > 0)
		{
			this.scrollPanel.ScrollToSnapPoint(num, 0.4f, false);
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
			return;
		}
		List<Vector2> ugcCityButtonLocations = base.Menu.City.GetUgcCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(ugcCityButtonLocations[num], UgcCityScreen.stationOffset);
		this.UpdatePosition(localPosition, 0f, true);
		this.UpdateCityStatistics();
		for (int j = 0; j < this.cityButtons.Count; j++)
		{
			if (j != num)
			{
				this.cityButtons[j].FocalDistance = 1000f;
				this.cityButtons[j].DockProgress = 0f;
			}
			else
			{
				this.cityButtons[j].FocalDistance = 0f;
				this.cityButtons[j].Dock(false);
			}
		}
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x000C4168 File Offset: 0x000C2368
	private void OnPlay(Button button, FTouch touch)
	{
		if (base.Menu.IsTweening)
		{
			return;
		}
		this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		if (this.selection != null && !this.selection.City.IsDisabled && this.selection.City.IsUnlocked(Profile.Instance.GameMode))
		{
			if (Main.Instance.SubscriptionPlatform.IsCityLocked(this.selection.City, Profile.Instance.GameMode))
			{
				Main.Instance.SubscriptionPlatform.ShowRoadblock(new SubscriptionPlatform.RoadblockSubscriptionHandler(this.Play));
				return;
			}
			this.Play();
		}
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x000C4214 File Offset: 0x000C2414
	private void Play()
	{
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			this.cityButtons[i].WasFocus = false;
			this.cityButtons[i].IsEnabled = false;
		}
		base.Menu.StartGame(new Game(Profile.Instance.GameMode, null, new City(this.selection.City, null, 0, false, true), null, false));
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x000B3A3F File Offset: 0x000B1C3F
	private void OnMode(Button button, FTouch touch)
	{
		base.Menu.Option = MenuOption.Mode;
	}

	// Token: 0x06001C35 RID: 7221 RVA: 0x000C42D4 File Offset: 0x000C24D4
	private void OnCityScreen(Button button, FTouch touch)
	{
		base.Menu.Option = MenuOption.City;
		MenuScreen screen = base.Menu.GetScreen(MenuOption.Mode);
		if (screen != null)
		{
			((ModeScreen)screen).ResetModeLine();
		}
	}

	// Token: 0x06001C36 RID: 7222 RVA: 0x000C4308 File Offset: 0x000C2508
	private void OnModFolder(Button button, FTouch touch)
	{
		string text = Path.Combine(Application.persistentDataPath, "mod");
		try
		{
			if (!global::System.IO.Directory.Exists(text))
			{
				global::System.IO.Directory.CreateDirectory(text);
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("Could not create mod folder {0}!\n{1}", new object[] { text, ex });
			return;
		}
		text += Path.DirectorySeparatorChar.ToString();
		Process.Start(new ProcessStartInfo
		{
			FileName = text,
			UseShellExecute = true,
			Verb = "open"
		});
	}

	// Token: 0x06001C37 RID: 7223 RVA: 0x000C439C File Offset: 0x000C259C
	private void OnCity(Button button, FTouch touch)
	{
		CityButton cityButton = button as CityButton;
		if (cityButton == null)
		{
			return;
		}
		if (cityButton == this.selection && cityButton.IsDocked)
		{
			this.OnPlay(button, touch);
			return;
		}
		this.SelectCity(cityButton, true);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, button, null, -1f, GameScreen.None, false));
	}

	// Token: 0x06001C38 RID: 7224 RVA: 0x000C43F3 File Offset: 0x000C25F3
	private void OnUgcHelp(Button button, FTouch touch)
	{
		this.VisitUgcHelp();
	}

	// Token: 0x06001C39 RID: 7225 RVA: 0x000C43FB File Offset: 0x000C25FB
	private void VisitUgcHelp()
	{
		Application.OpenURL("steam://openurl/https://steamcommunity.com/app/287980/workshop/");
	}

	// Token: 0x06001C3A RID: 7226 RVA: 0x000C4408 File Offset: 0x000C2608
	private void OnAlternateCity(Button button, FTouch touch)
	{
		if (this.selection != null)
		{
			this.selection.SwitchCity();
			this.UpdateCityStatistics();
			this.UpdatePlayButtons(Profile.Instance.GameMode);
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(this.selection.IsAlternate ? UIEventType.CheckboxChecked : UIEventType.CheckboxUnchecked, button, null, -1f, GameScreen.None, false));
		}
	}

	// Token: 0x06001C3B RID: 7227 RVA: 0x000C4469 File Offset: 0x000C2669
	private void OnButtonOver(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = true;
	}

	// Token: 0x06001C3C RID: 7228 RVA: 0x000C4477 File Offset: 0x000C2677
	private void OnButtonOut(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = false;
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x000C4485 File Offset: 0x000C2685
	private void OnLeaderboard(Button button, FTouch touch)
	{
		if (this.selection == null)
		{
			return;
		}
		base.Menu.LeaderboardScreen.City = this.selection.City;
		base.Menu.Option = MenuOption.Leaderboard;
	}

	// Token: 0x06001C3E RID: 7230 RVA: 0x000C44B8 File Offset: 0x000C26B8
	private void OnAchievement(Button button, FTouch touch)
	{
		Profile.Instance.SetTipRequired(AchievementModeIconTip.Type, false);
		this.achievementButtonBounceTimer = -1f;
		MenuScreen screen = base.Menu.GetScreen(MenuOption.Achievement);
		if (this.selection == null || screen == null || !(screen is AchievementScreen))
		{
			return;
		}
		((AchievementScreen)screen).City = this.selection.City;
		base.Menu.Option = MenuOption.Achievement;
	}

	// Token: 0x06001C3F RID: 7231 RVA: 0x000C4528 File Offset: 0x000C2728
	private void OnVisitUgc(Button button, FTouch touch)
	{
		if (this.selection != null && this.selection.City != null && this.selection.City.FromSteam)
		{
			Platform.Instance.VisitUgc(this.selection.City);
			return;
		}
		this.VisitUgcHelp();
	}

	// Token: 0x06001C40 RID: 7232 RVA: 0x000C4578 File Offset: 0x000C2778
	private void OnUploadUgc(Button button, FTouch touch)
	{
		CityScreenButton cityScreenButton = this.selection;
		if (((cityScreenButton != null) ? cityScreenButton.City : null) != null)
		{
			Platform.Instance.UploadUgc(this.selection.City);
		}
	}

	// Token: 0x0400138F RID: 5007
	private Station hostStation;

	// Token: 0x04001390 RID: 5008
	private Vector2 origin;

	// Token: 0x04001391 RID: 5009
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x04001392 RID: 5010
	private Panel cityPanel;

	// Token: 0x04001393 RID: 5011
	private DogEarButton alternateCityButton;

	// Token: 0x04001394 RID: 5012
	private FInstancedGeoSprite localCityStripe;

	// Token: 0x04001395 RID: 5013
	private LabelButton playButton;

	// Token: 0x04001396 RID: 5014
	private LabelButton modeButton;

	// Token: 0x04001397 RID: 5015
	private LabelButton cityScreenButton;

	// Token: 0x04001398 RID: 5016
	private List<CityScreenButton> cityButtons = new List<CityScreenButton>();

	// Token: 0x04001399 RID: 5017
	private CityScreenButton selection;

	// Token: 0x0400139A RID: 5018
	private bool lockFocusToSelection;

	// Token: 0x0400139B RID: 5019
	private FContainer infoPanel;

	// Token: 0x0400139C RID: 5020
	private Label scoreLabel;

	// Token: 0x0400139D RID: 5021
	private Label scoreValue;

	// Token: 0x0400139E RID: 5022
	private IconCircleButton leaderboardButton;

	// Token: 0x0400139F RID: 5023
	private IconCircleButton achievementButton;

	// Token: 0x040013A0 RID: 5024
	private IconCircleButton uploadButton;

	// Token: 0x040013A1 RID: 5025
	private Panel playPanel;

	// Token: 0x040013A2 RID: 5026
	private Panel ugcPanel;

	// Token: 0x040013A3 RID: 5027
	private ScrollPanel scrollPanel;

	// Token: 0x040013A4 RID: 5028
	private ButtonContext bottomLeftContext;

	// Token: 0x040013A5 RID: 5029
	private IconCircleButton openFolderButton;

	// Token: 0x040013A6 RID: 5030
	private IconCircleButton steamButton;

	// Token: 0x040013A7 RID: 5031
	private const int ACHIEVEMENT_BUTTON_BOUNCE_DELAY = 3;

	// Token: 0x040013A8 RID: 5032
	private float achievementButtonBounceTimer = -1f;

	// Token: 0x040013A9 RID: 5033
	private CircadianColor textColor;

	// Token: 0x040013AA RID: 5034
	private CircadianColor backgroundColor;

	// Token: 0x040013AB RID: 5035
	private CircadianColor iconColor;

	// Token: 0x040013AC RID: 5036
	private FInstancedGeoSprite highlightRectangle;

	// Token: 0x040013AD RID: 5037
	private global::Font statisticsLabelFont;

	// Token: 0x040013AE RID: 5038
	private global::Font statisticsValueFont;

	// Token: 0x040013AF RID: 5039
	protected static float CITY_TWEEN_DURATION = 0.6f;

	// Token: 0x040013B0 RID: 5040
	protected static GoEaseType CITY_TWEEN_EASE_TYPE = GoEaseType.QuadOut;

	// Token: 0x040013B1 RID: 5041
	private static DeviceVariable<Vector2> stationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(109f, -148f),
		new Vector2(109f, -181f)
	});

	// Token: 0x040013B2 RID: 5042
	private static Vector2 stationScrollOffset = new Vector2(0f, 0f);

	// Token: 0x040013B3 RID: 5043
	public static DeviceVariable<Vector2> HighlightDimensions = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(118f, 275f),
		new Vector2(140f, 318f)
	});

	// Token: 0x040013B4 RID: 5044
	private static DeviceVariable<Vector2> HighlightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 4f)
	});

	// Token: 0x040013B5 RID: 5045
	private static DeviceVariable<Vector2> InfoPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-102f, -215f),
		new Vector2(-118f, -245f)
	});

	// Token: 0x040013B6 RID: 5046
	private static DeviceVariable<global::Font> StatisticsLabelFontRegular = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica22
	});

	// Token: 0x040013B7 RID: 5047
	private static DeviceVariable<global::Font> StatisticsValueFontRegular = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18Bold,
		FontDatabase.Helvetica22
	});

	// Token: 0x040013B8 RID: 5048
	private static DeviceVariable<global::Font> StatisticsLabelFontSmall = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15,
		FontDatabase.Helvetica14
	});

	// Token: 0x040013B9 RID: 5049
	private static DeviceVariable<global::Font> StatisticsValueFontSmall = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15Bold,
		FontDatabase.Helvetica14
	});

	// Token: 0x040013BA RID: 5050
	private static DeviceVariable<float> StatisticsValueWidthThreshold = new DeviceVariable<float>(new float[] { 67.5f, 80f });

	// Token: 0x040013BB RID: 5051
	private static DeviceVariable<float> StatisticsValueMargin = new DeviceVariable<float>(new float[] { 5f, 9f });

	// Token: 0x040013BC RID: 5052
	private static Vector2 ScoreLabelPosition = new Vector2(0f, 0f);

	// Token: 0x040013BD RID: 5053
	private static DeviceVariable<Vector2> ScoreLabelSmallPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, -5f)
	});

	// Token: 0x040013BE RID: 5054
	private static DeviceVariable<Vector2> ScoreLabelRightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(204f, 0f),
		new Vector2(233f, 0f)
	});

	// Token: 0x040013BF RID: 5055
	private static DeviceVariable<Vector2> ScoreLabelSmallRightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(204f, 0f),
		new Vector2(233f, -5f)
	});

	// Token: 0x040013C0 RID: 5056
	private static float LocalCityStripeHeight = 6f;

	// Token: 0x040013C1 RID: 5057
	private static DeviceVariable<float> LeaderboardButtonScale = new DeviceVariable<float>(new float[] { 1.2f, 1.8f });

	// Token: 0x040013C2 RID: 5058
	private static DeviceVariable<Vector2> UgcButtonPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(175f, -10f),
		new Vector2(203f, -8f)
	});

	// Token: 0x040013C3 RID: 5059
	private static DeviceVariable<Vector2> AchievementButtonOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(55f, 0f),
		new Vector2(80f, 0f)
	});

	// Token: 0x040013C4 RID: 5060
	private static DeviceVariable<Vector2> UgcButtonPositionRight = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(30f, -10f),
		new Vector2(38f, -8f)
	});
}

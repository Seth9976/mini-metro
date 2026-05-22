using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x0200025E RID: 606
public class CityScreen : MenuScreen, ILocalized, IGameModeListener
{
	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x06001A72 RID: 6770 RVA: 0x000B1828 File Offset: 0x000AFA28
	private Vector2 AchievementButtonPosition
	{
		get
		{
			if (this.leaderboardButton.container != null)
			{
				Vector2 vector = CityScreen.AchievementButtonOffset;
				vector *= (float)((LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT) ? (-1) : 1);
				return this.leaderboardButton.GetPosition() - vector;
			}
			return this.leaderboardButton.GetPosition();
		}
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x000B1888 File Offset: 0x000AFA88
	public CityScreen(Menu menu)
		: base(menu)
	{
		this.textColor = new CircadianColor(global::UI.Constants.BLACK.DayColor, global::UI.Constants.BLACK.NightColor);
		this.backgroundColor = new CircadianColor(global::UI.Constants.CITY_BACKGROUND.DayColor, global::UI.Constants.CITY_BACKGROUND.NightColor);
		this.iconColor = new CircadianColor(global::UI.Constants.WHITE.DayColor, global::UI.Constants.WHITE.NightColor);
		base.Scale = 0.65f;
		base.Rotation = 45f;
		base.SetBackOption(MenuOption.Home, CardinalDirection.WEST, KeyCode.Escape);
		this.hostStation = base.Menu.City.GetHostStation(MenuOption.City);
		this.highlightRectangle = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 1, FInstancedGeoShader.Standard);
		this.highlightRectangle.color = global::UI.Constants.CITY_BACKGROUND;
		this.highlightRectangle.scaleX = CityScreen.HighlightDimensions.x;
		this.highlightRectangle.scaleY = CityScreen.HighlightDimensions.y;
		this.highlightRectangle.x = CityScreen.HighlightPosition.x;
		this.highlightRectangle.y = CityScreen.HighlightPosition.y;
		base.LocalFrame.AddChild(this.highlightRectangle);
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		this.infoPanel = new FContainer();
		this.infoPanel.SetPosition(CityScreen.InfoPanelPosition);
		this.statisticsLabelFont = CityScreen.StatisticsLabelFontRegular;
		this.statisticsValueFont = CityScreen.StatisticsValueFontRegular;
		this.scoreLabel = new Label(this.theme, StringId.BEST_SCORE, this.statisticsLabelFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.scoreLabel.BackgroundColor = this.backgroundColor;
		this.scoreLabel.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.scoreLabel.SetPosition(flag ? CityScreen.ScoreLabelRightPosition : CityScreen.ScoreLabelPosition);
		this.infoPanel.AddChild(this.scoreLabel);
		this.scoreValue = new Label(this.theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), this.statisticsValueFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.scoreValue.BackgroundColor = this.backgroundColor;
		this.scoreValue.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.scoreValue.SetPosition(this.GetScoreValuePosition());
		this.infoPanel.AddChild(this.scoreValue);
		this.UpdateStatisticsLabels();
		this.leaderboardButton = new IconCircleButton(this.theme, Icon.Type.LEADERBOARD, this.iconColor, this.buttonContext, true, 1, 1f, 2.2f);
		this.leaderboardButton.ShortcutKey = KeyCode.UpArrow;
		this.leaderboardButton.SetPosition(flag ? CityScreen.LeaderboardButtonPositionRight : CityScreen.LeaderboardButtonPosition);
		this.leaderboardButton.scale = CityScreen.LeaderboardButtonScale;
		this.leaderboardButton.Color = global::UI.Constants.BLACK;
		this.leaderboardButton.SignalPress += this.OnLeaderboard;
		this.infoPanel.AddChild(this.leaderboardButton);
		this.achievementButton = new IconCircleButton(this.theme, Icon.Type.ACHIEVEMENT, this.iconColor, this.buttonContext, true, 1, 1f, 2.2f);
		this.achievementButton.ShortcutKey = KeyCode.A;
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
		this.achievementButton.scale = CityScreen.LeaderboardButtonScale;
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
		if (Platform.Instance.SupportsUgc())
		{
			this.ugcButton = this.ugcPanel.AddButton(StringId.UGC_TO_UGC_MENU, buttonFlags, new Icon(this.theme, CardinalDirection.NORTH, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnUgc), 1f, KeyCode.None, 1, true);
			this.ugcButton.SignalMouseIn += this.OnButtonOver;
			this.ugcButton.SignalMouseOut += this.OnButtonOut;
			this.ugcButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		}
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
		List<Vector2> cityButtonLocations = base.Menu.City.GetCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(cityButtonLocations[0], CityScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(cityButtonLocations[cityButtonLocations.Count - 1], CityScreen.stationOffset);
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
		base.SetPosition(this.hostStation, CityScreen.stationOffset);
		this.origin = base.Position;
		LocaleDatabase.Instance.AddLocalizedObject(this);
		Profile.Instance.AddGameModeListener(this);
		this.HandleGameModeChanged(Profile.Instance.GameMode);
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x000B20B8 File Offset: 0x000B02B8
	private Vector2 GetScoreValuePosition()
	{
		return this.scoreLabel.GetPosition() - new Vector2(0f, this.scoreLabel.textRect.height);
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x000B20F4 File Offset: 0x000B02F4
	private ButtonFlags GetButtonFlags(ButtonFlags defaultFlags)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			return ButtonFlags.SMALL;
		}
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.playPanel.GetButtonFont(defaultFlags);
		float num = Mathf.Max(currentLocale.GetString(StringId.PLAY).GetWidth(buttonFont), currentLocale.GetString(StringId.MODE).GetWidth(buttonFont));
		float num2 = Futile.screen.halfWidth / Main.Instance.AspectScale - CityScreen.HighlightDimensions.x / Main.Instance.AspectScale;
		if (num <= num2 * 0.5f)
		{
			return defaultFlags;
		}
		return ButtonFlags.SMALL;
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x000B21A0 File Offset: 0x000B03A0
	private void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		base.Menu.SetLocalPosition(position, false);
		if (overThreshold)
		{
			base.GlobalFrame.CancelButtonTouches();
			base.LocalFrame.CancelButtonTouches();
		}
		float num = 0f;
		CityButton cityButton = null;
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			float num2 = Math.Abs(base.GetLocalPosition(this.ButtonPositionToLocal(this.cityButtons[i].GetPosition()), CityScreen.stationScrollOffset).x - position.x);
			if (cityButton == null || num2 < num)
			{
				cityButton = this.cityButtons[i];
				num = num2;
			}
		}
		if (cityButton != null)
		{
			this.FocusCity(cityButton, true);
		}
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x000B2247 File Offset: 0x000B0447
	private void OnDock(int city)
	{
		this.cityButtons[city].Dock(true);
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x000B225C File Offset: 0x000B045C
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

	// Token: 0x06001A79 RID: 6777 RVA: 0x000B22B4 File Offset: 0x000B04B4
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

	// Token: 0x06001A7A RID: 6778 RVA: 0x000B2330 File Offset: 0x000B0530
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		this.elapsedTime += time.Delta;
		this.buttonContext.Update();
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
		this.UpdateInfoPanel();
		if (this.cityButtons.Count <= 0)
		{
			return;
		}
		CityButton cityButton = null;
		float num = -1f;
		Vector2 vector = this.origin - this.ButtonPositionToLocal(this.cityButtons[0].GetPosition());
		for (int i = 0; i < this.cityButtons.Count; i++)
		{
			CityButton cityButton2 = this.cityButtons[i];
			Vector2 vector2 = this.ButtonPositionToLocal(cityButton2.GetPosition());
			float num2 = 1000f;
			if (this.scrollPanel.TargetSnapPoint == -1 || this.scrollPanel.TargetSnapPoint == i || cityButton2.WasFocus)
			{
				num2 = (vector2 - base.Menu.City.Position + vector).magnitude;
			}
			if (this.lockFocusToSelection && this.selection == cityButton2)
			{
				num2 = 0f;
			}
			cityButton2.FocalDistance = num2;
			if (cityButton == null || num > num2)
			{
				cityButton = cityButton2;
				num = num2;
			}
		}
		float num3 = 0f;
		float num4 = 0f;
		if (cityButton != null)
		{
			if (cityButton.IsAlternate)
			{
				num4 = cityButton.AlphaScale;
			}
			if (cityButton.HasAlternate)
			{
				num3 = cityButton.AlphaScale;
			}
		}
		CircadianColor.LerpInto(this.textColor, global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4);
		CircadianColor.LerpInto(this.backgroundColor, global::UI.Constants.CITY_BACKGROUND, global::UI.Constants.ALTERNATE_CITY_BACKGROUND, num4);
		CircadianColor.LerpInto(this.iconColor, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4);
		this.alternateCityButton.Size = num3 * 30f;
		this.alternateCityButton.AlternateColorT = num4;
		this.highlightRectangle.color = this.backgroundColor;
		this.leaderboardButton.SetColor(Color32.Lerp(global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4), false);
		this.leaderboardButton.UpdateIconColor();
		this.achievementButton.SetColor(Color32.Lerp(global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4), false);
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
		if (!base.Menu.City.HasGame)
		{
			ChallengeDatabase.ChallengeDefinition activeChallenge = Main.Instance.DeepLink.activeChallenge;
			if (activeChallenge != null && this.elapsedTime > 1.5f)
			{
				Main.Instance.DeepLink.ConsumeChallenge();
				Game game = new Game(activeChallenge.GameMode, null, new City(activeChallenge.City, null, 0, false, true), null, false);
				base.Menu.StartGame(game);
			}
		}
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x000B2726 File Offset: 0x000B0926
	public override void FixedUpdate(TimeInterval time)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x06001A7C RID: 6780 RVA: 0x000B273C File Offset: 0x000B093C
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

	// Token: 0x06001A7D RID: 6781 RVA: 0x000B27C4 File Offset: 0x000B09C4
	public void SelectChallenge(CityDefinition cityDefinition, GameMode gameMode)
	{
		this.SelectCity(cityDefinition, false);
		Profile.Instance.GameMode = gameMode;
		this.elapsedTime = 0f;
		base.GlobalFrame.IsLocked = true;
		base.LocalFrame.IsLocked = true;
		this.alternateCityButton.IsLocked = true;
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsLocked = true;
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.IsLocked = true;
		}
		this.backPanel.IsLocked = true;
		this.backPanel.isVisible = false;
		this.playPanel.isVisible = false;
		this.frame.IsLocked = true;
		this.globalFrame.IsLocked = true;
	}

	// Token: 0x06001A7E RID: 6782 RVA: 0x000B2878 File Offset: 0x000B0A78
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		if (this.cityPanel == null)
		{
			CityDatabase instance = CityDatabase.Instance;
			List<Vector2> cityButtonLocations = base.Menu.City.GetCityButtonLocations();
			this.cityPanel = new Panel(this.theme, -1f, false, this.buttonContext);
			for (int i = 0; i < instance.Count; i++)
			{
				CityDefinition cityDefinition = instance[i];
				if (!cityDefinition.IsDisabled)
				{
					CityButton cityButton = this.cityPanel.AddCityButton(cityDefinition, new Button.TouchEventDelegate(this.OnCity));
					cityButton.SetPosition(this.LocalToButtonPosition(cityButtonLocations[i]));
					cityButton.IsEnabled = false;
					this.cityButtons.Add(cityButton);
				}
			}
			this.cityPanel.Build(0f, 0f);
			base.GlobalFrame.AddPanel(this.cityPanel, Vector2.zero);
			this.alternateCityButton = new DogEarButton(this.cityPanel.ButtonContext);
			this.alternateCityButton.SetPosition(CityScreen.HighlightPosition + CityScreen.HighlightDimensions + new Vector2(0.5f, 1f));
			this.alternateCityButton.SignalMouseIn += this.OnButtonOver;
			this.alternateCityButton.SignalMouseOut += this.OnButtonOut;
			this.alternateCityButton.SignalRelease += this.OnAlternateCity;
			this.alternateCityButton.IsLocked = true;
			base.LocalFrame.AddChild(this.alternateCityButton);
		}
		else
		{
			for (int j = 0; j < this.cityButtons.Count; j++)
			{
				this.cityButtons[j].HandleTransitionIn(Profile.Instance.GameMode);
			}
		}
		base.LocalFrame.IsLocked = true;
		this.backPanel.IsLocked = true;
		base.HandleTransitionIn(previousScreen);
		this.UpdatePlayButtons(Profile.Instance.GameMode);
		bool flag = false;
		for (int k = 0; k < 4; k++)
		{
			if (Main.IsModeSupported((GameMode)k) && Profile.Instance.GameMode != (GameMode)k)
			{
				for (int l = 0; l < CityDatabase.Instance.Count; l++)
				{
					CityDefinition cityDefinition2 = CityDatabase.Instance[l];
					if (Profile.Instance.GetCityProfile(cityDefinition2.Id).IsNewlyUnlocked((GameMode)k))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		if (this.modeButton != null)
		{
			this.modeButton.IsNewIndicatorVisible = flag;
		}
		if (!Main.IsExpo && ((Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotSupported && Platform.Instance.HasPersistentLeaderboard) || Platform.Instance.HasHistogram))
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
		if (this.selection != null)
		{
			CityStatistics statistics = Profile.Instance.GetCityProfile(this.selection.City.Id).GetStatistics(Profile.Instance.GameMode);
			this.scoreValue.SetText(LocaleDatabase.Instance.CurrentLocale.FormatNumber((Profile.Instance.GameMode == GameMode.ZEN) ? statistics.MaxAverageTrips : statistics.MaxTrips), TextDirection.LEFT_TO_RIGHT);
		}
		this.lockFocusToSelection = true;
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
		this.ShowUGCButton();
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x000B2BF0 File Offset: 0x000B0DF0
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
		this.backPanel.IsLocked = false;
		this.alternateCityButton.IsLocked = false;
		this.lockFocusToSelection = false;
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsLocked = false;
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.IsLocked = false;
		}
		ChallengeDatabase.ChallengeDefinition activeChallenge = Main.Instance.DeepLink.activeChallenge;
		if (activeChallenge != null)
		{
			this.SelectChallenge(activeChallenge.City, activeChallenge.GameMode);
		}
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x000B2D24 File Offset: 0x000B0F24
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
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsLocked = true;
		}
		if (this.achievementButton != null)
		{
			this.achievementButton.IsLocked = true;
		}
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x000B2DB8 File Offset: 0x000B0FB8
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x000B2DC8 File Offset: 0x000B0FC8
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

	// Token: 0x06001A83 RID: 6787 RVA: 0x000B2E18 File Offset: 0x000B1018
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		this.scoreLabel.HandleLocaleChanged(newLocale);
		if (this.leaderboardButton != null)
		{
			bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
			this.leaderboardButton.SetPosition(flag ? CityScreen.LeaderboardButtonPositionRight : CityScreen.LeaderboardButtonPosition);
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

	// Token: 0x06001A84 RID: 6788 RVA: 0x000B2EBF File Offset: 0x000B10BF
	public void HandleGameModeChanged(GameMode newGameMode)
	{
		this.UpdateCityStatistics();
		this.UpdateStatisticsLabels();
		this.UpdatePlayButtons(newGameMode);
	}

	// Token: 0x06001A85 RID: 6789 RVA: 0x000B2ED4 File Offset: 0x000B10D4
	public override void HandleApplicationLostFocus()
	{
		this.scrollPanel.CancelPress();
	}

	// Token: 0x06001A86 RID: 6790 RVA: 0x000B2EE4 File Offset: 0x000B10E4
	private void UpdateInfoPanel()
	{
		if (this.selection != null && this.selection.City.IsUnlocked(Profile.Instance.GameMode))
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
	}

	// Token: 0x06001A87 RID: 6791 RVA: 0x000B2FC0 File Offset: 0x000B11C0
	private void UpdatePlayButtons(GameMode newGameMode)
	{
		this.playButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, false);
		if (this.modeButton != null)
		{
			this.modeButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, false);
		}
		if (this.selection != null)
		{
			this.playButton.IsEnabled = !this.selection.City.IsDisabled && this.selection.City.IsUnlocked(newGameMode);
			Profile.Instance.GetCityProfile(this.selection.City.Id).SetNewlyUnlocked(Profile.Instance.GameMode, false);
		}
		if (this.ugcButton != null)
		{
			this.ugcButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, false);
		}
	}

	// Token: 0x06001A88 RID: 6792 RVA: 0x000B3088 File Offset: 0x000B1288
	private Vector2 LocalToButtonPosition(Vector2 localPosition)
	{
		return (localPosition - base.Position).GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001A89 RID: 6793 RVA: 0x000B30AC File Offset: 0x000B12AC
	private Vector2 ButtonPositionToLocal(Vector2 buttonPosition)
	{
		return (buttonPosition * base.Scale).GetRotatedVector(base.Rotation * -1f) + this.origin;
	}

	// Token: 0x06001A8A RID: 6794 RVA: 0x000B30D8 File Offset: 0x000B12D8
	private void RepositionPanels()
	{
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
		Vector2 vector2 = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, Futile.screen.halfHeight - this.ugcPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN) - Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.ugcPanel.SetPosition(vector2);
	}

	// Token: 0x06001A8B RID: 6795 RVA: 0x000B321C File Offset: 0x000B141C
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
		this.HandleGameModeChanged(Profile.Instance.GameMode);
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x000B32D1 File Offset: 0x000B14D1
	protected void AddCityDetailsPanel(Panel cityDetailsPanel)
	{
		cityDetailsPanel.Build(0f, 0f);
		base.LocalFrame.AddPanel(cityDetailsPanel, new Vector2(-40f, -45f));
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x000B3300 File Offset: 0x000B1500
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
		FFont ffont = CityScreen.StatisticsLabelFontRegular.GetFFont(currentLocale);
		FFont ffont2 = CityScreen.StatisticsValueFontRegular.GetFFont(currentLocale);
		float num = Mathf.Max(ffont.GetQuadInfoForText(currentLocale.GetString(StringId.BEST_SCORE), ffont.textParams)[0].bounds.width + CityScreen.StatisticsValueMargin, ffont2.GetQuadInfoForText(currentLocale.FormatNumber(9999), ffont2.textParams, TextDirection.LEFT_TO_RIGHT)[0].bounds.width);
		bool flag = currentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT;
		this.statisticsLabelFont = CityScreen.StatisticsLabelFontRegular;
		this.statisticsValueFont = CityScreen.StatisticsValueFontRegular;
		if (num > CityScreen.StatisticsValueWidthThreshold)
		{
			this.statisticsLabelFont = CityScreen.StatisticsLabelFontSmall;
			this.statisticsValueFont = CityScreen.StatisticsValueFontSmall;
			if (flag)
			{
				this.scoreLabel.SetPosition(CityScreen.ScoreLabelSmallPosition);
			}
			else
			{
				this.scoreLabel.SetPosition(CityScreen.ScoreLabelSmallRightPosition);
			}
		}
		else if (flag)
		{
			this.scoreLabel.SetPosition(CityScreen.ScoreLabelPosition);
		}
		else
		{
			this.scoreLabel.SetPosition(CityScreen.ScoreLabelRightPosition);
		}
		FLabelAlignment flabelAlignment = (flag ? FLabelAlignment.Left : FLabelAlignment.Right);
		this.scoreLabel.alignment = flabelAlignment;
		this.scoreLabel.Font = this.statisticsLabelFont;
		this.scoreValue.alignment = flabelAlignment;
		this.scoreValue.SetPosition(this.GetScoreValuePosition());
	}

	// Token: 0x06001A8E RID: 6798 RVA: 0x000B34D4 File Offset: 0x000B16D4
	private void UpdateCityStatistics()
	{
		if (this.selection != null)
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
			if (this.selection.City.IsUgc && this.leaderboardButton != null)
			{
				this.leaderboardButton.isVisible = false;
				this.leaderboardButton.IsEnabled = false;
			}
		}
		this.achievementButton.SetPosition(this.AchievementButtonPosition);
	}

	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x06001A8F RID: 6799 RVA: 0x000B3678 File Offset: 0x000B1878
	private bool DoesCityHaveAchievements
	{
		get
		{
			if (this.selection != null && this.selection.City != null && this.selection.City.IsUgc)
			{
				return false;
			}
			if (Profile.Instance.GameMode != GameMode.CLASSIC || this.selection == null)
			{
				return false;
			}
			for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
			{
				AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
				if (achievementDefinition.CityId == this.selection.City.Id || achievementDefinition.CityId == this.selection.City.BaseCityId)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06001A90 RID: 6800 RVA: 0x000B3724 File Offset: 0x000B1924
	private bool FocusCity(CityButton button, bool tween = true)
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
		this.playButton.IsEnabled = !button.City.IsDisabled && button.City.IsUnlocked(Profile.Instance.GameMode);
		this.alternateCityButton.IsEnabled = button.HasAlternate;
		return true;
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x000B37A0 File Offset: 0x000B19A0
	private void SelectCity(CityButton button, bool tween = true)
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
		this.scrollPanel.ScrollToSnapPoint(num, 0f, false);
		List<Vector2> cityButtonLocations = base.Menu.City.GetCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(cityButtonLocations[num], CityScreen.stationOffset);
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

	// Token: 0x06001A92 RID: 6802 RVA: 0x000B38D4 File Offset: 0x000B1AD4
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

	// Token: 0x06001A93 RID: 6803 RVA: 0x000B3980 File Offset: 0x000B1B80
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

	// Token: 0x06001A94 RID: 6804 RVA: 0x000B3A3F File Offset: 0x000B1C3F
	private void OnMode(Button button, FTouch touch)
	{
		base.Menu.Option = MenuOption.Mode;
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x000B3A4D File Offset: 0x000B1C4D
	private void OnUgc(Button button, FTouch touch)
	{
		base.Menu.Option = MenuOption.UgcCity;
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x000B3A5C File Offset: 0x000B1C5C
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

	// Token: 0x06001A97 RID: 6807 RVA: 0x000B3AB4 File Offset: 0x000B1CB4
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

	// Token: 0x06001A98 RID: 6808 RVA: 0x000B3B15 File Offset: 0x000B1D15
	private void OnButtonOver(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = true;
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x000B3B23 File Offset: 0x000B1D23
	private void OnButtonOut(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = false;
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x000B3B31 File Offset: 0x000B1D31
	private void OnLeaderboard(Button button, FTouch touch)
	{
		if (this.selection == null)
		{
			return;
		}
		base.Menu.LeaderboardScreen.City = this.selection.City;
		base.Menu.Option = MenuOption.Leaderboard;
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x000B3B64 File Offset: 0x000B1D64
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

	// Token: 0x06001A9C RID: 6812 RVA: 0x000B3BD4 File Offset: 0x000B1DD4
	private void ShowUGCButton()
	{
		if (this.ugcButton != null)
		{
			if (Profile.Instance.IsSkippingTransitions)
			{
				this.ugcButton.alpha = 255;
				return;
			}
			Go.to(this.ugcButton, 0.4f, new GoTweenConfig().intProp("alpha", 255, false).setDelay(0.4f));
		}
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x000B3C38 File Offset: 0x000B1E38
	public void HideUGCButton()
	{
		if (this.ugcButton != null)
		{
			if (Profile.Instance.IsSkippingTransitions)
			{
				this.ugcButton.alpha = 0;
				return;
			}
			Go.to(this.ugcButton, 0.4f, new GoTweenConfig().intProp("alpha", 0, false).setDelay(0.4f));
		}
	}

	// Token: 0x04001209 RID: 4617
	private Station hostStation;

	// Token: 0x0400120A RID: 4618
	private Vector2 origin;

	// Token: 0x0400120B RID: 4619
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x0400120C RID: 4620
	private Panel cityPanel;

	// Token: 0x0400120D RID: 4621
	private DogEarButton alternateCityButton;

	// Token: 0x0400120E RID: 4622
	private LabelButton playButton;

	// Token: 0x0400120F RID: 4623
	private LabelButton modeButton;

	// Token: 0x04001210 RID: 4624
	private LabelButton ugcButton;

	// Token: 0x04001211 RID: 4625
	private List<CityButton> cityButtons = new List<CityButton>();

	// Token: 0x04001212 RID: 4626
	private CityButton selection;

	// Token: 0x04001213 RID: 4627
	private bool lockFocusToSelection;

	// Token: 0x04001214 RID: 4628
	private FContainer infoPanel;

	// Token: 0x04001215 RID: 4629
	private Label scoreLabel;

	// Token: 0x04001216 RID: 4630
	private Label scoreValue;

	// Token: 0x04001217 RID: 4631
	private IconCircleButton leaderboardButton;

	// Token: 0x04001218 RID: 4632
	private IconCircleButton achievementButton;

	// Token: 0x04001219 RID: 4633
	private Panel playPanel;

	// Token: 0x0400121A RID: 4634
	private Panel ugcPanel;

	// Token: 0x0400121B RID: 4635
	private ScrollPanel scrollPanel;

	// Token: 0x0400121C RID: 4636
	private const int ACHIEVEMENT_BUTTON_BOUNCE_DELAY = 3;

	// Token: 0x0400121D RID: 4637
	private float achievementButtonBounceTimer = -1f;

	// Token: 0x0400121E RID: 4638
	private CircadianColor textColor;

	// Token: 0x0400121F RID: 4639
	private CircadianColor backgroundColor;

	// Token: 0x04001220 RID: 4640
	private CircadianColor iconColor;

	// Token: 0x04001221 RID: 4641
	private FInstancedGeoSprite highlightRectangle;

	// Token: 0x04001222 RID: 4642
	private global::Font statisticsLabelFont;

	// Token: 0x04001223 RID: 4643
	private global::Font statisticsValueFont;

	// Token: 0x04001224 RID: 4644
	protected static float CITY_TWEEN_DURATION = 0.6f;

	// Token: 0x04001225 RID: 4645
	protected static GoEaseType CITY_TWEEN_EASE_TYPE = GoEaseType.QuadOut;

	// Token: 0x04001226 RID: 4646
	private static DeviceVariable<Vector2> stationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(109f, -148f),
		new Vector2(109f, -181f)
	});

	// Token: 0x04001227 RID: 4647
	private static Vector2 stationScrollOffset = new Vector2(0f, 0f);

	// Token: 0x04001228 RID: 4648
	private static DeviceVariable<Vector2> HighlightDimensions = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(118f, 275f),
		new Vector2(140f, 318f)
	});

	// Token: 0x04001229 RID: 4649
	private static DeviceVariable<Vector2> HighlightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 4f)
	});

	// Token: 0x0400122A RID: 4650
	private static DeviceVariable<Vector2> InfoPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-102f, -215f),
		new Vector2(-118f, -245f)
	});

	// Token: 0x0400122B RID: 4651
	private static DeviceVariable<global::Font> StatisticsLabelFontRegular = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica22
	});

	// Token: 0x0400122C RID: 4652
	private static DeviceVariable<global::Font> StatisticsValueFontRegular = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18Bold,
		FontDatabase.Helvetica22
	});

	// Token: 0x0400122D RID: 4653
	private static DeviceVariable<global::Font> StatisticsLabelFontSmall = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15,
		FontDatabase.Helvetica14
	});

	// Token: 0x0400122E RID: 4654
	private static DeviceVariable<global::Font> StatisticsValueFontSmall = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15Bold,
		FontDatabase.Helvetica14
	});

	// Token: 0x0400122F RID: 4655
	private static DeviceVariable<float> StatisticsValueWidthThreshold = new DeviceVariable<float>(new float[] { 67.5f, 80f });

	// Token: 0x04001230 RID: 4656
	private static DeviceVariable<float> StatisticsValueMargin = new DeviceVariable<float>(new float[] { 5f, 9f });

	// Token: 0x04001231 RID: 4657
	private static Vector2 ScoreLabelPosition = new Vector2(0f, 0f);

	// Token: 0x04001232 RID: 4658
	private static DeviceVariable<Vector2> ScoreLabelSmallPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, -5f)
	});

	// Token: 0x04001233 RID: 4659
	private static DeviceVariable<Vector2> ScoreLabelRightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(204f, 0f),
		new Vector2(233f, 0f)
	});

	// Token: 0x04001234 RID: 4660
	private static DeviceVariable<Vector2> ScoreLabelSmallRightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(204f, 0f),
		new Vector2(233f, -5f)
	});

	// Token: 0x04001235 RID: 4661
	private static DeviceVariable<float> LeaderboardButtonScale = new DeviceVariable<float>(new float[] { 1.2f, 1.8f });

	// Token: 0x04001236 RID: 4662
	private static DeviceVariable<Vector2> LeaderboardButtonPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(175f, -10f),
		new Vector2(203f, -8f)
	});

	// Token: 0x04001237 RID: 4663
	private static DeviceVariable<Vector2> AchievementButtonOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(55f, 0f),
		new Vector2(80f, 0f)
	});

	// Token: 0x04001238 RID: 4664
	private static DeviceVariable<Vector2> LeaderboardButtonPositionRight = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(30f, -10f),
		new Vector2(38f, -8f)
	});

	// Token: 0x04001239 RID: 4665
	private const float ChallengeCityDwellTime = 1.5f;

	// Token: 0x0400123A RID: 4666
	private float elapsedTime;

	// Token: 0x0400123B RID: 4667
	private const float UGCButtonFadeDuration = 0.4f;

	// Token: 0x0400123C RID: 4668
	private const float UGCButtonFadeDelay = 0.4f;
}

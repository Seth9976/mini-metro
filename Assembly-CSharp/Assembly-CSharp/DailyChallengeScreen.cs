using System;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000265 RID: 613
public class DailyChallengeScreen : MenuScreen
{
	// Token: 0x06001AC8 RID: 6856 RVA: 0x000B6804 File Offset: 0x000B4A04
	public DailyChallengeScreen(Menu menu, Vector2 homePosition, float homeScale)
		: base(menu)
	{
		base.SetBackOption(MenuOption.Home, CardinalDirection.WEST, KeyCode.Escape);
		this.playPanel = new Panel(this.theme, -1f, false, null);
		StringId stringId = StringId.DAILY_CHALLENGE_COMPETE;
		this.playButton = this.playPanel.AddButton(stringId, ButtonFlags.LARGE, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnPlay), 1f, KeyCode.Return, 1, true);
		this.playButton.BackgroundColor = global::UI.Constants.GREEN;
		this.playButton.AudioProfile = UIAudioProfile.StartGame;
		this.playButton.IsEnabled = false;
		this.playPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.playPanel);
		this.RepositionPanels();
		Panel panel = new Panel(base.Theme, -1f, false, null);
		panel.SetPosition(DailyChallengeScreen.InfoPanelPosition);
		panel.AddLabel(new Label(base.Theme, StringId.TODAY, DailyChallengeScreen.HeadingFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null)
		{
			alignment = FLabelAlignment.Center
		}, new Vector2(0f, 0f));
		panel.AddLabel(new Label(base.Theme, StringId.CITY, DailyChallengeScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null)
		{
			alignment = FLabelAlignment.Right
		}, DailyChallengeScreen.TitleBasePosition - Vector2.up * DailyChallengeScreen.LineHeight);
		this.cityLabel = new Label(base.Theme, StringId.NONE, DailyChallengeScreen.TextFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.cityLabel.alignment = FLabelAlignment.Left;
		panel.AddLabel(this.cityLabel, DailyChallengeScreen.LabelBasePosition - Vector2.up * DailyChallengeScreen.LineHeight);
		panel.AddLabel(new Label(base.Theme, StringId.MODE, DailyChallengeScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null)
		{
			alignment = FLabelAlignment.Right
		}, DailyChallengeScreen.TitleBasePosition - Vector2.up * DailyChallengeScreen.LineHeight * 2f);
		this.modeLabel = new Label(base.Theme, StringId.NONE, DailyChallengeScreen.TextFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.modeLabel.alignment = FLabelAlignment.Left;
		panel.AddLabel(this.modeLabel, DailyChallengeScreen.LabelBasePosition - Vector2.up * DailyChallengeScreen.LineHeight * 2f);
		panel.AddLabel(new Label(base.Theme, StringId.TIME_LEFT, DailyChallengeScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null)
		{
			alignment = FLabelAlignment.Right
		}, DailyChallengeScreen.TitleBasePosition - Vector2.up * DailyChallengeScreen.LineHeight * 3f);
		this.timeLeftLabel = new Label(base.Theme, StringId.NONE, DailyChallengeScreen.TextFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.timeLeftLabel.alignment = FLabelAlignment.Left;
		panel.AddLabel(this.timeLeftLabel, DailyChallengeScreen.LabelBasePosition - Vector2.up * DailyChallengeScreen.LineHeight * 3f);
		this.leaderboardButton = new IconCircleButton(this.theme, Icon.Type.LEADERBOARD, global::UI.Constants.WHITE, null, true, 1, 1f, 2.2f);
		this.leaderboardButton.ShortcutKey = KeyCode.UpArrow;
		this.leaderboardButton.scale = DailyChallengeScreen.LeaderboardButtonScale;
		this.leaderboardButton.Color = global::UI.Constants.BLACK;
		this.leaderboardButton.SignalPress += this.OnLeaderboard;
		panel.AddElement(this.leaderboardButton, DailyChallengeScreen.LeaderboardButtonPosition);
		this.unavailableMessage = new Label(base.Theme, Main.IsRetailDemo ? StringId.DEMO_DISABLED_FEATURE : StringId.DAILY_CHALLENGE_UNAVAILABLE, DailyChallengeScreen.MessageFont, global::UI.Constants.BLACK, TextJustification.Center, DailyChallengeScreen.MessageWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.unavailableMessage.isVisible = false;
		panel.AddLabel(this.unavailableMessage, DailyChallengeScreen.MessagePosition);
		this.updateMessage = new Label(base.Theme, StringId.DAILY_CHALLENGE_UNKNOWN_MAP, DailyChallengeScreen.MessageFont, global::UI.Constants.BLACK, TextJustification.Center, DailyChallengeScreen.MessageWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		this.updateMessage.isVisible = false;
		panel.AddLabel(this.updateMessage, DailyChallengeScreen.MessagePosition);
		base.LocalFrame.AddPanel(panel);
		base.Scale = homeScale;
		if (Main.IsMobile)
		{
			base.Position = homePosition + new Vector2(700f, 0f);
		}
		else
		{
			base.Position = new Vector2(1000f, -100f);
		}
		this.UpdateDailyChallengeState();
		DailyChallenge.Instance.SignalChange += this.OnDailyChallengeChange;
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x000B6DE2 File Offset: 0x000B4FE2
	public override void Release()
	{
		DailyChallenge.Instance.SignalChange -= this.OnDailyChallengeChange;
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x000B6DFC File Offset: 0x000B4FFC
	public override void Update(TimeInterval time)
	{
		if (this.loadingIndicator != null)
		{
			this.timeSinceLoad += time.Delta;
			this.UpdateLoadingIndicator();
		}
		this.timeSinceTimeLastRefresh += time.UnsyncedDelta;
		if (this.timeSinceTimeLastRefresh > 60f)
		{
			this.timeSinceTimeLastRefresh = 0f;
			this.UpdateTimeLeft();
		}
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x000B6E5C File Offset: 0x000B505C
	public void UpdateTimeLeft()
	{
		DailyChallenge instance = DailyChallenge.Instance;
		if (instance.State == DailyChallengeState.PollingWebsite || instance.SecondsLeft == -1)
		{
			this.timeLeftLabel.SetText("", LocaleDatabase.Instance.CurrentLocale.TextDirection);
			return;
		}
		int num = instance.SecondsLeft / 60;
		num = Mathf.Clamp(num, 1, 1440);
		this.timeLeftLabel.StringKey = LocaleDatabase.Instance.CurrentLocale.FormatMinutes(num);
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x000B6ED2 File Offset: 0x000B50D2
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.HandleThemeChanged(theme);
			this.leaderboardButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000B6F0A File Offset: 0x000B510A
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x000B6F18 File Offset: 0x000B5118
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		if (DailyChallenge.Instance.State == DailyChallengeState.Unavailable)
		{
			global::Metro.Debug.Log("DailyChallengeScreen: Loading challenge from DailyChallengeScreen.HandleTransitionIn().");
			DailyChallenge.Instance.LoadChallenge();
		}
		else if (DailyChallenge.Instance.State == DailyChallengeState.UnknownCity)
		{
			this.cityLabel.SetText(DailyChallenge.Instance.CityName);
		}
		this.UpdateLeaderboardButtonVisibility();
		if (this.leaderboardButton != null)
		{
			this.leaderboardButton.IsOver = false;
			this.leaderboardButton.HandleOverChanged(false);
			this.leaderboardButton.CancelAnimation();
		}
		this.UpdateTimeLeft();
		this.timeSinceTimeLastRefresh = 0f;
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x000B6FB4 File Offset: 0x000B51B4
	private void RepositionPanels()
	{
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x000B705D File Offset: 0x000B525D
	private void OnPlay(Button button, FTouch touch)
	{
		if (Main.Instance.SubscriptionPlatform.IsDailyChallengeLocked())
		{
			Main.Instance.SubscriptionPlatform.ShowRoadblock(new SubscriptionPlatform.RoadblockSubscriptionHandler(this.Play));
			return;
		}
		this.Play();
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x000B7094 File Offset: 0x000B5294
	private void Play()
	{
		Randomator randomator = new Randomator(DailyChallenge.Instance.Seed);
		base.Menu.StartGame(new Game(DailyChallenge.Instance.Mode, null, new City(CityDatabase.Instance[DailyChallenge.Instance.CityId], randomator, 0, false, true), randomator, true));
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x000B7132 File Offset: 0x000B5332
	private void OnLeaderboard(Button button, FTouch touch)
	{
		base.Menu.Option = MenuOption.DailyChallengeLeaderboard;
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x000B7140 File Offset: 0x000B5340
	private void OnDailyChallengeChange(DailyChallenge challenge)
	{
		this.UpdateDailyChallengeState();
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x000B7148 File Offset: 0x000B5348
	private void UpdateDailyChallengeState()
	{
		DailyChallenge instance = DailyChallenge.Instance;
		global::Metro.Debug.Log("DailyChallengeScreen: DailyChallenge.State = {0}, IsLoaded = {1}.", new object[] { instance.State, instance.IsChallengeLoaded });
		if (instance.IsChallengeLoaded)
		{
			CityDefinition city = instance.City;
			if (city != null)
			{
				this.cityLabel.StringKey = city.NameId;
			}
			else
			{
				this.cityLabel.StringKey = new StringKey(StringId.NONE, null);
				this.cityLabel.SetText(instance.CityName);
			}
			this.modeLabel.StringKey = Game.GameModeString(instance.Mode);
			this.UpdateTimeLeft();
		}
		else
		{
			this.cityLabel.StringKey = new StringKey(StringId.NONE, null);
			this.cityLabel.SetText("", LocaleDatabase.Instance.CurrentLocale.TextDirection);
			this.modeLabel.StringKey = new StringKey(StringId.NONE, null);
			this.modeLabel.SetText("", LocaleDatabase.Instance.CurrentLocale.TextDirection);
			this.UpdateTimeLeft();
		}
		if (Main.IsRetailDemo)
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = false;
			this.unavailableMessage.isVisible = true;
			this.updateMessage.isVisible = false;
			this.playButton.IsEnabled = false;
			return;
		}
		if (instance.State == DailyChallengeState.NotYetPlayed || instance.State == DailyChallengeState.AlreadyPlayed)
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = true;
			this.unavailableMessage.isVisible = false;
			this.updateMessage.isVisible = false;
		}
		else if (instance.State == DailyChallengeState.Unavailable)
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = true;
			this.unavailableMessage.isVisible = true;
			this.updateMessage.isVisible = false;
		}
		else if (instance.State == DailyChallengeState.WaitingOnPlatform)
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = true;
			this.unavailableMessage.isVisible = false;
			this.updateMessage.isVisible = false;
		}
		else if (instance.State == DailyChallengeState.UnknownCity)
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = false;
			this.unavailableMessage.isVisible = false;
			this.updateMessage.isVisible = true;
		}
		else if (instance.State == DailyChallengeState.PollingWebsite)
		{
			if (this.loadingIndicator == null)
			{
				this.timeSinceLoad = 0f;
				this.UpdateLoadingIndicator();
			}
			this.IsLeaderboardReady = false;
			this.unavailableMessage.isVisible = false;
			this.updateMessage.isVisible = false;
		}
		else
		{
			this.RemoveLoadingIndicator();
			this.IsLeaderboardReady = true;
			this.unavailableMessage.isVisible = false;
			this.updateMessage.isVisible = false;
		}
		this.playButton.IsEnabled = instance.CanPlay;
		if (!instance.HasBeenPlayedLocally)
		{
			this.playButton.StringKey = new StringKey(StringId.DAILY_CHALLENGE_COMPETE, null);
			return;
		}
		this.playButton.StringKey = new StringKey(StringId.DAILY_CHALLENGE_REPLAY, null);
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000B7418 File Offset: 0x000B5618
	private void UpdateLoadingIndicator()
	{
		if (this.loadingIndicator != null)
		{
			base.LocalFrame.RemoveChild(this.loadingIndicator);
		}
		this.loadingIndicator = GeoFactory.Instance.GetLoadingIndicator(DailyChallengeScreen.LoadingIndicatorSize, this.timeSinceLoad % 5f / 5f, Main.Instance.Scene.MenuGeoPartitionId, 1);
		this.loadingIndicator.color = base.Theme.UiGreyColor;
		this.loadingIndicator.SetPosition(DailyChallengeScreen.LoadingIndicatorPosition);
		base.LocalFrame.AddChild(this.loadingIndicator);
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000B74BB File Offset: 0x000B56BB
	private void RemoveLoadingIndicator()
	{
		if (this.loadingIndicator != null)
		{
			base.LocalFrame.RemoveChild(this.loadingIndicator);
			this.loadingIndicator = null;
		}
	}

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000B74DD File Offset: 0x000B56DD
	// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x000B74E5 File Offset: 0x000B56E5
	private bool IsLeaderboardReady
	{
		get
		{
			return this.isLeaderboardReady;
		}
		set
		{
			this.isLeaderboardReady = value;
			this.UpdateLeaderboardButtonVisibility();
		}
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000B74F4 File Offset: 0x000B56F4
	private void UpdateLeaderboardButtonVisibility()
	{
		if (this.leaderboardButton != null)
		{
			DailyChallenge instance = DailyChallenge.Instance;
			this.leaderboardButton.isVisible = this.IsLeaderboardReady && instance.State != DailyChallengeState.Unavailable && instance.State != DailyChallengeState.UnknownCity;
		}
	}

	// Token: 0x0400125A RID: 4698
	private Panel playPanel;

	// Token: 0x0400125B RID: 4699
	private LabelButton playButton;

	// Token: 0x0400125C RID: 4700
	private Label cityLabel;

	// Token: 0x0400125D RID: 4701
	private Label modeLabel;

	// Token: 0x0400125E RID: 4702
	private Label timeLeftLabel;

	// Token: 0x0400125F RID: 4703
	private IconCircleButton leaderboardButton;

	// Token: 0x04001260 RID: 4704
	private Label unavailableMessage;

	// Token: 0x04001261 RID: 4705
	private Label updateMessage;

	// Token: 0x04001262 RID: 4706
	private FGeoSprite loadingIndicator;

	// Token: 0x04001263 RID: 4707
	private float timeSinceLoad;

	// Token: 0x04001264 RID: 4708
	private float timeSinceTimeLastRefresh;

	// Token: 0x04001265 RID: 4709
	private bool isLeaderboardReady;

	// Token: 0x04001266 RID: 4710
	private const float TimeLeftRefreshTime = 60f;

	// Token: 0x04001267 RID: 4711
	private static Vector2 TitleBasePosition = new Vector2(-20f, -12f);

	// Token: 0x04001268 RID: 4712
	private static Vector2 LabelBasePosition = new Vector2(-2f, -12f);

	// Token: 0x04001269 RID: 4713
	private static DeviceVariable<global::Font> HeadingFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica55Bold
	});

	// Token: 0x0400126A RID: 4714
	private static DeviceVariable<global::Font> TitleFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica22Bold,
		FontDatabase.Helvetica45Bold
	});

	// Token: 0x0400126B RID: 4715
	private static DeviceVariable<global::Font> TextFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica22,
		FontDatabase.Helvetica45
	});

	// Token: 0x0400126C RID: 4716
	public static DeviceVariable<global::Font> MessageFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica22,
		FontDatabase.Helvetica28
	});

	// Token: 0x0400126D RID: 4717
	private static DeviceVariable<float> LineHeight = new DeviceVariable<float>(new float[] { 28f, 52f });

	// Token: 0x0400126E RID: 4718
	private static DeviceVariable<Vector2> InfoPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 100f),
		new Vector2(0f, 150f)
	});

	// Token: 0x0400126F RID: 4719
	private static DeviceVariable<float> LeaderboardButtonScale = new DeviceVariable<float>(new float[] { 1.5f, 3.5f });

	// Token: 0x04001270 RID: 4720
	private static DeviceVariable<Vector2> LeaderboardButtonPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -12f - DailyChallengeScreen.LineHeight * 6f),
		new Vector2(0f, -24f - DailyChallengeScreen.LineHeight * 5f)
	});

	// Token: 0x04001271 RID: 4721
	private static DeviceVariable<float> LoadingIndicatorSize = new DeviceVariable<float>(new float[] { 30f, 70f });

	// Token: 0x04001272 RID: 4722
	private static DeviceVariable<Vector2> LoadingIndicatorPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -60f),
		new Vector2(0f, -140f)
	});

	// Token: 0x04001273 RID: 4723
	private static DeviceVariable<Vector2> MessagePosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -160f),
		new Vector2(0f, -285f)
	});

	// Token: 0x04001274 RID: 4724
	private static float MessageWidth = 560f;
}

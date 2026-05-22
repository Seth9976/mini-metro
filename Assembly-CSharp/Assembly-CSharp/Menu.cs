using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000255 RID: 597
public class Menu : FSingleTouchableInterface, FCapturedTouchableInterface
{
	// Token: 0x060019ED RID: 6637 RVA: 0x000AD9F0 File Offset: 0x000ABBF0
	public Menu(Game game = null)
	{
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Screen = "Menu (Main)";
		}
		this.city = new MenuCity(this);
		this.nextPulseHour = Mathf.RoundToInt(this.city.City.Clock.Hour);
		AudioSystem.Instance.SignalPulse += this.OnPulse;
		this.screens = new MenuScreen[17];
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x000ADAA7 File Offset: 0x000ABCA7
	public void Release()
	{
		this.city.Release();
		this.ReleaseScreens();
		AudioSystem.Instance.SignalPulse -= this.OnPulse;
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x000ADAD0 File Offset: 0x000ABCD0
	public void Start(Game game = null)
	{
		if (game != null)
		{
			game.City.CityLayer.IsTransformingStage = false;
		}
		this.city.Start();
		this.CreateScreens();
		if (game == null)
		{
			if (Main.HasLoadingScreen)
			{
				this.Option = MenuOption.Loading;
			}
			else if (Main.Instance.DeepLink.hasChallengeToUse)
			{
				this.StartChallenge();
			}
			else
			{
				this.Option = MenuOption.Home;
			}
		}
		else
		{
			game.City.FadeOutAudio();
			MenuScreen menuScreen;
			if (Main.Instance.DeepLink.hasChallengeToUse)
			{
				this.StartChallenge();
				menuScreen = this.CurrentScreen;
			}
			else if (game.IsDailyChallenge && DailyChallenge.Instance.CanPlay)
			{
				menuScreen = this.screens[6];
				this.SetOption(MenuOption.DailyChallengeLeaderboard, false, false);
			}
			else if (game.City.Definition.IsUgc)
			{
				UgcCityScreen ugcCityScreen = this.screens[13] as UgcCityScreen;
				this.SetOption(MenuOption.UgcCity, false, false);
				ugcCityScreen.SelectCity(game.City.Definition, false);
				menuScreen = ugcCityScreen;
			}
			else
			{
				CityScreen cityScreen = this.screens[2] as CityScreen;
				this.SetOption(MenuOption.City, false, false);
				cityScreen.SelectCity(game.City.Definition, false);
				menuScreen = cityScreen;
			}
			if (Profile.Instance.IsSkippingTransitions || !this.city.StartTransition("city-game", game))
			{
				menuScreen.HandleTransitionedIn();
				game.Release();
				Main.Instance.PostFx.ConfigureVignette(1f, 0f, 0f);
				Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.DISABLE, 1f, 0f, 0f);
			}
			else
			{
				Main.Instance.PostFx.ConfigureVignette(1f, 4f, 0f);
				Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.DISABLE, 1f, 4f, 0f);
				menuScreen.Frame.IsLocked = true;
				menuScreen.GlobalFrame.IsLocked = true;
			}
		}
		Main.Instance.PostFx.HandleThemeChanged(this.city.City.Theme, true);
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x000ADCE8 File Offset: 0x000ABEE8
	public void Update(float deltaTime)
	{
		this.sync.SyncTime(deltaTime, (this.pulseTimes.Count > 0) ? this.pulseTimes[this.pulseTimes.Count - 1] : (-1.0), this.City.City.Clock, this.time);
		if (this.pulseTimes.Count > 0)
		{
			int num = 0;
			int num2 = 0;
			while (this.pulseTimes.Count > 0 && AudioSystem.Instance.DspTime >= this.pulseTimes[0])
			{
				num2 = this.pulseSteps[0];
				this.pulseTimes.RemoveAt(0);
				this.pulseSteps.RemoveAt(0);
				num++;
			}
			if (num > 0)
			{
				this.city.Pulse(this.time);
				if (this.sync.State == AudioSyncState.Synced)
				{
					this.nextPulseHour += num - 1;
					this.city.City.OnPulse((float)this.nextPulseHour * 0.8333333f, num2);
					this.nextPulseHour++;
				}
			}
		}
		MenuScreen currentScreen = this.CurrentScreen;
		if (this.isTweening)
		{
			Vector2 vector = this.tweenTarget - this.City.Position;
			float magnitude = vector.magnitude;
			if (magnitude > 0f)
			{
				vector /= magnitude;
				if (this.tweenSpeed * this.tweenSpeed / 3500f >= magnitude)
				{
					float num3 = this.tweenSpeed * this.tweenSpeed / (2f * magnitude);
					this.tweenSpeed -= num3 * this.time.Delta;
				}
				else
				{
					this.tweenSpeed += 1500f * this.time.Delta;
				}
				Vector2 vector2 = this.City.Position + vector * this.tweenSpeed * this.time.Delta;
				if (this.tweenSpeed <= 0f || Vector2.Dot(vector, this.tweenTarget - vector2) <= 0f)
				{
					this.tweenSpeed = 0f;
					vector2 = this.tweenTarget;
					this.isTweening = false;
				}
				this.city.Position = vector2;
				if (currentScreen != null)
				{
					currentScreen.LocalPosition = vector2;
				}
			}
			else
			{
				this.isTweening = false;
			}
		}
		if (currentScreen != null)
		{
			currentScreen.Update(this.time);
		}
		if (this.ModalScreen != null)
		{
			this.ModalScreen.Update(this.time);
		}
		this.city.Update(this.time);
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x000ADF87 File Offset: 0x000AC187
	public void FixedUpdate(float deltaTime)
	{
		this.time.Delta = deltaTime;
		if (this.CurrentScreen != null)
		{
			this.CurrentScreen.FixedUpdate(this.time);
		}
		if (this.ModalScreen != null)
		{
			this.ModalScreen.FixedUpdate(this.time);
		}
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x000ADFC8 File Offset: 0x000AC1C8
	public void StartGame(Game game)
	{
		bool flag = false;
		if (!Profile.Instance.IsSkippingTransitions)
		{
			flag = this.city.TransitionToGame(this.option, game);
		}
		if (flag)
		{
			global::UI.Screen currentScreen = this.CurrentScreen;
			if (currentScreen != null)
			{
				currentScreen.Frame.IsLocked = true;
				currentScreen.GlobalFrame.IsLocked = true;
				currentScreen.HandleTransitionOut(null);
				return;
			}
		}
		else
		{
			Main.Instance.StartGame(game);
		}
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x000AE030 File Offset: 0x000AC230
	public void SetOption(MenuOption option, bool tween = true, bool handleTransition = true)
	{
		if (this.option == option)
		{
			return;
		}
		if (Platform.Instance.SupportsAntiAddictionProfiles && option == MenuOption.Home && Profile.Instance.ActiveAaProfile == null && this.option != MenuOption.SelectProfile)
		{
			option = MenuOption.SelectProfile;
		}
		global::Metro.Debug.Log("Menu: Setting option to {0}.", new object[] { option });
		MenuScreen currentScreen = this.CurrentScreen;
		MenuScreen menuScreen = this.screens[(int)option];
		if (currentScreen != null)
		{
			currentScreen.HandleTransitionOut(menuScreen);
		}
		menuScreen.HandleTransitionIn(currentScreen);
		this.city.SkipTransition();
		bool flag = false;
		if (currentScreen != null && !Profile.Instance.IsSkippingTransitions && tween)
		{
			bool flag2 = false;
			string text = this.option.ToString().ToLower();
			string text2 = option.ToString().ToLower();
			if (this.option > option)
			{
				flag2 = true;
				string text3 = text;
				text = text2;
				text2 = text3;
			}
			flag = this.city.StartTransition(string.Format("{0}-{1}", text, text2), flag2, menuScreen.Position, -menuScreen.Rotation, 1f / menuScreen.Scale);
		}
		if (!flag)
		{
			this.city.Position = menuScreen.Position;
			this.city.Rotation = -menuScreen.Rotation;
			this.city.Scale = 1f / menuScreen.Scale;
			menuScreen.Frame.IsLocked = false;
			menuScreen.GlobalFrame.IsLocked = false;
			if (currentScreen != null)
			{
				currentScreen.Frame.Reset(false);
				currentScreen.IsVisible = menuScreen.IsOtherScreenVisible(currentScreen.Option);
			}
			if (handleTransition)
			{
				menuScreen.HandleTransitionedIn();
			}
		}
		this.isTweening = false;
		this.option = option;
	}

	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x060019F4 RID: 6644 RVA: 0x000AE1D0 File Offset: 0x000AC3D0
	public MenuCity City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000AE1D8 File Offset: 0x000AC3D8
	// (set) Token: 0x060019F6 RID: 6646 RVA: 0x000AE1E0 File Offset: 0x000AC3E0
	public MenuOption Option
	{
		get
		{
			return this.option;
		}
		set
		{
			this.SetOption(value, true, true);
		}
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x000AE1EB File Offset: 0x000AC3EB
	public void SetLocalPosition(Vector2 position, bool tween = true)
	{
		this.isTweening = tween;
		if (tween)
		{
			this.tweenTarget = position;
			return;
		}
		this.city.Position = position;
		if (this.CurrentScreen != null)
		{
			this.CurrentScreen.LocalPosition = position;
		}
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x000AE220 File Offset: 0x000AC420
	public CircadianColor GetModeColor(GameMode mode, bool ugcMode = false)
	{
		int num = (int)mode;
		if (ugcMode && mode == GameMode.CLASSIC)
		{
			num = 5;
		}
		return new CircadianColor(this.City.City.Theme.GetLineColor(num, false), false);
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x000AE254 File Offset: 0x000AC454
	public void HandleTransitionCompleted()
	{
		MenuScreen currentScreen = this.CurrentScreen;
		if (currentScreen != null)
		{
			currentScreen.Frame.IsLocked = false;
			currentScreen.GlobalFrame.IsLocked = false;
			for (int i = 0; i < this.screens.Length; i++)
			{
				if (this.screens[i] != currentScreen && this.screens[i] != null)
				{
					this.screens[i].IsVisible = currentScreen.IsOtherScreenVisible((MenuOption)i);
				}
			}
			currentScreen.HandleTransitionedIn();
		}
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x000AE2C8 File Offset: 0x000AC4C8
	public void HandleOrientationChanged()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleOrientationChanged();
			}
		}
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x000AE300 File Offset: 0x000AC500
	public void HandleApplicationLostFocus()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleApplicationLostFocus();
			}
		}
	}

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x060019FC RID: 6652 RVA: 0x000AE337 File Offset: 0x000AC537
	// (set) Token: 0x060019FD RID: 6653 RVA: 0x000AE348 File Offset: 0x000AC548
	public Color BackgroundColor
	{
		get
		{
			return Futile.instance.camera.backgroundColor;
		}
		set
		{
			Futile.instance.camera.backgroundColor = value;
		}
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x000AE35C File Offset: 0x000AC55C
	public void HandleThemeChanged()
	{
		Go.killAllTweensWithTarget(this);
		Go.to(this, global::Constants.THEME_TWEEN_DURATION, new GoTweenConfig().colorProp("BackgroundColor", this.city.City.Theme.BackgroundColor, false).setEaseType(global::Constants.THEME_TWEEN_EASE_TYPE));
		this.city.HandleThemeChanged();
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleThemeChanged(this.city.City.Theme);
			}
		}
		if (this.ModalScreen != null)
		{
			this.ModalScreen.HandleThemeChanged(this.city.City.Theme);
		}
		Main.Instance.PostFx.HandleThemeChanged(this.city.City.Theme, true);
		Main.Instance.ClearSprite.HandleThemeChanged(this.city.City.Theme, false);
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x000AE45C File Offset: 0x000AC65C
	public void HandleProfileChanged()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleProfileChanged();
			}
		}
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x000AE494 File Offset: 0x000AC694
	public void HandleGameArchivesChanged()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleGameArchivesChanged();
			}
		}
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000AE4CC File Offset: 0x000AC6CC
	public void HandleResolutionChanged(int width, int height)
	{
		this.CreateScreens();
		global::UI.Screen currentScreen = this.CurrentScreen;
		if (currentScreen != null)
		{
			currentScreen.HandleTransitionIn(null);
			currentScreen.Frame.IsLocked = false;
			currentScreen.GlobalFrame.IsLocked = false;
		}
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool HandleSingleTouchBegan(FTouch touch)
	{
		return false;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTouchMoved(FTouch touch)
	{
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTouchEnded(FTouch touch)
	{
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTouchCanceled(FTouch touch)
	{
	}

	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x06001A06 RID: 6662 RVA: 0x00003D18 File Offset: 0x00001F18
	int FCapturedTouchableInterface.touchPriority
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x06001A07 RID: 6663 RVA: 0x000AE508 File Offset: 0x000AC708
	public MenuScreen HomeScreen
	{
		get
		{
			return this.screens[0];
		}
	}

	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06001A08 RID: 6664 RVA: 0x000AE514 File Offset: 0x000AC714
	public MenuScreen CurrentScreen
	{
		get
		{
			if (this.option == MenuOption.None)
			{
				return null;
			}
			int num = (int)this.option;
			if (num < 0 || num >= this.screens.Length)
			{
				return null;
			}
			return this.screens[num];
		}
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x06001A09 RID: 6665 RVA: 0x000AE54C File Offset: 0x000AC74C
	// (set) Token: 0x06001A0A RID: 6666 RVA: 0x000AE554 File Offset: 0x000AC754
	public MenuScreen ModalScreen
	{
		get
		{
			return this.modalScreen;
		}
		set
		{
			if (this.modalScreen != null)
			{
				this.modalScreen.HandleTransitionOut(this.CurrentScreen);
			}
			this.modalScreen = value;
			if (this.modalScreen != null)
			{
				this.modalScreen.HandleTransitionIn(this.CurrentScreen);
				this.CurrentScreen.Frame.IsLocked = true;
				this.CurrentScreen.GlobalFrame.IsLocked = true;
				return;
			}
			this.CurrentScreen.Frame.IsLocked = false;
			this.CurrentScreen.GlobalFrame.IsLocked = false;
		}
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000AE5DF File Offset: 0x000AC7DF
	public LeaderboardScreen LeaderboardScreen
	{
		get
		{
			return this.leaderboardScreen;
		}
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x000AE5E7 File Offset: 0x000AC7E7
	public MenuScreen GetScreen(MenuOption option)
	{
		return this.screens[(int)option];
	}

	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x06001A0D RID: 6669 RVA: 0x000AE5F1 File Offset: 0x000AC7F1
	public bool IsTweening
	{
		get
		{
			return this.isTweening;
		}
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x000AE5FC File Offset: 0x000AC7FC
	private void CreateScreens()
	{
		this.ReleaseScreens();
		MenuScreen menuScreen = new HomeScreen(this);
		this.screens[0] = menuScreen;
		this.screens[1] = new OptionsScreen(this, menuScreen.Position, menuScreen.Scale);
		this.screens[2] = new CityScreen(this);
		this.screens[3] = new ModeScreen(this);
		this.leaderboardScreen = new LeaderboardScreen(this);
		this.screens[4] = this.leaderboardScreen;
		this.screens[5] = new DailyChallengeScreen(this, menuScreen.Position, menuScreen.Scale);
		this.screens[6] = new DailyChallengeLeaderboardScreen(this);
		this.screens[7] = new CreditsScreen(this, menuScreen.Position, menuScreen.Scale);
		if (!Main.IsMobile)
		{
			this.screens[8] = null;
		}
		this.screens[10] = new StudioScreen(this);
		this.screens[11] = new FAQScreen(this);
		this.screens[12] = new AchievementScreen(this);
		if (Platform.Instance.SupportsUgc())
		{
			this.screens[13] = new UgcCityScreen(this);
		}
		else
		{
			this.screens[13] = null;
		}
		if (Platform.Instance.CanResumeForeignArchives)
		{
			this.screens[14] = new ResumeScreen(this);
		}
		else
		{
			this.screens[14] = null;
		}
		MenuScreen menuScreen2 = null;
		if (Platform.Instance.SupportsAntiAddictionProfiles)
		{
			menuScreen2 = new ProfileSelectScreen(this);
			this.screens[15] = menuScreen2;
			this.screens[16] = new ProfileCreateEditScreen(this, menuScreen2.Position, menuScreen2.Rotation, menuScreen2.Scale);
		}
		if (Main.HasLoadingScreen)
		{
			Vector2 vector = menuScreen.Position;
			float num = menuScreen.Scale;
			float num2 = menuScreen.Rotation;
			if (menuScreen2 != null)
			{
				vector = menuScreen2.Position;
				num = menuScreen2.Scale;
				num2 = menuScreen2.Rotation;
			}
			this.screens[9] = new LoadingScreen(this, vector, num, num2);
		}
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x000AE7C8 File Offset: 0x000AC9C8
	private void ReleaseScreens()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].Release();
			}
		}
		Array.Clear(this.screens, 0, this.screens.Length);
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x000AE813 File Offset: 0x000ACA13
	private void OnPulse(double pulseTime, int pulseStep, int pulseCount)
	{
		this.pulseTimes.Add(pulseTime);
		this.pulseSteps.Add(pulseCount);
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x000AE830 File Offset: 0x000ACA30
	public void HandleChallengeActivated()
	{
		MenuOption menuOption = this.Option;
		if (menuOption != MenuOption.Loading && menuOption - MenuOption.SelectProfile > 1)
		{
			this.StartChallenge();
		}
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x000AE858 File Offset: 0x000ACA58
	public void StartChallenge()
	{
		ChallengeDatabase.ChallengeDefinition activeChallenge = Main.Instance.DeepLink.activeChallenge;
		if (activeChallenge != null)
		{
			CityScreen cityScreen = this.screens[2] as CityScreen;
			this.city.SkipTransition();
			this.SetOption(MenuOption.City, false, true);
			cityScreen.SelectChallenge(activeChallenge.City, activeChallenge.GameMode);
			return;
		}
		this.Option = MenuOption.Home;
	}

	// Token: 0x040011D2 RID: 4562
	private AudioSync sync = new AudioSync();

	// Token: 0x040011D3 RID: 4563
	private TimeInterval time = new TimeInterval();

	// Token: 0x040011D4 RID: 4564
	private MenuCity city;

	// Token: 0x040011D5 RID: 4565
	private bool isTweening;

	// Token: 0x040011D6 RID: 4566
	private Vector2 tweenTarget;

	// Token: 0x040011D7 RID: 4567
	private float tweenSpeed;

	// Token: 0x040011D8 RID: 4568
	private MenuOption option = MenuOption.None;

	// Token: 0x040011D9 RID: 4569
	private MenuScreen modalScreen;

	// Token: 0x040011DA RID: 4570
	private const float TWEEN_ACCELERATION = 1500f;

	// Token: 0x040011DB RID: 4571
	private const float TWEEN_DECELERATION = 1750f;

	// Token: 0x040011DC RID: 4572
	private MenuScreen[] screens;

	// Token: 0x040011DD RID: 4573
	private LeaderboardScreen leaderboardScreen;

	// Token: 0x040011DE RID: 4574
	private List<double> pulseTimes = new List<double>();

	// Token: 0x040011DF RID: 4575
	private List<int> pulseSteps = new List<int>();

	// Token: 0x040011E0 RID: 4576
	private int nextPulseHour = -1;
}

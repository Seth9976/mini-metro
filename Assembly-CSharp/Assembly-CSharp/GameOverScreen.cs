using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020001C1 RID: 449
public class GameOverScreen : EndScreen
{
	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x060014BA RID: 5306 RVA: 0x0007ADFF File Offset: 0x00078FFF
	private static float GameOverPosition
	{
		get
		{
			return GameOverScreen.gameOverPosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH).y;
		}
	}

	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x060014BB RID: 5307 RVA: 0x0007AE1D File Offset: 0x0007901D
	private Vector2 DownButtonTopPosition
	{
		get
		{
			return this.downButtonTopPosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH) / Main.AspectRatioDelta;
		}
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x060014BC RID: 5308 RVA: 0x0007AE3F File Offset: 0x0007903F
	private Vector2 DownButtonBottomPosition
	{
		get
		{
			return this.downButtonBottomPosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH) / Main.AspectRatioDelta;
		}
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x0007AE64 File Offset: 0x00079064
	public GameOverScreen(Game game)
		: base(game)
	{
		base.Scale = 1f / GameOverScreen.TargetZoom;
		this.buttonPanel = new Panel(this.theme, -1f, true, null);
		if (Main.IsMobile)
		{
			this.scrollDownButtonPanel = new Panel(this.theme, -1f, false, null);
			this.scrollDownButtonPanel.AddIconButton(new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, 150f, 1), new Button.TouchEventDelegate(this.OnScrollDown), 0f, KeyCode.Escape).AudioProfile = UIAudioProfile.Button;
			this.scrollDownButtonPanel.Build(0f, 0.5f);
			this.scrollDownButtonPanel.scale = Main.AspectRatioDelta;
			this.scrollDownButtonPanel.SetPosition(this.DownButtonTopPosition);
			base.ContentContainer.AddChild(this.scrollDownButtonPanel);
		}
		else
		{
			this.buttonPanel.SetPosition(new Vector2(0f, -115f));
			base.ContentContainer.AddChild(this.buttonPanel);
		}
		if (!Main.IsDemo)
		{
			this.catharsisPanel = base.BuildCatharsisPanel(false);
			this.SetAdjustedCatharsisPanelPosition();
			base.ContentContainer.AddChild(this.catharsisPanel);
			base.ScrollBuffer = this.catharsisPanel.Dimensions.height * Main.AspectRatioDelta + global::UI.Screen.MARGIN * 2f * (1f / Main.Instance.AspectScale);
			this.downButtonBottomPosition = new Vector2(0f, this.downButtonTopPosition.y + this.catharsisPanel.Dimensions.height * Main.AspectRatioDelta + global::UI.Screen.MARGIN);
			if (Main.IsMobile)
			{
				this.buttonPanel.SetPosition(new Vector2(0f, -Platform.Instance.SafeAreaHeight / Main.Instance.AspectScale + base.ScrollBuffer));
			}
		}
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SignalScrollStart += this.OnScrollStart;
			this.scrollPanel.SignalScrollEnd += this.OnScrollEnd;
		}
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0007B0BC File Offset: 0x000792BC
	private Button AddRateButton(Panel panel, ButtonFlags buttonFlags, float alignment)
	{
		this.rateButton = panel.AddButton(StringId.RATE_US, buttonFlags, new Icon(this.theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnRate), alignment, KeyCode.None, 1, true);
		this.rateButton.SignalPress += this.OnButtonPress;
		return this.rateButton;
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x0007B125 File Offset: 0x00079325
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.buttonPanel.HandleThemeChanged(theme);
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x0007B13C File Offset: 0x0007933C
	private void OnScrollStart()
	{
		base.ContentContainer.AddChild(this.buttonPanel);
		this.buttonPanel.IsLocked = true;
		this.buttonPanel.IsUpdating = !base.Frame.IsLocked;
		this.catharsisPanel.IsLocked = true;
		this.catharsisPanel.IsUpdating = true;
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x0007B197 File Offset: 0x00079397
	private void OnScrollEnd(bool organic)
	{
		this.buttonPanel.IsLocked = false;
		this.catharsisPanel.IsLocked = false;
		if (this.scrollDownButtonPanel != null)
		{
			this.scrollDownButtonPanel.IsLocked = false;
		}
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x0007B1C8 File Offset: 0x000793C8
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.buttonPanel.Reset(false);
		this.originZoom = this.game.GetZoom();
		PostGameScreen postGameScreen = previousScreen as PostGameScreen;
		if (postGameScreen != null)
		{
			this.originZoom *= postGameScreen.CityScaleDelta;
		}
		if (previousScreen == null)
		{
			bool allowRatingPromptOrButton = this.AllowRatingPromptOrButton;
			this.cachedAllowRatingPrompt = allowRatingPromptOrButton && this.ShouldShowAutomaticRatePromptIfAllowed;
			this.cachedAllowRatingButton = allowRatingPromptOrButton && this.ShouldShowRateUsButtonIfAllowed;
		}
		this.BuildButtonPanel();
		if (previousScreen == null)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionIn, null, null, 0f, GameScreen.GameOver, false));
			Profile.Instance.LocalSavedGame = null;
			this.hasExploded = false;
			this.focus = this.game.OvercrowdedStation;
			if (this.scorePanel != null)
			{
				base.ContentContainer.RemoveChild(this.scorePanel);
			}
			this.scorePanel = new Panel(this.theme, GameOverScreen.GameOverWidth, false, null);
			FLabel flabel = this.scorePanel.AddTitle(StringId.GAME_OVER, GameOverScreen.GameOverFont, TextHeight.LINE, 10f, 0f, 1);
			float num = Mathf.Max(flabel.textRect.width, GameOverScreen.MinScorePanelWidth);
			this.scorePanel.Width = Mathf.Max(num * GameOverScreen.ScorePanelMultiplier, GameOverScreen.MaxScorePanelWidth);
			if (Main.IsMobile)
			{
				this.scorePanel.Cursor += 220f;
			}
			this.labels.Add(this.scorePanel.AddParagraph(StringId.GAME_OVER_BLURB_LINE_1, FontDatabase.UseBigFonts ? GameOverScreen.BlurbFontBig : GameOverScreen.BlurbFont, TextJustification.Center, 10f, 4f, 1));
			LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.GAME_OVER_BLURB_PASSENGERS_TRAVELED, this.game.Score, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.SCORE,
				this.game.Score.ToString()
			} }));
			LocalizedString string2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.GAME_OVER_BLURB_DAYS, this.game.City.Clock.Day, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.DURATION,
				this.game.City.Clock.Day.ToString()
			} }));
			LocalizedString string3 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.GAME_OVER_BLURB_LINE_2, new Dictionary<StringParameterId, string>
			{
				{
					StringParameterId.PASSENGER,
					@string.localString
				},
				{
					StringParameterId.DURATION,
					string2.localString
				}
			}));
			this.labels.Add(this.scorePanel.AddParagraph(string3, FontDatabase.UseBigFonts ? GameOverScreen.BlurbFontBig : GameOverScreen.BlurbFont, TextJustification.Center, 4f, 4f));
			this.scorePanel.Build(0f, 0f);
			float num2 = 0f;
			for (int i = 0; i < this.labels.Count; i++)
			{
				num2 = Mathf.Max(num2, this.labels[i].textRect.width);
			}
			this.scorePanel.SetPosition(new Vector2(0f, GameOverScreen.GameOverPosition));
			flabel.SetPosition(new Vector2(flabel.textRect.width * -0.5f, 0f));
			for (int j = 0; j < this.labels.Count; j++)
			{
				FLabel flabel2 = this.labels[j];
				flabel2.SetPosition(new Vector2(num2 * -0.5f, flabel2.y));
			}
			base.ContentContainer.AddChild(this.scorePanel);
			if (GoogleAnalytics.instance)
			{
				GoogleAnalytics.instance.Event("Game", "Over", "", this.game.Score);
			}
			this.game.IsOver = true;
			this.game.HudScreen.Hide(true);
			this.cityPosition = this.game.City.CityLayer.GetPosition() / -this.game.City.CityLayer.scale;
			if (Main.IsMobile)
			{
				if (this.buttonPanel.container != null)
				{
					base.ContentContainer.RemoveChild(this.buttonPanel);
				}
				if (this.scorePanel.container == null)
				{
					base.ContentContainer.AddChild(this.scorePanel);
				}
				this.scrollDownButtonPanel.SetPosition(this.DownButtonTopPosition);
				if (this.scrollDownButtonPanel.container == null)
				{
					base.ContentContainer.AddChild(this.scrollDownButtonPanel);
				}
			}
		}
		bool flag = previousScreen != null && Profile.Instance.IsSkippingTransitions;
		this.delay = ((previousScreen == null) ? GameOverScreen.TWEEN_DELAY : 0f);
		this.isTransitioningIn = true;
		this.StartFocusTween(this.delay, flag);
		base.IsTransformLocked = false;
		if (previousScreen == null)
		{
			float num3 = 22.5f;
			if (this.cityPosition.x > this.focus.Position.x)
			{
				num3 *= -1f;
			}
			base.Rotation = num3;
			this.focusOffset = GameOverScreen.ViewportOffset.GetRotatedVector(-num3);
		}
		base.Frame.alpha = (flag ? 255 : 0);
		if (this.scrollDownButtonPanel != null)
		{
			this.scrollDownButtonPanel.IsLocked = true;
			this.scrollDownButtonPanel.HandleThemeChanged(this.theme);
		}
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x0007B764 File Offset: 0x00079964
	public override void HandleTransitionedIn()
	{
		base.HandleTransitionedIn();
		Vector2 vector;
		float num;
		this.game.GetDefaultOffsetPosition(out vector, out num);
		this.cityPosition = vector;
		if (this.scrollDownButtonPanel != null)
		{
			this.scrollDownButtonPanel.IsLocked = false;
		}
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x0007B7A4 File Offset: 0x000799A4
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionOut, null, null, 0f, GameScreen.GameOver, nextScreen != null));
		this.originZoom = this.game.GetZoom();
		PostGameScreen postGameScreen = nextScreen as PostGameScreen;
		if (postGameScreen != null)
		{
			this.originZoom *= postGameScreen.CityScaleDelta;
		}
		this.isTransitioningIn = false;
		if (nextScreen == null)
		{
			this.delay = -1f;
			if (this.focusTween != null)
			{
				this.focusTween.destroy();
				this.focusTween = null;
			}
			this.IsVisible = false;
			return;
		}
		if (Profile.Instance.IsSkippingTransitions)
		{
			this.FocusTimer = 0f;
			this.IsVisible = false;
			return;
		}
		for (int i = 0; i < this.labels.Count; i++)
		{
			this.labels[i].alignToPixel = false;
		}
		this.focusTween = Go.to(this, GameOverScreen.TWEEN_DURATION, new GoTweenConfig().floatProp("FocusTimer", 0f, false).setEaseType(GoEaseType.QuadInOut).setDelay(this.delay));
		this.focusTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnTransitionOutTweenComplete));
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.IsLocked = true;
		}
		this.buttonPanel.IsLocked = true;
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x0007B8F5 File Offset: 0x00079AF5
	private void OnTransitionOutTweenComplete(AbstractGoTween tween)
	{
		this.IsVisible = false;
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.Reset(false);
		}
		this.buttonPanel.Reset(false);
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x0007B920 File Offset: 0x00079B20
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.delay >= 0f)
		{
			this.delay -= time.Delta;
			if (this.delay <= 0f)
			{
				if (!this.hasExploded)
				{
					this.hasExploded = true;
					this.focus.DoExplosion();
				}
				base.Frame.isVisible = true;
				this.delay = -1f;
			}
		}
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x0007B992 File Offset: 0x00079B92
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.SetAdjustedCatharsisPanelPosition();
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x0007B9A0 File Offset: 0x00079BA0
	private void SetAdjustedCatharsisPanelPosition()
	{
		this.catharsisPanel.SetPosition(new Vector2((Futile.screen.halfWidth - global::UI.Screen.MARGIN + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x) / Main.Instance.AspectScale, -(Futile.screen.halfHeight - global::UI.Screen.MARGIN - Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).y) / Main.Instance.AspectScale));
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x0007BA18 File Offset: 0x00079C18
	protected override void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		base.UpdatePosition(position, percentage, overThreshold);
		if (Main.IsMobile)
		{
			if (overThreshold && this.scrollDownButtonPanel != null)
			{
				this.scrollDownButtonPanel.IsLocked = true;
				this.scrollDownButtonPanel.IsUpdating = true;
			}
			if (percentage > 0f && this.buttonPanel.container == null)
			{
				base.ContentContainer.AddChild(this.buttonPanel);
			}
			if (percentage < 1f && this.scorePanel.container == null)
			{
				base.ContentContainer.AddChild(this.scorePanel);
				base.ContentContainer.AddChild(this.scrollDownButtonPanel);
			}
			if (percentage == 0f)
			{
				if (this.buttonPanel.container != null)
				{
					base.ContentContainer.RemoveChild(this.buttonPanel);
				}
				if (this.scorePanel.container == null)
				{
					base.ContentContainer.AddChild(this.scorePanel);
					base.ContentContainer.AddChild(this.scrollDownButtonPanel);
				}
			}
			else if (percentage == 1f)
			{
				if (this.scorePanel.container != null)
				{
					base.ContentContainer.RemoveChild(this.scorePanel);
					base.ContentContainer.RemoveChild(this.scrollDownButtonPanel);
				}
				if (this.buttonPanel.container == null)
				{
					base.ContentContainer.AddChild(this.buttonPanel);
				}
				if (this.cachedAllowRatingPrompt)
				{
					Platform.Instance.ShowAutomaticRatingDialogIfApplicable();
				}
			}
		}
		if (percentage == 1f)
		{
			this.scrollDownButtonPanel.Reset(true);
		}
		if (this.scrollDownButtonPanel != null)
		{
			this.scrollDownButtonPanel.SetPosition(this.DownButtonTopPosition * (1f - percentage) + this.DownButtonBottomPosition * percentage);
		}
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x0007BBC4 File Offset: 0x00079DC4
	private void BuildButtonPanel()
	{
		ButtonFlags buttonFlags = GameOverScreen.ButtonFlags;
		StringId stringId = StringId.CONTINUE_ENDLESS;
		StringId stringId2 = StringId.CONTINUE_SANDBOX;
		if (buttonFlags == global::UI.ButtonFlags.XXLARGE)
		{
			float num = this.GetMaxButtonWidth(buttonFlags, false);
			float num2 = Futile.screen.width / Main.Instance.AspectScale;
			if (num > num2 * 0.82f)
			{
				num = this.GetMaxButtonWidth(buttonFlags, true);
				stringId2 = StringId.CONTINUE_SANDBOX_SHORT;
			}
			if (num > num2 * 0.82f)
			{
				buttonFlags = global::UI.ButtonFlags.MEDIUM;
			}
			else if (num > num2 * 0.7f)
			{
				buttonFlags = global::UI.ButtonFlags.LARGE;
			}
			if (num > num2 * 1.4f)
			{
				stringId = StringId.ZEN;
				stringId2 = StringId.SANDBOX;
			}
		}
		this.buttonPanel.Clear();
		float num3 = ((LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT) ? 0f : 1f);
		LabelButton labelButton = this.buttonPanel.AddButton(StringId.RESTART, buttonFlags, new Icon(this.theme, CardinalDirection.NORTHWEST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(base.OnRestart), num3, KeyCode.None, 1, true);
		labelButton.SignalPress += this.OnButtonPress;
		if (!this.game.CanRestart)
		{
			labelButton.IsEnabled = false;
		}
		if (!Main.IsDemo)
		{
			if (this.game.CanContinueInScenicMode && !Main.IsExpo)
			{
				this.buttonPanel.AddButton(stringId, buttonFlags, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnContinueInEndless), num3, KeyCode.None, 1, true).SignalPress += this.OnButtonPress;
				if (Main.IsModeSupported(GameMode.SANDBOX))
				{
					this.buttonPanel.AddButton(stringId2, buttonFlags, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnContinueInSandbox), num3, KeyCode.None, 1, true).SignalPress += this.OnButtonPress;
				}
			}
			this.buttonPanel.AddButton(StringId.MENU, buttonFlags, new Icon(this.theme, CardinalDirection.WEST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnExit), num3, KeyCode.Escape, 1, true).SignalPress += this.OnButtonPress;
		}
		else
		{
			StringId stringId3 = StringId.BUY;
			this.buttonPanel.AddButton(stringId3, buttonFlags, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnBuy), num3, KeyCode.None, 1, true).SignalPress += this.OnButtonPress;
		}
		if (this.cachedAllowRatingButton)
		{
			this.AddRateButton(this.buttonPanel, buttonFlags, num3);
		}
		this.buttonPanel.Build(0.5f, 0.5f);
		if (LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT)
		{
			this.buttonPanel.SetPosition(new Vector2(this.GetMaxButtonWidth(buttonFlags, false) * 0.5f, this.buttonPanel.y));
		}
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x0007BEC8 File Offset: 0x0007A0C8
	private float GetMaxButtonWidth(ButtonFlags flags, bool useShortSandboxString = false)
	{
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.buttonPanel.GetButtonFont(flags);
		float num = Mathf.Max(currentLocale.GetString(StringId.RESTART).GetWidth(buttonFont), currentLocale.GetString(StringId.MENU).GetWidth(buttonFont));
		if (Main.IsMobile)
		{
			num = Mathf.Max(new float[] { currentLocale.GetString(StringId.RATE_US).GetWidth(buttonFont) });
		}
		if (this.game.CanContinueInScenicMode && !Main.IsExpo && !Main.IsDemo)
		{
			num = Mathf.Max(num, currentLocale.GetString(StringId.CONTINUE_ENDLESS).GetWidth(buttonFont));
			if (!useShortSandboxString)
			{
				num = Mathf.Max(num, currentLocale.GetString(StringId.CONTINUE_SANDBOX).GetWidth(buttonFont));
			}
			else
			{
				num = Mathf.Max(num, currentLocale.GetString(StringId.CONTINUE_SANDBOX_SHORT).GetWidth(buttonFont));
			}
		}
		return num;
	}

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x060014CC RID: 5324 RVA: 0x0007BFD8 File Offset: 0x0007A1D8
	private bool ShouldShowRateUsButtonIfAllowed
	{
		get
		{
			if (Platform.Instance.PlatformStoreRatingType != Platform.StoreRatingType.OptInRating)
			{
				global::Metro.Debug.Log("Not showing rate button, incompatible store rating type.");
				return false;
			}
			if (Main.Instance.HasReceievedMemoryWarning)
			{
				global::Metro.Debug.Log("Not showing rate button, memory warning received.");
				return false;
			}
			if (Profile.Instance.NumGamesSinceRatingRequest == 0 || (Profile.Instance.NumGamesSinceRatingRequest == 1 && global::UnityEngine.Random.Range(0, 2) == 0))
			{
				global::Metro.Debug.Log("Not showing rate button, too soon after last rating request ({0} games).", new object[] { Profile.Instance.NumGamesSinceRatingRequest });
				Profile.Instance.NumGamesSinceRatingRequest = Profile.Instance.NumGamesSinceRatingRequest + 1;
				return false;
			}
			Profile.Instance.NumGamesSinceRatingRequest = 0;
			return true;
		}
	}

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x060014CD RID: 5325 RVA: 0x0007C080 File Offset: 0x0007A280
	private bool ShouldShowAutomaticRatePromptIfAllowed
	{
		get
		{
			if (Platform.Instance.PlatformStoreRatingType != Platform.StoreRatingType.AutomaticRating)
			{
				global::Metro.Debug.Log("Not showing rate prompt, incompatible store rating type.");
				return false;
			}
			if (Profile.Instance.NumGamesThatPassRatingCheck > 3)
			{
				return true;
			}
			global::Metro.Debug.Log("Not showing rate prompt, player has only played {0} rateable games so far.", new object[] { Profile.Instance.NumGamesThatPassRatingCheck });
			Profile.Instance.NumGamesThatPassRatingCheck++;
			return false;
		}
	}

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x060014CE RID: 5326 RVA: 0x0007C0EC File Offset: 0x0007A2EC
	private bool AllowRatingPromptOrButton
	{
		get
		{
			if (Platform.Instance.RateURL == null)
			{
				global::Metro.Debug.Log("Not allowing user rating, no rate URL.");
				return false;
			}
			if (Main.IsRetailDemo)
			{
				global::Metro.Debug.Log("Not allowing user rating on retail demo.");
				return false;
			}
			if (Profile.Instance.LastVersionRated != 0UL)
			{
				global::Metro.Debug.Log("Not allowing user rating, previously rated version {0}.", new object[] { Profile.Instance.LastVersionRated });
				return false;
			}
			if (this.game.City.Clock.Week < GameOverScreen.MinWeekToAskForRating)
			{
				global::Metro.Debug.Log("Not allowing user rating, only reached week {0} (minimum week is {1}).", new object[]
				{
					this.game.City.Clock.Week,
					GameOverScreen.MinWeekToAskForRating
				});
				return false;
			}
			if (!Platform.Instance.HasInternetConnection)
			{
				global::Metro.Debug.Log("Not allowing user rating, no Internet connection.");
				return false;
			}
			return true;
		}
	}

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x060014CF RID: 5327 RVA: 0x0007C1C5 File Offset: 0x0007A3C5
	// (set) Token: 0x060014D0 RID: 5328 RVA: 0x0007C1D0 File Offset: 0x0007A3D0
	public float FocusTimer
	{
		get
		{
			return this.focusTimer;
		}
		set
		{
			this.focusTimer = value;
			if (this.game == null || this.game.City == null || this.game.City.CityLayer == null)
			{
				return;
			}
			float num = GoEaseQuadratic.EaseOut(this.focusTimer, 0f, 1f, 1f);
			this.game.City.Zoom = this.originZoom + (GameOverScreen.TargetZoom - this.originZoom) * num;
			this.game.City.CityLayer.rotation = -base.Rotation * num;
			this.game.City.CityLayer.SetRotationOrigin(this.focus.Position + this.focusOffset);
			this.game.City.MoveTo(this.cityPosition + (this.focus.Position + this.focusOffset + this.positionScrollOffset.GetRotatedVector(-this.game.City.CityLayer.rotation) - this.cityPosition) * num, true);
			if (base.Frame != null)
			{
				float num2 = this.focusTimer;
				if (!this.isTransitioningIn)
				{
					num2 = Mathf.Clamp01((num2 - 0.3f) * 1.4285715f);
				}
				base.Frame.alpha = (int)(num2 * 255f);
			}
		}
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x0007C340 File Offset: 0x0007A540
	private void OnScrollDown(Button button, FTouch touch)
	{
		this.scrollPanel.ScrollToSnapPoint(1, 0.4f, false);
		this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x0007C364 File Offset: 0x0007A564
	private void StartFocusTween(float delay, bool snap = false)
	{
		bool flag = true;
		if (this.scrollDownButtonPanel != null && this.scrollDownButtonPanel.container == null)
		{
			flag = false;
		}
		if (snap)
		{
			this.FocusTimer = 1f;
			this.OnFocusTweenComplete(null);
			Main.Instance.PostFx.ConfigureVignette(2f, 0f, 0f);
			Main.Instance.PostFx.ConfigureBlur(1f, flag ? PostFx.MaskState.ENABLE : PostFx.MaskState.DISABLE, 1f, 0f, 0f);
			return;
		}
		this.focusTimer = 0f;
		this.focusTween = Go.to(this, GameOverScreen.TWEEN_DURATION, new GoTweenConfig().floatProp("FocusTimer", 1f, false).setEaseType(GoEaseType.Linear).setDelay(delay));
		this.focusTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnFocusTweenComplete));
		Main.Instance.PostFx.ConfigureVignette(2f, GameOverScreen.TWEEN_DURATION, delay);
		Main.Instance.PostFx.ConfigureBlur(1f, flag ? PostFx.MaskState.ENABLE : PostFx.MaskState.DISABLE, 1f, GameOverScreen.TWEEN_DURATION, delay);
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.IsLocked = true;
		}
		this.buttonPanel.IsLocked = true;
		base.Frame.IsLocked = true;
		base.Frame.Reset(false);
		for (int i = 0; i < this.labels.Count; i++)
		{
			this.labels[i].alignToPixel = false;
		}
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x0007C4DC File Offset: 0x0007A6DC
	private void OnFocusTweenComplete(AbstractGoTween tween)
	{
		for (int i = 0; i < this.labels.Count; i++)
		{
			this.labels[i].alignToPixel = true;
		}
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.IsLocked = false;
		}
		this.buttonPanel.IsLocked = false;
		base.Frame.IsLocked = false;
		this.HandleTransitionedIn();
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x0007C544 File Offset: 0x0007A744
	private void OnContinueInEndless(Button button, FTouch touch)
	{
		if (Main.Instance.SubscriptionPlatform.IsCityLocked(base.Game.City.Definition, GameMode.ZEN))
		{
			Main.Instance.SubscriptionPlatform.ShowRoadblock(delegate
			{
				this.ContinueInMode(new Action(this.SwitchToEndlessMode), null);
			});
			return;
		}
		this.ContinueInMode(new Action(this.SwitchToEndlessMode), null);
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x0007C5A4 File Offset: 0x0007A7A4
	private void OnContinueInSandbox(Button button, FTouch touch)
	{
		if (Main.Instance.SubscriptionPlatform.IsCityLocked(base.Game.City.Definition, GameMode.SANDBOX))
		{
			Main.Instance.SubscriptionPlatform.ShowRoadblock(delegate
			{
				this.ContinueInMode(new Action(this.SwitchToSandboxMode), null);
			});
			return;
		}
		this.ContinueInMode(new Action(this.SwitchToSandboxMode), new Action(this.PrepareSwitchToSandbox));
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x0007C610 File Offset: 0x0007A810
	private void ContinueInMode(Action onCompleteAction, Action preAction = null)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		}
		for (int i = 0; i < this.labels.Count; i++)
		{
			this.labels[i].alignToPixel = false;
		}
		if (preAction != null)
		{
			preAction();
		}
		this.focusTween = Go.to(this, GameOverScreen.TWEEN_DURATION, new GoTweenConfig().floatProp("FocusTimer", 0f, false).setEaseType(GoEaseType.QuadInOut).setDelay(this.delay));
		this.focusTween.setOnCompleteHandler(delegate(AbstractGoTween tween)
		{
			onCompleteAction();
		});
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, GameOverScreen.TWEEN_DURATION, GameScreen.None, false));
		Main.Instance.PostFx.ConfigureVignette(1f, 2f, 0f);
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 2f, 0f);
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.IsLocked = true;
		}
		this.buttonPanel.IsLocked = true;
		base.Frame.IsLocked = true;
		base.Game.HudScreen.AssetPanel.Restart();
		base.Game.TipSystem.Reset();
		base.Game.ActiveAchievementModeDefinition = null;
		base.Game.HudScreen.UpdateChallengeModeButtonState(true);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.GameContinue, this.game.City.Clock, 0.5f, 1f, null, -1f));
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("Game", "Continue", "", -1);
		}
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x0007C7F4 File Offset: 0x0007A9F4
	private void ContinueGame()
	{
		this.game.TipSystem.IsTransformLocked = false;
		this.game.HudScreen.IsTransformLocked = false;
		this.game.HudScreen.IsAttachedToGame = false;
		this.game.IsOver = false;
		this.game.IsPaused = false;
		this.game.IsLocked = false;
		this.game.City.CityLayer.SetRotationOrigin(Vector2.zero);
		this.game.Screen = GameScreen.None;
		this.game.HudScreen.Show(true);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x0007C88F File Offset: 0x0007AA8F
	private void SwitchToEndlessMode()
	{
		this.game.Mode = GameMode.ZEN;
		this.ContinueGame();
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x0007C8A4 File Offset: 0x0007AAA4
	private void PrepareSwitchToSandbox()
	{
		this.game.Mode = GameMode.SANDBOX;
		this.game.RegisterModeAssets();
		this.game.PrepareMode(false);
		this.cityPosition = this.game.City.GetLayerRectAtZoom(this.game.City.Definition.EndZoom).center;
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x0007C907 File Offset: 0x0007AB07
	private void SwitchToSandboxMode()
	{
		this.ContinueGame();
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x0007C90F File Offset: 0x0007AB0F
	protected override void OnButtonPress(Button button, FTouch touch)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		}
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x0007C929 File Offset: 0x0007AB29
	private void OnRate(Button button, FTouch touch)
	{
		Profile.Instance.LastVersionRated = global::Version.Timestamp;
		Application.OpenURL(Platform.Instance.RateURL);
		if (this.rateButton != null)
		{
			this.rateButton.IsEnabled = false;
		}
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x0007C95D File Offset: 0x0007AB5D
	private void OnBuy(Button button, FTouch touch)
	{
		if (WebPlayer.Instance.IsLocal)
		{
			Application.ExternalEval("$(\"#buy-link\").click()");
			return;
		}
		Application.OpenURL("https://dinopoloclub.com/minimetro/#buy");
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x0007C980 File Offset: 0x0007AB80
	private new void OnExit(Button button, FTouch touch)
	{
		this.game.HudScreen.Hide(false);
		base.IsTransformLocked = true;
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.IsLocked = true;
		}
		this.buttonPanel.IsLocked = true;
		base.Frame.IsLocked = true;
		base.OnExit(button, touch);
	}

	// Token: 0x04000C35 RID: 3125
	private Panel scorePanel;

	// Token: 0x04000C36 RID: 3126
	private List<FLabel> labels = new List<FLabel>();

	// Token: 0x04000C37 RID: 3127
	private Vector2 cityPosition;

	// Token: 0x04000C38 RID: 3128
	private float originZoom;

	// Token: 0x04000C39 RID: 3129
	private float focusTimer;

	// Token: 0x04000C3A RID: 3130
	private AbstractGoTween focusTween;

	// Token: 0x04000C3B RID: 3131
	private bool hasExploded;

	// Token: 0x04000C3C RID: 3132
	private float delay = -1f;

	// Token: 0x04000C3D RID: 3133
	private Panel buttonPanel;

	// Token: 0x04000C3E RID: 3134
	private Panel catharsisPanel;

	// Token: 0x04000C3F RID: 3135
	private Button rateButton;

	// Token: 0x04000C40 RID: 3136
	private bool isTransitioningIn;

	// Token: 0x04000C41 RID: 3137
	private static int MinWeekToAskForRating = 3;

	// Token: 0x04000C42 RID: 3138
	private static float TWEEN_DURATION = 2f;

	// Token: 0x04000C43 RID: 3139
	private static float TWEEN_DELAY = 0.6f;

	// Token: 0x04000C44 RID: 3140
	private static DeviceVariable<float> TargetZoom = new DeviceVariable<float>(new float[] { 1.6f, 3.25f });

	// Token: 0x04000C45 RID: 3141
	private static DeviceVariable<Vector2> ViewportOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -30f),
		new Vector2(0f, -12.5f)
	});

	// Token: 0x04000C46 RID: 3142
	private static DeviceVariable<float> MinScorePanelWidth = new DeviceVariable<float>(new float[] { 315f, 575f });

	// Token: 0x04000C47 RID: 3143
	private static DeviceVariable<float> MaxScorePanelWidth = new DeviceVariable<float>(new float[] { 600f, 650f });

	// Token: 0x04000C48 RID: 3144
	private static DeviceVariable<float> ScorePanelMultiplier = new DeviceVariable<float>(new float[] { 1.5f, 1.2f });

	// Token: 0x04000C49 RID: 3145
	private static DeviceVariable<ButtonFlags> ButtonFlags = new DeviceVariable<ButtonFlags>(new ButtonFlags[]
	{
		global::UI.ButtonFlags.DEFAULT,
		global::UI.ButtonFlags.XXLARGE
	});

	// Token: 0x04000C4A RID: 3146
	private static DeviceVariable<global::Font> GameOverFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica65Bold,
		FontDatabase.Helvetica100Bold
	});

	// Token: 0x04000C4B RID: 3147
	private static DeviceVariable<float> gameOverPosition = new DeviceVariable<float>(new float[] { 270f, 240f });

	// Token: 0x04000C4C RID: 3148
	private static DeviceVariable<global::Font> BlurbFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica28
	});

	// Token: 0x04000C4D RID: 3149
	private static global::Font BlurbFontBig = FontDatabase.Helvetica22;

	// Token: 0x04000C4E RID: 3150
	private static DeviceVariable<float> GameOverWidth = new DeviceVariable<float>(new float[] { 300f, 400f });

	// Token: 0x04000C4F RID: 3151
	private Panel scrollDownButtonPanel;

	// Token: 0x04000C50 RID: 3152
	private Vector2 downButtonTopPosition = new Vector2(0f, -280f);

	// Token: 0x04000C51 RID: 3153
	private Vector2 downButtonBottomPosition;

	// Token: 0x04000C52 RID: 3154
	private bool cachedAllowRatingPrompt;

	// Token: 0x04000C53 RID: 3155
	private bool cachedAllowRatingButton;
}

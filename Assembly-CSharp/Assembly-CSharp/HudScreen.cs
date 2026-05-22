using System;
using UI;
using UnityEngine;

// Token: 0x020001C6 RID: 454
public class HudScreen : global::UI.Screen, FSingleTouchableInterface, FCapturedTouchableInterface
{
	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x0600150C RID: 5388 RVA: 0x0007DF74 File Offset: 0x0007C174
	private Vector2 SandboxEditButtonPosition
	{
		get
		{
			Vector2 vector = new Vector2(-Futile.screen.halfWidth + Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x, -Futile.screen.halfHeight + Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH).y);
			if (this.currentGame.City.Definition.IsUgc)
			{
				vector.x = Futile.screen.halfWidth - Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x - this.sandboxPanel.Dimensions.width * 1.5f;
			}
			if (Main.IsMobile)
			{
				vector += new Vector2(0f, this.sandboxPanel.Dimensions.height * 0.25f);
			}
			else
			{
				vector += new Vector2(0f, this.sandboxPanel.Dimensions.height * 0.5f);
			}
			return vector;
		}
	}

	// Token: 0x170005F3 RID: 1523
	// (get) Token: 0x0600150D RID: 5389 RVA: 0x0007E074 File Offset: 0x0007C274
	public Vector2 SandboxEditButtonTipPosition
	{
		get
		{
			Vector2 vector = new Vector2(this.sandboxPanel.Dimensions.width, this.sandboxPanel.Dimensions.height * 2f * Main.AspectRatioDelta);
			return this.SandboxEditButtonPosition + vector;
		}
	}

	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x0600150E RID: 5390 RVA: 0x0007E0C6 File Offset: 0x0007C2C6
	// (set) Token: 0x0600150F RID: 5391 RVA: 0x0007E0CE File Offset: 0x0007C2CE
	public bool IsTransformLocked { get; set; }

	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x06001510 RID: 5392 RVA: 0x0007E0D7 File Offset: 0x0007C2D7
	public ClockWidget ClockWidget
	{
		get
		{
			return this.clockWidget;
		}
	}

	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x06001511 RID: 5393 RVA: 0x0007E0DF File Offset: 0x0007C2DF
	public ChallengeModeButton ChallengeModeButton
	{
		get
		{
			return this.challengeModeButton;
		}
	}

	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x06001512 RID: 5394 RVA: 0x0007E0E7 File Offset: 0x0007C2E7
	public ScoreWidget ScoreWidget
	{
		get
		{
			return this.scoreWidget;
		}
	}

	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x06001513 RID: 5395 RVA: 0x0007E0EF File Offset: 0x0007C2EF
	public ZenScoreWidget ZenScoreWidget
	{
		get
		{
			return this.zenScoreWidget;
		}
	}

	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x06001514 RID: 5396 RVA: 0x0007E0F7 File Offset: 0x0007C2F7
	public bool IsCondensed
	{
		get
		{
			return this.isCondensed;
		}
	}

	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x06001515 RID: 5397 RVA: 0x0007E0FF File Offset: 0x0007C2FF
	// (set) Token: 0x06001516 RID: 5398 RVA: 0x0007E107 File Offset: 0x0007C307
	public bool IsLocked { get; set; }

	// Token: 0x06001517 RID: 5399 RVA: 0x0007E110 File Offset: 0x0007C310
	public HudScreen(Game game)
		: base(game.City.Theme)
	{
		this.currentGame = game;
		this.isAttachedToGame = true;
		base.AddToGame(this.currentGame);
		this.IsVisible = true;
		this.IsLocked = false;
		this.buttonContext = new ButtonContext();
		this.assetPanel = new AssetPanel(base.Frame, this.currentGame);
		this.tipPanel = new FContainer();
		base.Frame.AddChild(this.tipPanel);
		this.deviceScale = 1f;
		if (Main.IsMobile)
		{
			this.deviceScale = 1.3023256f;
			this.deviceScale *= Main.AspectRatioDelta;
			this.scoreScale = this.deviceScale * 1.1276596f;
			this.isCondensed = true;
		}
		this.clockWidget = new ClockWidget(this.currentGame, this.buttonContext, this.isCondensed, this.deviceScale);
		this.clockWidget.SignalVCRChange += this.HandleVCRChange;
		base.Frame.AddChild(this.clockWidget);
		this.HandleGameModeChanged();
		float num = FontDatabase.Helvetica45Bold.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight * Main.AspectRatioDelta;
		this.ConfigureBackButton(CardinalDirection.WEST, KeyCode.Escape, 0, num, KeyCode.None);
		this.backPanelPosition = this.backPanel.GetPosition();
		this.UpdateCondensedBackButtonPosition();
		this.UpdateChallengeModeButtonState(false);
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x0007E28D File Offset: 0x0007C48D
	protected override void ConfigureBackButton(CardinalDirection direction, KeyCode shortcutKey = KeyCode.Escape, int layer = 0, float size = -1f, KeyCode alternateShortcutKey = KeyCode.None)
	{
		base.ConfigureBackButton(direction, shortcutKey, layer, size, alternateShortcutKey);
		this.backPanel.scale = 1f;
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x0007E2AC File Offset: 0x0007C4AC
	public void Restart(Clock clock)
	{
		base.Frame.isVisible = true;
		base.Frame.alpha = 255;
		this.assetPanel.Restart();
		this.clockWidget.Reset(clock);
		if (this.scoreWidget != null)
		{
			this.scoreWidget.Reset();
		}
		if (this.zenScoreWidget != null)
		{
			this.zenScoreWidget.Reset();
		}
		this.backPanel.SetPosition(this.backPanelPosition);
		this.buttonContext.Reset(false);
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x0007E32F File Offset: 0x0007C52F
	public void Sync()
	{
		this.assetPanel.Sync();
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x0007E33C File Offset: 0x0007C53C
	public void Show(bool tween = true)
	{
		if (tween)
		{
			this.assetPanel.Show(false);
			Go.killAllTweensWithTarget(this.backPanel);
			Go.to(this.backPanel, 0.65f, new GoTweenConfig().floatProp("y", this.backPanelPosition.y, false).setEaseType(GoEaseType.SineOut));
			if (!this.clockWidget.IsForcedHidden)
			{
				this.clockWidget.Show(true, false);
			}
			this.ShowEditModeButton();
			this.buttonContext.Reset(true);
			return;
		}
		base.Frame.isVisible = true;
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x0007E3D0 File Offset: 0x0007C5D0
	public void Hide(bool tween = true)
	{
		if (tween)
		{
			this.assetPanel.Hide();
			this.clockWidget.Hide();
			if (this.scoreWidget != null)
			{
				this.scoreWidget.Hide();
			}
			if (this.zenScoreWidget != null)
			{
				this.zenScoreWidget.Hide();
			}
			this.HideEditModeButton();
			Go.to(this.backPanel, 0.45f, new GoTweenConfig().floatProp("y", Futile.screen.height, false).setEaseType(GoEaseType.SineIn));
			return;
		}
		base.Frame.isVisible = false;
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x0007E460 File Offset: 0x0007C660
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (!this.IsLocked)
		{
			this.buttonContext.Update();
		}
		if (!this.IsTransformLocked)
		{
			this.UpdateTransform();
		}
		this.assetPanel.Update(time);
		this.clockWidget.Update(time, this.currentGame.City.Clock, this.currentGame.IsPaused, this.currentGame.ScheduledTimeScale);
		if (this.isCondensed)
		{
			if (this.scoreWidget != null && !this.scoreWidget.isVisible && this.clockWidget.isVisible)
			{
				this.scoreWidget.Show(false);
			}
			if (this.zenScoreWidget != null && !this.zenScoreWidget.isVisible && this.clockWidget.isVisible)
			{
				this.zenScoreWidget.Show(false);
			}
		}
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x0007E537 File Offset: 0x0007C737
	public void LateUpdate()
	{
		this.assetPanel.LateUpdate();
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x0007E544 File Offset: 0x0007C744
	public void SlideOnBackPanel()
	{
		this.backPanel.y = Futile.screen.height;
		Go.killAllTweensWithTarget(this.backPanel);
		Go.to(this.backPanel, 0.65f, new GoTweenConfig().floatProp("y", this.backPanelPosition.y, false).setEaseType(GoEaseType.BackOut));
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x0007E5A4 File Offset: 0x0007C7A4
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.clockWidget.HandleThemeChanged(theme);
		if (this.scoreWidget != null)
		{
			this.scoreWidget.HandleThemeChanged(theme);
		}
		if (this.zenScoreWidget != null)
		{
			this.zenScoreWidget.HandleThemeChanged(theme);
		}
		if (this.challengeModeButton != null)
		{
			this.challengeModeButton.HandleThemeChanged(theme);
		}
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x0007E600 File Offset: 0x0007C800
	public override void HandleGameModeChanged()
	{
		if (this.currentGame.Mode == GameMode.SANDBOX)
		{
			if (this.scoreWidget != null)
			{
				base.Frame.RemoveChild(this.scoreWidget);
				this.scoreWidget = null;
			}
			if (this.zenScoreWidget != null)
			{
				base.Frame.RemoveChild(this.zenScoreWidget);
				this.zenScoreWidget = null;
			}
			this.AssetPanel.HideButtonCounts();
			this.AddSandboxToggleButton();
			this.assetPanel.GetToolbar(AssetToolbarContent.Asset).AdditionalButtonOffset = 2;
			return;
		}
		if (this.currentGame.IsScoreRolling)
		{
			this.RemoveSandboxToggleButton();
			this.AssetPanel.ShowButtonCounts();
			if (this.zenScoreWidget == null)
			{
				this.zenScoreWidget = new ZenScoreWidget(this.currentGame.City.Theme, this.isCondensed, this.clockWidget.Width, this.deviceScale);
				base.Frame.AddChild(this.zenScoreWidget);
			}
			if (this.isCondensed)
			{
				this.zenScoreWidget.OverridePosition(this.clockWidget.x, this.clockWidget.DayLabelX);
			}
			if (this.scoreWidget != null)
			{
				base.Frame.RemoveChild(this.scoreWidget);
				this.scoreWidget = null;
			}
			this.assetPanel.SetToolbarOffset(0);
			return;
		}
		this.RemoveSandboxToggleButton();
		this.AssetPanel.ShowButtonCounts();
		if (this.scoreWidget == null)
		{
			this.scoreWidget = new ScoreWidget(this.currentGame.City.Theme, this.isCondensed, this.clockWidget.Width, this.scoreScale, -1);
			base.Frame.AddChild(this.scoreWidget);
			if (this.isCondensed)
			{
				this.scoreWidget.OverridePosition(this.clockWidget.x, this.clockWidget.DayLabelX);
			}
		}
		if (this.zenScoreWidget != null)
		{
			base.Frame.RemoveChild(this.zenScoreWidget);
			this.zenScoreWidget = null;
		}
		this.assetPanel.SetToolbarOffset(0);
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x0007E7F3 File Offset: 0x0007C9F3
	public void HandleScreenTransition(global::UI.Screen oldScreen, global::UI.Screen newScreen)
	{
		this.assetPanel.HandleScreenTransition(oldScreen, newScreen);
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x0007E802 File Offset: 0x0007CA02
	public void HandleCityChanged(City city)
	{
		base.AddToCity(city);
	}

	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x06001524 RID: 5412 RVA: 0x0007E80B File Offset: 0x0007CA0B
	// (set) Token: 0x06001525 RID: 5413 RVA: 0x0007E813 File Offset: 0x0007CA13
	public bool IsAttachedToGame
	{
		get
		{
			return this.isAttachedToGame;
		}
		set
		{
			if (this.isAttachedToGame == value)
			{
				return;
			}
			this.isAttachedToGame = value;
			if (this.isAttachedToGame)
			{
				base.AddToGame(this.currentGame);
			}
			else
			{
				base.AddToUI();
			}
			this.UpdateTransform();
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x0007E848 File Offset: 0x0007CA48
	public void UpdateTransform()
	{
		if (this.isAttachedToGame)
		{
			float num = 1f / this.currentGame.City.CityLayer.scale;
			Vector2 vector = -this.currentGame.City.CityLayer.GetPosition() * num;
			base.Position = vector;
			base.Scale = num;
			return;
		}
		base.Position = Vector2.zero;
		base.Scale = 1f;
	}

	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x06001527 RID: 5415 RVA: 0x0007E8BF File Offset: 0x0007CABF
	public FContainer TipPanel
	{
		get
		{
			return this.tipPanel;
		}
	}

	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x06001528 RID: 5416 RVA: 0x0007E8C7 File Offset: 0x0007CAC7
	public AssetPanel AssetPanel
	{
		get
		{
			return this.assetPanel;
		}
	}

	// Token: 0x170005FE RID: 1534
	// (set) Token: 0x06001529 RID: 5417 RVA: 0x0007E8CF File Offset: 0x0007CACF
	public int Score
	{
		set
		{
			if (this.scoreWidget != null)
			{
				this.scoreWidget.Score = value;
			}
		}
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x0007E8E5 File Offset: 0x0007CAE5
	public void SetZenScore(float score, int milestone, int previousMilestone)
	{
		if (this.zenScoreWidget != null)
		{
			this.zenScoreWidget.Update(score, milestone, previousMilestone);
		}
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0007E900 File Offset: 0x0007CB00
	public bool HandleSingleTouchBegan(FTouch touch)
	{
		if (this.IsLocked)
		{
			return false;
		}
		this.activePanel = this.assetPanel.HandleSingleTouchBegan(touch);
		if (this.activePanel != null)
		{
			return true;
		}
		if (this.clockWidget.HandleSingleTouchBegan(touch))
		{
			this.activePanel = this.clockWidget;
			return true;
		}
		return false;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x0007E950 File Offset: 0x0007CB50
	public void HandleSingleTouchMoved(FTouch touch)
	{
		if (this.activePanel != null)
		{
			this.activePanel.HandleSingleTouchMoved(touch);
		}
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x0007E966 File Offset: 0x0007CB66
	public void HandleSingleTouchEnded(FTouch touch)
	{
		if (this.activePanel != null)
		{
			this.activePanel.HandleSingleTouchEnded(touch);
			this.activePanel = null;
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x0007E983 File Offset: 0x0007CB83
	public void HandleSingleTouchCanceled(FTouch touch)
	{
		if (this.activePanel != null)
		{
			this.activePanel.HandleSingleTouchCanceled(touch);
			this.activePanel = null;
		}
	}

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x0600152F RID: 5423 RVA: 0x0007E9A0 File Offset: 0x0007CBA0
	public int touchPriority
	{
		get
		{
			return global::UI.Constants.LOWEST_TOUCH_PRIORITY;
		}
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x0007E9A7 File Offset: 0x0007CBA7
	public override void HandleLocaleChanged(Locale newLocale)
	{
		this.clockWidget.HandleLocaleChanged(newLocale);
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x0007E9B5 File Offset: 0x0007CBB5
	protected override void OnBack(Button button, FTouch touch)
	{
		if (this.currentGame.IsScreenChangeScheduled)
		{
			return;
		}
		this.currentGame.Screen = GameScreen.Pause;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x0007E9D1 File Offset: 0x0007CBD1
	protected void OnChallenge(Button button, FTouch touch)
	{
		if (this.currentGame.IsScreenChangeScheduled)
		{
			return;
		}
		this.currentGame.Screen = GameScreen.Achievement;
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x0007E9F0 File Offset: 0x0007CBF0
	protected void HandleVCRChange(VCRButtonType type)
	{
		switch (type)
		{
		case VCRButtonType.PAUSE:
			this.currentGame.IsPaused = true;
			if (AudioSystem.Instance.ScheduledPulseTimeScale == TimeScale.Single)
			{
				AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.SingleSlow;
				return;
			}
			if (AudioSystem.Instance.ScheduledPulseTimeScale == TimeScale.Double)
			{
				AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.DoubleSlow;
				return;
			}
			break;
		case VCRButtonType.PLAY:
			this.currentGame.IsPaused = false;
			this.currentGame.ScheduledTimeScale = TimeScale.Single;
			return;
		case VCRButtonType.FAST_FORWARD:
			this.currentGame.IsPaused = false;
			this.currentGame.ScheduledTimeScale = TimeScale.Double;
			break;
		default:
			return;
		}
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x0007EA98 File Offset: 0x0007CC98
	public void UpdateChallengeModeButtonState(bool shouldOverrideState = false)
	{
		if (this.challengeModeButton == null && this.currentGame.ActiveAchievementModeDefinition != null)
		{
			this.challengeModeButton = new ChallengeModeButton(this.currentGame.City.Theme, this.backPanel.ButtonContext);
			this.challengeModeButton.ShortcutKey = KeyCode.Tab;
			this.challengeModeButton.SignalRelease += this.OnChallenge;
			this.backPanel.AddChild(this.challengeModeButton);
		}
		if (this.challengeModeButton != null)
		{
			if (shouldOverrideState)
			{
				this.challengeModeButton.IsActive = this.currentGame.ActiveAchievementModeDefinition != null;
				return;
			}
			this.challengeModeButton.IsActive = this.challengeModeButton.IsActive || this.currentGame.ActiveAchievementModeDefinition != null;
		}
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x0007EB64 File Offset: 0x0007CD64
	public void UpdateCondensedBackButtonPosition()
	{
		if (this.IsCondensed)
		{
			this.backPanelPosition.x = -Futile.screen.halfWidth + AssetToolbar.SideOffset + Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x;
			this.backPanelPosition.y = Futile.screen.halfHeight - AssetToolbar.SideOffset;
			this.backPanel.SetPosition(this.backPanelPosition);
		}
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void HandleOrientationChanged()
	{
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0007EBD2 File Offset: 0x0007CDD2
	public void SetEditModeButton(bool isChecked)
	{
		this.editModeToggle.IsChecked = isChecked;
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0007EBE0 File Offset: 0x0007CDE0
	public void ShowEditModeButton()
	{
		if (this.sandboxPanel != null)
		{
			this.sandboxPanel.alpha = 255;
			Go.to(this.sandboxPanel, 0.65f, new GoTweenConfig().floatProp("y", this.SandboxEditButtonPosition.y, false).setEaseType(GoEaseType.ElasticOut));
		}
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0007EC38 File Offset: 0x0007CE38
	public void HideEditModeButton()
	{
		if (this.sandboxPanel != null)
		{
			Go.to(this.sandboxPanel, 0.65f, new GoTweenConfig().floatProp("y", this.SandboxEditButtonPosition.y - this.sandboxPanel.Dimensions.y * 2f, false).setEaseType(GoEaseType.ElasticOut)).setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				this.sandboxPanel.alpha = 0;
			});
		}
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x0007ECAA File Offset: 0x0007CEAA
	private void RemoveSandboxToggleButton()
	{
		if (this.editModeToggle != null)
		{
			this.editModeToggle.alpha = 0;
			this.editModeToggle.ShortcutKey = KeyCode.None;
		}
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x0007ECCC File Offset: 0x0007CECC
	private void AddSandboxToggleButton()
	{
		bool flag = this.sandboxPanel == null;
		if (flag)
		{
			this.sandboxPanel = new Panel(this.currentGame.City.Theme, -1f, false, null);
		}
		float height = this.AssetPanel.GetToolbar(AssetToolbarContent.Asset).Height;
		if (this.editModeToggle == null)
		{
			this.editModeToggle = this.sandboxPanel.AddSliderCheckbox(this.currentGame.IsEditModeActive, height * 2f, height, delegate(Checkbox checkbox)
			{
				this.currentGame.TipSystem.HandleSandboxEditButtonToggled();
				this.currentGame.IsEditModeActive = checkbox.IsChecked;
			}, true);
		}
		else
		{
			this.editModeToggle.alpha = 255;
		}
		this.editModeToggle.TouchPriorityOverride = global::UI.Constants.LOW_TOUCH_PRIORITY;
		this.editModeToggle.ShortcutKey = KeyCode.Tab;
		this.editModeToggle.ButtonScale = 1f / Main.AspectRatioDelta;
		if (flag)
		{
			this.sandboxPanel.scale *= Main.AspectRatioDelta;
			this.sandboxPanel.Build(0.5f, 0.5f);
			base.Frame.AddPanel(this.sandboxPanel, this.SandboxEditButtonPosition);
			this.sandboxPanel.y = this.SandboxEditButtonPosition.y - this.sandboxPanel.Dimensions.y * 2f;
			this.sandboxPanel.alpha = 0;
		}
	}

	// Token: 0x04000C73 RID: 3187
	private Game currentGame;

	// Token: 0x04000C74 RID: 3188
	private ButtonContext buttonContext;

	// Token: 0x04000C75 RID: 3189
	private AssetPanel assetPanel;

	// Token: 0x04000C76 RID: 3190
	private FContainer tipPanel;

	// Token: 0x04000C77 RID: 3191
	private ClockWidget clockWidget;

	// Token: 0x04000C78 RID: 3192
	private ScoreWidget scoreWidget;

	// Token: 0x04000C79 RID: 3193
	private ZenScoreWidget zenScoreWidget;

	// Token: 0x04000C7A RID: 3194
	private Checkbox editModeToggle;

	// Token: 0x04000C7B RID: 3195
	private Panel sandboxPanel;

	// Token: 0x04000C7C RID: 3196
	private ChallengeModeButton challengeModeButton;

	// Token: 0x04000C7D RID: 3197
	private FSingleTouchableInterface activePanel;

	// Token: 0x04000C7E RID: 3198
	private Vector2 backPanelPosition;

	// Token: 0x04000C7F RID: 3199
	private bool isAttachedToGame;

	// Token: 0x04000C82 RID: 3202
	private float deviceScale = 1f;

	// Token: 0x04000C83 RID: 3203
	private float scoreScale = 1f;

	// Token: 0x04000C84 RID: 3204
	private bool isCondensed;
}

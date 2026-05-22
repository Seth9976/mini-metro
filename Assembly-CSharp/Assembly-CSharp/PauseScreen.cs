using System;
using UI;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class PauseScreen : InGameScreen, ILocalized
{
	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x060015C3 RID: 5571 RVA: 0x00082DD9 File Offset: 0x00080FD9
	private Vector2 SharePosition
	{
		get
		{
			return this.unmodifiedSharePosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST) / Main.Instance.AspectScale;
		}
	}

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00082E00 File Offset: 0x00081000
	private Vector2 MiniOptionsPanelPosition
	{
		get
		{
			Vector2 safeAreaOffset = Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST);
			safeAreaOffset.y = 0f;
			return this.unmodifiedMiniOptionsPanelPosition + safeAreaOffset / Main.Instance.AspectScale;
		}
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x00082E40 File Offset: 0x00081040
	public PauseScreen(Game game)
		: base(game, true)
	{
		base.AddToGame(this.game);
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		float num = (flag ? 1f : 0f);
		this.buttonPanel = new Panel(this.theme, -1f, true, null);
		KeyCode keyCode = KeyCode.Escape;
		KeyCode keyCode2 = KeyCode.X;
		if (Application.platform == RuntimePlatform.Android)
		{
			keyCode = KeyCode.None;
			keyCode2 = KeyCode.Escape;
		}
		this.resumeButton = this.buttonPanel.AddButton(StringId.RESUME, ButtonFlags.LARGE, new Icon(this.game.City.Theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnResume), num, keyCode, 1, true);
		float num2 = this.resumeButton.Dimensions.width - this.resumeButton.Dimensions.height;
		Icon icon = (Main.IsMobile ? new Icon(this.game.City.Theme, CardinalDirection.SOUTHEAST, global::UI.Constants.BLACK, -1f, 1) : null);
		this.restartButton = this.buttonPanel.AddButton(StringId.RESTART, ButtonFlags.LARGE, icon, new Button.TouchEventDelegate(this.OnRestart), num, KeyCode.None, 1, true);
		num2 = Mathf.Max(num2, this.restartButton.Dimensions.width - this.restartButton.Dimensions.height);
		if (Main.IsMobile)
		{
			this.miniOptionsPanel = new Panel(this.theme, -1f, true, null);
			this.nightModeCheckboxButton = new IconCircleToggleButton(this.theme, Icon.Type.DAY_MODE, global::UI.Constants.BLACK, global::UI.Constants.WHITE, null);
			this.nightModeCheckboxButton.AddIcon(Icon.Type.NIGHT_MODE);
			this.nightModeCheckboxButton.scale = 2f;
			this.nightModeCheckboxButton.IconSize = 2f;
			this.nightModeCheckboxButton.SignalPress += this.OnNightMode;
			this.miniOptionsPanel.AddElement(this.nightModeCheckboxButton, new Vector2(0f, 0f));
			this.UpdateNightModeButtonIcon();
			this.audioCheckboxButton = new IconCircleToggleButton(this.theme, Icon.Type.AUDIO_OFF, global::UI.Constants.BLACK, global::UI.Constants.WHITE, null);
			this.audioCheckboxButton.AddIcon(Icon.Type.AUDIO_ON);
			this.audioCheckboxButton.scale = 2f;
			this.audioCheckboxButton.IconSize = 2f;
			this.audioCheckboxButton.SignalPress += this.OnAudio;
			this.miniOptionsPanel.AddElement(this.audioCheckboxButton, new Vector2(-100f, 0f));
			this.UpdateAudioButtonIcon();
			this.unmodifiedMiniOptionsPanelPosition = new Vector2(Futile.screen.halfWidth - global::UI.Screen.MARGIN, Futile.screen.halfHeight - global::UI.Screen.MARGIN) / Main.Instance.AspectScale - new Vector2(this.nightModeCheckboxButton.Radius * 2f, this.nightModeCheckboxButton.Radius * 2f);
			base.Frame.AddPanel(this.miniOptionsPanel, this.MiniOptionsPanelPosition);
			if (!Main.IsDemo)
			{
				this.exitToMenuButton = this.buttonPanel.AddButton(StringId.EXIT, ButtonFlags.LARGE, Main.AreGamesArchivedOnExit ? new Icon(this.game.City.Theme, Icon.Type.DISK, global::UI.Constants.BLACK, false, -1f, 1) : null, new Button.TouchEventDelegate(this.OnExit), num, keyCode2, 1, true);
			}
		}
		else
		{
			if (!Main.IsDemo)
			{
				this.exitToMenuButton = this.buttonPanel.AddButton(StringId.EXIT_TO_MENU, ButtonFlags.DEFAULT, Main.AreGamesArchivedOnExit ? new Icon(this.game.City.Theme, Icon.Type.DISK, global::UI.Constants.BLACK, false, -1f, 1) : null, new Button.TouchEventDelegate(this.OnExit), num, keyCode2, 1, true);
				num2 = Mathf.Max(num2, this.exitToMenuButton.Dimensions.width - this.exitToMenuButton.Dimensions.height);
				if (!Main.IsExpo)
				{
					this.exitToDesktopButton = this.buttonPanel.AddButton(StringId.EXIT_TO_DESKTOP, ButtonFlags.DEFAULT, Main.AreGamesArchivedOnExit ? new Icon(this.game.City.Theme, Icon.Type.DISK, global::UI.Constants.BLACK, false, -1f, 1) : null, new Button.TouchEventDelegate(this.OnExitToDesktop), num, KeyCode.None, 1, true);
					num2 = Mathf.Max(num2, this.exitToDesktopButton.Dimensions.width - this.exitToDesktopButton.Dimensions.height);
					this.exitToDesktopButton.AudioProfile = UIAudioProfile.None;
				}
			}
			this.buttonPanel.AddCheckbox(StringId.NIGHT_MODE, CheckboxStyle.MENU, Profile.Instance.IsNightModeOn, new Checkbox.SignalDelegate(this.OnNightMode), num, true, 1);
			this.buttonPanel.AddCheckbox(StringId.AUDIO, CheckboxStyle.MENU, Profile.Instance.IsAudioOn, new Checkbox.SignalDelegate(this.OnAudio), num, true, 1);
		}
		base.Frame.AddPanel(this.buttonPanel, flag ? new Vector2(num2 * 0.5f, 0f) : Vector2.zero);
		if (!Main.IsDemo)
		{
			this.catharsisPanel = base.BuildCatharsisPanel(true);
			this.unmodifiedSharePosition = new Vector2(Futile.screen.halfWidth - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + global::UI.Screen.MARGIN) / Main.Instance.AspectScale;
			base.Frame.AddPanel(this.catharsisPanel, this.SharePosition);
		}
		this.transitionPath = new FPath(4, false);
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x0008341C File Offset: 0x0008161C
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.transition != null)
		{
			this.transition.Update(time);
			this.game.City.CityLayer.rotation = this.transition.Rotation;
			this.game.City.CityLayer.SetScale(this.transition.Scale);
			this.game.City.MoveTo(this.transition.Position.GetRotatedVector(-this.transition.Rotation), false);
			if (this.transition.IsComplete)
			{
				this.transition = null;
				this.game.HudScreen.Scale = 1f / this.game.GetMinZoom();
				this.game.HudScreen.Position = this.game.City.GetCentrePlayableArea(this.game.City.Clock.ZoomTime).center;
				if (this.isTransitioningBackToGame)
				{
					if (!this.wasPaused)
					{
						this.game.IsPaused = false;
					}
					this.game.IsLocked = false;
					this.game.TipSystem.IsTransformLocked = false;
					this.game.HudScreen.IsAttachedToGame = false;
					this.game.HudScreen.IsTransformLocked = false;
					this.game.HudScreen.Frame.IsLocked = false;
					this.game.City.IsInTransition = false;
					this.IsVisible = false;
				}
				if (this.isTransitioningToPause)
				{
					base.Frame.IsLocked = false;
					this.HideGameElements();
				}
			}
		}
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x000835CF File Offset: 0x000817CF
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		if (this.catharsisPanel != null)
		{
			this.catharsisPanel.SetPosition(this.SharePosition);
		}
		if (this.miniOptionsPanel != null)
		{
			this.miniOptionsPanel.SetPosition(this.MiniOptionsPanelPosition);
		}
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x0008360C File Offset: 0x0008180C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		if (!(previousScreen is InGameFAQScreen))
		{
			this.game.City.IsInTransition = true;
		}
		this.game.TipSystem.HideTouchTip();
		this.game.TipSystem.IsTransformLocked = true;
		this.game.HudScreen.IsAttachedToGame = true;
		this.game.HudScreen.IsTransformLocked = true;
		this.game.HudScreen.Frame.IsLocked = true;
		this.restartButton.IsEnabled = this.game.CanRestart;
		Profile instance = Profile.Instance;
		this.wasNightModeOn = instance.IsNightModeOn;
		this.wasAudioOn = instance.IsAudioOn;
		this.hadPlayedTutorial = instance.HasPlayedTutorial;
		if (Main.AreGamesArchivedOnExit)
		{
			if (this.exitToMenuButton != null)
			{
				this.exitToMenuButton.IsIconVisible = this.game.CanArchive;
			}
			if (this.exitToDesktopButton != null)
			{
				this.exitToDesktopButton.IsIconVisible = this.game.CanArchive;
			}
		}
		Rect layerRectAtTime = this.game.City.GetLayerRectAtTime(this.game.City.Clock.ZoomTime, new Vector2(this.game.City.Origin.x, this.game.City.Definition.StartArea.yMin));
		Vector2 vector = new Vector2(layerRectAtTime.xMin, layerRectAtTime.yMax);
		vector += new Vector2(0f, (layerRectAtTime.width + layerRectAtTime.height) * 0.5f).GetRotatedVector(45f);
		this.pauseScale = 1f / this.game.GetDefaultZoomScale();
		base.Position = vector;
		base.Rotation = -45f;
		base.Scale = this.pauseScale;
		if (previousScreen == null)
		{
			this.wasPaused = this.game.IsPaused;
		}
		this.game.IsPaused = true;
		this.game.IsLocked = true;
		this.isTransitioningToPause = true;
		this.isTransitioningBackToGame = false;
		this.TransitionFrom(previousScreen);
		if (this.transition.Duration > 0f)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, this.transition.Duration, GameScreen.None, false));
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionIn, null, null, this.transition.Duration, GameScreen.Pause, false));
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x00083890 File Offset: 0x00081A90
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		base.Frame.IsLocked = true;
		this.game.HudScreen.Frame.Reset(false);
		this.SaveProfileIfChanged();
		if (nextScreen == null)
		{
			this.isTransitioningBackToGame = true;
			this.ShowGameElements();
			this.game.RestoreZoom(true);
		}
		this.isTransitioningToPause = false;
		this.GeneratePathTo(nextScreen);
		float num = 1f;
		if (Profile.Instance.IsSkippingTransitions)
		{
			num = 0f;
		}
		else if (nextScreen is InGameFAQScreen)
		{
			num = 2f;
		}
		this.transition = new Transition(this.transitionPath, true, base.Position, this.transitionPath.GetPoint(0), 0f, 0f, -1f, 0.66f, false);
		this.transition.Duration = num;
		this.transition.ScaleDuration = num;
		this.transition.RotationDuration = num;
		this.transition.Delay = 0f;
		this.transition.ScaleStart = 1f / this.pauseScale;
		if (nextScreen is InGameFAQScreen)
		{
			this.transition.ScaleEnd = FAQInfoPanel.City.Definition.StartZoom;
		}
		else
		{
			float num2 = this.game.City.CityLayer.scale;
			PhotoScreen photoScreen = nextScreen as PhotoScreen;
			if (photoScreen != null)
			{
				num2 *= photoScreen.CityScaleDelta;
			}
			this.transition.ScaleEnd = num2 / Main.Instance.AspectScale;
		}
		this.transition.RotationStart = 45f;
		this.transition.RotationEnd = 0f;
		this.game.HudScreen.Scale = 1f / (this.game.GetMinZoom() * Main.Instance.AspectScale);
		this.game.HudScreen.Position = this.game.City.GetCentrePlayableArea(this.game.City.Clock.ZoomTime).center;
		if (this.wasPaused)
		{
			this.game.HudScreen.AssetPanel.IsUp = true;
		}
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, num, 0f);
		if (this.transition.Duration > 0f)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, this.transition.Duration, GameScreen.None, false));
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionOut, null, null, this.transition.Duration, GameScreen.Pause, nextScreen != null));
		LocaleDatabase.Instance.RemoveLocalizedObject(this);
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x00083B34 File Offset: 0x00081D34
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		bool flag = newLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		Vector2 zero = Vector2.zero;
		if (flag)
		{
			float num = this.resumeButton.Dimensions.width - this.resumeButton.Dimensions.height;
			num = Mathf.Max(num, this.restartButton.Dimensions.width - this.restartButton.Dimensions.height);
			if (this.exitToMenuButton != null)
			{
				num = Mathf.Max(num, this.exitToMenuButton.Dimensions.width - this.exitToMenuButton.Dimensions.height);
			}
			if (this.exitToDesktopButton != null)
			{
				num = Mathf.Max(num, this.exitToDesktopButton.Dimensions.width - this.exitToDesktopButton.Dimensions.height);
			}
			zero = new Vector2(num * 0.5f, 0f);
		}
		this.buttonPanel.SetPosition(zero);
		float num2 = (flag ? 1f : 0f);
		this.resumeButton.AnchorX = num2;
		this.restartButton.AnchorX = num2;
		if (this.exitToMenuButton != null)
		{
			this.exitToMenuButton.AnchorX = num2;
		}
		if (this.exitToDesktopButton != null)
		{
			this.exitToDesktopButton.AnchorX = num2;
		}
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x00083C8D File Offset: 0x00081E8D
	public override void HandleProfileChanged()
	{
		this.UpdateNightModeButtonIcon();
		this.UpdateAudioButtonIcon();
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x00083C9C File Offset: 0x00081E9C
	private void GeneratePath(Vector2 origin, Vector2 destination)
	{
		Vector2 vector = origin - destination;
		this.transitionPath.SetPoint(0, origin);
		this.transitionPath.SetPoint(1, origin - vector.GetRotatedVector(-45f) * 0.3f);
		this.transitionPath.SetPoint(2, destination + vector.GetRotatedVector(45f) * 0.3f);
		this.transitionPath.SetPoint(3, destination);
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x00083D1C File Offset: 0x00081F1C
	private void GeneratePathTo(global::UI.Screen destination)
	{
		Vector2 vector;
		if (destination is PauseScreen)
		{
			vector = -this.game.City.CanonicalPosition / this.game.City.CityLayer.scale;
		}
		else if (destination is InGameFAQScreen)
		{
			vector = destination.Position;
		}
		else
		{
			vector = this.game.City.GetCentrePlayableArea(this.game.City.Clock.ZoomTime).center;
		}
		Vector2 position = base.Position;
		this.GeneratePath(vector, position);
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00083DB1 File Offset: 0x00081FB1
	private void HideGameElements()
	{
		this.game.HudScreen.Hide(false);
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x00083DC4 File Offset: 0x00081FC4
	private void ShowGameElements()
	{
		this.game.HudScreen.Show(false);
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x00083DD8 File Offset: 0x00081FD8
	private void TransitionFrom(global::UI.Screen origin)
	{
		if (origin == null)
		{
			this.GeneratePathTo(this);
		}
		else
		{
			this.GeneratePath(origin.Position, base.Position);
		}
		float num = 1f;
		if (Profile.Instance.IsSkippingTransitions)
		{
			num = 0f;
		}
		else if (origin is InGameFAQScreen)
		{
			num = 2f;
		}
		this.transition = new Transition(this.transitionPath, false, this.transitionPath.GetPoint(0), base.Position, 0f, 0f, -1f, 0.66f, false);
		this.transition.Duration = num;
		this.transition.ScaleDuration = num;
		this.transition.RotationDuration = num;
		this.transition.Delay = 0f;
		this.transition.ScaleStart = this.game.City.CityLayer.scale / Main.Instance.AspectScale;
		this.transition.ScaleEnd = 1f / this.pauseScale;
		this.transition.SyncScale = true;
		this.transition.RotationStart = 0f;
		this.transition.RotationEnd = 45f;
		float num2 = 0.2f;
		if (origin is GifCaptureScreen)
		{
			num2 = num;
		}
		if (Profile.Instance.IsSkippingTransitions)
		{
			num2 = 0f;
		}
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, num2, 0f);
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00083F48 File Offset: 0x00082148
	private void OnResume(Button button, FTouch touch)
	{
		Profile.Instance.Save();
		this.game.Screen = GameScreen.None;
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x00083F64 File Offset: 0x00082164
	private void OnRestart(Button button, FTouch touch)
	{
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("Game", "Restart", "", -1);
		}
		Platform.Instance.IsIdleTimerDisabled = true;
		this.wasPaused = false;
		this.ShowGameElements();
		this.game.IsOver = true;
		this.game.Restart();
		this.game.Screen = GameScreen.None;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00083FD3 File Offset: 0x000821D3
	private void OnAudio(Checkbox checkbox)
	{
		Profile.Instance.IsAudioOn = checkbox.IsChecked;
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x00083FE8 File Offset: 0x000821E8
	private void OnAudio(Button button, FTouch touch)
	{
		Profile.Instance.IsAudioOn = !Profile.Instance.IsAudioOn;
		this.UpdateAudioButtonIcon();
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(Profile.Instance.IsAudioOn ? UIEventType.CheckboxChecked : UIEventType.CheckboxUnchecked, button, null, -1f, GameScreen.None, false));
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0008403C File Offset: 0x0008223C
	private void UpdateAudioButtonIcon()
	{
		if (this.audioCheckboxButton != null)
		{
			this.audioCheckboxButton.CurrentIcon = (Profile.Instance.IsAudioOn ? 1 : 0);
		}
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00084061 File Offset: 0x00082261
	private void OnNightMode(Checkbox checkbox)
	{
		Profile.Instance.IsNightModeOn = checkbox.IsChecked;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x00084074 File Offset: 0x00082274
	private void OnNightMode(Button button, FTouch touch)
	{
		Profile.Instance.IsNightModeOn = !Profile.Instance.IsNightModeOn;
		this.UpdateNightModeButtonIcon();
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(Profile.Instance.IsNightModeOn ? UIEventType.CheckboxChecked : UIEventType.CheckboxUnchecked, button, null, -1f, GameScreen.None, false));
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x000840C8 File Offset: 0x000822C8
	private void UpdateNightModeButtonIcon()
	{
		if (this.nightModeCheckboxButton != null)
		{
			this.nightModeCheckboxButton.CurrentIcon = (Profile.Instance.IsNightModeOn ? 1 : 0);
		}
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x000840ED File Offset: 0x000822ED
	private void OnExit(Button button, FTouch touch)
	{
		Profile.Instance.HasPlayedTutorial = true;
		this.SaveProfileIfChanged();
		base.Frame.IsLocked = true;
		this.game.OnExitToMenu();
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x00084118 File Offset: 0x00082318
	private void OnExitToDesktop(Button button, FTouch touch)
	{
		if (Main.AreGamesArchivedOnExit && this.game.CanArchive)
		{
			Profile.Instance.LocalSavedGame = this.game.CreateArchive(GameArchiveMotive.PlayerQuit);
		}
		Profile.Instance.HasPlayedTutorial = true;
		this.SaveProfileIfChanged();
		this.game.IsOver = true;
		Main.Instance.Exit();
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00084178 File Offset: 0x00082378
	private void SaveProfileIfChanged()
	{
		Profile instance = Profile.Instance;
		if (this.wasNightModeOn != instance.IsNightModeOn || this.wasAudioOn != instance.IsAudioOn || this.hadPlayedTutorial != instance.HasPlayedTutorial)
		{
			Profile.Instance.Save();
		}
	}

	// Token: 0x04000CE1 RID: 3297
	private bool wasPaused;

	// Token: 0x04000CE2 RID: 3298
	private float pauseScale;

	// Token: 0x04000CE3 RID: 3299
	private Panel buttonPanel;

	// Token: 0x04000CE4 RID: 3300
	private LabelButton resumeButton;

	// Token: 0x04000CE5 RID: 3301
	private LabelButton restartButton;

	// Token: 0x04000CE6 RID: 3302
	private LabelButton exitToMenuButton;

	// Token: 0x04000CE7 RID: 3303
	private LabelButton exitToDesktopButton;

	// Token: 0x04000CE8 RID: 3304
	private IconCircleToggleButton nightModeCheckboxButton;

	// Token: 0x04000CE9 RID: 3305
	private IconCircleToggleButton audioCheckboxButton;

	// Token: 0x04000CEA RID: 3306
	private Transition transition;

	// Token: 0x04000CEB RID: 3307
	private FPath transitionPath;

	// Token: 0x04000CEC RID: 3308
	private bool isTransitioningBackToGame;

	// Token: 0x04000CED RID: 3309
	private bool isTransitioningToPause;

	// Token: 0x04000CEE RID: 3310
	private bool wasNightModeOn;

	// Token: 0x04000CEF RID: 3311
	private bool wasAudioOn;

	// Token: 0x04000CF0 RID: 3312
	private bool hadPlayedTutorial;

	// Token: 0x04000CF1 RID: 3313
	private Panel catharsisPanel;

	// Token: 0x04000CF2 RID: 3314
	private Vector2 unmodifiedSharePosition = Vector2.zero;

	// Token: 0x04000CF3 RID: 3315
	private Panel miniOptionsPanel;

	// Token: 0x04000CF4 RID: 3316
	private Vector2 unmodifiedMiniOptionsPanelPosition = Vector2.zero;
}

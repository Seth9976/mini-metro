using System;
using UI;
using UnityEngine;

// Token: 0x0200019E RID: 414
public class ClockWidget : CircleButton
{
	// Token: 0x1400000A RID: 10
	// (add) Token: 0x0600123C RID: 4668 RVA: 0x000695E0 File Offset: 0x000677E0
	// (remove) Token: 0x0600123D RID: 4669 RVA: 0x00069618 File Offset: 0x00067818
	public event ClockWidget.VCRDelegate SignalVCRChange;

	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x0600123E RID: 4670 RVA: 0x0006964D File Offset: 0x0006784D
	private float ClockRadius
	{
		get
		{
			return 19.2f;
		}
	}

	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x0600123F RID: 4671 RVA: 0x00069654 File Offset: 0x00067854
	public float AdjustedX
	{
		get
		{
			if (this.isCondensed)
			{
				return Futile.screen.halfWidth - this.offset.x + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x;
			}
			return Futile.screen.halfWidth - this.ClockRadius - (10f + this.offset.x);
		}
	}

	// Token: 0x1700052E RID: 1326
	// (get) Token: 0x06001240 RID: 4672 RVA: 0x000696B4 File Offset: 0x000678B4
	// (set) Token: 0x06001241 RID: 4673 RVA: 0x000696BC File Offset: 0x000678BC
	public float Width { get; private set; }

	// Token: 0x06001242 RID: 4674 RVA: 0x000696C8 File Offset: 0x000678C8
	public ClockWidget(Game game, ButtonContext context, bool isCondensed, float scale)
		: base(game.City.Theme, context, 0, -1, Main.IsMobile, Main.AspectRatioDelta, true)
	{
		this.game = game;
		this.isCondensed = isCondensed;
		base.AudioProfile = UIAudioProfile.Clock;
		this.IsForcedHidden = false;
		this.day = -1;
		LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(StringId.MONDAY);
		this.dayLabel = new FLabel(this.DayFont.GetFFont(@string.locale), "", @string.locale.TextDirection, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.dayLabel.alignToPixel = true;
		this.dayLabel.x = (-this.ClockRadius - 8f) * scale;
		this.dayLabel.scale = Main.AspectRatioDelta;
		this.dayLabel.anchorX = 1f;
		this.dayLabel.anchorY = (this.isCondensed ? 0f : 0.6f);
		this.AddChild(this.dayLabel);
		this.outline = GeoFactory.Instance.GetClockOutline(this.ClockRadius, this.isThemeDark ? global::UI.Constants.WHITE.NightColor : global::UI.Constants.WHITE.DayColor, 0);
		this.circleContainer.AddChild(this.outline);
		this.face = GeoFactory.Instance.GetClockFace(this.ClockRadius, this.isThemeDark ? global::UI.Constants.BLACK.NightColor : global::UI.Constants.BLACK.DayColor, 0);
		this.circleContainer.AddChild(this.face);
		this.hourHand = GeoFactory.Instance.GetClockHourHand(this.ClockRadius, global::UI.Constants.BLACK.DayColor, 0);
		this.circleContainer.AddChild(this.hourHand);
		Clock clock = this.game.City.Clock;
		this.SetTime(clock);
		if (this.isCondensed)
		{
			this.offset = new Vector2(AssetToolbar.SideOffset, AssetToolbar.SideOffset);
			base.x = this.AdjustedX;
		}
		else
		{
			this.offset = new Vector2(17f, 9f) * Main.AspectRatioDelta;
			this.height = Mathf.Max(this.ClockRadius * 2f, this.dayLabel.textRect.height);
			base.x = this.AdjustedX;
			float num = 0f;
			for (int i = 6; i >= 0; i--)
			{
				this.dayLabel.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(LocaleDatabase.Instance.CurrentLocale.GetDayLabel(i)));
				num = Mathf.Max(num, this.dayLabel.textRect.width);
			}
			this.Width = Futile.screen.halfWidth - (base.x + this.dayLabel.x - num - 20f);
		}
		base.isVisible = false;
		clock.IsSchedulingAudioEvents = false;
		base.HasShadow = true;
		Theme theme = this.game.City.Theme;
		float num2 = ClockWidget.VCRButtonScale * Main.AspectRatioDelta;
		this.vcrButtons[0] = new VCRButton(VCRButtonType.PAUSE, theme, context, num2, 0, true, true);
		this.vcrButtons[0].ShortcutKey = KeyCode.Alpha1;
		this.vcrButtons[0].AlternateShortcutKey = KeyCode.Keypad1;
		this.vcrButtons[1] = new VCRButton(VCRButtonType.PLAY, theme, context, num2, 0, true, true);
		this.vcrButtons[1].ShortcutKey = KeyCode.Alpha2;
		this.vcrButtons[1].AlternateShortcutKey = KeyCode.Keypad2;
		this.vcrButtons[2] = new VCRButton(VCRButtonType.FAST_FORWARD, theme, context, num2, 0, true, true);
		this.vcrButtons[2].ShortcutKey = KeyCode.Alpha3;
		this.vcrButtons[2].AlternateShortcutKey = KeyCode.Keypad3;
		for (int j = 0; j < this.vcrButtons.Length; j++)
		{
			this.AddChild(this.vcrButtons[j]);
			this.vcrButtons[j].MoveToBack();
			this.vcrButtons[j].DisableSingleTouch();
			this.vcrButtons[j].SignalRelease += this.HandleVCRClick;
			this.vcrButtons[j].alpha = 0;
		}
		this.ConfigureVCRControls(VCRButtonType.PLAY);
		this.HandleThemeChanged(theme);
		base.DisableSingleTouch();
	}

	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x06001243 RID: 4675 RVA: 0x00069B36 File Offset: 0x00067D36
	public global::Font DayFont
	{
		get
		{
			if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
			{
				return FontDatabase.Helvetica22Bold;
			}
			return FontDatabase.Helvetica18Bold;
		}
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00069B54 File Offset: 0x00067D54
	public void Reset(Clock clock)
	{
		base.isVisible = false;
		clock.IsSchedulingAudioEvents = false;
		this.AreVCRControlsVisible = false;
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			this.vcrButtons[i].alpha = 0;
		}
		this.pauseColor = 0f;
		if (this.pauseColorTween != null)
		{
			this.pauseColorTween.destroy();
		}
		this.ConfigureVCRControls(VCRButtonType.PLAY);
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00069BBC File Offset: 0x00067DBC
	public void UpdateNotchState()
	{
		if (Main.IsMobile)
		{
			this.Show(false, false);
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00069BD0 File Offset: 0x00067DD0
	public void Show(bool resetStartingPoint = true, bool snap = false)
	{
		base.isVisible = true;
		if (resetStartingPoint)
		{
			float num = Futile.screen.halfHeight - this.offset.y;
			base.y = num + ClockWidget.OffscreenTranslation;
		}
		if (this.isCondensed)
		{
			float num2 = Futile.screen.halfHeight - this.offset.y;
			float adjustedX = this.AdjustedX;
			if (snap)
			{
				base.x = adjustedX;
				base.y = num2;
				return;
			}
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("y", num2, false).setEaseType(GoEaseType.BackOut));
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("x", adjustedX, false).setEaseType(GoEaseType.ElasticOut));
			return;
		}
		else
		{
			float num3 = Futile.screen.halfHeight - this.height * 0.5f - (10f + this.offset.y);
			if (snap)
			{
				base.y = num3;
				return;
			}
			Go.to(this, 0.65f, new GoTweenConfig().floatProp("y", num3, false).setEaseType(GoEaseType.BackOut));
			return;
		}
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00069CE5 File Offset: 0x00067EE5
	public void Hide()
	{
		if (base.isVisible)
		{
			Go.killAllTweensWithTarget(this);
			Go.to(this, 0.45f, new GoTweenConfig().floatProp("y", Futile.screen.height, false).setEaseType(GoEaseType.SineIn));
		}
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00069D24 File Offset: 0x00067F24
	public void Update(TimeInterval time, Clock clock, bool isPaused, TimeScale scheduledTimeScale)
	{
		this.SetTime(clock);
		if (!base.isVisible && !this.IsForcedHidden)
		{
			if (clock.Hour > 11f || clock.Day > 0)
			{
				clock.IsSchedulingAudioEvents = true;
			}
			if (clock.Hour > 12f || clock.Day > 0)
			{
				this.Show(true, false);
			}
		}
		if (this.AreVCRControlsVisible && time.Scale == TimeScale.Single && !time.IsPaused && !this.AreAnyButtonsOver && this.game.HasScenario)
		{
			if (this.vcrDropTimer < 0f)
			{
				this.vcrDropTimer = ClockWidget.DROP_DELAY;
			}
			this.vcrDropTimer -= time.Delta;
			if (this.vcrDropTimer <= 0f)
			{
				this.vcrDropTimer = -1f;
				this.AreVCRControlsVisible = false;
			}
		}
		else
		{
			this.vcrDropTimer = -1f;
		}
		this.UpdateVCRControls(isPaused, scheduledTimeScale);
	}

	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x06001249 RID: 4681 RVA: 0x00069E15 File Offset: 0x00068015
	// (set) Token: 0x0600124A RID: 4682 RVA: 0x00069E1D File Offset: 0x0006801D
	public bool IsForcedHidden { get; set; }

	// Token: 0x0600124B RID: 4683 RVA: 0x00069E26 File Offset: 0x00068026
	public void TogglePause()
	{
		if (this.activeVCRControl == VCRButtonType.PAUSE)
		{
			this.vcrButtons[(this.game.ScheduledTimeScale == TimeScale.Single) ? 1 : 2].Click();
			return;
		}
		this.vcrButtons[0].Click();
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x00069E60 File Offset: 0x00068060
	public void IncreaseSpeed()
	{
		if (this.activeVCRControl == VCRButtonType.PAUSE)
		{
			this.vcrButtons[1].Click();
			return;
		}
		if (this.activeVCRControl == VCRButtonType.PLAY)
		{
			this.vcrButtons[2].Click();
		}
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00069E8E File Offset: 0x0006808E
	public void DecreaseSpeed()
	{
		if (this.activeVCRControl == VCRButtonType.FAST_FORWARD)
		{
			this.vcrButtons[1].Click();
			return;
		}
		if (this.activeVCRControl == VCRButtonType.PLAY)
		{
			this.vcrButtons[0].Click();
		}
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00069EBD File Offset: 0x000680BD
	protected override void HandleRadiusChanged()
	{
		base.HandleRadiusChanged();
		base.SnapRadius();
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00069ECC File Offset: 0x000680CC
	public override bool HandleSingleTouchBegan(FTouch touch)
	{
		if (this.AreVCRControlsVisible)
		{
			for (int i = 0; i < this.vcrButtons.Length; i++)
			{
				if (this.vcrButtons[i].HandleSingleTouchBegan(touch))
				{
					this.activeVCRButton = this.vcrButtons[i];
					return true;
				}
			}
		}
		return base.HandleSingleTouchBegan(touch);
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00069F1B File Offset: 0x0006811B
	public override void HandleSingleTouchMoved(FTouch touch)
	{
		if (this.activeVCRButton == null)
		{
			base.HandleSingleTouchMoved(touch);
			return;
		}
		this.activeVCRButton.HandleSingleTouchMoved(touch);
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00069F39 File Offset: 0x00068139
	public override void HandleSingleTouchEnded(FTouch touch)
	{
		if (this.activeVCRButton == null)
		{
			base.HandleSingleTouchEnded(touch);
			return;
		}
		this.activeVCRButton.HandleSingleTouchEnded(touch);
		this.activeVCRButton = null;
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00069F5E File Offset: 0x0006815E
	public override void HandleSingleTouchCanceled(FTouch touch)
	{
		if (this.activeVCRButton == null)
		{
			base.HandleSingleTouchCanceled(touch);
			return;
		}
		this.activeVCRButton.HandleSingleTouchEnded(touch);
		this.activeVCRButton = null;
	}

	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x06001253 RID: 4691 RVA: 0x00069F83 File Offset: 0x00068183
	// (set) Token: 0x06001254 RID: 4692 RVA: 0x00069F8C File Offset: 0x0006818C
	public bool AreVCRControlsVisible
	{
		get
		{
			return this.areVCRControlsVisible;
		}
		set
		{
			if (this.areVCRControlsVisible == value)
			{
				return;
			}
			if (!this.areVCRControlsVisible)
			{
				for (int i = 0; i < this.vcrButtons.Length; i++)
				{
					if (this.vcrButtons[i].y < 0f)
					{
						return;
					}
				}
			}
			this.areVCRControlsVisible = value;
			if (this.areVCRControlsVisible)
			{
				float num = 0f;
				for (int j = 0; j < this.vcrButtons.Length; j++)
				{
					Go.killAllTweensWithTarget(this.vcrButtons[j]);
					this.vcrButtons[j].alpha = 0;
					this.vcrButtons[j].y = num;
					float num2 = (float)j * 0.3f;
					float num3 = -(this.ClockRadius * Main.AspectRatioDelta * ClockWidget.ClockMarginScale + ClockWidget.VCRButtonOffset + ClockWidget.VCRButtonSeparation * Main.AspectRatioDelta * (float)j);
					Go.to(this.vcrButtons[j], 1.3f + num2 - 0.2f, new GoTweenConfig().floatProp("y", num3, false).intProp("alpha", 255, false).setDelay(num2)
						.setEaseType(GoEaseType.ElasticOut));
					num = num3;
					this.AddChild(this.vcrButtons[j]);
					this.vcrButtons[j].MoveToBack();
				}
				return;
			}
			for (int k = 0; k < this.vcrButtons.Length; k++)
			{
				Go.killAllTweensWithTarget(this.vcrButtons[k]);
				Go.to(this.vcrButtons[k], 0.45f, new GoTweenConfig().floatProp("y", 0f, false).setDelay((float)k * 0.25f).setEaseType(GoEaseType.BackIn));
			}
		}
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x0006A13C File Offset: 0x0006833C
	private void UpdateVCRControls(bool isPaused, TimeScale scheduledTimeScale)
	{
		if (!this.areVCRControlsVisible)
		{
			for (int i = 0; i < this.vcrButtons.Length; i++)
			{
				if (this.vcrButtons[i].y == 0f)
				{
					this.vcrButtons[i].RemoveFromContainer();
				}
			}
		}
		VCRButtonType vcrbuttonType = VCRButtonType.PLAY;
		if (isPaused)
		{
			vcrbuttonType = VCRButtonType.PAUSE;
		}
		else if (scheduledTimeScale == TimeScale.Double)
		{
			vcrbuttonType = VCRButtonType.FAST_FORWARD;
		}
		if (vcrbuttonType == this.activeVCRControl)
		{
			return;
		}
		this.ConfigureVCRControls(vcrbuttonType);
	}

	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x06001256 RID: 4694 RVA: 0x0006A1A9 File Offset: 0x000683A9
	// (set) Token: 0x06001257 RID: 4695 RVA: 0x0006A1B1 File Offset: 0x000683B1
	public float PauseColor
	{
		get
		{
			return this.pauseColor;
		}
		set
		{
			this.pauseColor = value;
		}
	}

	// Token: 0x17000533 RID: 1331
	// (get) Token: 0x06001258 RID: 4696 RVA: 0x0006A1BA File Offset: 0x000683BA
	public float DayLabelX
	{
		get
		{
			return this.dayLabel.x;
		}
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x0006A1C7 File Offset: 0x000683C7
	protected override void HandleClick()
	{
		this.AreVCRControlsVisible = !this.AreVCRControlsVisible;
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x0006A1D8 File Offset: 0x000683D8
	private void SetTime(Clock clock)
	{
		if (this.day != clock.DayOfTheWeek)
		{
			this.day = clock.DayOfTheWeek;
			this.dayLabel.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(LocaleDatabase.Instance.CurrentLocale.GetDayLabel(this.day)));
		}
		float num = clock.Hour;
		if (num > 12f)
		{
			num -= 12f;
		}
		this.hourHand.rotation = num / 12f * 360f;
		float num2;
		if (clock.Hour <= 5f)
		{
			num2 = 0f;
		}
		else if (clock.Hour < 7f)
		{
			num2 = (clock.Hour - 5f) / 2f;
		}
		else if (clock.Hour < 17f)
		{
			num2 = 1f;
		}
		else if (clock.Hour < 19f)
		{
			num2 = 1f - (clock.Hour - 17f) / 2f;
		}
		else
		{
			num2 = 0f;
		}
		float num3 = GoEaseCircular.EaseInOut(num2, 0f, 1f, 1f);
		Color32 color = global::UnityEngine.Color.Lerp(global::UI.Constants.BLACK.DayColor, global::UI.Constants.WHITE.DayColor, num3);
		float num4 = GoEaseExponential.EaseInOut(num2, 0f, 1f, 1f);
		Color32 color2 = global::UnityEngine.Color.Lerp(global::UI.Constants.CLOCK_HANDS.DayColor, global::UI.Constants.CLOCK_HANDS.NightColor, num4);
		Color32 color3 = (this.isThemeDark ? global::UI.Constants.BLACK.NightColor : global::UI.Constants.BLACK.DayColor);
		if (this.pauseColor > 0f)
		{
			color = global::UnityEngine.Color.Lerp(color, global::UI.Constants.ERROR_RED.DayColor, this.pauseColor);
			color3 = global::UnityEngine.Color.Lerp(color3, global::UI.Constants.ERROR_RED.DayColor, this.pauseColor);
			color2 = global::UnityEngine.Color.Lerp(color2, global::UI.Constants.CLOCK_HANDS.DayColor, this.pauseColor);
		}
		this.circle.color = color;
		this.face.color = color2;
		this.hourHand.color = color2;
		this.outline.color = color3;
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0006A43C File Offset: 0x0006863C
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.isThemeDark = theme.IsDark;
		this.dayLabel.color = global::UI.Constants.BLACK.GetColor(theme);
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			if (this.vcrButtons[i] != null)
			{
				this.vcrButtons[i].HandleThemeChanged(theme);
			}
		}
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0006A4A0 File Offset: 0x000686A0
	public void HandleLocaleChanged(Locale newLocale)
	{
		this.dayLabel.font = this.DayFont.GetFFont(newLocale);
		this.dayLabel.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(newLocale.GetDayLabel(this.day)));
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x0006A4F0 File Offset: 0x000686F0
	public void SetButtonsMuted(bool muted)
	{
		VCRButton[] array = this.vcrButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].IsAudioSuppressed = muted;
		}
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0006A51C File Offset: 0x0006871C
	private void ConfigureVCRControls(VCRButtonType activeControl)
	{
		this.activeVCRControl = activeControl;
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			this.vcrButtons[i].IsEnabled = activeControl != this.vcrButtons[i].Type;
		}
		if (activeControl != VCRButtonType.PAUSE)
		{
			if (this.pauseColorTween != null)
			{
				this.pauseColorTween.destroy();
			}
			if (this.pauseColor > 0f)
			{
				this.pauseColorTween = Go.to(this, 0.2f, new GoTweenConfig().floatProp("PauseColor", 0f, false).setEaseType(GoEaseType.CircInOut));
			}
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x0006A5B4 File Offset: 0x000687B4
	private void HandleVCRClick(Button button, FTouch touch)
	{
		VCRButton vcrbutton = button as VCRButton;
		if (vcrbutton == null || this.game.HasBreachedTrackedAchievementRestriction(null, true))
		{
			return;
		}
		this.TriggerVCRButtonPress(vcrbutton.Type);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x0006A5E8 File Offset: 0x000687E8
	public void TriggerVCRButtonPress(VCRButtonType buttonType)
	{
		if (buttonType == this.activeVCRControl)
		{
			return;
		}
		if (buttonType == VCRButtonType.PAUSE)
		{
			if (this.pauseColorTween != null)
			{
				this.pauseColorTween.destroy();
			}
			this.pauseColorTween = Go.to(this, 0.2f, new GoTweenConfig().floatProp("PauseColor", 1f, false).setEaseType(GoEaseType.CircInOut));
		}
		if (this.SignalVCRChange != null)
		{
			this.SignalVCRChange(buttonType);
		}
		this.ConfigureVCRControls(buttonType);
	}

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x06001261 RID: 4705 RVA: 0x0006A660 File Offset: 0x00068860
	private bool AreAnyButtonsOver
	{
		get
		{
			for (int i = 0; i < this.vcrButtons.Length; i++)
			{
				if (this.vcrButtons[i].IsOver)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x0006A692 File Offset: 0x00068892
	protected override Rect AdjustHitboxForTolerance(Rect hitbox)
	{
		return base.AdjustHitboxForTolerance(Rect.MinMaxRect(hitbox.xMin - 40f, hitbox.yMin, hitbox.xMax, hitbox.yMax));
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x0006A6C4 File Offset: 0x000688C4
	protected override void HandleLockChanged()
	{
		base.HandleLockChanged();
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			this.vcrButtons[i].IsLocked = base.IsLocked;
		}
	}

	// Token: 0x04000A95 RID: 2709
	private Game game;

	// Token: 0x04000A96 RID: 2710
	private bool isThemeDark;

	// Token: 0x04000A97 RID: 2711
	private float height;

	// Token: 0x04000A98 RID: 2712
	private int day;

	// Token: 0x04000A99 RID: 2713
	private FLabel dayLabel;

	// Token: 0x04000A9A RID: 2714
	private FGeoSprite outline;

	// Token: 0x04000A9B RID: 2715
	private FGeoSprite face;

	// Token: 0x04000A9C RID: 2716
	private FGeoSprite hourHand;

	// Token: 0x04000A9D RID: 2717
	public static float OffscreenTranslation = 250f;

	// Token: 0x04000A9E RID: 2718
	private bool isCondensed;

	// Token: 0x04000A9F RID: 2719
	private bool areVCRControlsVisible;

	// Token: 0x04000AA0 RID: 2720
	private VCRButtonType activeVCRControl;

	// Token: 0x04000AA1 RID: 2721
	private VCRButton[] vcrButtons = new VCRButton[3];

	// Token: 0x04000AA2 RID: 2722
	private VCRButton activeVCRButton;

	// Token: 0x04000AA3 RID: 2723
	private static DeviceVariable<float> VCRButtonScale = new DeviceVariable<float>(new float[] { 0.9f, 1.3f });

	// Token: 0x04000AA4 RID: 2724
	private static DeviceVariable<float> ClockMarginScale = new DeviceVariable<float>(new float[] { 2.2f, 2.75f });

	// Token: 0x04000AA5 RID: 2725
	private static DeviceVariable<float> VCRButtonOffset = new DeviceVariable<float>(new float[] { 0f, 5f });

	// Token: 0x04000AA6 RID: 2726
	private static DeviceVariable<float> VCRButtonSeparation = new DeviceVariable<float>(new float[] { 31f, 52f });

	// Token: 0x04000AA7 RID: 2727
	private float pauseColor;

	// Token: 0x04000AA8 RID: 2728
	private AbstractGoTween pauseColorTween;

	// Token: 0x04000AA9 RID: 2729
	private float vcrDropTimer = -1f;

	// Token: 0x04000AAA RID: 2730
	private static float DROP_DELAY = 8f;

	// Token: 0x04000AAB RID: 2731
	private Vector2 offset;

	// Token: 0x04000AAC RID: 2732
	private const float CLOCK_RADIUS = 19.2f;

	// Token: 0x04000AAD RID: 2733
	private const float MIN_DAYLIGHT_HOUR = 6f;

	// Token: 0x04000AAE RID: 2734
	private const float MAX_DAYLIGHT_HOUR = 18f;

	// Token: 0x04000AAF RID: 2735
	private const float DAYLIGHT_TRANSITION_TIME = 2f;

	// Token: 0x0200019F RID: 415
	// (Invoke) Token: 0x06001266 RID: 4710
	public delegate void VCRDelegate(VCRButtonType type);
}

using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000278 RID: 632
public class OptionsScreen : MenuScreen
{
	// Token: 0x17000734 RID: 1844
	// (get) Token: 0x06001B7C RID: 7036 RVA: 0x000BBE1D File Offset: 0x000BA01D
	private Vector2 RestartPanelPosition
	{
		get
		{
			return this.unmodifiedRestartPanelPosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST) / Main.Instance.AspectScale;
		}
	}

	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x06001B7D RID: 7037 RVA: 0x000BBE44 File Offset: 0x000BA044
	private float SelectOptionWidth
	{
		get
		{
			if (!Main.IsMobile)
			{
				return 230f;
			}
			return 300f;
		}
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x000BBE58 File Offset: 0x000BA058
	public OptionsScreen(Menu menu, Vector2 homePosition, float homeScale)
		: base(menu)
	{
		base.SetBackOption(MenuOption.Home, CardinalDirection.NORTH, KeyCode.Escape);
		Panel panel = new Panel(this.theme, -1f, false, null);
		this.resolutionSelect = panel.AddSelect(StringId.RESOLUTION, new Select.SignalDelegate(this.OnResolution), false, true, 0, 230f, false);
		this.PopulateResolutionOptions();
		this.resolutionTimer = panel.AddTimer(new Vector2(385f, this.resolutionSelect.y), 45f);
		this.resolutionTimer.Completion = 0f;
		this.fullscreen = panel.AddCheckbox(StringId.FULLSCREEN, CheckboxStyle.OPTION, global::UnityEngine.Screen.fullScreen, new Checkbox.SignalDelegate(this.OnFullscreen), -1f, true, 0);
		this.displaySelect = panel.AddSelect(StringId.DISPLAY, new Select.SignalDelegate(this.OnDisplay), false, true, 0, 230f, false);
		int num = Mathf.Max(1, NativeExtensions.getDisplayCount());
		int num2 = Mathf.Min(num - 1, NativeExtensions.getActiveDisplayIndex());
		for (int i = 0; i < num; i++)
		{
			this.displaySelect.AddOption(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, string.Format("{0}", i + 1)), null, i == num2);
		}
		this.languageSelect = panel.AddSelect(StringId.LANGUAGE, new Select.SignalDelegate(this.OnLanguage), true, true, 0, this.SelectOptionWidth, false);
		for (int j = 0; j < LocaleDatabase.Instance.LocaleCount; j++)
		{
			Locale locale = LocaleDatabase.Instance.GetLocale(j);
			if (locale.IsSelectable)
			{
				this.languageSelect.AddOption(new LocalizedString(locale, locale.Name), locale, locale == LocaleDatabase.Instance.CurrentLocale);
			}
		}
		this.nightModeCheckbox = panel.AddCheckbox(StringId.NIGHT_MODE, CheckboxStyle.OPTION, Profile.Instance.IsNightModeOn, new Checkbox.SignalDelegate(this.OnNightMode), -1f, true, 0);
		this.colorblindModeCheckbox = panel.AddCheckbox(StringId.COLORBLIND_MODE, CheckboxStyle.OPTION, Profile.Instance.IsColorblindModeOn, new Checkbox.SignalDelegate(this.OnColorblindMode), -1f, true, 0);
		this.audioSelect = panel.AddSelect(StringId.AUDIO, new Select.SignalDelegate(this.OnAudio), false, true, 0, this.SelectOptionWidth, false);
		this.audioSelect.AddOption(StringId.AUDIO_SILENT, null, true);
		this.audioSelect.AddOption(StringId.AUDIO_MINIMAL, null, true);
		this.audioSelect.AddOption(StringId.AUDIO_FULL, null, true);
		this.volumeSelect = panel.AddSelect(StringId.VOLUME, new Select.SignalDelegate(this.OnVolume), false, true, 0, this.SelectOptionWidth, false);
		this.volumeSelect.AddOption(StringId.AUDIO_SILENT, null, true);
		this.volumeSelect.AddOption(StringId.VOLUME_QUIET, null, true);
		this.volumeSelect.AddOption(StringId.VOLUME_MEDIUM, null, true);
		this.volumeSelect.AddOption(StringId.VOLUME_LOUD, null, true);
		if (Platform.Instance.HasHapticEngine)
		{
			this.hapticCheckbox = panel.AddCheckbox(StringId.VIBRATION, CheckboxStyle.OPTION, Profile.Instance.UseHaptic, new Checkbox.SignalDelegate(this.OnHaptic), -1f, true, 0);
		}
		this.skipTransitionsCheckbox = panel.AddCheckbox(StringId.SKIP_TRANSITIONS, CheckboxStyle.OPTION, Profile.Instance.IsSkippingTransitions, new Checkbox.SignalDelegate(this.OnSkipTransitions), -1f, true, 0);
		this.HandleProfileChanged();
		Platform.Instance.AddInterfaceToOptionsScreen(panel);
		float num3;
		if (Main.IsMobile)
		{
			base.LocalFrame.AddPanel(panel, new Vector2(0f, 0f));
			num3 = -550f;
		}
		else
		{
			base.LocalFrame.AddPanel(panel, new Vector2(40f, 0f));
			num3 = -740f;
		}
		base.Scale = homeScale;
		base.Position = homePosition + new Vector2(0f, Mathf.Min(Futile.screen.height / homeScale, num3));
		this.restartPanel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = (Main.IsMobile ? ButtonFlags.DEFAULT : ButtonFlags.SECONDARY);
		bool flag = !Main.IsMobile;
		if (this.ShouldPlaceGuideButtonFirst(buttonFlags))
		{
			this.faqButton = this.restartPanel.AddButton(StringId.GUIDE, buttonFlags, flag ? new Icon(this.theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 0) : null, new Button.TouchEventDelegate(this.OnFAQ), 1f, KeyCode.None, 1, true);
			this.restartPanel.AddButton(StringId.TUTORIAL, buttonFlags, flag ? new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 0) : null, new Button.TouchEventDelegate(this.OnReplayTutorial), 1f, KeyCode.None, 0, true);
		}
		else
		{
			this.restartPanel.AddButton(StringId.TUTORIAL, buttonFlags, flag ? new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 0) : null, new Button.TouchEventDelegate(this.OnReplayTutorial), 1f, KeyCode.None, 0, true);
			this.faqButton = this.restartPanel.AddButton(StringId.GUIDE, buttonFlags, flag ? new Icon(this.theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 0) : null, new Button.TouchEventDelegate(this.OnFAQ), 1f, KeyCode.None, 1, true);
		}
		this.restartPanel.Build(0.5f, 0.5f);
		this.unmodifiedRestartPanelPosition = new Vector2((Futile.screen.halfWidth - this.restartPanel.Dimensions.width * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale, -((Futile.screen.halfHeight - global::UI.Screen.MARGIN) / Main.Instance.AspectScale - this.restartPanel.Dimensions.height * 0.5f));
		base.LocalFrame.AddPanel(this.restartPanel, this.RestartPanelPosition);
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x000BC490 File Offset: 0x000BA690
	public override void Update(TimeInterval time)
	{
		if (this.isResolutionChangePending)
		{
			this.resolutionChangeTimer -= time.Delta;
			if (this.resolutionChangeTimer <= 0f)
			{
				this.ApplyResolutionChange();
			}
			else
			{
				this.resolutionTimer.Completion = 1f - this.resolutionChangeTimer / 2f;
			}
		}
		if (this.faqBounceTimer > 0f)
		{
			this.faqBounceTimer -= time.Delta;
			if (this.faqBounceTimer <= 0f)
			{
				this.faqButton.Pulse();
				this.faqBounceTimer = 3f;
			}
		}
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x000BC52D File Offset: 0x000BA72D
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		if (this.restartPanel != null)
		{
			this.restartPanel.SetPosition(this.RestartPanelPosition);
		}
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000BC550 File Offset: 0x000BA750
	public override void HandleProfileChanged()
	{
		Profile instance = Profile.Instance;
		if (this.languageSelect != null)
		{
			this.languageSelect.SelectOptionWithData(LocaleDatabase.Instance.GetLocale(instance.LocaleId));
		}
		this.nightModeCheckbox.IsChecked = instance.IsNightModeOn;
		this.colorblindModeCheckbox.IsChecked = instance.IsColorblindModeOn;
		this.skipTransitionsCheckbox.IsChecked = instance.IsSkippingTransitions;
		if (this.hapticCheckbox != null)
		{
			this.hapticCheckbox.IsChecked = instance.UseHaptic;
		}
		if (!Profile.Instance.IsAudioOn)
		{
			this.audioSelect.SelectionIndex = 0;
		}
		else
		{
			this.audioSelect.SelectionIndex = (Profile.Instance.IsAudioMinimal ? 1 : 2);
		}
		if (Profile.Instance.Volume == 3)
		{
			this.volumeSelect.SelectionIndex = 0;
			return;
		}
		this.volumeSelect.SelectionIndex = Profile.Instance.Volume + 1;
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000BC639 File Offset: 0x000BA839
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.faqBounceTimer = (float)(Profile.Instance.IsTipRequired(FAQTip.Type) ? 3 : (-1));
		this.ConfigureDisplayOptions();
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x000BC664 File Offset: 0x000BA864
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		Profile.Instance.Save();
		Profile.Instance.SaveLocal();
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x000BC684 File Offset: 0x000BA884
	private bool ShouldPlaceGuideButtonFirst(ButtonFlags flags)
	{
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.restartPanel.GetButtonFont(flags);
		return currentLocale.GetString(StringId.GUIDE).GetWidth(buttonFont) < currentLocale.GetString(StringId.TUTORIAL).GetWidth(buttonFont);
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x000BC6E0 File Offset: 0x000BA8E0
	private void PopulateResolutionOptions()
	{
		this.resolutionSelect.Clear();
		int resolutionIndex = this.ResolutionIndex;
		List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
		this.width = resolutions[resolutionIndex].Width;
		this.height = resolutions[resolutionIndex].Height;
		for (int i = 0; i < resolutions.Count; i++)
		{
			this.resolutionSelect.AddOption(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, string.Format("{0}x{1}", resolutions[i].Width, resolutions[i].Height)), null, i == resolutionIndex);
		}
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x000BC788 File Offset: 0x000BA988
	private void ConfigureDisplayOptions()
	{
		this.resolutionSelect.SelectionIndex = this.ResolutionIndex;
		this.fullscreen.IsChecked = global::UnityEngine.Screen.fullScreen;
		if (this.displaySelect != null)
		{
			this.displaySelect.SelectionIndex = this.DisplayIndex;
			this.display = -1;
		}
	}

	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x06001B87 RID: 7047 RVA: 0x000BC7D8 File Offset: 0x000BA9D8
	private int ResolutionIndex
	{
		get
		{
			int num = (int)Futile.screen.pixelWidth;
			int num2 = (int)Futile.screen.pixelHeight;
			int num3 = -1;
			int num4 = -1;
			List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
			for (int i = 0; i < resolutions.Count; i++)
			{
				int num5 = Math.Abs(num - resolutions[i].Width) + Math.Abs(num2 - resolutions[i].Height);
				if (num4 == -1 || num5 < num4)
				{
					num3 = i;
					num4 = num5;
					if (num4 == 0)
					{
						break;
					}
				}
			}
			return num3;
		}
	}

	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x06001B88 RID: 7048 RVA: 0x000BC85E File Offset: 0x000BAA5E
	private int DisplayIndex
	{
		get
		{
			return Mathf.Max(0, Mathf.Min(NativeExtensions.getDisplayCount() - 1, NativeExtensions.getActiveDisplayIndex()));
		}
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x000BC878 File Offset: 0x000BAA78
	private void UpdateResolutionChange()
	{
		this.isResolutionChangePending = false;
		if (this.width != global::UnityEngine.Screen.width || this.height != global::UnityEngine.Screen.height)
		{
			this.isResolutionChangePending = true;
		}
		if (this.isResolutionChangePending)
		{
			this.resolutionChangeTimer = 2f;
			return;
		}
		this.resolutionTimer.Completion = 0f;
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000BC8D4 File Offset: 0x000BAAD4
	private void ApplyResolutionChange()
	{
		Main.Instance.SetResolution(this.width, this.height, this.fullscreen.IsChecked, this.display);
		this.isResolutionChangePending = false;
		this.display = -1;
		this.resolutionTimer.Completion = 0f;
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000BC928 File Offset: 0x000BAB28
	private void OnResolution(Select select)
	{
		List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
		int selectionIndex = select.SelectionIndex;
		if (selectionIndex >= 0 && selectionIndex < resolutions.Count)
		{
			this.width = resolutions[selectionIndex].Width;
			this.height = resolutions[selectionIndex].Height;
		}
		this.UpdateResolutionChange();
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000BC97C File Offset: 0x000BAB7C
	private void OnFullscreen(Checkbox checkbox)
	{
		List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
		int num = resolutions.Count - 1;
		if (checkbox.IsChecked)
		{
			if (num >= 0 && num < resolutions.Count)
			{
				this.width = resolutions[num].Width;
				this.height = resolutions[num].Height;
			}
		}
		else if (num >= 0 && num < resolutions.Count && resolutions[num].Height > 0)
		{
			float num2 = (float)(resolutions[num].Width / resolutions[num].Height);
			int num3 = -1;
			for (int i = 0; i < resolutions.Count; i++)
			{
				if (i != num && resolutions[i].Width < resolutions[num].Width && resolutions[i].Height > 0 && Mathf.Approximately((float)(resolutions[i].Width / resolutions[i].Height), num2) && (num3 == -1 || resolutions[num3].Width < resolutions[i].Width))
				{
					num3 = i;
				}
			}
			if (num3 >= 0)
			{
				this.width = resolutions[num3].Width;
				this.height = resolutions[num3].Height;
			}
		}
		this.ApplyResolutionChange();
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x000BCADA File Offset: 0x000BACDA
	private void OnDisplay(Select select)
	{
		this.display = select.SelectionIndex;
		this.ApplyResolutionChange();
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x000BCAF0 File Offset: 0x000BACF0
	private void OnLanguage(Select select)
	{
		if (select.Selection == null)
		{
			return;
		}
		Locale locale = select.Selection.Data as Locale;
		if (locale != null)
		{
			global::Metro.Debug.Log("Selecting language {0} on frame {1}", new object[]
			{
				locale.Id,
				Time.frameCount
			});
			Profile.Instance.LocaleId = locale.Id;
		}
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x000BCB50 File Offset: 0x000BAD50
	private void OnHaptic(Checkbox checkbox)
	{
		Profile.Instance.UseHaptic = checkbox.IsChecked;
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x00084061 File Offset: 0x00082261
	private void OnNightMode(Checkbox checkbox)
	{
		Profile.Instance.IsNightModeOn = checkbox.IsChecked;
	}

	// Token: 0x06001B91 RID: 7057 RVA: 0x000BCB62 File Offset: 0x000BAD62
	private void OnColorblindMode(Checkbox checkbox)
	{
		Profile.Instance.IsColorblindModeOn = checkbox.IsChecked;
	}

	// Token: 0x06001B92 RID: 7058 RVA: 0x000BCB74 File Offset: 0x000BAD74
	private void OnSkipTransitions(Checkbox checkbox)
	{
		Profile.Instance.IsSkippingTransitions = checkbox.IsChecked;
		if (checkbox.IsChecked)
		{
			base.Menu.HomeScreen.Frame.Reset(false);
		}
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x000BCBA4 File Offset: 0x000BADA4
	private void OnAudio(Select select)
	{
		Profile.Instance.IsAudioOn = select.SelectionIndex != 0;
		Profile.Instance.IsAudioMinimal = select.SelectionIndex != 2;
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x000BCBCF File Offset: 0x000BADCF
	private void OnVolume(Select select)
	{
		if (select.SelectionIndex == 0)
		{
			Profile.Instance.Volume = 3;
			return;
		}
		Profile.Instance.Volume = select.SelectionIndex - 1;
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x000BCBF8 File Offset: 0x000BADF8
	private void OnReplayTutorial(Button button, FTouch touch)
	{
		Profile.Instance.ResetTips();
		base.Menu.StartGame(new Game(GameMode.CLASSIC, new Scenario(ScenarioDatabase.Instance["tutorial"]), new City(CityDatabase.Instance["tutorial"], null, 0, false, true), null, false));
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x000BCC4E File Offset: 0x000BAE4E
	private void OnFAQ(Button button, FTouch touch)
	{
		this.faqBounceTimer = -1f;
		base.Menu.Option = MenuOption.FAQ;
	}

	// Token: 0x040012FC RID: 4860
	private int width;

	// Token: 0x040012FD RID: 4861
	private int height;

	// Token: 0x040012FE RID: 4862
	private int display = -1;

	// Token: 0x040012FF RID: 4863
	private bool isResolutionChangePending;

	// Token: 0x04001300 RID: 4864
	private float resolutionChangeTimer;

	// Token: 0x04001301 RID: 4865
	private const float RESOLUTION_CHANGE_DURATION = 2f;

	// Token: 0x04001302 RID: 4866
	private Select resolutionSelect;

	// Token: 0x04001303 RID: 4867
	private Checkbox fullscreen;

	// Token: 0x04001304 RID: 4868
	private Select displaySelect;

	// Token: 0x04001305 RID: 4869
	private TimerSprite resolutionTimer;

	// Token: 0x04001306 RID: 4870
	private Select languageSelect;

	// Token: 0x04001307 RID: 4871
	private Checkbox hapticCheckbox;

	// Token: 0x04001308 RID: 4872
	private const int FAQ_BUTTON_BOUNCE_DELAY = 3;

	// Token: 0x04001309 RID: 4873
	private Checkbox nightModeCheckbox;

	// Token: 0x0400130A RID: 4874
	private Checkbox colorblindModeCheckbox;

	// Token: 0x0400130B RID: 4875
	private Checkbox skipTransitionsCheckbox;

	// Token: 0x0400130C RID: 4876
	private Select audioSelect;

	// Token: 0x0400130D RID: 4877
	private Select volumeSelect;

	// Token: 0x0400130E RID: 4878
	private Panel restartPanel;

	// Token: 0x0400130F RID: 4879
	private AnimButton faqButton;

	// Token: 0x04001310 RID: 4880
	private float faqBounceTimer = -1f;

	// Token: 0x04001311 RID: 4881
	private Vector2 unmodifiedRestartPanelPosition = Vector2.zero;
}

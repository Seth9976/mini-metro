using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200027C RID: 636
public class ResumeScreen : MenuScreen, ILocalized
{
	// Token: 0x06001BCB RID: 7115 RVA: 0x000BF824 File Offset: 0x000BDA24
	public ResumeScreen(Menu menu)
		: base(menu)
	{
		this.textColor = new CircadianColor(global::UI.Constants.BLACK.DayColor, global::UI.Constants.BLACK.NightColor);
		this.backgroundColor = new CircadianColor(global::UI.Constants.CITY_BACKGROUND.DayColor, global::UI.Constants.CITY_BACKGROUND.NightColor);
		this.iconColor = new CircadianColor(global::UI.Constants.WHITE.DayColor, global::UI.Constants.WHITE.NightColor);
		base.Scale = 0.65f;
		base.Rotation = 45f;
		base.SetBackOption(MenuOption.Home, CardinalDirection.WEST, KeyCode.Escape);
		this.highlightRectangle = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 0, FInstancedGeoShader.Standard);
		this.highlightRectangle.color = global::UI.Constants.CITY_BACKGROUND;
		this.highlightRectangle.scaleX = ResumeScreen.HighlightDimensions.x;
		this.highlightRectangle.scaleY = ResumeScreen.HighlightDimensions.y;
		this.highlightRectangle.x = ResumeScreen.HighlightPosition.x;
		this.highlightRectangle.y = ResumeScreen.HighlightPosition.y;
		base.LocalFrame.AddChild(this.highlightRectangle);
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		this.infoPanel = new FContainer();
		this.infoPanel.SetPosition(ResumeScreen.InfoPanelPosition);
		this.metadataFont = ResumeScreen.MetadataFont;
		this.deviceLabel = new Label(this.theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, "iPhone 12 Pro Max"), this.metadataFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.deviceLabel.BackgroundColor = this.backgroundColor;
		this.deviceLabel.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.deviceLabel.SetPosition(flag ? ResumeScreen.MetadataLabelRightPosition : ResumeScreen.MetadataLabelPosition);
		this.infoPanel.AddChild(this.deviceLabel);
		this.dateLabel = new Label(this.theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, "date"), this.metadataFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.dateLabel.BackgroundColor = this.backgroundColor;
		this.dateLabel.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.dateLabel.SetPosition(this.DateLabelPosition);
		this.infoPanel.AddChild(this.dateLabel);
		this.timeLabel = new Label(this.theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, "time"), this.metadataFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.timeLabel.BackgroundColor = this.backgroundColor;
		this.timeLabel.alignment = (flag ? FLabelAlignment.Right : FLabelAlignment.Left);
		this.timeLabel.SetPosition(this.TimeLabelPosition);
		this.infoPanel.AddChild(this.timeLabel);
		this.UpdateMetadataLabels();
		this.deleteButton = new IconCircleButton(this.theme, Icon.Type.DELETE_RUBBISH_BIN, this.iconColor, this.buttonContext, true, 0, 1f, 2.2f);
		this.deleteButton.SetPosition(flag ? ResumeScreen.DeleteButtonPositionRight : ResumeScreen.DeleteButtonPosition);
		this.deleteButton.scale = ResumeScreen.DeleteButtonScale;
		this.deleteButton.Color = global::UI.Constants.BLACK;
		this.deleteButton.SignalPress += this.OnDelete;
		this.infoPanel.AddChild(this.deleteButton);
		base.LocalFrame.AddChild(this.infoPanel);
		this.playPanel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = this.GetButtonFlags(ButtonFlags.MEDIUMLARGE);
		this.resumeButton = this.playPanel.AddButton(StringId.RESUME, buttonFlags, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnPlay), 1f, KeyCode.Return, 0, true);
		this.resumeButton.AudioProfile = UIAudioProfile.StartGame;
		this.resumeButton.SignalMouseIn += this.OnButtonOver;
		this.resumeButton.SignalMouseOut += this.OnButtonOut;
		this.resumeButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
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
		Vector2 localPosition = base.GetLocalPosition(cityButtonLocations[0], ResumeScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(cityButtonLocations[1], ResumeScreen.stationOffset);
		this.scrollPanel = this.playPanel.AddScrollPanel(localPosition, localPosition2);
		this.scrollPanel.SignalPosition += this.UpdatePosition;
		this.scrollPanel.SignalDocking += this.OnDock;
		this.scrollPanel.SignalScrollStart += this.OnScrollStart;
		this.scrollPanel.SignalScrollEnd += this.OnScrollEnd;
		this.playPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.playPanel);
		this.RepositionPanels();
		Station hostStation = base.Menu.City.GetHostStation(MenuOption.City);
		base.SetPosition(hostStation, ResumeScreen.stationOffset);
		this.origin = base.Position;
		this.deleteConfirmationPopup = new ConfirmationPopupScreen(menu, base.Scale, StringId.DELETE_SAVED_GAME_CONFIRM, new Action(this.OnDeleteConfirmed), new Action(this.OnDeleteCanceled));
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x06001BCC RID: 7116 RVA: 0x000BFE9F File Offset: 0x000BE09F
	private Vector2 DateLabelPosition
	{
		get
		{
			return this.deviceLabel.GetPosition() - new Vector2(0f, this.deviceLabel.font.lineHeight * this.deviceLabel.font.LineHeightScale);
		}
	}

	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000BFEDC File Offset: 0x000BE0DC
	private Vector2 TimeLabelPosition
	{
		get
		{
			return this.deviceLabel.GetPosition() - new Vector2(0f, this.deviceLabel.font.lineHeight * this.deviceLabel.font.LineHeightScale * 2f);
		}
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x000BFF2C File Offset: 0x000BE12C
	private ButtonFlags GetButtonFlags(ButtonFlags defaultFlags)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			return ButtonFlags.SMALL;
		}
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.playPanel.GetButtonFont(defaultFlags);
		float width = currentLocale.GetString(StringId.RESUME).GetWidth(buttonFont);
		float num = Futile.screen.halfWidth / Main.Instance.AspectScale - ResumeScreen.HighlightDimensions.x / Main.Instance.AspectScale;
		if (width <= num * 0.5f)
		{
			return defaultFlags;
		}
		return ButtonFlags.SMALL;
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x000BFFB8 File Offset: 0x000BE1B8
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
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			float num2 = Math.Abs(base.GetLocalPosition(this.ButtonPositionToLocal(this.resumeGameButtons[i].GetPosition()), ResumeScreen.stationScrollOffset).x - position.x);
			if (cityButton == null || num2 < num)
			{
				cityButton = this.resumeGameButtons[i];
				num = num2;
			}
		}
		if (cityButton != null)
		{
			this.FocusCity(cityButton, true);
		}
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x000C005F File Offset: 0x000BE25F
	private void OnDock(int city)
	{
		this.resumeGameButtons[city].Dock(true);
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x000C0073 File Offset: 0x000BE273
	private void OnScrollStart()
	{
		this.backPanel.IsLocked = true;
		if (this.deleteButton != null)
		{
			this.deleteButton.IsLocked = true;
		}
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x000C0098 File Offset: 0x000BE298
	private void OnScrollEnd(bool organic)
	{
		this.backPanel.IsLocked = false;
		if (this.deleteButton != null)
		{
			this.deleteButton.IsLocked = false;
		}
		if (organic)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.selection, null, -1f, GameScreen.None, false));
		}
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000C00EC File Offset: 0x000BE2EC
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.hotloadArchives && !this.isConfirmingDelete && !this.scrollPanel.IsPressed && this.scrollPanel.IsStopped && this.hasTransitionedIn)
		{
			this.hotloadArchives = false;
			if (!this.BuildCityPanel(true))
			{
				base.Menu.Option = base.GetBackOption();
			}
		}
		this.buttonContext.Update();
		if (this.selection == null && this.resumeGameButtons.Count > 0)
		{
			int num = Mathf.Clamp(this.previousSelectedCityIndex, 0, this.resumeGameButtons.Count - 1);
			this.SelectCity(this.resumeGameButtons[num], false);
			this.previousSelectedCityIndex = -1;
		}
		this.UpdateInfoPanel();
		if (this.resumeGameButtons.Count <= 0)
		{
			return;
		}
		CityButton cityButton = null;
		float num2 = -1f;
		Vector2 vector = this.origin - this.ButtonPositionToLocal(this.resumeGameButtons[0].GetPosition());
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			CityButton cityButton2 = this.resumeGameButtons[i];
			Vector2 vector2 = this.ButtonPositionToLocal(cityButton2.GetPosition());
			float num3 = 1000f;
			if (this.scrollPanel.TargetSnapPoint == -1 || this.scrollPanel.TargetSnapPoint == i || cityButton2.WasFocus)
			{
				num3 = (vector2 - base.Menu.City.Position + vector).magnitude;
			}
			if (this.lockFocusToSelection && this.selection == cityButton2)
			{
				num3 = 0f;
			}
			cityButton2.FocalDistance = num3;
			if (cityButton == null || num2 > num3)
			{
				cityButton = cityButton2;
				num2 = num3;
			}
		}
		float num4 = 0f;
		if (cityButton != null && cityButton.IsAlternate)
		{
			num4 = cityButton.AlphaScale;
		}
		CircadianColor.LerpInto(this.textColor, global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4);
		CircadianColor.LerpInto(this.backgroundColor, global::UI.Constants.CITY_BACKGROUND, global::UI.Constants.ALTERNATE_CITY_BACKGROUND, num4);
		CircadianColor.LerpInto(this.iconColor, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4);
		this.highlightRectangle.color = this.backgroundColor;
		this.deleteButton.SetColor(Color32.Lerp(global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num4), false);
		this.deleteButton.UpdateIconColor();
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
				num5 += this.resumeGameButtons.IndexOf(this.selection);
				if (num5 >= 0 && num5 < this.resumeGameButtons.Count)
				{
					this.SelectCity(this.resumeGameButtons[num5], true);
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.resumeGameButtons[num5], null, -1f, GameScreen.None, false));
				}
			}
		}
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetLocalPosition(base.Menu.City.Position);
		}
		this.deleteConfirmationPopup.Position = base.Position;
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x000C042E File Offset: 0x000BE62E
	public override void FixedUpdate(TimeInterval time)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x000C0444 File Offset: 0x000BE644
	public void SelectCity(CityDefinition cityDefinition, bool tween = false)
	{
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			if (this.resumeGameButtons[i].HasCity(cityDefinition))
			{
				this.SelectCity(this.resumeGameButtons[i], tween);
				this.resumeGameButtons[i].SelectCity(cityDefinition);
				this.UpdateMetadataLabels();
				return;
			}
		}
		if (this.resumeGameButtons.Count > 0)
		{
			this.SelectCity(this.resumeGameButtons[0], tween);
		}
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000C04CC File Offset: 0x000BE6CC
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		Station hostStation = base.Menu.City.GetHostStation(MenuOption.City);
		base.SetPosition(hostStation, ResumeScreen.stationOffset);
		this.BuildCityPanel(false);
		this.previousSelectedCityIndex = -1;
		base.LocalFrame.IsLocked = true;
		base.HandleTransitionIn(previousScreen);
		this.UpdatePlayButtons(Profile.Instance.GameMode);
		this.lockFocusToSelection = true;
		this.hasTransitionedIn = false;
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000C053C File Offset: 0x000BE73C
	public override void HandleTransitionedIn()
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetTouchCoordinates(this.resumeGameButtons[0].LocalToGlobal(new Vector2(0f, 0f)), this.resumeGameButtons[this.resumeGameButtons.Count - 1].LocalToGlobal(new Vector2(0f, 0f)));
			this.scrollPanel.SetNumSnapPoints(this.resumeGameButtons.Count);
		}
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			this.resumeGameButtons[i].IsEnabled = true;
			this.resumeGameButtons[i].HandleTransitionedIn();
		}
		base.LocalFrame.IsLocked = false;
		this.lockFocusToSelection = false;
		if (this.resumeGameButtons.Count == 0 || !Profile.Instance.HasAnySavedGames)
		{
			base.Menu.Option = base.GetBackOption();
		}
		this.hasTransitionedIn = true;
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000C063C File Offset: 0x000BE83C
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			this.resumeGameButtons[i].IsEnabled = false;
			this.resumeGameButtons[i].HandleTransitionOut();
		}
		base.LocalFrame.IsLocked = true;
		this.lockFocusToSelection = true;
		this.hasTransitionedIn = false;
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000C06A3 File Offset: 0x000BE8A3
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001BDA RID: 7130 RVA: 0x000C06B1 File Offset: 0x000BE8B1
	public override void HandleGameArchivesChanged()
	{
		if (base.Menu.Option == MenuOption.Resume)
		{
			this.hotloadArchives = true;
		}
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x000C06CC File Offset: 0x000BE8CC
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		this.deviceLabel.HandleLocaleChanged(newLocale);
		if (this.deleteButton != null)
		{
			bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
			this.deleteButton.SetPosition(flag ? ResumeScreen.DeleteButtonPositionRight : ResumeScreen.DeleteButtonPosition);
		}
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			this.resumeGameButtons[i].HandleLocaleChanged(newLocale);
		}
		this.deleteConfirmationPopup.HandleLocaleChanged(newLocale);
		this.UpdateMetadataLabels();
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x000C0760 File Offset: 0x000BE960
	public override void HandleApplicationLostFocus()
	{
		this.scrollPanel.CancelPress();
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x000C0770 File Offset: 0x000BE970
	private void UpdateInfoPanel()
	{
		if (this.selection != null)
		{
			if (this.infoPanel.alpha == 0)
			{
				this.UpdateMetadataLabels();
			}
			if (this.selection.DockProgress > 0f)
			{
				int num = (int)(this.selection.DockProgress * 255f);
				this.deviceLabel.Opacity = num;
				this.dateLabel.Opacity = num;
				this.timeLabel.Opacity = num;
				this.infoPanel.alpha = num;
			}
			else
			{
				this.infoPanel.alpha = 0;
			}
			this.deleteButton.IsEnabled = true;
			return;
		}
		this.infoPanel.alpha = 0;
		this.deleteButton.IsEnabled = false;
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x000C0824 File Offset: 0x000BEA24
	private bool BuildCityPanel(bool hotload)
	{
		global::Metro.Debug.Log("Building the resume screen's city panel.");
		Profile instance = Profile.Instance;
		if (!instance.HasAnySavedGames)
		{
			global::Metro.Debug.Log("No archived games!");
			return false;
		}
		List<Vector2> cityButtonLocations = base.Menu.City.GetCityButtonLocations();
		Vector2 vector = cityButtonLocations[0];
		Vector2 vector2 = this.LocalToButtonDisplacement(cityButtonLocations[1] - cityButtonLocations[0]);
		if (this.resumeGameButtons.Count > 0)
		{
			vector = this.resumeGameButtons[0].GetPosition();
		}
		else
		{
			vector = this.LocalToButtonPosition(vector);
		}
		int num = -1;
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			if (this.resumeGameButtons[i] == this.selection)
			{
				num = i;
			}
			this.buttonContext.RemoveButton(this.resumeGameButtons[i]);
		}
		this.resumeGameButtons.Clear();
		if (this.cityPanel != null)
		{
			base.GlobalFrame.RemovePanel(this.cityPanel, false);
		}
		this.cityPanel = new Panel(this.theme, -1f, false, this.buttonContext);
		List<GameArchive> list = new List<GameArchive>();
		if (instance.LocalSavedGame != null)
		{
			global::Metro.Debug.Log("Adding the local archived game.");
			list.Add(instance.LocalSavedGame);
		}
		global::Metro.Debug.Log("Adding {0} foreign archived games.", new object[] { instance.ForeignSavedGames.Count });
		list.AddRange(instance.ForeignSavedGames);
		foreach (GameArchive gameArchive in list)
		{
			CityButton cityButton = this.cityPanel.AddResumeGameButton(gameArchive, new Button.TouchEventDelegate(this.OnCity));
			cityButton.SetPosition(vector + vector2 * (float)this.resumeGameButtons.Count);
			cityButton.IsEnabled = false;
			this.resumeGameButtons.Add(cityButton);
		}
		this.cityPanel.Build(0f, 0f);
		base.GlobalFrame.AddPanel(this.cityPanel, Vector2.zero);
		Vector2 localPosition = base.GetLocalPosition(cityButtonLocations[0], ResumeScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(cityButtonLocations[0] + (cityButtonLocations[1] - cityButtonLocations[0]) * (float)(this.resumeGameButtons.Count - 1), ResumeScreen.stationOffset);
		this.scrollPanel.SetLocalCoordinates(localPosition, localPosition2);
		this.scrollPanel.Reset();
		if (hotload)
		{
			this.scrollPanel.SetTouchCoordinates(this.resumeGameButtons[0].LocalToGlobal(new Vector2(0f, 0f)), this.resumeGameButtons[this.resumeGameButtons.Count - 1].LocalToGlobal(new Vector2(0f, 0f)));
			this.scrollPanel.SetNumSnapPoints(this.resumeGameButtons.Count);
			for (int j = 0; j < this.resumeGameButtons.Count; j++)
			{
				this.resumeGameButtons[j].IsEnabled = true;
				this.resumeGameButtons[j].HandleTransitionedIn();
			}
			this.previousSelectedCityIndex = num;
		}
		this.selection = null;
		return true;
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x000C0B88 File Offset: 0x000BED88
	private void UpdatePlayButtons(GameMode newGameMode)
	{
		this.resumeButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, false);
		if (this.selection != null)
		{
			this.resumeButton.IsEnabled = true;
		}
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x000B3088 File Offset: 0x000B1288
	private Vector2 LocalToButtonPosition(Vector2 localPosition)
	{
		return (localPosition - base.Position).GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x000BEC92 File Offset: 0x000BCE92
	private Vector2 LocalToButtonDisplacement(Vector2 localDisplacement)
	{
		return localDisplacement.GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x000C0BB6 File Offset: 0x000BEDB6
	private Vector2 ButtonPositionToLocal(Vector2 buttonPosition)
	{
		return (buttonPosition * base.Scale).GetRotatedVector(base.Rotation * -1f) + this.origin;
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x000C0BE0 File Offset: 0x000BEDE0
	private void RepositionPanels()
	{
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x000C0C8C File Offset: 0x000BEE8C
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.highlightRectangle.color = global::UI.Constants.LIGHT_BEIGE.GetColor(this.theme);
		this.deviceLabel.HandleThemeChanged(theme);
		this.dateLabel.HandleThemeChanged(theme);
		if (this.deleteButton != null)
		{
			this.deleteButton.HandleThemeChanged(theme);
			this.deleteButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		this.deleteConfirmationPopup.HandleThemeChanged(theme);
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x000B32D1 File Offset: 0x000B14D1
	protected void AddCityDetailsPanel(Panel cityDetailsPanel)
	{
		cityDetailsPanel.Build(0f, 0f);
		base.LocalFrame.AddPanel(cityDetailsPanel, new Vector2(-40f, -45f));
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x000C0D10 File Offset: 0x000BEF10
	private void UpdateMetadataLabels()
	{
		if (this.selection != null)
		{
			GameArchive gameArchive = this.selection.GameArchive;
			Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
			this.deviceLabel.isVisible = true;
			this.deviceLabel.SetText(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, DeviceNameLookup.GetDeviceNameFromModel(gameArchive.DeviceModel)));
			this.dateLabel.isVisible = true;
			this.dateLabel.SetText(new LocalizedString(currentLocale, currentLocale.FormatDate(gameArchive.UtcTimestamp.ToLocalTime())));
			this.timeLabel.isVisible = true;
			this.timeLabel.SetText(new LocalizedString(currentLocale, currentLocale.FormatTime(gameArchive.UtcTimestamp.ToLocalTime())));
			bool flag = currentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT;
			if (flag)
			{
				this.deviceLabel.SetPosition(ResumeScreen.MetadataLabelPosition);
			}
			else
			{
				this.deviceLabel.SetPosition(ResumeScreen.MetadataLabelRightPosition);
			}
			FLabelAlignment flabelAlignment = (flag ? FLabelAlignment.Left : FLabelAlignment.Right);
			this.deviceLabel.alignment = flabelAlignment;
			this.deviceLabel.Font = this.metadataFont;
			this.dateLabel.alignment = flabelAlignment;
			this.dateLabel.SetPosition(this.DateLabelPosition);
			this.timeLabel.alignment = flabelAlignment;
			this.timeLabel.SetPosition(this.TimeLabelPosition);
			return;
		}
		this.deviceLabel.isVisible = false;
		this.dateLabel.isVisible = false;
		this.timeLabel.isVisible = false;
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x000C0E8D File Offset: 0x000BF08D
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
		this.resumeButton.IsEnabled = true;
		return true;
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x000C0ECC File Offset: 0x000BF0CC
	private void SelectCity(CityButton button, bool tween = true)
	{
		int num = 0;
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			if (this.resumeGameButtons[i] == button)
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
		List<Vector2> cityButtonLocations = base.Menu.City.GetCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(cityButtonLocations[num], ResumeScreen.stationOffset);
		this.UpdatePosition(localPosition, 0f, true);
		this.UpdateMetadataLabels();
		for (int j = 0; j < this.resumeGameButtons.Count; j++)
		{
			if (j != num)
			{
				this.resumeGameButtons[j].FocalDistance = 1000f;
				this.resumeGameButtons[j].DockProgress = 0f;
			}
			else
			{
				this.resumeGameButtons[j].FocalDistance = 0f;
				this.resumeGameButtons[j].Dock(false);
			}
		}
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x000C0FED File Offset: 0x000BF1ED
	private void OnPlay(Button button, FTouch touch)
	{
		if (base.Menu.IsTweening)
		{
			return;
		}
		this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		if (this.selection != null)
		{
			this.Play(this.selection.GameArchive);
		}
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x000C1028 File Offset: 0x000BF228
	private void Play(GameArchive archive)
	{
		for (int i = 0; i < this.resumeGameButtons.Count; i++)
		{
			this.resumeGameButtons[i].WasFocus = false;
			this.resumeGameButtons[i].IsEnabled = false;
		}
		base.Menu.StartGame(new Game(archive, false));
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x000C10C8 File Offset: 0x000BF2C8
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

	// Token: 0x06001BEC RID: 7148 RVA: 0x000C111F File Offset: 0x000BF31F
	private void OnButtonOver(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = true;
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000C112D File Offset: 0x000BF32D
	private void OnButtonOut(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = false;
	}

	// Token: 0x06001BEE RID: 7150 RVA: 0x000C113B File Offset: 0x000BF33B
	private void OnDelete(Button button, FTouch touch)
	{
		if (this.selection == null)
		{
			return;
		}
		this.isConfirmingDelete = true;
		this.deleteButton.IsLocked = true;
		this.deleteConfirmationPopup.Show();
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x000C1164 File Offset: 0x000BF364
	private void OnDeleteConfirmed()
	{
		this.isConfirmingDelete = false;
		this.deleteConfirmationPopup.Hide();
		this.deleteButton.IsLocked = false;
		if (this.selection != null)
		{
			Profile.Instance.DeleteArchivedGame(this.selection.GameArchive);
		}
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x000C11A1 File Offset: 0x000BF3A1
	private void OnDeleteCanceled()
	{
		this.isConfirmingDelete = false;
		this.deleteConfirmationPopup.Hide();
		this.deleteButton.IsLocked = false;
	}

	// Token: 0x0400135E RID: 4958
	private Vector2 origin;

	// Token: 0x0400135F RID: 4959
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x04001360 RID: 4960
	private Panel cityPanel;

	// Token: 0x04001361 RID: 4961
	private LabelButton resumeButton;

	// Token: 0x04001362 RID: 4962
	private List<CityButton> resumeGameButtons = new List<CityButton>();

	// Token: 0x04001363 RID: 4963
	private CityButton selection;

	// Token: 0x04001364 RID: 4964
	private bool lockFocusToSelection;

	// Token: 0x04001365 RID: 4965
	private FContainer infoPanel;

	// Token: 0x04001366 RID: 4966
	private Label deviceLabel;

	// Token: 0x04001367 RID: 4967
	private Label dateLabel;

	// Token: 0x04001368 RID: 4968
	private Label timeLabel;

	// Token: 0x04001369 RID: 4969
	private IconCircleButton deleteButton;

	// Token: 0x0400136A RID: 4970
	private Panel playPanel;

	// Token: 0x0400136B RID: 4971
	private ScrollPanel scrollPanel;

	// Token: 0x0400136C RID: 4972
	private CircadianColor textColor;

	// Token: 0x0400136D RID: 4973
	private CircadianColor backgroundColor;

	// Token: 0x0400136E RID: 4974
	private CircadianColor iconColor;

	// Token: 0x0400136F RID: 4975
	private FInstancedGeoSprite highlightRectangle;

	// Token: 0x04001370 RID: 4976
	private global::Font metadataFont;

	// Token: 0x04001371 RID: 4977
	private ConfirmationPopupScreen deleteConfirmationPopup;

	// Token: 0x04001372 RID: 4978
	private bool isConfirmingDelete;

	// Token: 0x04001373 RID: 4979
	private bool hotloadArchives;

	// Token: 0x04001374 RID: 4980
	private int previousSelectedCityIndex;

	// Token: 0x04001375 RID: 4981
	private bool hasTransitionedIn;

	// Token: 0x04001376 RID: 4982
	private static DeviceVariable<Vector2> stationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(109f, -148f),
		new Vector2(109f, -181f)
	});

	// Token: 0x04001377 RID: 4983
	private static Vector2 stationScrollOffset = new Vector2(0f, 0f);

	// Token: 0x04001378 RID: 4984
	private static DeviceVariable<Vector2> HighlightDimensions = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(118f, 275f),
		new Vector2(140f, 318f)
	});

	// Token: 0x04001379 RID: 4985
	private static DeviceVariable<Vector2> HighlightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 4f)
	});

	// Token: 0x0400137A RID: 4986
	private static DeviceVariable<Vector2> InfoPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-102f, -215f),
		new Vector2(-118f, -245f)
	});

	// Token: 0x0400137B RID: 4987
	private static DeviceVariable<global::Font> MetadataFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica18
	});

	// Token: 0x0400137C RID: 4988
	private static DeviceVariable<Vector2> MetadataLabelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-2f, 6f),
		new Vector2(-1f, 13f)
	});

	// Token: 0x0400137D RID: 4989
	private static DeviceVariable<Vector2> MetadataLabelRightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(204f, 6f),
		new Vector2(232f, 13f)
	});

	// Token: 0x0400137E RID: 4990
	private static DeviceVariable<float> DeleteButtonScale = new DeviceVariable<float>(new float[] { 1.2f, 1.8f });

	// Token: 0x0400137F RID: 4991
	private static DeviceVariable<Vector2> DeleteButtonPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(175f, -10f),
		new Vector2(203f, -8f)
	});

	// Token: 0x04001380 RID: 4992
	private static DeviceVariable<Vector2> DeleteButtonPositionRight = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(30f, -10f),
		new Vector2(38f, -8f)
	});
}

using System;
using UI;
using UnityEngine;

// Token: 0x02000277 RID: 631
public class ModeScreen : MenuScreen, IGameModeListener
{
	// Token: 0x06001B6C RID: 7020 RVA: 0x000BB1F0 File Offset: 0x000B93F0
	public ModeScreen(Menu menu)
		: base(menu)
	{
		base.SetBackOption(MenuOption.City, CardinalDirection.NORTH, KeyCode.Escape);
		Panel panel = new Panel(this.theme, -1f, true, null);
		this.classicButton = panel.AddRadioButton(StringId.CLASSIC, menu.GetModeColor(GameMode.CLASSIC, false), ButtonFlags.RADIO | ButtonFlags.LARGE, new Button.TouchEventDelegate(this.OnClassic), 0.5f, KeyCode.None);
		this.classicButton.SignalMouseIn += this.OnHoverChange;
		this.classicButton.SignalMouseOut += this.OnHoverChange;
		this.extremeButton = panel.AddRadioButton(StringId.EXTREME, menu.GetModeColor(GameMode.EXTREME, false), ButtonFlags.RADIO | ButtonFlags.LARGE, new Button.TouchEventDelegate(this.OnExtreme), 0.5f, KeyCode.None);
		this.extremeButton.SignalMouseIn += this.OnHoverChange;
		this.extremeButton.SignalMouseOut += this.OnHoverChange;
		if (Main.IsModeSupported(GameMode.ZEN))
		{
			this.zenButton = panel.AddRadioButton(StringId.ZEN, menu.GetModeColor(GameMode.ZEN, false), ButtonFlags.RADIO | ButtonFlags.LARGE, new Button.TouchEventDelegate(this.OnZen), 0.5f, KeyCode.None);
			this.zenButton.SignalMouseIn += this.OnHoverChange;
			this.zenButton.SignalMouseOut += this.OnHoverChange;
		}
		if (Main.IsModeSupported(GameMode.SANDBOX))
		{
			this.sandboxButton = panel.AddRadioButton(StringId.SANDBOX, menu.GetModeColor(GameMode.SANDBOX, false), ButtonFlags.RADIO | ButtonFlags.LARGE, new Button.TouchEventDelegate(this.OnSandbox), 0.5f, KeyCode.None);
			this.sandboxButton.SignalMouseIn += this.OnHoverChange;
			this.sandboxButton.SignalMouseOut += this.OnHoverChange;
		}
		panel.AddWhitespace(ModeScreen.DescriptionSpacing);
		this.description = panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), ModeScreen.DescriptionFont, TextJustification.DontBreak, 4f, 4f);
		this.description.alignment = FLabelAlignment.Center;
		this.description.anchorY = 0.5f;
		panel.Build(0f, 0.5f);
		base.LocalFrame.AddPanel(panel, ModeScreen.ButtonPanelPosition);
		base.Scale = ModeScreen.ScreenScale;
		this.UpdateDescription();
		if (Profile.Instance.GameMode == GameMode.ZEN && this.zenButton != null)
		{
			this.zenButton.IsSelected = true;
		}
		else if (Profile.Instance.GameMode == GameMode.EXTREME && this.extremeButton != null)
		{
			this.extremeButton.IsSelected = true;
		}
		else if (Profile.Instance.GameMode == GameMode.SANDBOX && this.sandboxButton != null)
		{
			this.sandboxButton.IsSelected = true;
		}
		else
		{
			this.classicButton.IsSelected = true;
		}
		this.onScreenStation = menu.City.City.GetStationByTag("mode.onscreen");
		this.offScreenStation = menu.City.City.GetStationByTag("mode.offscreen");
		this.onScreenStation.AreSpawnsSuppressed = true;
		this.offScreenStation.AreSpawnsSuppressed = true;
		Profile.Instance.AddGameModeListener(this);
		this.HandleGameModeChanged(Profile.Instance.GameMode);
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000BB538 File Offset: 0x000B9738
	public void ResetModeLine()
	{
		MenuScreen screen = base.Menu.GetScreen(MenuOption.City);
		base.Position = screen.Position + ModeScreen.PositionOffset.GetRotatedVector(-screen.Rotation);
		base.Rotation = screen.Rotation + 45f;
		this.onScreenStation.Position = base.GetLocalPosition(base.Position, ModeScreen.OnscreenStationOffset);
		this.offScreenStation.Position = base.GetLocalPosition(base.Position, ModeScreen.OffscreenStationOffset);
		Line line = base.Menu.City.GetLine(MenuLine.MODE);
		line.IsAnimated = false;
		line.RemoveLink(line[line.Count - 1], false);
		line.RemoveTerminator(line.GetTerminator(0), false);
		line.RemoveTerminator(line.GetTerminator(1), false);
		Link link = line.AddLink(this.onScreenStation, LineDirection.FORWARDS);
		link.End.Station = this.offScreenStation;
		link.Start.Configuration = new LinkStopConfiguration(CardinalDirection.WEST, 0);
		link.End.Configuration = new LinkStopConfiguration(CardinalDirection.EAST, 0);
		line.Start(LineDirection.FORWARDS, null, true, true, false);
		while (line.TrainCount > 0)
		{
			line.RemoveTrain(line.GetTrain(0), false);
		}
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x000BB67C File Offset: 0x000B987C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		if (base.Menu.Option == MenuOption.UgcCity)
		{
			base.SetBackOption(MenuOption.UgcCity, CardinalDirection.NORTH, KeyCode.Escape);
			this.classicButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.CLASSIC, true));
			if (this.zenButton != null)
			{
				this.zenButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.ZEN, true));
			}
			if (this.sandboxButton != null)
			{
				this.sandboxButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.SANDBOX, true));
			}
			this.extremeButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.EXTREME, true));
		}
		else
		{
			base.SetBackOption(MenuOption.City, CardinalDirection.NORTH, KeyCode.Escape);
			this.classicButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.CLASSIC, false));
			if (this.zenButton != null)
			{
				this.zenButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.ZEN, false));
			}
			if (this.sandboxButton != null)
			{
				this.sandboxButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.SANDBOX, false));
			}
			this.extremeButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.EXTREME, false));
		}
		base.HandleTransitionIn(previousScreen);
		float num = 1f;
		if (previousScreen is UgcCityScreen)
		{
			num = Mathf.Max(1f, Main.Instance.AspectRatio / Main.DefaultAspectRatio);
		}
		base.Position = previousScreen.Position + (ModeScreen.PositionOffset * num).GetRotatedVector(-previousScreen.Rotation);
		base.Rotation = previousScreen.Rotation + 45f;
		this.onScreenStation.Position = base.GetLocalPosition(base.Position, ModeScreen.OnscreenStationOffset);
		this.offScreenStation.Position = base.GetLocalPosition(base.Position, ModeScreen.OffscreenStationOffset);
		Line line = base.Menu.City.GetLine(MenuLine.MODE);
		line.IsAnimated = false;
		line.RemoveLink(line[line.Count - 1], false);
		line.RemoveTerminator(line.GetTerminator(0), false);
		line.RemoveTerminator(line.GetTerminator(1), false);
		Link link = line.AddLink(this.onScreenStation, LineDirection.FORWARDS);
		link.End.Station = this.offScreenStation;
		link.Start.Configuration = new LinkStopConfiguration(CardinalDirection.WEST, 0);
		link.End.Configuration = new LinkStopConfiguration(CardinalDirection.EAST, 0);
		line.Start(LineDirection.FORWARDS, null, true, true, false);
		while (line.TrainCount > 0)
		{
			line.RemoveTrain(line.GetTrain(0), false);
		}
		for (int i = 0; i < 4; i++)
		{
			bool flag = false;
			if (base.Menu.Option != MenuOption.UgcCity)
			{
				for (int j = 0; j < CityDatabase.Instance.Count; j++)
				{
					CityDefinition cityDefinition = CityDatabase.Instance[j];
					if (Profile.Instance.GetCityProfile(cityDefinition.Id).IsNewlyUnlocked((GameMode)i))
					{
						flag = true;
						break;
					}
				}
			}
			switch (i)
			{
			case 0:
				this.classicButton.IsNewIndicatorVisible = flag;
				break;
			case 1:
				if (this.zenButton != null)
				{
					this.zenButton.IsNewIndicatorVisible = flag;
				}
				break;
			case 2:
				this.extremeButton.IsNewIndicatorVisible = flag;
				break;
			case 3:
				if (this.sandboxButton != null)
				{
					this.sandboxButton.IsNewIndicatorVisible = flag;
				}
				break;
			}
		}
		this.UpdateDescription();
		line.SetColorIndex(this.GetColorIndexForMode(Profile.Instance.GameMode), false);
		this.HandleGameModeChanged(Profile.Instance.GameMode);
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x000BB9E5 File Offset: 0x000B9BE5
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		Profile.Instance.Save();
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x000BB9FC File Offset: 0x000B9BFC
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.classicButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.CLASSIC, false));
		if (this.zenButton != null)
		{
			this.zenButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.ZEN, false));
		}
		if (this.sandboxButton != null)
		{
			this.sandboxButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.SANDBOX, false));
		}
		this.extremeButton.SetSelectedBackgroundColor(base.Menu.GetModeColor(GameMode.EXTREME, false));
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x000BBA80 File Offset: 0x000B9C80
	public override void HandleProfileChanged()
	{
		Button modeButton = this.GetModeButton(Profile.Instance.GameMode);
		if (modeButton == null)
		{
			return;
		}
		modeButton.IsSelected = true;
		this.UpdateDescription();
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000BBAB0 File Offset: 0x000B9CB0
	public void HandleGameModeChanged(GameMode newGameMode)
	{
		base.Menu.City.GetLine(MenuLine.MODE).ColorIndex = this.GetColorIndexForMode(newGameMode);
		Button modeButton = this.GetModeButton(newGameMode);
		if (modeButton != null && !modeButton.IsSelected)
		{
			modeButton.Click();
			this.UpdateDescription();
		}
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x000BBAFC File Offset: 0x000B9CFC
	private int GetColorIndexForMode(GameMode newGameMode)
	{
		if (base.GetBackOption().Equals(MenuOption.UgcCity) && newGameMode == GameMode.CLASSIC)
		{
			return 5;
		}
		return (int)newGameMode;
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x000BBB2C File Offset: 0x000B9D2C
	private Button GetModeButton(GameMode mode)
	{
		switch (mode)
		{
		case GameMode.CLASSIC:
			return this.classicButton;
		case GameMode.ZEN:
			if (this.zenButton == null)
			{
				return this.classicButton;
			}
			return this.zenButton;
		case GameMode.EXTREME:
			return this.extremeButton;
		case GameMode.SANDBOX:
			if (this.sandboxButton == null)
			{
				return this.classicButton;
			}
			return this.sandboxButton;
		default:
			return null;
		}
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x000BBB8C File Offset: 0x000B9D8C
	private void UpdateDescription()
	{
		StringId stringId;
		if (this.classicButton.IsOver)
		{
			stringId = StringId.CLASSIC_DESCRIPTION;
		}
		else if (this.zenButton != null && this.zenButton.IsOver)
		{
			stringId = StringId.ZEN_DESCRIPTION;
		}
		else if (this.extremeButton.IsOver)
		{
			stringId = StringId.EXTREME_DESCRIPTION;
		}
		else if (this.sandboxButton != null && this.sandboxButton.IsOver)
		{
			stringId = StringId.SANDBOX_DESCRIPTION;
		}
		else if (Profile.Instance.GameMode == GameMode.CLASSIC)
		{
			stringId = StringId.CLASSIC_DESCRIPTION;
		}
		else if (Profile.Instance.GameMode == GameMode.ZEN)
		{
			stringId = StringId.ZEN_DESCRIPTION;
		}
		else if (Profile.Instance.GameMode == GameMode.EXTREME)
		{
			stringId = StringId.EXTREME_DESCRIPTION;
		}
		else
		{
			if (Profile.Instance.GameMode != GameMode.SANDBOX)
			{
				this.description.SetText("", LocaleDatabase.Instance.CurrentLocale.TextDirection);
				return;
			}
			stringId = StringId.SANDBOX_DESCRIPTION;
		}
		this.description.StringKey = new StringKey(stringId, null);
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x000BBC8B File Offset: 0x000B9E8B
	private void OnClassic(Button button, FTouch position)
	{
		Profile.Instance.GameMode = GameMode.CLASSIC;
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x000BBC98 File Offset: 0x000B9E98
	private void OnHoverChange(Button button, FTouch position)
	{
		this.UpdateDescription();
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x000BBCA0 File Offset: 0x000B9EA0
	private void OnZen(Button button, FTouch position)
	{
		Profile.Instance.GameMode = GameMode.ZEN;
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x000BBCAD File Offset: 0x000B9EAD
	private void OnExtreme(Button button, FTouch position)
	{
		Profile.Instance.GameMode = GameMode.EXTREME;
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x000BBCBA File Offset: 0x000B9EBA
	private void OnSandbox(Button button, FTouch position)
	{
		Profile.Instance.GameMode = GameMode.SANDBOX;
	}

	// Token: 0x040012EE RID: 4846
	private RadioButton classicButton;

	// Token: 0x040012EF RID: 4847
	private RadioButton zenButton;

	// Token: 0x040012F0 RID: 4848
	private RadioButton extremeButton;

	// Token: 0x040012F1 RID: 4849
	private RadioButton sandboxButton;

	// Token: 0x040012F2 RID: 4850
	private Label description;

	// Token: 0x040012F3 RID: 4851
	private Station onScreenStation;

	// Token: 0x040012F4 RID: 4852
	private Station offScreenStation;

	// Token: 0x040012F5 RID: 4853
	private static DeviceVariable<float> ScreenScale = new DeviceVariable<float>(new float[] { 0.5f, 0.4f });

	// Token: 0x040012F6 RID: 4854
	private static DeviceVariable<Vector2> PositionOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-350f, -550f),
		new Vector2(-375f, -575f)
	});

	// Token: 0x040012F7 RID: 4855
	private static DeviceVariable<global::Font> DescriptionFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		null,
		FontDatabase.Helvetica24
	});

	// Token: 0x040012F8 RID: 4856
	private static DeviceVariable<Vector2> ButtonPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 40f),
		new Vector2(0f, 100f)
	});

	// Token: 0x040012F9 RID: 4857
	private static DeviceVariable<Vector2> OnscreenStationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -250f),
		new Vector2(0f, -300f)
	});

	// Token: 0x040012FA RID: 4858
	private static DeviceVariable<Vector2> OffscreenStationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -600f),
		new Vector2(0f, -700f)
	});

	// Token: 0x040012FB RID: 4859
	private static DeviceVariable<float> DescriptionSpacing = new DeviceVariable<float>(new float[] { 35f, 45f });
}

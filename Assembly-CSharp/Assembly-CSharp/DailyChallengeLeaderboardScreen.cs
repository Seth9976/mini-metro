using System;
using UI;
using UnityEngine;

// Token: 0x02000264 RID: 612
public class DailyChallengeLeaderboardScreen : MenuScreen, ILocalized
{
	// Token: 0x06001AB9 RID: 6841 RVA: 0x000B5F2C File Offset: 0x000B412C
	public DailyChallengeLeaderboardScreen(Menu menu)
		: base(menu)
	{
		base.SetBackOption(MenuOption.DailyChallenge, CardinalDirection.SOUTH, KeyCode.Escape);
		this.buttonContext = new ButtonContext();
		this.buttonPanel = new Panel(base.Theme, -1f, false, this.buttonContext);
		for (int i = 0; i < 7; i++)
		{
			this.dayScores[i] = new Label(base.Theme, new LocalizedString(LocaleDatabase.Instance.FallbackLocale, ""), DailyChallengeLeaderboardScreen.DayScoreFont, global::UI.Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			this.dayScores[i].anchorY = 1f;
			this.dayScores[i].alignment = FLabelAlignment.Left;
			this.buttonPanel.AddLabel(this.dayScores[i], new Vector2(0f, -304f));
		}
		base.LocalFrame.AddPanel(this.buttonPanel);
		this.leaderboardPanel = new LeaderboardPanel(base.Theme, null);
		this.leaderboardPanel.Build(0.5f, 0f);
		this.leaderboardPanel.SetPosition(0f, DailyChallengeLeaderboardScreen.PanelPosition);
		base.LocalFrame.AddPanel(this.leaderboardPanel);
		base.Scale = 0.7f;
		base.Position = new Vector2(1300f, 600f);
		base.Rotation = 45f;
		this.UpdateDailyChallengeState();
		DailyChallenge.Instance.SignalChange += this.OnDailyChallengeChange;
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x000B60E0 File Offset: 0x000B42E0
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		this.buttonContext.Update();
		this.leaderboardPanel.Update(time);
		this.RepositionScores();
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x000B6108 File Offset: 0x000B4308
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		DailyChallenge instance = DailyChallenge.Instance;
		for (int i = 0; i < 7; i++)
		{
			Leaderboard leaderboard = instance.GetLeaderboard(i);
			if (i <= instance.DayIndex)
			{
				leaderboard.DownloadScores(false);
				leaderboard.Histogram.RequestData();
			}
		}
		this.dayButtons[instance.DayIndex].IsSelected = true;
		this.ShowLeaderboard(instance.GetLeaderboard(instance.DayIndex));
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x000B6177 File Offset: 0x000B4377
	public override void HandleTransitionedIn()
	{
		LeaderboardPanel leaderboardPanel = this.leaderboardPanel;
		if (leaderboardPanel == null)
		{
			return;
		}
		leaderboardPanel.RefreshLeaderboard();
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x000B6189 File Offset: 0x000B4389
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.leaderboardPanel.HandleThemeChanged(theme);
		this.leaderboardPanel.RefreshLeaderboard();
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x000B61A9 File Offset: 0x000B43A9
	public override void HandleLocaleChanged(Locale newLocale)
	{
		this.RepositionButtons();
		this.leaderboardPanel.RefreshLeaderboard();
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x000B61BC File Offset: 0x000B43BC
	private void RepositionButtons()
	{
		if (this.dayButtons[0] == null)
		{
			return;
		}
		float num = 0f;
		for (int i = 0; i < 7; i++)
		{
			this.dayButtons[i].MinWidth = 0f;
			this.dayButtons[i].Font = DailyChallengeLeaderboardScreen.DayButtonFont;
			num = Mathf.Max(num, this.dayButtons[i].Dimensions.width);
		}
		float num2 = (Futile.screen.width - DailyChallengeLeaderboardScreen.Margin * 8f) / 7f;
		if (num > num2)
		{
			num = 0f;
			for (int j = 0; j < 7; j++)
			{
				this.dayButtons[j].Font = DailyChallengeLeaderboardScreen.DayButtonBackupFont;
				num = Mathf.Max(num, this.dayButtons[j].Dimensions.width);
			}
		}
		num = Mathf.Min(num, num2);
		float num3 = num * 7f + DailyChallengeLeaderboardScreen.Margin * 6f;
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		float num4 = num3 * -0.5f;
		for (int k = 0; k < 7; k++)
		{
			this.dayButtons[k].MinWidth = num;
			if (k > 0)
			{
				num4 += num * 0.5f + DailyChallengeLeaderboardScreen.Margin;
			}
			num4 += num * 0.5f;
			int num5 = k;
			if (flag)
			{
				num5 = 6 - k;
			}
			this.dayButtons[num5].x = num4;
		}
		this.RepositionScores();
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x000B6344 File Offset: 0x000B4544
	private void RepositionScores()
	{
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT;
		for (int i = 0; i < 7; i++)
		{
			if (this.dayScores[i] != null && this.dayButtons[i] != null)
			{
				float num = this.dayButtons[i].Dimensions.width * this.dayButtons[i].scale * 0.5f;
				if (flag)
				{
					this.dayScores[i].x = this.dayButtons[i].x - num;
				}
				else
				{
					this.dayScores[i].x = this.dayButtons[i].x + num;
				}
				this.dayScores[i].alignment = (flag ? FLabelAlignment.Left : FLabelAlignment.Right);
				this.dayScores[i].scale = this.dayButtons[i].scale;
			}
		}
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x000B6425 File Offset: 0x000B4625
	private void OnDailyChallengeChange(DailyChallenge challenge)
	{
		this.UpdateDailyChallengeState();
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x000B6430 File Offset: 0x000B4630
	private void UpdateDailyChallengeState()
	{
		DailyChallenge instance = DailyChallenge.Instance;
		if (instance.State == DailyChallengeState.PollingWebsite)
		{
			for (int i = 0; i < 7; i++)
			{
				this.dayScores[i].SetText(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, ""));
			}
		}
		else
		{
			if (instance.State == DailyChallengeState.PollingLeaderboard)
			{
				for (int j = 0; j < 7; j++)
				{
					this.SetLeaderboardScoreText(instance.GetLeaderboard(j));
					if (!this.attachedToLeaderboards && j <= instance.DayIndex)
					{
						instance.GetLeaderboard(j).SignalChange += this.OnLeaderboardLoad;
					}
				}
				this.attachedToLeaderboards = true;
			}
			for (int k = 0; k < 7; k++)
			{
				if (this.dayButtons[k] == null)
				{
					this.dayButtons[k] = new LabelButton(base.Theme, LocaleDatabase.Instance.CurrentLocale.GetDayLabel(k), DailyChallengeLeaderboardScreen.DayButtonFont, global::UI.Constants.WHITE, base.Theme.UiGreyColor, null, 0.5f, 0f, this.buttonContext, 1, null);
					this.dayButtons[k].IsRadio = true;
					this.dayButtons[k].SignalRelease += this.OnDayButton;
					this.buttonPanel.AddElement(this.dayButtons[k], new Vector2(0f, -300f));
				}
			}
			this.RepositionButtons();
		}
		if (instance.State == DailyChallengeState.AlreadyPlayed || instance.State == DailyChallengeState.NotYetPlayed || instance.State == DailyChallengeState.WaitingOnPlatform || instance.State == DailyChallengeState.PollingLeaderboard)
		{
			for (int l = 0; l < 7; l++)
			{
				this.SetLeaderboardScoreText(instance.GetLeaderboard(l));
				if (l < instance.DayIndex)
				{
					this.dayButtons[l].BackgroundColor = global::UI.Constants.BLACK;
				}
				else if (l == instance.DayIndex)
				{
					this.dayButtons[l].BackgroundColor = global::UI.Constants.GREEN;
				}
				else
				{
					this.dayButtons[l].IsEnabled = false;
				}
			}
		}
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x000B6624 File Offset: 0x000B4824
	private void OnDayButton(Button button, FTouch touch)
	{
		for (int i = 0; i < 7; i++)
		{
			if (button == this.dayButtons[i])
			{
				Leaderboard leaderboard = DailyChallenge.Instance.GetLeaderboard(i);
				this.ShowLeaderboard(leaderboard);
				leaderboard.Histogram.RequestData();
				this.leaderboardPanel.RefreshLeaderboard();
				return;
			}
		}
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x000B6674 File Offset: 0x000B4874
	private void ShowLeaderboard(Leaderboard leaderboard)
	{
		DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(leaderboard.DailyChallengeId);
		this.leaderboardPanel.SetLeaderboard(leaderboard, (dailyChallengeResult != null) ? dailyChallengeResult.Score : (-1));
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x000B66AC File Offset: 0x000B48AC
	private void SetLeaderboardScoreText(Leaderboard leaderboard)
	{
		LeaderboardEntry localEntry = leaderboard.GetLocalEntry();
		DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(leaderboard.DailyChallengeId);
		if (localEntry != null || dailyChallengeResult != null)
		{
			for (int i = 0; i <= DailyChallenge.Instance.DayIndex; i++)
			{
				if (leaderboard == DailyChallenge.Instance.GetLeaderboard(i))
				{
					int num = 0;
					if (localEntry != null)
					{
						num = localEntry.Score;
					}
					else if (dailyChallengeResult != null)
					{
						num = dailyChallengeResult.Score;
						leaderboard.AddLocalScore(dailyChallengeResult.Score);
					}
					this.dayScores[i].SetText(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, LocaleDatabase.Instance.CurrentLocale.FormatNumber(num)));
				}
			}
		}
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x000B674A File Offset: 0x000B494A
	private void OnLeaderboardLoad(Leaderboard leaderboard)
	{
		this.SetLeaderboardScoreText(leaderboard);
	}

	// Token: 0x0400124C RID: 4684
	private Panel playPanel;

	// Token: 0x0400124D RID: 4685
	private LabelButton playButton;

	// Token: 0x0400124E RID: 4686
	private Panel buttonPanel;

	// Token: 0x0400124F RID: 4687
	private ButtonContext buttonContext;

	// Token: 0x04001250 RID: 4688
	private LabelButton[] dayButtons = new LabelButton[7];

	// Token: 0x04001251 RID: 4689
	private Label[] dayScores = new Label[7];

	// Token: 0x04001252 RID: 4690
	private LeaderboardPanel leaderboardPanel;

	// Token: 0x04001253 RID: 4691
	private bool attachedToLeaderboards;

	// Token: 0x04001254 RID: 4692
	private static DeviceVariable<float> PanelPosition = new DeviceVariable<float>(new float[] { 270f, 285f });

	// Token: 0x04001255 RID: 4693
	private static DeviceVariable<float> Margin = new DeviceVariable<float>(new float[] { 9f, 20f });

	// Token: 0x04001256 RID: 4694
	private const float ButtonY = -300f;

	// Token: 0x04001257 RID: 4695
	private static DeviceVariable<global::Font> DayScoreFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.HelveticaNeue22,
		FontDatabase.HelveticaNeue30
	});

	// Token: 0x04001258 RID: 4696
	private static DeviceVariable<global::Font> DayButtonFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica40Bold
	});

	// Token: 0x04001259 RID: 4697
	private static DeviceVariable<global::Font> DayButtonBackupFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica30Bold
	});
}

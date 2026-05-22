using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001C7 RID: 455
public class InGameAchievementScreen : BlurredInGameScreen
{
	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x0600153E RID: 5438 RVA: 0x00003D18 File Offset: 0x00001F18
	protected override bool ResumesGameAfter
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0007EE49 File Offset: 0x0007D049
	public InGameAchievementScreen(Game game)
		: base(game)
	{
		this.City = game.City.Definition;
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x0007EE64 File Offset: 0x0007D064
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.BuildScreen();
		float num = FontDatabase.Helvetica45Bold.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight * Main.AspectRatioDelta;
		num += 4f;
		this.ConfigureBackButton(CardinalDirection.WEST, KeyCode.Escape, 1, num, KeyCode.Tab);
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x0007EEB4 File Offset: 0x0007D0B4
	public void BuildScreen()
	{
		if (this.achievementPanel != null)
		{
			this.achievementPanel.RemoveFromContainer();
		}
		this.achievementPanel = new Panel(this.theme, -1f, false, null);
		Label label = new Label(this.theme, StringId.CHALLENGE, InGameAchievementScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		label.SetAnchor(0.5f, 0.5f);
		this.achievementPanel.Cursor += label.textRect.height;
		this.achievementPanel.AddLabel(label, new Vector2(label.textRect.width * 0.25f, -this.achievementPanel.Cursor));
		label.x -= label.textRect.width / 12f;
		this.achievementPanel.Cursor += label.textRect.height * 2f;
		this.buttonContext = new ButtonContext();
		AchievementScreen.AddAchievementsToPanel(this.theme, this.achievementPanel, this.AchievementsForCity, new Func<AchievementDefinition, Checkbox.SignalDelegate>(this.CreateAchievementModeStartDelegate), this.buttonContext, this.subjectGame.ActiveAchievementModeDefinition, InGameAchievementScreen.AchievementCheckboxFont, out this.achievementButtons, out this.achievementLabels, this.subjectGame);
		this.selectedAchievement = this.subjectGame.ActiveAchievementModeDefinition;
		for (int i = 0; i < this.achievementLabels.Count; i++)
		{
			if (this.selectedAchievement != null && this.AchievementsForCity[i] != this.selectedAchievement)
			{
				this.achievementLabels[i].Opacity = 50;
			}
		}
		ButtonFlags buttonFlags = (Main.IsMobile ? ButtonFlags.TINY : ButtonFlags.MEDIUMLARGE);
		Icon icon = new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1);
		Icon icon2 = new Icon(this.theme, Icon.Type.ACHIEVEMENT, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1);
		LabelButton labelButton = this.achievementPanel.AddButton(StringId.PLAY, buttonFlags, icon, icon2, global::UI.Constants.GREEN, new Button.TouchEventDelegate(this.OnPlay), 0f, KeyCode.None, 1);
		labelButton.ShortcutKey = KeyCode.Return;
		labelButton.AudioProfile = UIAudioProfile.StartGame;
		labelButton.x -= labelButton.Dimensions.width / 5f;
		Icon icon3 = new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 1);
		Icon icon4 = new Icon(this.theme, Icon.Type.CROSS, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1);
		this.abandonButton = this.achievementPanel.AddButton(StringId.ABANDON_CHALLENGE, buttonFlags, icon3, icon4, global::UI.Constants.ERROR_RED, new Button.TouchEventDelegate(this.OnAbandon), 0f, KeyCode.None, 1);
		this.abandonButton.x -= labelButton.Dimensions.width / 5f;
		this.abandonButton.IsEnabled = this.selectedAchievement != null;
		this.achievementPanel.Build(0f, 0.5f);
		this.achievementPanel.SetPosition(new Vector2(-this.achievementButtons[0].Dimensions.width / 2f, 0f));
		base.Frame.AddPanel(this.achievementPanel);
	}

	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x06001542 RID: 5442 RVA: 0x0007F23C File Offset: 0x0007D43C
	public List<AchievementDefinition> AchievementsForCity
	{
		get
		{
			if (this.achievementsForCity == null || this.achievementsForCity.Count == 0 || this.achievementsForCity[0].CityId != this.City.Id)
			{
				this.achievementsForCity = new List<AchievementDefinition>();
				for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
				{
					AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
					if (achievementDefinition.CityId == this.City.Id || (!string.IsNullOrEmpty(this.City.BaseCityId) && achievementDefinition.CityId == this.City.BaseCityId))
					{
						this.achievementsForCity.Add(achievementDefinition);
					}
				}
			}
			Locale locale = LocaleDatabase.Instance.CurrentLocale;
			global::Font font = InGameAchievementScreen.AchievementCheckboxFont;
			this.achievementsForCity.Sort(delegate(AchievementDefinition a, AchievementDefinition b)
			{
				float width = locale.GetString(a.Description).GetWidth(font);
				float width2 = locale.GetString(b.Description).GetWidth(font);
				return width.CompareTo(width2);
			});
			return this.achievementsForCity;
		}
	}

	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x06001543 RID: 5443 RVA: 0x0007F33E File Offset: 0x0007D53E
	// (set) Token: 0x06001544 RID: 5444 RVA: 0x0007F346 File Offset: 0x0007D546
	public CityDefinition City { get; set; }

	// Token: 0x06001545 RID: 5445 RVA: 0x0007F34F File Offset: 0x0007D54F
	public override void Update(TimeInterval time)
	{
		if (this.buttonContext != null)
		{
			this.buttonContext.Update();
		}
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x00079E27 File Offset: 0x00078027
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x0007F364 File Offset: 0x0007D564
	protected override void OnBack(Button button, FTouch touch)
	{
		this.subjectGame.Screen = GameScreen.None;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0007F372 File Offset: 0x0007D572
	private void OnAbandon(Button x, FTouch touch)
	{
		this.subjectGame.ActiveAchievementModeDefinition = null;
		this.subjectGame.AchievementHelper.AbandonAchievement();
		this.wasPaused = false;
		this.subjectGame.Screen = GameScreen.None;
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0007F3A4 File Offset: 0x0007D5A4
	private void OnPlay(Button x, FTouch touch)
	{
		if (this.subjectGame.ActiveAchievementModeDefinition != this.selectedAchievement)
		{
			this.subjectGame.ActiveAchievementModeDefinition = this.selectedAchievement;
			this.subjectGame.AchievementHelper.StartDifferentAchievement();
		}
		this.subjectGame.Screen = GameScreen.None;
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x0007F3F1 File Offset: 0x0007D5F1
	private Checkbox.SignalDelegate CreateAchievementModeStartDelegate(AchievementDefinition achievement)
	{
		return delegate(Checkbox checkbox)
		{
			if (!checkbox.IsChecked)
			{
				checkbox.IsChecked = true;
			}
			this.selectedAchievement = achievement;
			this.abandonButton.IsEnabled = this.selectedAchievement != null;
			for (int i = 0; i < this.achievementButtons.Count; i++)
			{
				Checkbox checkbox2 = this.achievementButtons[i];
				Label label = this.achievementLabels[i];
				if (checkbox2 != checkbox && checkbox.IsChecked)
				{
					checkbox2.IsChecked = false;
					Go.killAllTweensWithTarget(label);
					Go.to(label, 0.2f, new GoTweenConfig().intProp("Opacity", 50, false));
				}
				else
				{
					Go.killAllTweensWithTarget(label);
					Go.to(label, 0.2f, new GoTweenConfig().intProp("Opacity", 255, false));
				}
			}
		};
	}

	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x0600154B RID: 5451 RVA: 0x0007F414 File Offset: 0x0007D614
	protected override Vector2 BackPosition
	{
		get
		{
			Vector2 vector = new Vector2(-Futile.screen.halfWidth + Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x, Futile.screen.halfHeight);
			if (this.subjectGame == null)
			{
				vector /= Main.Instance.AspectScale;
			}
			vector += new Vector2(this.backPanel.Dimensions.width + (global::UI.Screen.MARGIN + 3f), -this.backPanel.Dimensions.height * 0.5f - (global::UI.Screen.MARGIN - 2f));
			return vector;
		}
	}

	// Token: 0x04000C85 RID: 3205
	private Panel achievementPanel;

	// Token: 0x04000C86 RID: 3206
	private Panel playPanel;

	// Token: 0x04000C87 RID: 3207
	private LabelButton abandonButton;

	// Token: 0x04000C88 RID: 3208
	private List<Checkbox> achievementButtons;

	// Token: 0x04000C89 RID: 3209
	private List<Label> achievementLabels;

	// Token: 0x04000C8A RID: 3210
	private ButtonContext buttonContext;

	// Token: 0x04000C8B RID: 3211
	private AchievementDefinition selectedAchievement;

	// Token: 0x04000C8C RID: 3212
	private static DeviceVariable<global::Font> AchievementCheckboxFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15,
		FontDatabase.Helvetica19
	});

	// Token: 0x04000C8D RID: 3213
	private static DeviceVariable<global::Font> TitleFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica45Bold,
		FontDatabase.Helvetica30Bold
	});

	// Token: 0x04000C8E RID: 3214
	private List<AchievementDefinition> achievementsForCity;
}

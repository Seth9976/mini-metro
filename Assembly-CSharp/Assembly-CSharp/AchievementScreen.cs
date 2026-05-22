using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class AchievementScreen : MenuScreen, ILocalized
{
	// Token: 0x06001A50 RID: 6736 RVA: 0x000B066A File Offset: 0x000AE86A
	public AchievementScreen(Menu menu)
		: base(menu)
	{
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x000B0680 File Offset: 0x000AE880
	public void BuildMenu()
	{
		if (this.achievementPanel != null)
		{
			this.achievementPanel.RemoveFromContainer();
		}
		this.achievementPanel = new Panel(this.theme, -1f, false, null);
		Label label = new Label(this.theme, StringId.CHALLENGE, AchievementScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		label.SetAnchor(0.5f, 0.5f);
		this.achievementPanel.Cursor += label.textRect.height;
		this.achievementPanel.AddLabel(label, new Vector2(label.textRect.width * 0.25f, -this.achievementPanel.Cursor));
		label.x -= label.textRect.width / 12f;
		this.achievementPanel.Cursor += label.textRect.height * 2f;
		this.buttonContext = new ButtonContext();
		AchievementScreen.AddAchievementsToPanel(this.theme, this.achievementPanel, this.AchievementsForCity, new Func<AchievementDefinition, Checkbox.SignalDelegate>(this.CreateAchievementModeStartDelegate), this.buttonContext, null, AchievementScreen.AchievementCheckboxFont, out this.achievementButtons, out this.achievementLabels, null);
		ButtonFlags buttonFlags = ButtonFlags.SMALL;
		Icon icon = new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1);
		Icon icon2 = new Icon(this.theme, Icon.Type.ACHIEVEMENT, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1);
		this.playButton = this.achievementPanel.AddButton(StringId.PLAY, buttonFlags, icon, icon2, global::UI.Constants.GREEN, new Button.TouchEventDelegate(this.OnPlay), 0f, KeyCode.None, 1);
		this.playButton.ShortcutKey = KeyCode.Return;
		this.playButton.AudioProfile = UIAudioProfile.StartGame;
		this.playButton.x -= this.playButton.Dimensions.width / 5f;
		this.playButton.IsEnabled = false;
		this.achievementPanel.Build(0f, 0.5f);
		this.achievementPanel.SetPosition(new Vector2(-this.achievementButtons[0].Dimensions.width / 2f, 0f));
		base.Frame.AddPanel(this.achievementPanel);
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x000B0904 File Offset: 0x000AEB04
	public static void AddAchievementsToPanel(Theme theme, Panel panel, List<AchievementDefinition> achievements, Func<AchievementDefinition, Checkbox.SignalDelegate> achievementAction, ButtonContext buttonContext, AchievementDefinition activeAchievement, global::Font font, out List<Checkbox> buttons, out List<Label> labels, Game optionalGame = null)
	{
		buttons = new List<Checkbox>();
		labels = new List<Label>();
		float num = font.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight * 2f;
		foreach (AchievementDefinition achievementDefinition in achievements)
		{
			Icon icon = AchievementScreen.IconForAchievement(theme, achievementDefinition, num);
			Icon icon2 = AchievementScreen.IconForAchievement(theme, achievementDefinition, num);
			OutlineIconCheckbox outlineIconCheckbox = new OutlineIconCheckbox(theme, icon, icon2, num, achievementDefinition == activeAchievement, buttonContext, 1);
			outlineIconCheckbox.SignalChange += achievementAction(achievementDefinition);
			panel.AddElement(outlineIconCheckbox, Vector2.down * panel.Cursor);
			buttons.Add(outlineIconCheckbox);
			global::Metro.Debug.Assert(achievementDefinition.Description != StringId.NONE || achievementDefinition.IsUgc, "Achievement {0} does not have a translated description.", new object[] { achievementDefinition.Id });
			float num2 = Futile.screen.halfWidth * 0.75f;
			Label label = new Label(theme, achievementDefinition.Description, font, global::UI.Constants.BLACK, TextJustification.Left, num2, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			if (achievementDefinition.IsUgc)
			{
				label.SetText(achievementDefinition.CustomDescription);
			}
			label.BackgroundColor = global::UI.Constants.DIM_GREY;
			if (label.GetDirection() == TextDirection.LEFT_TO_RIGHT)
			{
				label.SetAnchor(0f, 0.5f);
				panel.AddLabel(label, Vector2.right * num * 1.25f);
			}
			else
			{
				label.SetAnchor(1f, 0.5f);
				panel.AddLabel(label, Vector2.right * num * 1.25f + Vector2.right * num2);
			}
			label.Opacity = 255;
			labels.Add(label);
			outlineIconCheckbox.AddUnscaledChild(label);
			Rect dimensions = outlineIconCheckbox.Dimensions;
			dimensions.width += label.textRect.width * 1.25f;
			outlineIconCheckbox.UpdateHitbox(dimensions.CloneWithExpansion(5f));
			bool flag = false;
			bool flag2 = true;
			if (optionalGame != null)
			{
				if (optionalGame.ActiveAchievementModeDefinition != achievementDefinition && !optionalGame.CheckIfAchievementCanBeCompleted(achievementDefinition))
				{
					flag2 = false;
				}
				if (optionalGame.CheckIfAchievementWasCompletedThisGame(achievementDefinition))
				{
					flag = true;
				}
				if (!flag2 || flag)
				{
					outlineIconCheckbox.IsEnabled = false;
					label.Opacity = 50;
				}
			}
			else
			{
				flag = Profile.Instance.IsAchievementCompleted(achievementDefinition.Id, false);
			}
			if (flag)
			{
				Icon icon3 = new Icon(theme, Icon.Type.TICK, global::UI.Constants.GREEN, false, num / 2f, 1);
				icon3.SetPosition(Vector2.down * panel.Cursor + Vector2.right * (num2 + num * 2f + icon3.Size * 1.5f));
				panel.Body.AddChild(icon3);
			}
			else if (!flag2)
			{
				Icon icon4 = new Icon(theme, Icon.Type.CROSS, global::UI.Constants.ERROR_RED, false, num / 2f, 1);
				icon4.SetPosition(Vector2.down * panel.Cursor + Vector2.right * (label.textRect.width + num * 2f + icon4.Size * 1.5f));
				panel.Body.AddChild(icon4);
			}
			panel.Cursor += outlineIconCheckbox.Dimensions.height * 1.2f;
			outlineIconCheckbox.x = outlineIconCheckbox.Dimensions.width / 2f;
		}
	}

	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x06001A53 RID: 6739 RVA: 0x000B0CC0 File Offset: 0x000AEEC0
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
			this.achievementsForCity.Sort((AchievementDefinition a, AchievementDefinition b) => a.DifficultyPriority.CompareTo(b.DifficultyPriority));
			return this.achievementsForCity;
		}
	}

	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x06001A54 RID: 6740 RVA: 0x000B0DAF File Offset: 0x000AEFAF
	// (set) Token: 0x06001A55 RID: 6741 RVA: 0x000B0DB7 File Offset: 0x000AEFB7
	public CityDefinition City { get; set; }

	// Token: 0x06001A56 RID: 6742 RVA: 0x000B0DC0 File Offset: 0x000AEFC0
	public override bool IsOtherScreenVisible(MenuOption otherScreen)
	{
		return otherScreen == MenuOption.City || otherScreen == MenuOption.UgcCity;
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x000B0DCD File Offset: 0x000AEFCD
	public override void Update(TimeInterval time)
	{
		this.buttonContext.Update();
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x000B0DDC File Offset: 0x000AEFDC
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.BuildMenu();
		if (base.Menu.Option == MenuOption.UgcCity)
		{
			base.SetBackOption(MenuOption.UgcCity, CardinalDirection.SOUTH, KeyCode.Escape);
		}
		else
		{
			base.SetBackOption(MenuOption.City, CardinalDirection.SOUTH, KeyCode.Escape);
		}
		float num = (Main.Instance.AspectRatio - 1.3333334f) / 0.44444442f;
		float num2 = 50f + 87f * num;
		float num3 = 460f + 40f * num;
		base.Position = previousScreen.Position + new Vector2(num2, num3).GetRotatedVector(-previousScreen.Rotation);
		base.Rotation = previousScreen.Rotation - 45f;
		base.Scale = previousScreen.Scale;
		CityScreen cityScreen = base.Menu.GetScreen(MenuOption.City) as CityScreen;
		if (cityScreen == null)
		{
			return;
		}
		cityScreen.HideUGCButton();
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x000B0EAC File Offset: 0x000AF0AC
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x00079E27 File Offset: 0x00078027
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x000B0EB8 File Offset: 0x000AF0B8
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		if (this.achievementLabels != null)
		{
			foreach (Label label in this.achievementLabels)
			{
				label.HandleLocaleChanged(newLocale);
			}
		}
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x000B0F18 File Offset: 0x000AF118
	private static Icon IconForAchievement(Theme theme, AchievementDefinition achievement, float size)
	{
		try
		{
			AssetType assetType = (AssetType)Enum.Parse(typeof(AssetType), achievement.IconId, true);
			return new Icon(theme, assetType, global::UI.Constants.BLACK, global::UI.Constants.WHITE, size, 1);
		}
		catch (ArgumentException)
		{
		}
		try
		{
			Icon.Type type = (Icon.Type)Enum.Parse(typeof(Icon.Type), achievement.IconId, true);
			return new Icon(theme, type, global::UI.Constants.BLACK, false, size, 1);
		}
		catch (ArgumentException)
		{
			global::Metro.Debug.Log("Icon id {0} is not an Icon or an asset type! Resorting to default icon", new object[] { achievement.IconId });
		}
		return new Icon(theme, Icon.Type.CROSS, global::UI.Constants.BLACK, false, size, 1);
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x000B0FD4 File Offset: 0x000AF1D4
	private void OnPlay(Button x, FTouch touch)
	{
		Game game = new Game(Profile.Instance.GameMode, null, new City(this.City, null, 0, false, true), null, false);
		game.ActiveAchievementModeDefinition = this.selectedAchievement;
		base.Menu.StartGame(game);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x000B1062 File Offset: 0x000AF262
	private Checkbox.SignalDelegate CreateAchievementModeStartDelegate(AchievementDefinition achievement)
	{
		return delegate(Checkbox checkbox)
		{
			if (!checkbox.IsChecked)
			{
				checkbox.IsChecked = true;
			}
			this.playButton.IsEnabled = true;
			this.selectedAchievement = (checkbox.IsChecked ? achievement : null);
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

	// Token: 0x040011F7 RID: 4599
	private Panel achievementPanel;

	// Token: 0x040011F8 RID: 4600
	private Panel playPanel;

	// Token: 0x040011F9 RID: 4601
	private LabelButton playButton;

	// Token: 0x040011FA RID: 4602
	private List<Checkbox> achievementButtons;

	// Token: 0x040011FB RID: 4603
	private List<Label> achievementLabels;

	// Token: 0x040011FC RID: 4604
	private ButtonContext buttonContext;

	// Token: 0x040011FD RID: 4605
	public const int DIM_LABEL_OPACITY = 50;

	// Token: 0x040011FE RID: 4606
	private AchievementDefinition selectedAchievement;

	// Token: 0x040011FF RID: 4607
	private static DeviceVariable<global::Font> AchievementCheckboxFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15,
		FontDatabase.Helvetica22
	});

	// Token: 0x04001200 RID: 4608
	private static global::Font TitleFont = FontDatabase.Helvetica45Bold;

	// Token: 0x04001201 RID: 4609
	private List<AchievementDefinition> achievementsForCity;
}

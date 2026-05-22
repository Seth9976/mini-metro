using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001BB RID: 443
public class CompletedAchievementScreen : BlurredInGameScreen
{
	// Token: 0x06001477 RID: 5239 RVA: 0x00079B4B File Offset: 0x00077D4B
	public CompletedAchievementScreen(Game game)
		: base(game)
	{
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x00079B54 File Offset: 0x00077D54
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.BuildScreen();
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x00079B64 File Offset: 0x00077D64
	public void BuildScreen()
	{
		if (this.achievementPanel != null)
		{
			this.achievementPanel.RemoveFromContainer();
		}
		this.achievementPanel = new Panel(this.theme, -1f, false, null);
		Label label = new Label(this.theme, StringId.CHALLENGE_COMPLETED, CompletedAchievementScreen.TitleFont, global::UI.Constants.BLACK, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		label.SetAnchor(0.5f, 0.5f);
		this.achievementPanel.Cursor += label.textRect.height;
		this.achievementPanel.AddLabel(label, new Vector2(label.textRect.width * 0.25f, -this.achievementPanel.Cursor));
		label.x -= label.textRect.width / 12f;
		this.achievementPanel.Cursor += label.textRect.height * 2f;
		this.buttonContext = new ButtonContext();
		List<Label> list;
		AchievementScreen.AddAchievementsToPanel(this.theme, this.achievementPanel, new List<AchievementDefinition> { this.subjectGame.ActiveAchievementModeDefinition }, new Func<AchievementDefinition, Checkbox.SignalDelegate>(this.CreateAchievementModeStartDelegate), this.buttonContext, this.subjectGame.ActiveAchievementModeDefinition, CompletedAchievementScreen.AchievementCheckboxFont, out this.achievementButtons, out list, null);
		if (this.achievementButtons.Count > 0)
		{
			this.achievementButtons[0].IsLocked = true;
		}
		ButtonFlags buttonFlags = (Main.IsMobile ? ButtonFlags.TINY : ButtonFlags.MEDIUMLARGE);
		Icon icon = new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1);
		Icon icon2 = new Icon(this.theme, Icon.Type.ACHIEVEMENT, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1);
		LabelButton labelButton = this.achievementPanel.AddButton(StringId.CONTINUE, buttonFlags, icon, icon2, global::UI.Constants.GREEN, new Button.TouchEventDelegate(this.OnContinue), 0f, KeyCode.None, 1);
		labelButton.ShortcutKey = KeyCode.Return;
		labelButton.AlternateShortcutKey = KeyCode.Escape;
		labelButton.AudioProfile = UIAudioProfile.StartGame;
		labelButton.x -= labelButton.Dimensions.width / 5f;
		this.achievementPanel.Build(0f, 0.5f);
		this.achievementPanel.SetPosition(new Vector2(-this.achievementButtons[0].Dimensions.width / 2f, 0f));
		base.Frame.AddPanel(this.achievementPanel);
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x00079E12 File Offset: 0x00078012
	public override void Update(TimeInterval time)
	{
		if (this.buttonContext != null)
		{
			this.buttonContext.Update();
		}
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x00079E27 File Offset: 0x00078027
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x00079E2F File Offset: 0x0007802F
	private void OnContinue(Button x, FTouch touch)
	{
		this.subjectGame.ActiveAchievementModeDefinition = null;
		this.subjectGame.Screen = GameScreen.None;
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x0002987E File Offset: 0x00027A7E
	private Checkbox.SignalDelegate CreateAchievementModeStartDelegate(AchievementDefinition achievement)
	{
		return null;
	}

	// Token: 0x04000C12 RID: 3090
	private Panel achievementPanel;

	// Token: 0x04000C13 RID: 3091
	private Panel continuePanel;

	// Token: 0x04000C14 RID: 3092
	private List<Checkbox> achievementButtons;

	// Token: 0x04000C15 RID: 3093
	private ButtonContext buttonContext;

	// Token: 0x04000C16 RID: 3094
	private static DeviceVariable<global::Font> AchievementCheckboxFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica15,
		FontDatabase.Helvetica19
	});

	// Token: 0x04000C17 RID: 3095
	private static global::Font TitleFont = FontDatabase.Helvetica45Bold;
}

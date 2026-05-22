using System;
using UI;

// Token: 0x020001B9 RID: 441
public class BlurredInGameScreen : Screen
{
	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x0600146E RID: 5230 RVA: 0x00003D18 File Offset: 0x00001F18
	protected virtual bool AssetPanelShouldBeVisible
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x0600146F RID: 5231 RVA: 0x0000F230 File Offset: 0x0000D430
	protected virtual bool ResumesGameAfter
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x000796B5 File Offset: 0x000778B5
	public BlurredInGameScreen(Game game)
		: base(game.City.Theme)
	{
		base.AddToUI();
		this.subjectGame = game;
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x000796D8 File Offset: 0x000778D8
	public override void HandleTransitionIn(Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionIn, null, null, 0f, GameScreen.NewAsset, false));
		this.wasPaused = this.subjectGame.IsPaused;
		this.subjectGame.IsPaused = true;
		this.subjectGame.IsLocked = true;
		this.subjectGame.HudScreen.IsLocked = true;
		this.subjectGame.TipSystem.HideTouchTip();
		base.Frame.IsLocked = false;
		if (this.AssetPanelShouldBeVisible)
		{
			this.wasAssetPanelForcedUpOrUp = this.subjectGame.HudScreen.AssetPanel.IsForcedUp;
			this.subjectGame.HudScreen.AssetPanel.IsForcedUp = true;
			this.subjectGame.HudScreen.AssetPanel.DeselectAllLines();
			this.subjectGame.HudScreen.AssetPanel.ResetButtonContext();
		}
		else
		{
			this.wasAssetPanelForcedUpOrUp = this.subjectGame.HudScreen.AssetPanel.IsUp;
			this.subjectGame.HudScreen.AssetPanel.Hide();
		}
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, BlurredInGameScreen.TWEEN_DURATION, 0f);
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x00079818 File Offset: 0x00077A18
	public override void HandleTransitionOut(Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		AudioEnvironment audioEnvironment = this.subjectGame.City.AudioEnvironment;
		if (audioEnvironment != null)
		{
			audioEnvironment.WeekIndex++;
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionOut, null, null, 0f, GameScreen.NewAsset, false));
		this.IsVisible = false;
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, BlurredInGameScreen.TWEEN_DURATION, 0f);
		if (this.AssetPanelShouldBeVisible)
		{
			if (!this.wasAssetPanelForcedUpOrUp)
			{
				this.subjectGame.HudScreen.AssetPanel.IsForcedUp = false;
			}
		}
		else
		{
			this.subjectGame.HudScreen.AssetPanel.Show(false);
			if (this.wasAssetPanelForcedUpOrUp)
			{
				this.subjectGame.HudScreen.AssetPanel.IsForcedUp = true;
			}
		}
		this.subjectGame.HudScreen.IsLocked = false;
		this.subjectGame.IsLocked = false;
		if (this.ResumesGameAfter)
		{
			this.subjectGame.IsPaused = false;
			return;
		}
		this.subjectGame.IsPaused = this.wasPaused;
	}

	// Token: 0x04000C0D RID: 3085
	private bool wasAssetPanelForcedUpOrUp;

	// Token: 0x04000C0E RID: 3086
	protected bool wasPaused;

	// Token: 0x04000C0F RID: 3087
	private static float TWEEN_DURATION = 0.5f;

	// Token: 0x04000C10 RID: 3088
	protected Game subjectGame;
}

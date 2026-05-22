using System;
using UI;
using UnityEngine;

// Token: 0x020001D8 RID: 472
public class SigilScreen : global::UI.Screen
{
	// Token: 0x06001604 RID: 5636 RVA: 0x00085AD4 File Offset: 0x00083CD4
	public SigilScreen(Game game)
		: base(game.City.Theme)
	{
		this.game = game;
		base.AddToUI();
		Panel panel = new Panel(game.City.Theme, -1f, false, null);
		panel.AddButton(StringId.CONTINUE, ButtonFlags.DEFAULT, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnContinue), 1f, KeyCode.Return, 1, true);
		panel.Build(0.5f, 0.5f);
		base.Frame.AddPanel(panel, new Vector2(Futile.screen.halfWidth - panel.Dimensions.width * 0.5f - global::UI.Screen.MARGIN, -(Futile.screen.halfHeight - panel.Dimensions.height * 0.5f - global::UI.Screen.MARGIN)));
		base.Frame.isVisible = false;
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x00085BD0 File Offset: 0x00083DD0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionIn, null, null, 0f, GameScreen.Sigil, false));
		base.Frame.isVisible = true;
		base.Frame.IsLocked = false;
		this.game.IsPaused = true;
		this.game.IsLocked = true;
		this.game.HudScreen.AssetPanel.IsUp = false;
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, 0.65f, 0f);
		this.viewer = new PassengerIcon();
		Main.Instance.Scene.OverlayStage.AddChild(this.viewer);
		this.viewer.FadeIn(0.65f, 0.65f);
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x00085CA8 File Offset: 0x00083EA8
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionOut, null, null, 0f, GameScreen.Sigil, false));
		base.Frame.isVisible = false;
		base.Frame.IsLocked = true;
		this.game.IsPaused = false;
		this.game.IsLocked = false;
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 1f, 0f);
		this.viewer.FadeOut(0.45f, 0f);
		this.IsVisible = false;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x00085D49 File Offset: 0x00083F49
	private void OnContinue(Button button, FTouch touch)
	{
		this.game.Screen = GameScreen.None;
	}

	// Token: 0x04000D1A RID: 3354
	private PassengerIcon viewer;
}

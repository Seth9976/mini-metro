using System;
using UI;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class IntroScreen : global::UI.Screen
{
	// Token: 0x0600156C RID: 5484 RVA: 0x00080293 File Offset: 0x0007E493
	public IntroScreen(Game game)
		: base(game.City.Theme)
	{
		this.subjectGame = game;
		base.AddToUI();
		base.Frame.isVisible = false;
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x000802C0 File Offset: 0x0007E4C0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionIn, null, null, 0f, GameScreen.Intro, false));
		if (this.panel == null)
		{
			this.panel = new Panel(this.theme, 500f, false, null);
			StringKey stringKey = StringId.MINI_METRO;
			string text = "Hello, and thank you for trying out the demo of Mini Metro!";
			Label label = this.panel.AddTitle(stringKey, FontDatabase.Helvetica65Bold, TextHeight.LINE, 10f, 50f, 1);
			label.x = (this.panel.Width - label.textRect.width) * 0.5f;
			label.alignToPixel = true;
			label = this.panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, text), FontDatabase.Helvetica28, TextJustification.Left, 10f, 10f);
			label.alignToPixel = true;
			label = this.panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, "To get your subway started, drag a line between two stations to connect them."), FontDatabase.Helvetica28, TextJustification.Left, 10f, 60f);
			label.alignToPixel = true;
			this.panel.AddButton(StringId.COOLMATH_PLAY, ButtonFlags.XXLARGE, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnPlay), 0.5f, KeyCode.Return, 1, true).x = this.panel.Dimensions.width * 0.5f;
			Vector2 zero = Vector2.zero;
			base.Frame.AddPanel(this.panel, zero);
		}
		base.Frame.isVisible = true;
		base.Frame.IsLocked = false;
		this.subjectGame.IsPaused = true;
		this.subjectGame.IsLocked = true;
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, 0f, 0f);
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x000804A8 File Offset: 0x0007E6A8
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.ScreenTransitionOut, null, null, 0f, GameScreen.Intro, false));
		base.Frame.isVisible = false;
		base.Frame.IsLocked = true;
		this.subjectGame.IsPaused = false;
		this.subjectGame.IsLocked = false;
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 1f, 0f);
		this.IsVisible = false;
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00080534 File Offset: 0x0007E734
	private void OnPlay(Button button, FTouch touch)
	{
		this.subjectGame.Screen = GameScreen.None;
	}

	// Token: 0x04000CA5 RID: 3237
	private Panel panel;

	// Token: 0x04000CA6 RID: 3238
	private Panel upsellPanel;

	// Token: 0x04000CA7 RID: 3239
	private Game subjectGame;
}

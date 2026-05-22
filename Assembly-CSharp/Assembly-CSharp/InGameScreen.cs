using System;
using System.Collections.Generic;
using Metro;
using UI;

// Token: 0x020001CB RID: 459
public class InGameScreen : Screen
{
	// Token: 0x0600155F RID: 5471 RVA: 0x0007FC58 File Offset: 0x0007DE58
	public InGameScreen(Game game, bool canStartReplay)
		: base(game.City.Theme)
	{
		this.game = game;
		this.canStartReplay = canStartReplay;
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x0007FC90 File Offset: 0x0007DE90
	public override void Update(TimeInterval time)
	{
		if (this.recordButton != null && this.isStartingReplay && ReplayKit.isRecording())
		{
			this.recordButton.IsLive = true;
			this.isStartingReplay = false;
		}
		if (this.faqBounceTimer > 0f && this.faqButton != null)
		{
			this.faqBounceTimer -= time.Delta;
			if (this.faqBounceTimer <= 0f)
			{
				this.faqButton.Pulse();
				this.faqBounceTimer = 3f;
			}
		}
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x0007FD14 File Offset: 0x0007DF14
	public override void HandleTransitionIn(Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.faqBounceTimer = (float)(Profile.Instance.IsTipRequired(FAQTip.Type) ? 3 : (-1));
		if (this.statisticsButton != null)
		{
			this.statisticsButton.isVisible = this.game.Statistics.GetNumDays() > 5;
		}
		this.isStartingReplay = false;
		if (this.replayButton != null)
		{
			this.replayButton.IsEnabled = ReplayKit.isRecording() || ReplayKit.hasRecording();
			this.replayButton.isVisible = this.replayButton.IsEnabled;
		}
		else if (this.recordButton != null)
		{
			this.recordButton.IsLive = ReplayKit.isRecording();
			if (!this.recordButton.IsLive)
			{
				this.recordButton.Snap();
			}
		}
		this.UpdateButtonPositions();
		if (this.gifCaptureButton != null)
		{
			this.gifCaptureButton.IsEnabled = this.game.IsGifCaptureAvailable;
		}
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x0007FDFF File Offset: 0x0007DFFF
	public override void HandleTransitionedIn()
	{
		base.HandleTransitionedIn();
		this.game.RestoreZoom(false);
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x0007FE14 File Offset: 0x0007E014
	protected Panel BuildCatharsisPanel(bool showGuideButton = false)
	{
		Panel panel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = (Main.IsMobile ? ButtonFlags.XXLARGE : ButtonFlags.LARGE);
		if (!Main.IsMobile)
		{
			panel.Cursor = 0f;
			this.statisticsButton = panel.AddButton(new Icon(this.theme, Icon.Type.STATISTICS, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1), buttonFlags, null, new Button.TouchEventDelegate(this.OnStatistics), 0.5f, 1, -1f);
			this.statisticsButton.AudioProfile = UIAudioProfile.Statistics;
			this.statisticsButton.SignalPress += this.OnButtonPress;
			this.buttons.Add(this.statisticsButton);
		}
		if (showGuideButton)
		{
			panel.Cursor = 0f;
			this.faqButton = panel.AddButton(new Icon(this.theme, Icon.Type.FAQ, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1), buttonFlags, null, new Button.TouchEventDelegate(this.OnFAQ), 0.5f, 1, -1f);
			this.faqButton.AudioProfile = UIAudioProfile.Picture;
			this.faqButton.SignalPress += this.OnButtonPress;
			this.buttons.Add(this.faqButton);
		}
		if (!Main.IsRetailDemo && ReplayKit.isReplayKitSupported() && ReplayKit.isAvailable())
		{
			panel.Cursor = 0f;
			if (this.canStartReplay)
			{
				this.recordButton = panel.AddReplayButton(buttonFlags, new Button.TouchEventDelegate(this.OnRecord), 0.5f);
				this.recordButton.SignalPress += this.OnButtonPress;
				this.buttons.Add(this.recordButton);
			}
			else
			{
				this.replayButton = panel.AddButton(new Icon(this.theme, Icon.Type.MOVIE, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1), buttonFlags, null, new Button.TouchEventDelegate(this.OnReplay), 0.5f, 1, -1f);
				this.replayButton.SignalPress += this.OnButtonPress;
				this.buttons.Add(this.replayButton);
			}
		}
		panel.Cursor = 0f;
		LabelButton labelButton = panel.AddButton(new Icon(this.theme, Icon.Type.CAMERA, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1), buttonFlags, null, new Button.TouchEventDelegate(this.OnCamera), 0.5f, 1, -1f);
		labelButton.AudioProfile = UIAudioProfile.Picture;
		labelButton.SignalPress += this.OnButtonPress;
		this.buttons.Add(labelButton);
		panel.Cursor = 0f;
		this.gifCaptureButton = panel.AddButton(new Icon(this.theme, Icon.Type.GIF_CAPTURE, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 1), buttonFlags, null, new Button.TouchEventDelegate(this.OnGifCapture), 0.5f, 1, -1f);
		this.gifCaptureButton.SignalPress += this.OnButtonPress;
		this.buttons.Add(this.gifCaptureButton);
		panel.Build(1f, 1f);
		panel.scale = Main.AspectRatioDelta;
		return panel;
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnButtonPress(Button button, FTouch touch)
	{
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x0008013C File Offset: 0x0007E33C
	protected virtual void OnCamera(Button button, FTouch touch)
	{
		this.game.Screen = GameScreen.Photo;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x0008014A File Offset: 0x0007E34A
	protected virtual void OnStatistics(Button button, FTouch touch)
	{
		this.game.Screen = GameScreen.Statistics;
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00080158 File Offset: 0x0007E358
	protected virtual void OnReplay(Button button, FTouch touch)
	{
		Debug.Log("InGameScreen: Showing recording preview.");
		ReplayKit.showRecordingPreview();
		if (this.replayButton != null)
		{
			this.replayButton.IsEnabled = false;
			this.replayButton.isVisible = false;
		}
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x0008018C File Offset: 0x0007E38C
	protected virtual void OnRecord(Button button, FTouch touch)
	{
		if (ReplayKit.isRecording())
		{
			Debug.Log("InGameScreen: Stopping current recording.");
			ReplayKit.stopRecording(true);
			this.recordButton.IsLive = false;
			return;
		}
		if (this.recordButton.IsLive)
		{
			this.recordButton.IsLive = false;
		}
		else
		{
			this.isStartingReplay = true;
			ReplayKit.startRecording();
		}
		Debug.Log("InGameScreen: isStartingReplay = {0}.", new object[] { this.isStartingReplay });
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00080204 File Offset: 0x0007E404
	protected virtual void OnFAQ(Button button, FTouch touch)
	{
		this.game.Screen = GameScreen.FAQ;
		this.faqBounceTimer = -1f;
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x0008021D File Offset: 0x0007E41D
	protected virtual void OnGifCapture(Button button, FTouch touch)
	{
		this.game.Screen = GameScreen.GifCapture;
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x0008022C File Offset: 0x0007E42C
	private void UpdateButtonPositions()
	{
		float num = 0f;
		for (int i = 0; i < this.buttons.Count; i++)
		{
			LabelButton labelButton = this.buttons[i];
			if (labelButton.isVisible)
			{
				float num2 = labelButton.Dimensions.width * 0.55f;
				if (i > 0)
				{
					num -= num2;
				}
				labelButton.x = num;
				num -= num2;
			}
		}
	}

	// Token: 0x04000C9B RID: 3227
	private List<LabelButton> buttons = new List<LabelButton>();

	// Token: 0x04000C9C RID: 3228
	private LabelButton statisticsButton;

	// Token: 0x04000C9D RID: 3229
	private LabelButton replayButton;

	// Token: 0x04000C9E RID: 3230
	private ReplayButton recordButton;

	// Token: 0x04000C9F RID: 3231
	private LabelButton gifCaptureButton;

	// Token: 0x04000CA0 RID: 3232
	private bool canStartReplay;

	// Token: 0x04000CA1 RID: 3233
	protected bool isStartingReplay;

	// Token: 0x04000CA2 RID: 3234
	private LabelButton faqButton;

	// Token: 0x04000CA3 RID: 3235
	private float faqBounceTimer = -1f;

	// Token: 0x04000CA4 RID: 3236
	private const int FAQ_BUTTON_BOUNCE_DELAY = 3;
}

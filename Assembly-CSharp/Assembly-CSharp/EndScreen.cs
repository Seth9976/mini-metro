using System;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020001C0 RID: 448
public class EndScreen : InGameScreen
{
	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x060014A8 RID: 5288 RVA: 0x0007A6E4 File Offset: 0x000788E4
	// (set) Token: 0x060014A7 RID: 5287 RVA: 0x0007A6DB File Offset: 0x000788DB
	private protected Element ContentContainer { protected get; private set; }

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0007A6EC File Offset: 0x000788EC
	// (set) Token: 0x060014AA RID: 5290 RVA: 0x0007A6F4 File Offset: 0x000788F4
	public bool IsTransformLocked { get; set; }

	// Token: 0x060014AB RID: 5291 RVA: 0x0007A700 File Offset: 0x00078900
	public EndScreen(Game game)
		: base(game, false)
	{
		base.AddToGame(game);
		base.Frame.IsLocked = true;
		this.ContentContainer = new Element();
		Panel panel = new Panel(this.theme, -1f, false, null);
		panel.AddElement(this.ContentContainer, new Vector2(0f, 0f));
		base.Frame.AddPanel(panel);
		if (Main.IsMobile)
		{
			Panel panel2 = new Panel(this.theme, -1f, false, null);
			this.scrollPanel = panel2.AddScrollPanel(new Vector2(0f, 0f), new Vector2(0f, this.ScrollPanelHeight));
			this.scrollPanel.SignalPosition += this.UpdatePosition;
			this.ContentContainer.AddChild(panel2);
		}
	}

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x060014AC RID: 5292 RVA: 0x0007A7EB File Offset: 0x000789EB
	// (set) Token: 0x060014AD RID: 5293 RVA: 0x0007A7F4 File Offset: 0x000789F4
	protected float ScrollBuffer
	{
		get
		{
			return this.scrollBuffer;
		}
		set
		{
			if (this.scrollBuffer != value)
			{
				this.scrollBuffer = value;
				if (this.scrollPanel != null)
				{
					this.scrollPanel.SetLocalCoordinates(new Vector2(0f, 0f), new Vector2(0f, this.ScrollPanelHeight));
				}
			}
		}
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x0007A844 File Offset: 0x00078A44
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		if (this.scrollPanel != null && previousScreen == null)
		{
			this.initialised = false;
			this.scrollPanel.Reset();
			this.positionScrollOffset = Vector2.zero;
			this.ContentContainer.SetPosition(Vector2.zero);
		}
		base.HandleTransitionIn(previousScreen);
		this.game.IsLocked = true;
		this.game.IsPaused = true;
		this.game.TipSystem.HideTips();
		this.game.TipSystem.IsTransformLocked = true;
		this.game.HudScreen.IsTransformLocked = true;
		this.game.HudScreen.IsAttachedToGame = false;
		this.game.HudScreen.Hide(true);
		this.game.HudScreen.ClockWidget.AreVCRControlsVisible = false;
		this.game.HudScreen.AssetPanel.DeselectAllLines();
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IsLocked = true;
		}
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x0007A93B File Offset: 0x00078B3B
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IsLocked = true;
		}
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x0007A954 File Offset: 0x00078B54
	public override void HandleTransitionedIn()
	{
		base.HandleTransitionedIn();
		if (ReplayKit.isRecording())
		{
			global::Metro.Debug.Log("EndScreen: Stopping ReplayKit recording.");
			ReplayKit.stopRecording(false);
		}
		if (!this.initialised)
		{
			if (this.scrollPanel != null)
			{
				this.scrollPanel.SetTouchCoordinates(new Vector2(0f, Futile.screen.halfHeight) / Main.Instance.AspectScale, new Vector2(0f, -Futile.screen.halfHeight) / Main.Instance.AspectScale);
				this.scrollPanel.SetNumSnapPoints(2);
			}
			this.cityLayerPosition = this.game.City.CityLayer.GetPosition();
			this.initialised = true;
		}
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IsLocked = false;
		}
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x0007AA28 File Offset: 0x00078C28
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (base.Frame.isVisible && base.Frame.container != null && !this.IsTransformLocked)
		{
			this.UpdateTransform();
		}
		if (this.scrollPanel != null && !base.Frame.IsLocked)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0007AA88 File Offset: 0x00078C88
	public void UpdateTransform()
	{
		if (this.focus != null)
		{
			base.Position = this.focus.Position + this.focusOffset + this.positionScrollOffset;
			return;
		}
		float num = 1f / this.game.City.CityLayer.scale;
		Vector2 vector = -this.game.City.CityLayer.GetPosition() * num;
		base.Position = vector + this.positionScrollOffset;
		base.Scale = num;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x0007AB1C File Offset: 0x00078D1C
	protected virtual void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		this.ContentContainer.SetPosition(position);
		if (this.game.City != null)
		{
			this.game.City.CityLayer.SetPosition(this.cityLayerPosition + new Vector2(0f, EndScreen.CityScrollAmount) * percentage);
			Vector2 rotatedVector = new Vector2(0f, -EndScreen.CityScrollAmount / this.game.City.CityLayer.scale).GetRotatedVector(this.game.City.CityLayer.rotation);
			this.positionScrollOffset = rotatedVector * percentage;
			Main.Instance.PostFx.BlurMaskStrength = 1f - Math.Min(percentage * 2f, 1f);
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x0007ABEE File Offset: 0x00078DEE
	protected override void OnCamera(Button button, FTouch touch)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		}
		base.OnCamera(button, touch);
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x0007AC10 File Offset: 0x00078E10
	protected override void OnStatistics(Button button, FTouch touch)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		}
		base.OnStatistics(button, touch);
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0007AC34 File Offset: 0x00078E34
	protected void OnRestart(Button button, FTouch touch)
	{
		ReplayKit.discardRecording();
		if (this.scrollPanel != null)
		{
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		}
		this.initialised = false;
		if (this.scrollPanel != null)
		{
			this.scrollPanel.ScrollToSnapPoint(0, 0f, false);
		}
		if (GoogleAnalytics.instance != null)
		{
			GoogleAnalytics.instance.Event("Game", "Restart", "", -1);
		}
		Main.Instance.PostFx.ConfigureVignette(1f, 0f, 0f);
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 0f, 0f);
		this.game.City.CityLayer.rotation = 0f;
		this.game.Restart();
		this.game.Screen = GameScreen.None;
		base.Frame.Reset(false);
		this.game.TipSystem.IsTransformLocked = false;
		this.game.HudScreen.IsTransformLocked = false;
		this.game.HudScreen.IsAttachedToGame = false;
		this.game.IsLocked = false;
		this.game.IsPaused = false;
		this.game.HudScreen.Show(true);
		this.game.City.CityLayer.SetRotationOrigin(Vector2.zero);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x0007AD9C File Offset: 0x00078F9C
	protected void OnExit(Button button, FTouch touch)
	{
		ReplayKit.discardRecording();
		this.game.IsOver = true;
		Main.Instance.StartMenu(this.game);
		Platform.Instance.StopPlaytimeTracking();
		base.Frame.IsLocked = true;
	}

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0007ADD5 File Offset: 0x00078FD5
	private float ScrollPanelHeight
	{
		get
		{
			return Platform.Instance.SafeAreaHeight / Main.Instance.AspectScale - this.scrollBuffer;
		}
	}

	// Token: 0x04000C2B RID: 3115
	private bool initialised;

	// Token: 0x04000C2C RID: 3116
	protected Station focus;

	// Token: 0x04000C2D RID: 3117
	protected Vector2 focusOffset = new Vector2(0f, 0f);

	// Token: 0x04000C2F RID: 3119
	protected ScrollPanel scrollPanel;

	// Token: 0x04000C30 RID: 3120
	private float scrollBuffer;

	// Token: 0x04000C31 RID: 3121
	private Vector2 cityLayerPosition;

	// Token: 0x04000C32 RID: 3122
	protected Vector2 positionScrollOffset;

	// Token: 0x04000C33 RID: 3123
	private static float CityScrollAmount = 175f;
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021D RID: 541
public abstract class TouchTip : Tip
{
	// Token: 0x17000682 RID: 1666
	// (get) Token: 0x060017B8 RID: 6072 RVA: 0x0008F135 File Offset: 0x0008D335
	// (set) Token: 0x060017B9 RID: 6073 RVA: 0x0008F13D File Offset: 0x0008D33D
	public bool IsAnimating { get; private set; }

	// Token: 0x060017BA RID: 6074 RVA: 0x0008F148 File Offset: 0x0008D348
	public TouchTip(TipSystem tipSystem)
	{
		tipSystem.Game.City.CityLayer.MessageLayer.AddChild(this);
		this.game = tipSystem.Game;
		this.isCancelled = false;
		this.selectionSprite = tipSystem.SelectionSprite;
		this.selectionSprite.isVisible = false;
		this.AddChild(this.selectionSprite);
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x0008F1D0 File Offset: 0x0008D3D0
	public TouchTip(Game game)
	{
		this.game = game;
		this.game.City.CityLayer.MessageLayer.AddChild(this);
		this.isCancelled = false;
		this.selectionSprite = GeoFactory.Instance.GetMouse();
		this.selectionSprite.isVisible = false;
		this.AddChild(this.selectionSprite);
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x0008F255 File Offset: 0x0008D455
	public virtual void HandleThemeChanged(Theme theme)
	{
		this.selectionSprite.color = theme.SelectionColor;
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x0008F268 File Offset: 0x0008D468
	public void DoMove(Vector2 start, Vector2 end)
	{
		base.SetPosition(start);
		this.fadeAlpha = 0;
		this.cancelAlpha = 255;
		this.selectionSprite.alpha = 0;
		this.selectionSprite.isVisible = true;
		this.animation = new GoTweenFlow();
		float num = 0f;
		this.animation.insert(num, new GoTween(this, 0.5f, new GoTweenConfig().intProp("FadeAlpha", 255, false), null));
		this.animation.insert(num, new GoTween(this, 2f, new GoTweenConfig().floatProp("x", end.x, false).floatProp("y", end.y, false).setEaseType(GoEaseType.SineInOut), null));
		num += 2.5f;
		this.animation.insert(num, new GoTween(this.selectionSprite, 0.5f, new GoTweenConfig().intProp("FadeAlpha", 0, false), null));
		this.animation.play();
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x0008F370 File Offset: 0x0008D570
	public void DoDrag(Vector2 start, Vector2 end, TipSystem tipSystem = null, bool isInteractingWithHUD = false, Action startAction = null, Action endAction = null, List<Vector2> pathPoints = null)
	{
		Go.killAllTweensWithTarget(this);
		this.isCancelled = false;
		this.IsAnimating = true;
		if (tipSystem != null && isInteractingWithHUD)
		{
			this.unScaledPos = start;
			this.game = tipSystem.Game;
			this.updatePosition = true;
			start = tipSystem.Game.City.CityLayer.GlobalToLocal(start);
		}
		base.SetPosition(start);
		this.fadeAlpha = 0;
		this.cancelAlpha = 255;
		this.selectionSprite.alpha = 0;
		this.selectionSprite.isVisible = true;
		this.selectionSprite.scale = 195f;
		this.animation = new GoTweenFlow();
		float num = 0f;
		this.animation.insert(num, new GoTween(this, 0.5f, new GoTweenConfig().intProp("FadeAlpha", 255, false), null));
		GoTween goTween = new GoTween(this.selectionSprite, 1f, new GoTweenConfig().floatProp("scale", 65f, false).floatProp("rotation", 20f, false).setEaseType(GoEaseType.SineInOut), null);
		if (startAction != null)
		{
			goTween.setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				if (this.container != null && !this.isCancelled)
				{
					startAction();
				}
			});
		}
		this.animation.insert(num, goTween);
		num += 1.5f;
		this.touchPressTime = num;
		this.touchReleaseTime = num + 2f + 0.5f;
		Vector2 vector = start;
		float num2 = 0f;
		int num3 = 0;
		while (pathPoints != null && num3 < pathPoints.Count)
		{
			num2 += Vector2.Distance(vector, pathPoints[num3]);
			vector = pathPoints[num3];
			num3++;
		}
		num2 += Vector2.Distance(vector, end);
		if (pathPoints != null)
		{
			vector = start;
			for (int i = 0; i < pathPoints.Count; i++)
			{
				float num4 = Vector2.Distance(vector, pathPoints[i]) / num2 * 2f;
				vector = pathPoints[i];
				GoEaseType goEaseType = ((i == 0) ? GoEaseType.SineIn : GoEaseType.Linear);
				GoTween goTween2 = new GoTween(this, num4, new GoTweenConfig().floatProp("x", pathPoints[i].x, false).floatProp("y", pathPoints[i].y, false).setEaseType(goEaseType)
					.onStart(new Action<AbstractGoTween>(this.SwitchToAnimationPosition)), null);
				this.animation.insert(num, goTween2);
				num += num4;
			}
		}
		GoEaseType goEaseType2 = ((pathPoints != null) ? GoEaseType.SineOut : GoEaseType.SineInOut);
		float num5 = Vector2.Distance(vector, end) / num2 * 2f;
		GoTween goTween3 = new GoTween(this, num5, new GoTweenConfig().floatProp("x", end.x, false).floatProp("y", end.y, false).setEaseType(goEaseType2)
			.onStart(new Action<AbstractGoTween>(this.SwitchToAnimationPosition)), null);
		if (endAction != null)
		{
			goTween3.setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				if (this.container != null && !this.isCancelled)
				{
					endAction();
				}
			});
		}
		this.animation.insert(num, goTween3);
		num += 2.5f;
		this.animation.insert(num, new GoTween(this.selectionSprite, 1f, new GoTweenConfig().floatProp("scale", 195f, true).floatProp("rotation", -20f, false).setEaseType(GoEaseType.SineInOut), null));
		GoTween goTween4 = new GoTween(this, 0.5f, new GoTweenConfig().intProp("FadeAlpha", 0, false), null);
		goTween4.setOnCompleteHandler(delegate(AbstractGoTween c)
		{
			this.IsAnimating = false;
		});
		this.animation.insert(num, goTween4);
		this.animation.play();
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x0008F72B File Offset: 0x0008D92B
	public override void Release()
	{
		this.isCancelled = true;
		Go.to(this, 0.5f, new GoTweenConfig().intProp("CancelAlpha", 0, false));
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x0008F754 File Offset: 0x0008D954
	public override bool Update(TimeInterval time)
	{
		if (this.animation == null)
		{
			return false;
		}
		if (this.animation.completedIterations > 0)
		{
			return false;
		}
		if (!this.isCancelled)
		{
			if (this.touchPressTime > 0f)
			{
				this.touchPressTime -= time.UnsyncedDelta;
				if (this.touchPressTime <= AudioSystem.Instance.PulseLatency)
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime + (double)Mathf.Max(0f, this.touchPressTime), AudioEventType.TipTouchDown, null, 0.5f, 1f, null, -1f));
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime + (double)Mathf.Max(0f, this.touchPressTime), AudioEventType.TipTouchDown, null, 0.5f, 1f, null, 4f));
					this.touchPressTime = -1f;
				}
			}
			if (this.touchReleaseTime > 0f)
			{
				this.touchReleaseTime -= time.UnsyncedDelta;
				if (this.touchReleaseTime <= AudioSystem.Instance.PulseLatency)
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime + (double)Mathf.Max(0f, this.touchReleaseTime), AudioEventType.TipTouchUp, null, 0.5f, 1f, null, -1f));
					this.touchReleaseTime = -1f;
				}
			}
		}
		if (this.updatePosition)
		{
			base.SetPosition(this.game.City.CityLayer.GlobalToLocal(this.unScaledPos));
		}
		return true;
	}

	// Token: 0x17000683 RID: 1667
	// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0008F8FF File Offset: 0x0008DAFF
	// (set) Token: 0x060017C2 RID: 6082 RVA: 0x0008F907 File Offset: 0x0008DB07
	public int FadeAlpha
	{
		get
		{
			return this.fadeAlpha;
		}
		set
		{
			this.fadeAlpha = value;
			this.UpdateAlpha();
		}
	}

	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x060017C3 RID: 6083 RVA: 0x0008F916 File Offset: 0x0008DB16
	// (set) Token: 0x060017C4 RID: 6084 RVA: 0x0008F91E File Offset: 0x0008DB1E
	public int CancelAlpha
	{
		get
		{
			return this.cancelAlpha;
		}
		set
		{
			this.cancelAlpha = value;
			this.UpdateAlpha();
		}
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x0008F92D File Offset: 0x0008DB2D
	private void UpdateAlpha()
	{
		this.selectionSprite.alpha = Mathf.Min(this.fadeAlpha, this.cancelAlpha);
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x0008F94B File Offset: 0x0008DB4B
	private void SwitchToAnimationPosition(AbstractGoTween tween)
	{
		this.updatePosition = false;
	}

	// Token: 0x04000E15 RID: 3605
	protected FInstancedGeoSprite selectionSprite;

	// Token: 0x04000E16 RID: 3606
	private GoTweenFlow animation;

	// Token: 0x04000E17 RID: 3607
	private float touchPressTime = -1f;

	// Token: 0x04000E18 RID: 3608
	private float touchReleaseTime = -1f;

	// Token: 0x04000E19 RID: 3609
	private bool isCancelled;

	// Token: 0x04000E1B RID: 3611
	private int fadeAlpha;

	// Token: 0x04000E1C RID: 3612
	private int cancelAlpha;

	// Token: 0x04000E1D RID: 3613
	private const float PROLOGUE_MOVEMENT_X = 75f;

	// Token: 0x04000E1E RID: 3614
	private const float PROLOGUE_MOVEMENT_Y = 50f;

	// Token: 0x04000E1F RID: 3615
	private const float FADE_DURATION = 0.5f;

	// Token: 0x04000E20 RID: 3616
	private const float PROLOGUE_DURATION = 1f;

	// Token: 0x04000E21 RID: 3617
	private const float MOVE_DURATION = 2f;

	// Token: 0x04000E22 RID: 3618
	private const float CLICK_DURATION = 0.5f;

	// Token: 0x04000E23 RID: 3619
	private const float SCALE_AND_ROTATE_DURATION = 1f;

	// Token: 0x04000E24 RID: 3620
	private const float ROTATION_ANGLE = 20f;

	// Token: 0x04000E25 RID: 3621
	protected const float SCALE_FACTOR = 3f;

	// Token: 0x04000E26 RID: 3622
	protected const float ORIGINAL_SCALE = 65f;

	// Token: 0x04000E27 RID: 3623
	private Vector2 unScaledPos = Vector2.zero;

	// Token: 0x04000E28 RID: 3624
	private bool updatePosition;

	// Token: 0x04000E29 RID: 3625
	private Game game;
}

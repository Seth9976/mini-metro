using System;
using UI;
using UnityEngine;

// Token: 0x020001BD RID: 445
public class DragHandle : CircleButton
{
	// Token: 0x06001487 RID: 5255 RVA: 0x0007A10C File Offset: 0x0007830C
	public DragHandle(Theme theme, float width, ButtonContext buttonContext)
		: base(theme, buttonContext, 1, -1, false, 1f, true)
	{
		base.TouchTolerance = 5f;
		base.AudioProfile = UIAudioProfile.AssetHandle;
		base.ShortcutKey = KeyCode.UpArrow;
		base.SignalPress += this.OnPress;
		base.SignalRelease += this.OnRelease;
		base.SignalReleaseOutside += this.OnRelease;
		base.SignalMove += this.OnDrag;
		this.barAlpha = 0;
		this.SetWidth(width * 0.5f, width * 0.5f);
		this.lockButton = new LockButton(theme, buttonContext);
		this.lockButton.x = 34f;
		this.AddChild(this.lockButton);
		this.UpdateRadius();
		base.HasShadow = true;
		this.HandleThemeChanged(theme);
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x06001488 RID: 5256 RVA: 0x0007A1F6 File Offset: 0x000783F6
	// (set) Token: 0x06001489 RID: 5257 RVA: 0x0007A1FE File Offset: 0x000783FE
	public bool CanLock
	{
		get
		{
			return this.canLock;
		}
		set
		{
			this.canLock = value;
			if (!this.canLock)
			{
				this.lockButton.IsPinned = false;
			}
			if (this.isOver)
			{
				this.lockButton.IsEnabled = this.canLock;
			}
		}
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x0600148A RID: 5258 RVA: 0x0007A234 File Offset: 0x00078434
	// (set) Token: 0x0600148B RID: 5259 RVA: 0x0007A241 File Offset: 0x00078441
	public bool IsPinned
	{
		get
		{
			return this.lockButton.IsPinned;
		}
		set
		{
			this.lockButton.IsPinned = value;
		}
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x0007A24F File Offset: 0x0007844F
	public override void HandleThemeChanged(Theme theme)
	{
		this.Color = global::UI.Constants.BLACK.GetColor(theme);
		this.barColor = global::UI.Constants.BLACK.GetColor(theme);
		if (this.barSprite != null)
		{
			this.barSprite.color = this.barColor;
		}
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x0007A28C File Offset: 0x0007848C
	public override void HandleOverButtonChanged(Button overButton)
	{
		if (this.oldOverButton == this.lockButton)
		{
			this.UpdateRadius();
		}
		this.oldOverButton = overButton;
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x0007A2A9 File Offset: 0x000784A9
	public void ReleaseDrag()
	{
		if (this.isDragging)
		{
			this.OnRelease(null, null);
		}
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x0007A2BC File Offset: 0x000784BC
	public void SetWidth(float leftWidth, float rightWidth)
	{
		this.leftWidth = leftWidth;
		this.rightWidth = rightWidth;
		int alpha = this.barAlpha;
		if (this.barSprite != null)
		{
			alpha = this.barSprite.alpha;
			this.barSprite.RemoveFromContainer();
		}
		FPath fpath = new FPath(2, false);
		fpath.SetPoint(0, Vector2.zero);
		fpath.SetPoint(1, new Vector2(-leftWidth, 0f));
		FGeo fgeo = fpath.Stroke(new FDashedBorderBrush(1f, 1f, 14f, 6f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		fpath.SetPoint(1, new Vector2(rightWidth, 0f));
		fgeo.AddGeo(fpath.Stroke(new FDashedBorderBrush(1f, 1f, 14f, 6f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		this.barSprite = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
		this.barSprite.color = this.barColor;
		this.barSprite.alpha = alpha;
		this.AddChild(this.barSprite);
		this.barSprite.MoveToBack();
		base.x = leftWidth;
		this.ResizeHitbox();
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x06001490 RID: 5264 RVA: 0x0007A411 File Offset: 0x00078611
	public LockButton LockButton
	{
		get
		{
			return this.lockButton;
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x0007A41C File Offset: 0x0007861C
	protected override void UpdateRadius()
	{
		if (this.isOver || this.isDragging || this.lockButton.IsOver)
		{
			base.Radius = 10f;
			this.CircleAlpha = 255;
			this.BarAlpha = 24;
			this.lockButton.IsEnabled = this.CanLock;
			return;
		}
		base.Radius = 5f;
		this.CircleAlpha = 128;
		this.BarAlpha = 0;
		this.lockButton.IsEnabled = false;
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x0007A49F File Offset: 0x0007869F
	protected override void HandleRadiusChanged()
	{
		base.HandleRadiusChanged();
		this.ResizeHitbox();
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x0007A4AD File Offset: 0x000786AD
	protected override void HandleColorChanged()
	{
		base.HandleColorChanged();
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x0007A4B5 File Offset: 0x000786B5
	private void ResizeHitbox()
	{
		base.Hitbox = new Rect(-this.leftWidth, -base.Radius - DragHandle.HEIGHT, this.leftWidth + this.rightWidth, base.Radius * 2f + DragHandle.HEIGHT);
	}

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x06001495 RID: 5269 RVA: 0x0007A4F5 File Offset: 0x000786F5
	// (set) Token: 0x06001496 RID: 5270 RVA: 0x0007A500 File Offset: 0x00078700
	private int CircleAlpha
	{
		get
		{
			return this.circleAlpha;
		}
		set
		{
			if (this.circleAlpha == value)
			{
				return;
			}
			if (this.circleAlphaTween != null)
			{
				this.circleAlphaTween.destroy();
				this.circleAlphaTween = null;
			}
			this.circleAlpha = value;
			this.circleAlphaTween = Go.to(this.circle, CircleButton.TWEEN_DURATION, new GoTweenConfig().intProp("alpha", this.circleAlpha, false).setEaseType(GoEaseType.SineInOut));
		}
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x06001497 RID: 5271 RVA: 0x0007A56A File Offset: 0x0007876A
	// (set) Token: 0x06001498 RID: 5272 RVA: 0x0007A574 File Offset: 0x00078774
	private int BarAlpha
	{
		get
		{
			return this.barAlpha;
		}
		set
		{
			if (this.barAlpha == value)
			{
				return;
			}
			if (this.barAlphaTween != null)
			{
				this.barAlphaTween.destroy();
				this.barAlphaTween = null;
			}
			this.barAlpha = value;
			this.barAlphaTween = Go.to(this, CircleButton.TWEEN_DURATION, new GoTweenConfig().intProp("_BarAlpha", this.barAlpha, false).setEaseType(GoEaseType.SineInOut));
		}
	}

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x06001499 RID: 5273 RVA: 0x0007A5D9 File Offset: 0x000787D9
	// (set) Token: 0x0600149A RID: 5274 RVA: 0x0007A5F5 File Offset: 0x000787F5
	public int _BarAlpha
	{
		get
		{
			if (this.barSprite != null)
			{
				return this.barSprite.alpha;
			}
			return this.barAlpha;
		}
		set
		{
			if (this.barSprite != null)
			{
				this.barSprite.alpha = value;
			}
		}
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x0007A60B File Offset: 0x0007880B
	private void OnPress(Button button, FTouch touch)
	{
		this.isDragging = false;
		this.dragOrigin = touch.position.y;
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x0007A625 File Offset: 0x00078825
	private void OnRelease(Button button, FTouch touch)
	{
		if (!this.isDragging)
		{
			if (this.SignalClick != null)
			{
				this.SignalClick();
			}
		}
		else
		{
			this.isDragging = false;
			if (this.SignalDragEnded != null)
			{
				this.SignalDragEnded();
			}
		}
		this.UpdateRadius();
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x0007A664 File Offset: 0x00078864
	private void OnDrag(Button button, FTouch touch)
	{
		float num = touch.position.y - this.dragOrigin;
		if (!this.isDragging && Mathf.Abs(num) > 5f)
		{
			this.isDragging = true;
			if (this.SignalDragBegun != null)
			{
				this.SignalDragBegun();
			}
		}
		if (this.isDragging && this.SignalDrag != null)
		{
			this.SignalDrag(num);
		}
	}

	// Token: 0x04000C19 RID: 3097
	private bool isDragging;

	// Token: 0x04000C1A RID: 3098
	private float dragOrigin;

	// Token: 0x04000C1B RID: 3099
	private float leftWidth;

	// Token: 0x04000C1C RID: 3100
	private float rightWidth;

	// Token: 0x04000C1D RID: 3101
	private int circleAlpha = 255;

	// Token: 0x04000C1E RID: 3102
	private GoTween circleAlphaTween;

	// Token: 0x04000C1F RID: 3103
	private FGeoSprite barSprite;

	// Token: 0x04000C20 RID: 3104
	private Color32 barColor;

	// Token: 0x04000C21 RID: 3105
	private int barAlpha;

	// Token: 0x04000C22 RID: 3106
	private GoTween barAlphaTween;

	// Token: 0x04000C23 RID: 3107
	private LockButton lockButton;

	// Token: 0x04000C24 RID: 3108
	private bool canLock;

	// Token: 0x04000C25 RID: 3109
	private Button oldOverButton;

	// Token: 0x04000C26 RID: 3110
	public DragHandle.SignalDelegate SignalClick;

	// Token: 0x04000C27 RID: 3111
	public DragHandle.SignalDragDelegate SignalDrag;

	// Token: 0x04000C28 RID: 3112
	public DragHandle.SignalDelegate SignalDragBegun;

	// Token: 0x04000C29 RID: 3113
	public DragHandle.SignalDelegate SignalDragEnded;

	// Token: 0x04000C2A RID: 3114
	private static float HEIGHT = 20f;

	// Token: 0x020001BE RID: 446
	// (Invoke) Token: 0x060014A0 RID: 5280
	public delegate void SignalDragDelegate(float dragDelta);

	// Token: 0x020001BF RID: 447
	// (Invoke) Token: 0x060014A4 RID: 5284
	public delegate void SignalDelegate();
}

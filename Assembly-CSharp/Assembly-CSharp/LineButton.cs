using System;
using UI;
using UnityEngine;

// Token: 0x020001CD RID: 461
public class LineButton : AssetToolbarButton
{
	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06001570 RID: 5488 RVA: 0x00080544 File Offset: 0x0007E744
	// (remove) Token: 0x06001571 RID: 5489 RVA: 0x0008057C File Offset: 0x0007E77C
	public event LineButton.SignalDelegate SignalSelect;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06001572 RID: 5490 RVA: 0x000805B4 File Offset: 0x0007E7B4
	// (remove) Token: 0x06001573 RID: 5491 RVA: 0x000805EC File Offset: 0x0007E7EC
	public event LineButton.SignalDeleteDelegate SignalDelete;

	// Token: 0x06001574 RID: 5492 RVA: 0x00080624 File Offset: 0x0007E824
	public LineButton(AssetToolbar toolbar, Game game, int lineIndex, Rect touchHitbox, bool showDeleteButton, ButtonContext context, bool onSecondRow = false)
		: base(toolbar, context, onSecondRow)
	{
		base.AudioProfile = UIAudioProfile.Line;
		float num = 19f;
		float num2 = 22f;
		bool flag = true;
		if (!this.toolbar.IsHorizontal)
		{
			base.InactiveRadius = LineButton.MobileInactiveRadius * Main.AspectRatioDelta;
			float num3 = LineButton.MobileActiveRadius * Main.AspectRatioDelta;
			base.ActiveRadius = num3;
			base.OverRadius = num3;
			base.SelectedRadius = num3;
			num = num3;
			num2 = num3;
			flag = false;
		}
		else
		{
			base.IsRadio = true;
			base.IsToggleable = true;
		}
		this.touchHitbox = touchHitbox;
		this.game = game;
		this.lineIndex = lineIndex;
		this.showDeleteButton = showDeleteButton;
		this.Color = this.game.City.Theme.UiGreyColor;
		this.pendingColor = this.Color;
		base.IsActive = false;
		base.IsEnabled = false;
		base.IsLocked = true;
		this.deleteButton = new DeleteButton(game, context, num, num2, touchHitbox, flag);
		this.deleteButton.SignalRelease += this.OnDelete;
		if (!this.toolbar.IsHorizontal)
		{
			this.deleteButton.SignalDrag += this.OnDeleteDrag;
		}
		this.deleteButton.IsActive = false;
		Theme theme = game.City.Theme;
		float num4 = num * 0.6f;
		float num5 = num * 0.065f;
		this.locomotiveAllowedButton = new AssetAllowedButton(theme, AssetType.Locomotive, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4, num5, null, true);
		this.tramAllowedButton = new AssetAllowedButton(theme, AssetType.Tram, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4, num5, null, true);
		this.shinkansenAllowedButton = new AssetAllowedButton(theme, AssetType.Shinkansen, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4, num5, null, true);
		this.carriageAllowedButton = new AssetAllowedButton(theme, AssetType.Carriage, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4, num5, null, true);
		AssetType assetType = ((this.game.City.Definition.CrossingStyle == CrossingStyle.Tunnel) ? AssetType.Crossing : AssetType.Bridge);
		this.crossingAllowedButton = new AssetAllowedButton(theme, assetType, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num4, num5, null, true);
		this.locomotiveAllowedButton.IsActive = false;
		this.tramAllowedButton.IsActive = false;
		this.shinkansenAllowedButton.IsActive = false;
		this.carriageAllowedButton.IsActive = false;
		this.crossingAllowedButton.IsActive = false;
		base.SnapRadius();
		if (Main.IsMobile)
		{
			if (showDeleteButton)
			{
				this.dragX = new InertialValue(-base.SelectedRadius * 1.7f, 0f, 20f);
				return;
			}
		}
		else
		{
			this.deleteButton.x = base.SelectedRadius * -0.707f;
			this.deleteButton.y = base.SelectedRadius * 0.707f + (base.SelectedRadius - base.OverRadius);
			this.locomotiveAllowedButton.x = base.SelectedRadius * 0.707f;
			this.locomotiveAllowedButton.y = base.SelectedRadius * 0.707f;
			this.tramAllowedButton.x = base.SelectedRadius;
			this.tramAllowedButton.y = 0f;
			this.shinkansenAllowedButton.x = base.SelectedRadius * 0.707f;
			this.shinkansenAllowedButton.y = base.SelectedRadius * -0.707f;
			this.carriageAllowedButton.x = -base.SelectedRadius;
			this.carriageAllowedButton.y = 0f;
			this.crossingAllowedButton.x = base.SelectedRadius * -0.707f;
			this.crossingAllowedButton.y = base.SelectedRadius * -0.707f;
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x000809C0 File Offset: 0x0007EBC0
	public override void Restart()
	{
		base.Restart();
		this.Color = this.game.City.Theme.UiGreyColor;
		this.pendingColor = this.Color;
		base.IsActive = false;
		base.IsEnabled = false;
		base.IsLocked = true;
		this.isAvailable = false;
		this.deleteHideTimer = -1f;
		this.deleteButton.IsActive = false;
		this.deleteButton.IsEnabled = false;
		this.deleteButton.RemoveFromContainer();
		if (this.dragX != null)
		{
			this.dragX.RawValue = 0f;
			this.dragX.Hold();
			this.circleContainer.x = 0f;
		}
		this.locomotiveAllowedButton.RemoveFromContainer();
		this.tramAllowedButton.RemoveFromContainer();
		this.shinkansenAllowedButton.RemoveFromContainer();
		this.carriageAllowedButton.RemoveFromContainer();
		this.crossingAllowedButton.RemoveFromContainer();
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x00080AB4 File Offset: 0x0007ECB4
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (!this.deleteButton.IsActive && this.deleteButton.container != null && this.deleteButton.Scale <= 0f)
		{
			this.deleteButton.RemoveFromContainer();
			this.locomotiveAllowedButton.RemoveFromContainer();
			this.tramAllowedButton.RemoveFromContainer();
			this.shinkansenAllowedButton.RemoveFromContainer();
			this.carriageAllowedButton.RemoveFromContainer();
			this.crossingAllowedButton.RemoveFromContainer();
		}
		if (this.dragX != null)
		{
			if (this.deleteHideTimer > 0f)
			{
				this.deleteHideTimer -= time.UnsyncedDelta;
				if (this.deleteHideTimer <= 0f)
				{
					this.dragX.SpringTo(0f);
					this.deleteButton.IsEnabled = false;
				}
			}
			bool isSpringing = this.dragX.IsSpringing;
			this.dragX.Update(time);
			this.circleContainer.x = this.dragX.ConstrainedValue;
			base.HitboxPosition = new Vector2(this.circleContainer.x, 0f);
			if (isSpringing && !this.dragX.IsSpringing && Mathf.Approximately(this.circleContainer.x, 0f))
			{
				this.deleteButton.IsActive = false;
				this.deleteButton.RemoveFromContainer();
				this.locomotiveAllowedButton.RemoveFromContainer();
				this.tramAllowedButton.RemoveFromContainer();
				this.shinkansenAllowedButton.RemoveFromContainer();
				this.carriageAllowedButton.RemoveFromContainer();
				this.crossingAllowedButton.RemoveFromContainer();
			}
		}
	}

	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x06001577 RID: 5495 RVA: 0x00080C46 File Offset: 0x0007EE46
	public bool IsAvailable
	{
		get
		{
			return this.isAvailable;
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x00080C50 File Offset: 0x0007EE50
	public void SetAvailable(bool available)
	{
		if (this.isAvailable == available)
		{
			return;
		}
		this.isAvailable = available;
		Color32 color = (this.isAvailable ? this.game.City.Theme.GetLineColor(this.lineIndex, false) : this.game.City.Theme.UiGreyColor);
		if (!base.IsFrozen)
		{
			this.Color = color;
			return;
		}
		this.pendingColor = color;
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00080CC6 File Offset: 0x0007EEC6
	public void CancelDrag()
	{
		if (this.dragX != null)
		{
			this.wasDragCancelled = true;
			this.dragX.SpringTo(0f);
			if (this.deleteButton.IsEnabled)
			{
				this.deleteButton.IsEnabled = false;
			}
		}
	}

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x0600157A RID: 5498 RVA: 0x00080D00 File Offset: 0x0007EF00
	public Line Line
	{
		get
		{
			return this.game.City.GetLineByIndex(this.lineIndex);
		}
	}

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x0600157B RID: 5499 RVA: 0x00080D18 File Offset: 0x0007EF18
	public int LineIndex
	{
		get
		{
			return this.lineIndex;
		}
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00080D20 File Offset: 0x0007EF20
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.Color = (this.isAvailable ? this.game.City.Theme.GetLineColor(this.lineIndex, false) : this.game.City.Theme.UiGreyColor);
		this.pendingColor = this.Color;
	}

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x0600157D RID: 5501 RVA: 0x00080D86 File Offset: 0x0007EF86
	public DeleteButton DeleteButton
	{
		get
		{
			return this.deleteButton;
		}
	}

	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x0600157E RID: 5502 RVA: 0x00080D8E File Offset: 0x0007EF8E
	public AssetAllowedButton LocomotiveAllowedButton
	{
		get
		{
			return this.locomotiveAllowedButton;
		}
	}

	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x0600157F RID: 5503 RVA: 0x00080D96 File Offset: 0x0007EF96
	public AssetAllowedButton TramAllowedButton
	{
		get
		{
			return this.tramAllowedButton;
		}
	}

	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06001580 RID: 5504 RVA: 0x00080D9E File Offset: 0x0007EF9E
	public AssetAllowedButton ShinkansenAllowedButton
	{
		get
		{
			return this.shinkansenAllowedButton;
		}
	}

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x06001581 RID: 5505 RVA: 0x00080DA6 File Offset: 0x0007EFA6
	public AssetAllowedButton CarriageAllowedButton
	{
		get
		{
			return this.carriageAllowedButton;
		}
	}

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x06001582 RID: 5506 RVA: 0x00080DAE File Offset: 0x0007EFAE
	public AssetAllowedButton CrossingAllowedButton
	{
		get
		{
			return this.crossingAllowedButton;
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00080DB6 File Offset: 0x0007EFB6
	public override string ToString()
	{
		return string.Format("[LineButton: LineIndex={0}]", this.lineIndex);
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x00080DD0 File Offset: 0x0007EFD0
	protected override void HandleActiveChanged()
	{
		base.IsLocked = !base.IsActive;
		base.IsEnabled = base.IsActive;
		base.HasShadow = base.IsActive;
		if (!base.IsActive)
		{
			if (this.dragX != null)
			{
				this.dragX.SpringTo(0f);
			}
			if (this.deleteButton != null)
			{
				this.deleteButton.IsActive = false;
			}
			if (this.locomotiveAllowedButton != null)
			{
				this.locomotiveAllowedButton.IsActive = false;
			}
			if (this.tramAllowedButton != null)
			{
				this.tramAllowedButton.IsActive = false;
			}
			if (this.shinkansenAllowedButton != null)
			{
				this.shinkansenAllowedButton.IsActive = false;
			}
			if (this.carriageAllowedButton != null)
			{
				this.carriageAllowedButton.IsActive = false;
			}
			if (this.crossingAllowedButton != null)
			{
				this.crossingAllowedButton.IsActive = false;
			}
		}
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x00080EA0 File Offset: 0x0007F0A0
	public override void HandleSelectedChanged(bool isSelected)
	{
		base.HandleSelectedChanged(isSelected);
		if (this.SignalSelect != null)
		{
			this.SignalSelect(this, isSelected);
		}
		if (this.showDeleteButton || !isSelected)
		{
			this.deleteButton.IsActive = isSelected;
			if (this.game.City.Definition.IsUgc)
			{
				this.locomotiveAllowedButton.IsActive = isSelected && this.game.City.Definition.AllowedTrains.Count > this.lineIndex && this.game.City.Definition.AllowedTrains[this.lineIndex].Contains(AssetType.Locomotive);
				this.tramAllowedButton.IsActive = isSelected && this.game.City.Definition.AllowedTrains.Count > this.lineIndex && this.game.City.Definition.AllowedTrains[this.lineIndex].Contains(AssetType.Tram);
				this.shinkansenAllowedButton.IsActive = isSelected && this.game.City.Definition.AllowedTrains.Count > this.lineIndex && this.game.City.Definition.AllowedTrains[this.lineIndex].Contains(AssetType.Shinkansen);
				this.carriageAllowedButton.IsActive = isSelected && this.game.City.Definition.AllowedTrains.Count > this.lineIndex && this.game.City.Definition.AllowedTrains[this.lineIndex].Contains(AssetType.Carriage);
				this.crossingAllowedButton.IsActive = isSelected && this.game.City.Definition.AllowedTrains.Count > this.lineIndex && this.game.City.Definition.AllowedTrains[this.lineIndex].Contains(AssetType.Crossing);
			}
			if (isSelected)
			{
				this.AddChild(this.deleteButton);
				if (this.game.City.Definition.IsUgc)
				{
					this.AddChild(this.locomotiveAllowedButton);
					this.AddChild(this.tramAllowedButton);
					this.AddChild(this.shinkansenAllowedButton);
					this.AddChild(this.carriageAllowedButton);
					this.AddChild(this.crossingAllowedButton);
				}
			}
		}
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x0008111C File Offset: 0x0007F31C
	protected override void HandleFrozenChanged(bool isFrozen)
	{
		base.HandleFrozenChanged(isFrozen);
		if (!isFrozen && !this.pendingColor.Equals(this.Color))
		{
			this.Color = this.pendingColor;
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x00081152 File Offset: 0x0007F352
	public override bool HandleSingleTouchBegan(FTouch touch)
	{
		bool flag = base.HandleSingleTouchBegan(touch);
		if (flag && this.dragX != null)
		{
			this.BeginDrag(touch.position);
			this.HandleForceTouch(touch);
		}
		return flag;
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0008117C File Offset: 0x0007F37C
	public override void HandleSingleTouchMoved(FTouch touch)
	{
		base.HandleSingleTouchMoved(touch);
		if (this.dragX != null && !this.wasDragCancelled)
		{
			this.dragX.RawValue = this.touchOffset + touch.position.x;
			if (!this.deleteButton.IsActive)
			{
				this.ShowDeleteButton();
			}
			this.deleteButton.IsEnabled = true;
			this.HandleForceTouch(touch);
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x000811E3 File Offset: 0x0007F3E3
	public override void HandleSingleTouchEnded(FTouch touch)
	{
		base.HandleSingleTouchEnded(touch);
		this.StopDrag();
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x000811F2 File Offset: 0x0007F3F2
	public override void HandleSingleTouchCanceled(FTouch touch)
	{
		base.HandleSingleTouchCanceled(touch);
		this.StopDrag();
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x00081201 File Offset: 0x0007F401
	private void HandleForceTouch(FTouch touch)
	{
		if (touch.IsForceful)
		{
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.CloseLine);
			this.OnDelete(null, touch);
			this.SlideClosed();
		}
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x00081224 File Offset: 0x0007F424
	private void OnDelete(Button button, FTouch touch)
	{
		if (this.SignalDelete != null)
		{
			this.SignalDelete(this);
		}
		base.IsSelected = false;
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00081241 File Offset: 0x0007F441
	private void OnDeleteDrag(DeleteButton button, Vector2 dragOrigin, FTouch touch)
	{
		Futile.touchManager.ReplaceCapturedTouchable(button, this);
		this.BeginDrag(dragOrigin);
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x00081258 File Offset: 0x0007F458
	private void BeginDrag(Vector2 touchPosition)
	{
		this.wasDragCancelled = false;
		this.deleteHideTimer = -1f;
		if (this.dragX != null)
		{
			this.dragX.Hold();
		}
		this.touchOffset = this.circleContainer.x - touchPosition.x;
		this.dragStartTime = Time.realtimeSinceStartup;
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x000812B0 File Offset: 0x0007F4B0
	private void StopDrag()
	{
		if (this.dragX != null && !this.wasDragCancelled)
		{
			if (!this.dragX.IsWithinConstraints)
			{
				this.dragX.SpringBackToExtents();
				if (this.dragX.RawValue > this.dragX.Max)
				{
					this.deleteButton.IsEnabled = false;
				}
			}
			else
			{
				bool flag;
				if (Mathf.Abs(this.dragX.AverageVelocity) >= 2f)
				{
					flag = this.dragX.AverageVelocity < 0f;
				}
				else if (Mathf.Abs(this.dragX.AverageVelocity) < LineButton.TapVelocityThreshold && Time.realtimeSinceStartup - this.dragStartTime < LineButton.TapTimeThreshold)
				{
					flag = Mathf.Abs(this.dragX.RawValue - this.dragX.Max) < Math.Abs(this.dragX.RawValue - this.dragX.Min);
					if (flag)
					{
						this.ShowDeleteButton();
					}
				}
				else
				{
					flag = (this.dragX.RawValue - this.dragX.Min) / (this.dragX.Max - this.dragX.Min) < 0.5f;
				}
				if (flag)
				{
					this.dragX.SpringToMin();
				}
				else
				{
					this.SlideClosed();
				}
			}
			this.deleteHideTimer = (this.deleteButton.IsEnabled ? 5f : (-1f));
		}
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x00081424 File Offset: 0x0007F624
	protected override Rect AdjustHitboxForTolerance(Rect hitbox)
	{
		return this.touchHitbox;
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0008142C File Offset: 0x0007F62C
	private void SlideClosed()
	{
		if (this.dragX != null)
		{
			this.dragX.SpringTo(0f);
		}
		this.deleteButton.IsEnabled = false;
		this.wasDragCancelled = true;
		this.locomotiveAllowedButton.IsEnabled = false;
		this.tramAllowedButton.IsEnabled = false;
		this.shinkansenAllowedButton.IsEnabled = false;
		this.carriageAllowedButton.IsEnabled = false;
		this.crossingAllowedButton.IsEnabled = false;
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x000814A0 File Offset: 0x0007F6A0
	private void ShowDeleteButton()
	{
		if (this.deleteButton.container == null)
		{
			this.AddChild(this.deleteButton);
		}
		this.deleteButton.IsActive = true;
		this.deleteButton.SnapRadius();
		if (this.game.City.Definition.IsUgc)
		{
			if (this.locomotiveAllowedButton.container == null)
			{
				this.AddChild(this.locomotiveAllowedButton);
			}
			if (this.tramAllowedButton.container == null)
			{
				this.AddChild(this.tramAllowedButton);
			}
			if (this.shinkansenAllowedButton.container == null)
			{
				this.AddChild(this.shinkansenAllowedButton);
			}
			if (this.carriageAllowedButton.container == null)
			{
				this.AddChild(this.carriageAllowedButton);
			}
			if (this.crossingAllowedButton.container == null)
			{
				this.AddChild(this.crossingAllowedButton);
			}
		}
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x00081571 File Offset: 0x0007F771
	public void SnapAssetButtons()
	{
		this.locomotiveAllowedButton.SnapRadius();
		this.tramAllowedButton.SnapRadius();
		this.shinkansenAllowedButton.SnapRadius();
		this.carriageAllowedButton.SnapRadius();
		this.crossingAllowedButton.SnapRadius();
	}

	// Token: 0x04000CA8 RID: 3240
	private Game game;

	// Token: 0x04000CA9 RID: 3241
	private int lineIndex;

	// Token: 0x04000CAA RID: 3242
	private bool isAvailable;

	// Token: 0x04000CAB RID: 3243
	private Color32 pendingColor;

	// Token: 0x04000CAC RID: 3244
	private bool showDeleteButton;

	// Token: 0x04000CAD RID: 3245
	private DeleteButton deleteButton;

	// Token: 0x04000CAE RID: 3246
	private AssetAllowedButton locomotiveAllowedButton;

	// Token: 0x04000CAF RID: 3247
	private AssetAllowedButton tramAllowedButton;

	// Token: 0x04000CB0 RID: 3248
	private AssetAllowedButton shinkansenAllowedButton;

	// Token: 0x04000CB1 RID: 3249
	private AssetAllowedButton carriageAllowedButton;

	// Token: 0x04000CB2 RID: 3250
	private AssetAllowedButton crossingAllowedButton;

	// Token: 0x04000CB3 RID: 3251
	private float touchOffset;

	// Token: 0x04000CB4 RID: 3252
	private InertialValue dragX;

	// Token: 0x04000CB5 RID: 3253
	private float dragStartTime;

	// Token: 0x04000CB6 RID: 3254
	private float deleteHideTimer = -1f;

	// Token: 0x04000CB7 RID: 3255
	private const float DeleteHideDuration = 5f;

	// Token: 0x04000CB8 RID: 3256
	private bool wasDragCancelled;

	// Token: 0x04000CB9 RID: 3257
	private Rect touchHitbox;

	// Token: 0x04000CBC RID: 3260
	private static float MobileInactiveRadius = CircleButton.DefaultMobileInactiveRadius * 0.75f;

	// Token: 0x04000CBD RID: 3261
	public static float MobileActiveRadius = CircleButton.DefaultMobileActiveRadius * 0.75f;

	// Token: 0x04000CBE RID: 3262
	private static float TapVelocityThreshold = 0.1f;

	// Token: 0x04000CBF RID: 3263
	private static float TapTimeThreshold = 0.4f;

	// Token: 0x020001CE RID: 462
	// (Invoke) Token: 0x06001596 RID: 5526
	public delegate void SignalDelegate(LineButton button, bool selected);

	// Token: 0x020001CF RID: 463
	// (Invoke) Token: 0x0600159A RID: 5530
	public delegate void SignalDeleteDelegate(LineButton button);
}

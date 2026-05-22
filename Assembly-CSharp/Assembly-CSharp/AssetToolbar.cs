using System;
using System.Collections;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class AssetToolbar : Panel, FSingleTouchableInterface, FCapturedTouchableInterface
{
	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00075A5C File Offset: 0x00073C5C
	public static float SideOffset
	{
		get
		{
			return 37f * Main.AspectRatioDelta;
		}
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x00075A6C File Offset: 0x00073C6C
	public AssetToolbar(Game game, AssetToolbarContent content, CardinalDirection position, bool isLocked)
		: base(game.City.Theme, -1f, false, null)
	{
		float num;
		float num2;
		if (!isLocked)
		{
			num = -71f;
			num2 = -11f;
		}
		else
		{
			num = -60f;
			num2 = 0f;
		}
		this.game = game;
		this.content = content;
		Vector2 safeAreaOffset = Platform.Instance.GetSafeAreaOffset(position);
		Vector2 zero = Vector2.zero;
		float num3 = ((position == CardinalDirection.SOUTH) ? 50f : AssetToolbar.SideOffset);
		this.onPosition = Vector2.zero;
		this.offPosition = Vector2.zero;
		if (position == CardinalDirection.EAST)
		{
			this.direction = new Vector2(-1f, 0f);
			zero.x = safeAreaOffset.x;
			this.onPosition.x = Futile.screen.halfWidth - num3;
			this.offPosition.x = Futile.screen.halfWidth + num3 * 1.5f;
			this.offPosition.y = safeAreaOffset.y;
		}
		else if (position == CardinalDirection.SOUTH)
		{
			this.direction = new Vector2(0f, 1f);
			zero.y = safeAreaOffset.y;
			this.onPosition.y = -Futile.screen.halfHeight + num3;
			this.offPosition.x = safeAreaOffset.x;
			this.offPosition.y = -Futile.screen.halfHeight - num3;
		}
		else if (position == CardinalDirection.WEST)
		{
			this.direction = new Vector2(1f, 0f);
			zero.x = safeAreaOffset.x;
			this.onPosition.x = -Futile.screen.halfWidth + num3;
			this.offPosition.x = -Futile.screen.halfWidth - num3 * 1.5f;
			this.offPosition.y = safeAreaOffset.y;
		}
		else
		{
			global::Metro.Debug.Assert(false);
		}
		this.onPosition += safeAreaOffset;
		this.downPosition = this.direction * num - zero;
		this.upPosition = this.direction * num2;
		if (this.game.City.Definition.IsUgc && this.game.City.Definition.LineCount - this.game.City.Definition.PermanentLineCount > 10)
		{
			this.upPosition.y = this.upPosition.y + 52f;
		}
		base.SetPosition(this.offPosition);
		this.body.RemoveFromContainer();
		this.buttonContext = new ButtonContext();
		this.dragContainer = new FContainer();
		this.dragContainer.SetPosition(this.downPosition);
		this.downAnim = new GoTweenConfig().floatProp("x", this.downPosition.x, false).floatProp("y", this.downPosition.y, false).setEaseType(GoEaseType.BackIn);
		this.upAnim = new GoTweenConfig().floatProp("x", this.upPosition.x, false).floatProp("y", this.upPosition.y, false).setEaseType(GoEaseType.ElasticOut);
		this.body.AddChild(this.dragContainer);
		this.buttonDiameter = 52f;
		this.lineButtonDiameter = this.buttonDiameter;
		this.assetButtonDiameter = 68f;
		float num4 = 0f;
		if (!this.IsHorizontal)
		{
			float aspectRatioDelta = Main.AspectRatioDelta;
			this.buttonDiameter *= aspectRatioDelta;
			this.lineButtonDiameter *= aspectRatioDelta;
			this.assetButtonDiameter *= aspectRatioDelta;
			int num5 = ((game.Mode == GameMode.SANDBOX && !this.IsHorizontal) ? 5 : 4);
			float num6 = Mathf.Max(this.assetButtonDiameter * (float)num5 + AssetToolbar.SideOffset, Futile.screen.halfHeight);
			if ((this.content & AssetToolbarContent.Asset) == AssetToolbarContent.Asset)
			{
				num4 = num6;
			}
			else if ((this.content & AssetToolbarContent.Line) == AssetToolbarContent.Line)
			{
				num6 = Mathf.Max(this.assetButtonDiameter * 4f + AssetToolbar.SideOffset, Futile.screen.halfHeight);
				float num7 = num6 + (CircleButton.DefaultMobileActiveRadius - LineButton.MobileActiveRadius);
				this.buttonDiameter = (num7 - AssetToolbar.SideOffset) / 6f;
				this.lineButtonDiameter = this.buttonDiameter;
				num4 = num7;
			}
		}
		this.dimensions.width = this.CreateButtons();
		base.Build(0f, 0.5f);
		if (!this.IsHorizontal)
		{
			this.body.y = -Futile.screen.halfHeight + num4;
		}
		if (!isLocked)
		{
			this.handle = new DragHandle(game.City.Theme, this.dimensions.width, this.buttonContext);
			this.elements.Add(this.handle);
			this.elements.Add(this.handle.LockButton);
			this.handle.y = 40f;
			DragHandle dragHandle = this.handle;
			dragHandle.SignalClick = (DragHandle.SignalDelegate)Delegate.Combine(dragHandle.SignalClick, new DragHandle.SignalDelegate(this.OnHandleClick));
			DragHandle dragHandle2 = this.handle;
			dragHandle2.SignalDrag = (DragHandle.SignalDragDelegate)Delegate.Combine(dragHandle2.SignalDrag, new DragHandle.SignalDragDelegate(this.OnHandleDrag));
			DragHandle dragHandle3 = this.handle;
			dragHandle3.SignalDragBegun = (DragHandle.SignalDelegate)Delegate.Combine(dragHandle3.SignalDragBegun, new DragHandle.SignalDelegate(this.OnHandleDragBegun));
			DragHandle dragHandle4 = this.handle;
			dragHandle4.SignalDragEnded = (DragHandle.SignalDelegate)Delegate.Combine(dragHandle4.SignalDragEnded, new DragHandle.SignalDelegate(this.OnHandleDragEnded));
			this.dragContainer.AddChild(this.handle);
		}
		this.LateUpdate();
		this.UpdateAtoms(null, true);
	}

	// Token: 0x170005A6 RID: 1446
	// (set) Token: 0x060013D4 RID: 5076 RVA: 0x000760B1 File Offset: 0x000742B1
	public int AdditionalButtonOffset
	{
		set
		{
			if (this.additionalButtonOffset == value)
			{
				return;
			}
			this.MoveButtons(this.additionalButtonOffset * -1);
			this.additionalButtonOffset = value;
			this.MoveButtons(this.additionalButtonOffset);
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x000760DE File Offset: 0x000742DE
	private void MoveButtons(int steps = 2)
	{
		if (!this.IsHorizontal)
		{
			this.body.y = this.buttonDiameter * Main.AspectRatioDelta * (float)steps;
		}
	}

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00076102 File Offset: 0x00074302
	public Game Game
	{
		get
		{
			return this.game;
		}
	}

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0007610A File Offset: 0x0007430A
	public AssetToolbarContent Content
	{
		get
		{
			return this.content;
		}
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x00076112 File Offset: 0x00074312
	public void HandleScreenTransition(global::UI.Screen oldScreen, global::UI.Screen newScreen)
	{
		if (newScreen != null && this.handle != null)
		{
			this.handle.ReleaseDrag();
		}
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x0007612C File Offset: 0x0007432C
	public void Restart()
	{
		if (this.handle != null)
		{
			this.handle.ReleaseDrag();
		}
		Go.killAllTweensWithTarget(this);
		this.isDragging = false;
		if (this.handle != null && !this.handle.IsPinned)
		{
			this.isUp = false;
			this.handle.ShortcutKey = KeyCode.UpArrow;
			this.handle.LockButton.ShortcutKey = KeyCode.None;
			this.handle.CanLock = false;
			this.dragContainer.SetPosition(this.downPosition);
			this.buttonContainer.isVisible = false;
		}
		else
		{
			this.dragContainer.SetPosition(this.upPosition);
			this.buttonContainer.isVisible = true;
			if (this.handle != null)
			{
				this.handle.ShortcutKey = KeyCode.DownArrow;
				this.handle.LockButton.ShortcutKey = KeyCode.UpArrow;
			}
		}
		this.dragContainer.isVisible = true;
		base.SetPosition(this.offPosition);
		this.body.RemoveFromContainer();
		this.isForcedUp = false;
		this.manualDropTimer = -1f;
		this.actions.Clear();
		this.actionTimer = -1f;
		this.autoDropTimer = -1f;
		this.activeButton = null;
		this.hoverTimer = -1f;
		this.suppressHover = false;
		this.ignoreHoverUntilOverLost = false;
		this.DeselectAllLines();
		AssetDatabase assetDatabase = this.game.AssetDatabase;
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			this.assetButtons[i].Restart();
			this.assetButtons[i].Count = this.game.AssetDatabase.GetAvailableAssets(this.assetButtons[i].Type);
		}
		int totalAssets = assetDatabase.GetTotalAssets(AssetType.Line);
		for (int j = 0; j < this.lineButtons.Count; j++)
		{
			this.lineButtons[j].Restart();
			this.lineButtons[j].SetAvailable(j < totalAssets);
			this.lineButtons[j].IsActive = this.game.City.GetLineByIndex(j) != null;
		}
		this.hiddenAssets.Clear();
		this.RestartAtoms();
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x00076368 File Offset: 0x00074568
	public void Sync()
	{
		int totalAssets = this.game.AssetDatabase.GetTotalAssets(AssetType.Line);
		for (int i = 0; i < this.lineButtons.Count; i++)
		{
			this.lineButtons[i].Restart();
			this.lineButtons[i].SetAvailable(i < totalAssets);
			this.lineButtons[i].IsActive = this.game.City.GetLineByIndex(i) != null;
			this.lineButtons[i].UpdateHeight(false, this.IsHorizontal ? this.dragContainer.y : this.dragContainer.x);
		}
		this.buttonContainer.isVisible = false;
		this.RestartAtoms();
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x00076433 File Offset: 0x00074633
	public void UpdateNotchState()
	{
		if (Main.IsMobile)
		{
			this.Show(false);
		}
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x00076444 File Offset: 0x00074644
	public void Show(bool snap = false)
	{
		this.AddChild(this.body);
		Go.killAllTweensWithTarget(this);
		if (snap)
		{
			base.x = this.onPosition.x;
			base.y = this.onPosition.y;
			return;
		}
		Go.to(this, 0.65f, new GoTweenConfig().floatProp("x", this.onPosition.x, false).setEaseType(GoEaseType.ElasticOut));
		Go.to(this, 0.65f, new GoTweenConfig().floatProp("y", this.onPosition.y, false).setEaseType(GoEaseType.ElasticOut));
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x000764E8 File Offset: 0x000746E8
	public void Hide()
	{
		Go.killAllTweensWithTarget(this);
		Go.to(this, 0.45f, new GoTweenConfig().floatProp("x", this.offPosition.x, false).setEaseType(GoEaseType.BackIn));
		Go.to(this, 0.45f, new GoTweenConfig().floatProp("y", this.offPosition.y, false).setEaseType(GoEaseType.BackIn)).setOnCompleteHandler(new Action<AbstractGoTween>(this.RemoveBody));
		if (!this.IsUp && !this.AreAnyButtonsForcedUp)
		{
			this.buttonContainer.isVisible = false;
		}
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x00076583 File Offset: 0x00074783
	private void RemoveBody(AbstractGoTween tween)
	{
		this.body.RemoveFromContainer();
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x00076590 File Offset: 0x00074790
	public void Update(TimeInterval time)
	{
		if (this.actionTimer >= 0f)
		{
			this.actionTimer -= time.Delta;
			while (this.actionTimer <= 0f)
			{
				if (this.actions.Count == 0)
				{
					this.actionTimer = -1f;
					break;
				}
				AssetToolbar.Action action = this.actions[0];
				this.actions.RemoveAt(0);
				float num = this.DoAction(action);
				if (num >= 0f)
				{
					this.actionTimer += num;
					this.autoDropTimer = AssetToolbar.AUTO_DROP_DELAY;
					if (this.manualDropTimer >= 0f)
					{
						this.manualDropTimer = Mathf.Max(this.manualDropTimer, this.autoDropTimer);
					}
				}
			}
		}
		if (this.AreAnyButtonsOver || this.game.AssetBuilder.IsBuilding || this.game.LineBuilder.IsBuilding)
		{
			float num2 = 1f;
			if (this.manualDropTimer > 0f)
			{
				this.manualDropTimer = Mathf.Max(this.manualDropTimer, num2);
			}
		}
		if (this.autoDropTimer > 0f && this.actions.Count == 0 && !this.IsForcedUp)
		{
			this.autoDropTimer -= time.Delta;
			if (this.autoDropTimer <= 0f)
			{
				int num3 = 0;
				for (int i = 0; i < this.assetButtons.Count; i++)
				{
					if (this.assetButtons[i].IsForcedUp)
					{
						this.assetButtons[i].SetIsForcedUp(false, this.dragContainer.y, (float)num3 * 0.033333335f);
						num3++;
					}
				}
				for (int j = 0; j < this.lineButtons.Count; j++)
				{
					if (this.lineButtons[j].IsForcedUp)
					{
						this.lineButtons[j].SetIsForcedUp(false, this.dragContainer.y, (float)num3 * 0.033333335f);
						num3++;
					}
				}
				this.autoDropTimer = -1f;
			}
		}
		if (this.handle != null)
		{
			if (this.manualDropTimer > 0f && !this.IsForcedUp && !this.handle.IsPinned)
			{
				this.manualDropTimer -= time.Delta;
				if (this.manualDropTimer <= 0f)
				{
					this.IsUp = false;
					this.manualDropTimer = -1f;
				}
			}
			if (!this.suppressHover && !this.ignoreHoverUntilOverLost)
			{
				bool flag = this.game.AssetBuilder.IsBuilding || this.game.LineBuilder.IsBuilding;
				if (!this.IsUp && this.handle.IsOver && !Input.GetMouseButton(0) && !flag)
				{
					if (this.hoverTimer == -1f)
					{
						this.hoverTimer = AssetToolbar.HOVER_DELAY;
					}
					this.hoverTimer -= time.Delta;
					if (this.hoverTimer <= 0f)
					{
						this.IsUp = true;
						this.suppressHover = true;
						this.hoverTimer = -1f;
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.AssetPanelUp, null, null, -1f, GameScreen.None, false));
					}
				}
				else
				{
					this.hoverTimer = -1f;
				}
			}
			else
			{
				if (this.dragContainer.y == this.DownY)
				{
					this.suppressHover = false;
				}
				if (!this.handle.IsOver)
				{
					this.ignoreHoverUntilOverLost = false;
				}
			}
			if (this.IsUp && this.dragContainer.y == this.UpY)
			{
				this.handle.CanLock = true;
			}
		}
		for (int k = 0; k < this.assetButtons.Count; k++)
		{
			AssetButton assetButton = this.assetButtons[k];
			assetButton.Update(time);
			if (this.IsAssetVisible(assetButton.Type) && !assetButton.Atom.IsVisible && assetButton.VisibleCount > 0)
			{
				assetButton.Atom.SetVisibility(this.buttonContainer, true, true, 0f);
			}
		}
		for (int l = 0; l < this.lineButtons.Count; l++)
		{
			this.lineButtons[l].Update(time);
		}
		this.UpdateAtoms(time, false);
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x000769EC File Offset: 0x00074BEC
	public void LateUpdate()
	{
		float num = (this.IsHorizontal ? this.dragContainer.y : this.dragContainer.x);
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			this.assetButtons[i].UpdateHeight(this.IsUp, num);
		}
		for (int j = 0; j < this.lineButtons.Count; j++)
		{
			this.lineButtons[j].UpdateHeight(this.IsUp, num);
		}
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x00076A78 File Offset: 0x00074C78
	public void ScheduleAudioEvents(float latency)
	{
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			this.assetButtons[i].ScheduleAudioEvents(latency);
		}
		for (int j = 0; j < this.lineButtons.Count; j++)
		{
			this.lineButtons[j].ScheduleAudioEvents(latency);
		}
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x00076AD8 File Offset: 0x00074CD8
	public void Pulse()
	{
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			this.assetButtons[i].Pulse();
		}
		for (int j = 0; j < this.lineButtons.Count; j++)
		{
			this.lineButtons[j].Pulse();
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x00076B34 File Offset: 0x00074D34
	public void PulseAsset(AssetType type, int startCount = -1, int endCount = -1)
	{
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			if (this.assetButtons[i].Type == type)
			{
				this.assetButtons[i].Count = startCount;
				this.assetButtons[i].Atom.SetScale(this.IsHorizontal ? 1.5f : 2f, 0f);
				Main.Instance.StartCoroutine(this.WaitAndSetCount(this.assetButtons[i], 1.2f, endCount));
				Main.Instance.StartCoroutine(this.WaitAndScale(this.assetButtons[i], 2.4f, 1f));
				return;
			}
		}
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x00076C00 File Offset: 0x00074E00
	private IEnumerator WaitAndSetCount(AssetButton button, float delay, int count)
	{
		yield return new WaitForSeconds(delay);
		Vector2 zero = Vector2.zero;
		if (this.game.City.GetCrossingPosition(out zero))
		{
			button.AlertToPosition(zero);
		}
		button.Count = count;
		yield break;
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x00076C24 File Offset: 0x00074E24
	private IEnumerator WaitAndScale(AssetToolbarButton button, float delay, float scale)
	{
		yield return new WaitForSeconds(delay);
		button.Atom.SetScale(scale, 0f);
		yield break;
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x00076C44 File Offset: 0x00074E44
	public AssetButton GetButton(AssetType assetType)
	{
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			if (this.assetButtons[i].Type == assetType)
			{
				return this.assetButtons[i];
			}
		}
		return null;
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00076C89 File Offset: 0x00074E89
	public LineButton GetButton(int lineIndex)
	{
		if (lineIndex < 0 || lineIndex >= this.lineButtons.Count)
		{
			return null;
		}
		return this.lineButtons[lineIndex];
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x00076CAB File Offset: 0x00074EAB
	public Vector2 GetGlobalButtonPosition(Vector2 localButtonPosition)
	{
		return this.buttonContainer.LocalToGlobal(localButtonPosition);
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x00076CBC File Offset: 0x00074EBC
	public void SetLineOpen(int lineIndex, bool isOpen)
	{
		if (isOpen)
		{
			if (this.areLinesVisible)
			{
				if (this.forceUpOnNextLineOpen)
				{
					this.forceUpOnNextLineOpen = false;
					this.IsForcedUp = true;
				}
				else
				{
					this.AddAction(new AssetToolbar.Action(AssetToolbar.ActionType.FORCE_LINES_UP_INFO));
				}
			}
			AssetToolbar.Action action = new AssetToolbar.Action(AssetToolbar.ActionType.OPEN_LINE, lineIndex);
			if (!Main.IsMobile)
			{
				this.AddAction(action);
				return;
			}
			this.DoAction(action);
			return;
		}
		else
		{
			AssetToolbar.Action action2 = new AssetToolbar.Action(AssetToolbar.ActionType.CLOSE_LINE, lineIndex);
			if (!Main.IsMobile && (this.IsUp || this.isDragging || this.AreLinesForcedUp))
			{
				this.AddAction(action2);
				return;
			}
			this.DoAction(action2);
			return;
		}
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x00076D54 File Offset: 0x00074F54
	public void AddAsset(AssetType assetType, bool snap)
	{
		if (assetType == AssetType.Line)
		{
			int totalAssets = this.game.AssetDatabase.GetTotalAssets(AssetType.Line);
			for (int i = 0; i < this.lineButtons.Count; i++)
			{
				this.lineButtons[i].SetAvailable(i < totalAssets);
			}
			return;
		}
		this.UpdateAsset(assetType, snap);
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x00076DAC File Offset: 0x00074FAC
	public void UpdateAsset(AssetType assetType, bool snap = false)
	{
		if (assetType != AssetType.Line)
		{
			if (snap)
			{
				this.DoAction(new AssetToolbar.Action(AssetToolbar.ActionType.SNAP_UPDATE_ASSET, assetType));
				return;
			}
			this.DoAction(new AssetToolbar.Action(AssetToolbar.ActionType.UPDATE_ASSET, assetType));
			AssetButton button = this.GetButton(assetType);
			if (button != null && !button.IsDown)
			{
				this.SetMinDropTimer(0.25f);
			}
		}
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00076DFC File Offset: 0x00074FFC
	public void SetAssetAlert(AssetType assetType, bool isAlerting)
	{
		if (assetType == AssetType.Line)
		{
			if (!isAlerting)
			{
				this.RemoveAction(AssetToolbar.ActionType.ALERT_LINES_EMPTY, AssetType.None);
				for (int i = 0; i < this.lineButtons.Count; i++)
				{
					this.lineButtons[i].IsAlerting = false;
				}
				return;
			}
			bool flag = false;
			for (int j = 0; j < this.lineButtons.Count; j++)
			{
				if (!this.lineButtons[j].IsAvailable)
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.AddAction(new AssetToolbar.Action(AssetToolbar.ActionType.FORCE_LINES_UP_ERROR, assetType));
				this.AddAction(new AssetToolbar.Action(AssetToolbar.ActionType.ALERT_LINES_EMPTY));
				return;
			}
		}
		else
		{
			AssetButton button = this.GetButton(assetType);
			if (button == null)
			{
				return;
			}
			if (isAlerting)
			{
				this.AddAction(new AssetToolbar.Action(AssetToolbar.ActionType.FORCE_ASSET_UP_ERROR, assetType));
				this.AddAction(new AssetToolbar.Action(AssetToolbar.ActionType.ALERT_ASSET_EMPTY, assetType));
				return;
			}
			this.RemoveAction(AssetToolbar.ActionType.ALERT_ASSET_EMPTY, assetType);
			button.IsAlerting = false;
		}
	}

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x060013ED RID: 5101 RVA: 0x00076ECC File Offset: 0x000750CC
	public float DropTimer
	{
		get
		{
			if (!this.isUp)
			{
				return -1f;
			}
			return Mathf.Max(this.autoDropTimer, this.manualDropTimer);
		}
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x00076EF0 File Offset: 0x000750F0
	public void SnapUp()
	{
		this.IsUp = true;
		if (this.upTween != null)
		{
			this.upTween.destroy();
		}
		this.dragContainer.x = this.upPosition.x;
		this.dragContainer.y = this.upPosition.y;
	}

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x060013EF RID: 5103 RVA: 0x00076F43 File Offset: 0x00075143
	// (set) Token: 0x060013F0 RID: 5104 RVA: 0x00076F4C File Offset: 0x0007514C
	public bool IsUp
	{
		get
		{
			return this.isUp;
		}
		set
		{
			this.isUp = value;
			if (this.isUp && this.forceUpOnNextLineOpen)
			{
				this.forceUpOnNextLineOpen = false;
				this.IsForcedUp = true;
			}
			if (this.handle != null)
			{
				this.handle.ShortcutKey = (this.isUp ? KeyCode.DownArrow : KeyCode.UpArrow);
				this.handle.LockButton.ShortcutKey = (this.isUp ? KeyCode.UpArrow : KeyCode.None);
			}
			if (!this.isUp)
			{
				if (this.handle != null)
				{
					this.handle.CanLock = false;
				}
				this.ignoreHoverUntilOverLost = true;
			}
			if (this.isUp)
			{
				this.manualDropTimer = AssetToolbar.MANUAL_DROP_DELAY;
				if (this.dragContainer.GetPosition() != this.upPosition)
				{
					if (this.upTween != null)
					{
						this.upTween.destroy();
					}
					this.upTween = Go.to(this.dragContainer, 0.6f, this.upAnim);
				}
			}
			else
			{
				this.DeselectAllLines();
				this.manualDropTimer = -1f;
				if (this.dragContainer.GetPosition() != this.downPosition)
				{
					if (this.upTween != null)
					{
						this.upTween.destroy();
					}
					this.upTween = Go.to(this.dragContainer, 0.25f, this.downAnim);
				}
			}
			this.buttonContainer.isVisible = true;
		}
	}

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x060013F2 RID: 5106 RVA: 0x000770D0 File Offset: 0x000752D0
	// (set) Token: 0x060013F1 RID: 5105 RVA: 0x000770AB File Offset: 0x000752AB
	public bool IsForcedUp
	{
		get
		{
			if (this.isForcedUp)
			{
				return true;
			}
			for (int i = 0; i < this.assetButtons.Count; i++)
			{
				if (this.assetButtons[i].IsAlerting)
				{
					return true;
				}
			}
			for (int j = 0; j < this.lineButtons.Count; j++)
			{
				if (this.lineButtons[j].IsAlerting)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			this.isForcedUp = value;
			if (this.isForcedUp)
			{
				this.IsUp = true;
				return;
			}
			this.manualDropTimer = AssetToolbar.FORCED_DROP_DELAY;
		}
	}

	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0007713E File Offset: 0x0007533E
	public Vector2 PositionDifference
	{
		get
		{
			return this.downPosition - this.upPosition;
		}
	}

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00077151 File Offset: 0x00075351
	public float UpY
	{
		get
		{
			return this.upPosition.y;
		}
	}

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0007715E File Offset: 0x0007535E
	public float DownY
	{
		get
		{
			return this.downPosition.y;
		}
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0007716B File Offset: 0x0007536B
	public void ForceUpOnNextLineOpen()
	{
		this.forceUpOnNextLineOpen = true;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x00077174 File Offset: 0x00075374
	public void DeselectAllLines()
	{
		for (int i = 0; i < this.lineButtons.Count; i++)
		{
			this.lineButtons[i].IsSelected = false;
			this.lineButtons[i].CancelDrag();
		}
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x000771BA File Offset: 0x000753BA
	public void ResetButtonContext()
	{
		this.buttonContext.Reset(true);
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x000771C8 File Offset: 0x000753C8
	public AssetToolbarAtom GetAtom(int index)
	{
		if (index < 0 || index >= this.atoms.Count)
		{
			return null;
		}
		return this.atoms[index];
	}

	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x060013FA RID: 5114 RVA: 0x000771EA File Offset: 0x000753EA
	public DragHandle Handle
	{
		get
		{
			return this.handle;
		}
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x000771F4 File Offset: 0x000753F4
	public bool HandleSingleTouchBegan(FTouch touch)
	{
		for (int i = 0; i < this.assetButtons.Count; i++)
		{
			if (this.assetButtons[i].HandleSingleTouchBegan(touch))
			{
				this.activeButton = this.assetButtons[i];
				return true;
			}
		}
		for (int j = 0; j < this.lineButtons.Count; j++)
		{
			if (this.lineButtons[j].HandleSingleTouchBegan(touch))
			{
				this.activeButton = this.lineButtons[j];
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0007727E File Offset: 0x0007547E
	public void HandleSingleTouchMoved(FTouch touch)
	{
		if (this.activeButton != null)
		{
			this.activeButton.HandleSingleTouchMoved(touch);
		}
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x00077294 File Offset: 0x00075494
	public void HandleSingleTouchEnded(FTouch touch)
	{
		if (this.activeButton != null)
		{
			this.activeButton.HandleSingleTouchEnded(touch);
			this.activeButton = null;
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x00077294 File Offset: 0x00075494
	public void HandleSingleTouchCanceled(FTouch touch)
	{
		if (this.activeButton != null)
		{
			this.activeButton.HandleSingleTouchEnded(touch);
			this.activeButton = null;
		}
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x000772B1 File Offset: 0x000754B1
	public void OnHandleClick()
	{
		this.IsUp = !this.IsUp;
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(this.IsUp ? UIEventType.AssetPanelUp : UIEventType.AssetPanelDown, null, null, -1f, GameScreen.None, false));
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x000772F0 File Offset: 0x000754F0
	public void OnHandleDrag(float dragDelta)
	{
		float num = this.dragOrigin + dragDelta;
		if (num < this.DownY)
		{
			num = this.DownY;
		}
		else if (num > this.UpY)
		{
			float num2 = Mathf.Min(num - this.UpY, 80f);
			float num3 = num2 / 40f;
			float num4 = 1f / (num3 + 1f);
			num2 *= num4;
			num = this.UpY + num2;
		}
		this.dragContainer.y = num;
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x00077363 File Offset: 0x00075563
	public void OnHandleDragBegun()
	{
		this.dragOrigin = this.dragContainer.y;
		this.isDragging = true;
		this.manualDropTimer = -1f;
		this.buttonContainer.isVisible = true;
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x00077394 File Offset: 0x00075594
	public void OnHandleDragEnded()
	{
		if (this.dragContainer.y > this.UpY)
		{
			this.IsUp = true;
		}
		else if (this.dragContainer.y <= this.DownY)
		{
			this.dragContainer.y = this.DownY;
			this.IsUp = false;
		}
		else
		{
			this.IsUp = (this.dragContainer.y - this.DownY) / (this.UpY - this.DownY) > 0.5f;
		}
		this.isDragging = false;
	}

	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x06001403 RID: 5123 RVA: 0x0007741E File Offset: 0x0007561E
	// (set) Token: 0x06001404 RID: 5124 RVA: 0x00077435 File Offset: 0x00075635
	public bool IsHandleVisible
	{
		get
		{
			return this.handle == null || this.handle.isVisible;
		}
		set
		{
			if (this.handle != null)
			{
				this.handle.isVisible = value;
				this.handle.IsEnabled = value;
			}
		}
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x06001405 RID: 5125 RVA: 0x00077457 File Offset: 0x00075657
	// (set) Token: 0x06001406 RID: 5126 RVA: 0x0007745F File Offset: 0x0007565F
	public bool AreLinesVisible
	{
		get
		{
			return this.areLinesVisible;
		}
		set
		{
			this.areLinesVisible = value;
			if (this.content == AssetToolbarContent.Line)
			{
				this.buttonContainer.isVisible = this.areLinesVisible;
			}
		}
	}

	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x06001407 RID: 5127 RVA: 0x00077482 File Offset: 0x00075682
	// (set) Token: 0x06001408 RID: 5128 RVA: 0x0007748C File Offset: 0x0007568C
	public bool AreUnavailableLinesVisible
	{
		get
		{
			return this.areUnavailableLinesVisible;
		}
		set
		{
			this.areUnavailableLinesVisible = value;
			float num = 0f;
			bool flag = this.areUnavailableLinesVisible;
			for (int i = 0; i < this.lineButtons.Count; i++)
			{
				if (!this.lineButtons[i].IsAvailable)
				{
					if (flag)
					{
						num += 0.33333334f;
					}
					this.lineButtons[i].Atom.SetVisibility(this.buttonContainer, this.areUnavailableLinesVisible, flag, num);
				}
			}
		}
	}

	// Token: 0x170005B3 RID: 1459
	// (set) Token: 0x06001409 RID: 5129 RVA: 0x00077508 File Offset: 0x00075708
	public bool AreAssetsVisible
	{
		set
		{
			if ((this.content & AssetToolbarContent.Asset) != AssetToolbarContent.Asset)
			{
				return;
			}
			for (int i = 0; i < this.assetButtons.Count; i++)
			{
				if (value)
				{
					this.hiddenAssets.Remove(this.assetButtons[i].Type);
				}
				else
				{
					this.hiddenAssets.Add(this.assetButtons[i].Type);
				}
				this.assetButtons[i].Atom.SetVisibility(this.buttonContainer, value, value, 0f);
			}
			if (value && this.forceUpOnNextLineOpen)
			{
				this.forceUpOnNextLineOpen = false;
				this.IsForcedUp = true;
			}
		}
	}

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x0600140A RID: 5130 RVA: 0x000775B1 File Offset: 0x000757B1
	// (set) Token: 0x0600140B RID: 5131 RVA: 0x000775B9 File Offset: 0x000757B9
	public bool IsPauseVisible
	{
		get
		{
			return this.isPauseVisible;
		}
		set
		{
			this.isPauseVisible = value;
		}
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x000775C2 File Offset: 0x000757C2
	public bool IsAssetVisible(AssetType type)
	{
		return !this.hiddenAssets.Contains(type);
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x000775D4 File Offset: 0x000757D4
	public void SetAssetVisible(AssetType type, bool visible, bool applyImmediately = true)
	{
		if ((this.content & AssetToolbarContent.Asset) != AssetToolbarContent.Asset)
		{
			return;
		}
		if (visible)
		{
			while (this.hiddenAssets.Contains(type))
			{
				this.hiddenAssets.Remove(type);
			}
		}
		else if (!this.hiddenAssets.Contains(type))
		{
			this.hiddenAssets.Add(type);
		}
		if (applyImmediately)
		{
			for (int i = 0; i < this.assetButtons.Count; i++)
			{
				if (this.assetButtons[i].Type == type)
				{
					this.assetButtons[i].Atom.SetVisibility(this.buttonContainer, visible, visible, 0f);
					break;
				}
			}
			if (this.forceUpOnNextLineOpen)
			{
				this.forceUpOnNextLineOpen = false;
				this.IsForcedUp = true;
			}
		}
	}

	// Token: 0x170005B5 RID: 1461
	// (get) Token: 0x0600140E RID: 5134 RVA: 0x00077691 File Offset: 0x00075891
	public bool IsHorizontal
	{
		get
		{
			return this.direction.y > 0f || this.direction.y < 0f;
		}
	}

	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x0600140F RID: 5135 RVA: 0x000776B9 File Offset: 0x000758B9
	public float Height
	{
		get
		{
			return this.assetButtons[0].Radius;
		}
	}

	// Token: 0x170005B7 RID: 1463
	// (get) Token: 0x06001410 RID: 5136 RVA: 0x000776CC File Offset: 0x000758CC
	public Vector2 Direction
	{
		get
		{
			return this.direction;
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x000776D4 File Offset: 0x000758D4
	public void HideButtonCounts()
	{
		foreach (AssetButton assetButton in this.assetButtons)
		{
			assetButton.HideCount();
		}
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x00077724 File Offset: 0x00075924
	public void ShowButtonCounts()
	{
		foreach (AssetButton assetButton in this.assetButtons)
		{
			assetButton.ShowCount();
		}
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x00077774 File Offset: 0x00075974
	private AssetButton CreateAssetButton(AssetType assetType)
	{
		if (this.IsHorizontal)
		{
			return new CountAssetButton(this, this.game, assetType, this.buttonContext, !this.game.HasInfiniteAssets);
		}
		return new StackedAssetButton(this, this.game, assetType, this.buttonContext, !this.game.HasInfiniteAssets);
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x000777CC File Offset: 0x000759CC
	private float CreateButtons()
	{
		float num = this.buttonDiameter * 0.5f;
		this.buttonContainer = new FContainer();
		this.buttonContainer.isVisible = false;
		this.body.AddChild(this.buttonContainer);
		bool flag = (this.content & AssetToolbarContent.Asset) == AssetToolbarContent.Asset;
		bool flag2 = (this.content & AssetToolbarContent.Line) == AssetToolbarContent.Line;
		if (flag)
		{
			for (int i = 0; i < 10; i++)
			{
				AssetType assetType = (AssetType)i;
				if (assetType != AssetType.None && assetType != AssetType.Line && !Asset.IsPassive(assetType))
				{
					AssetButton assetButton = this.CreateAssetButton(assetType);
					this.AddButton(assetButton, num);
					num += this.assetButtonDiameter;
					assetButton.DisableSingleTouch();
					assetButton.SignalPress += this.OnAsset;
					this.buttonContainer.AddChild(assetButton);
					this.assetButtons.Add(assetButton);
				}
			}
		}
		if (flag2)
		{
			if (flag)
			{
				num += 26f;
			}
			int totalAssets = this.game.AssetDatabase.GetTotalAssets(AssetType.Line);
			for (int j = 0; j < this.game.City.Definition.LineCount; j++)
			{
				LineButton lineButton = new LineButton(this, this.game, j, new Rect(-this.lineButtonDiameter * 0.5f, -this.lineButtonDiameter * 0.5f, this.lineButtonDiameter * 0.5f + AssetToolbar.SideOffset, this.lineButtonDiameter), this.game.CanRemoveTracks, this.buttonContext, this.lineButtons.Count > 9);
				bool flag3 = !this.game.City.Definition.IsUgc || this.game.City.Definition.CanEditLines == null || this.game.City.Definition.CanEditLines[j];
				if (flag3)
				{
					this.AddButton(lineButton, num);
					this.elements.Add(lineButton.DeleteButton);
					if (this.game.City.Definition.IsUgc)
					{
						this.elements.Add(lineButton.LocomotiveAllowedButton);
						this.elements.Add(lineButton.TramAllowedButton);
						this.elements.Add(lineButton.ShinkansenAllowedButton);
						this.elements.Add(lineButton.CarriageAllowedButton);
						this.elements.Add(lineButton.CrossingAllowedButton);
					}
					lineButton.SetAvailable(j < totalAssets);
				}
				if (!Main.IsMobile)
				{
					lineButton.SignalRelease += this.OnLine;
				}
				if (flag3)
				{
					num += this.buttonDiameter;
				}
				lineButton.SignalSelect += this.LineButtonSelected;
				lineButton.SignalDelete += this.LineButtonDelete;
				if (flag3)
				{
					this.buttonContainer.AddChild(lineButton);
					this.visibleLineButtons.Add(lineButton);
				}
				else
				{
					lineButton.SetAvailable(true);
				}
				this.lineButtons.Add(lineButton);
			}
		}
		if (flag)
		{
			num += 26f;
			for (int k = 0; k < 10; k++)
			{
				AssetType assetType2 = (AssetType)k;
				if (assetType2 != AssetType.Line && Asset.IsPassive(assetType2))
				{
					AssetButton assetButton2 = this.CreateAssetButton(assetType2);
					this.AddButton(assetButton2, num);
					num += this.assetButtonDiameter;
					assetButton2.DisableSingleTouch();
					this.buttonContainer.AddChild(assetButton2);
					this.assetButtons.Add(assetButton2);
				}
			}
		}
		num -= 26f;
		for (int l = 0; l < this.assetButtons.Count; l++)
		{
			AssetButton assetButton3 = this.assetButtons[l];
			if (!Asset.IsPassive(assetButton3.Type))
			{
				this.atoms.Add(new AssetToolbarAtom(this, this.atoms.Count, assetButton3, this.assetButtonDiameter));
			}
		}
		if (this.lineButtons.Count > 0)
		{
			if (this.assetButtons.Count > 0)
			{
				this.atoms.Add(new AssetToolbarAtom(this, this.atoms.Count, null, -1f));
			}
			for (int m = 0; m < this.visibleLineButtons.Count; m++)
			{
				LineButton lineButton2 = this.visibleLineButtons[m];
				AssetToolbarAtom assetToolbarAtom = new AssetToolbarAtom(this, this.atoms.Count, lineButton2, this.lineButtonDiameter);
				this.atoms.Add(assetToolbarAtom);
				lineButton2.AtomWidth = assetToolbarAtom.Width;
			}
			if (this.assetButtons.Count > 0)
			{
				this.atoms.Add(new AssetToolbarAtom(this, this.atoms.Count, null, -1f));
			}
		}
		for (int n = 0; n < this.assetButtons.Count; n++)
		{
			AssetButton assetButton4 = this.assetButtons[n];
			if (Asset.IsPassive(assetButton4.Type))
			{
				this.atoms.Add(new AssetToolbarAtom(this, this.atoms.Count, assetButton4, this.assetButtonDiameter));
			}
		}
		for (int num2 = 0; num2 < this.atoms.Count; num2++)
		{
			AssetToolbarButton button = this.atoms[num2].Button;
			if (button != null)
			{
				button.SnapRadius();
			}
		}
		return this.RestartAtoms();
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x00077CF1 File Offset: 0x00075EF1
	private void AddButton(AssetToolbarButton button, float cursor)
	{
		this.elements.Add(button);
		if (this.IsHorizontal)
		{
			button.x = cursor;
			return;
		}
		button.y = cursor;
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x00077D18 File Offset: 0x00075F18
	private void LineButtonSelected(LineButton button, bool isSelected)
	{
		Line line = button.Line;
		if (line != null)
		{
			line.IsSelected = isSelected;
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x00077D38 File Offset: 0x00075F38
	private void LineButtonDelete(LineButton button)
	{
		Line line = button.Line;
		if (line != null)
		{
			line.Mothball();
		}
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x00077D58 File Offset: 0x00075F58
	private float RestartAtoms()
	{
		foreach (AssetButton assetButton in this.assetButtons)
		{
			assetButton.Atom.SetVisibility(this.buttonContainer, (assetButton.Count > 0 || this.game.AssetDatabase.GetTotalAssets(assetButton.Type) > 0) && this.IsAssetVisible(assetButton.Type), false, 0f);
			assetButton.SnapRadius();
		}
		for (int i = 0; i < this.lineButtons.Count; i++)
		{
			if (!this.lineButtons[i].IsAvailable)
			{
				this.lineButtons[i].Atom.SetVisibility(this.buttonContainer, this.areUnavailableLinesVisible, false, 0f);
			}
		}
		foreach (AssetToolbarAtom assetToolbarAtom in this.atoms)
		{
			assetToolbarAtom.Snap();
			AssetToolbarButton button = assetToolbarAtom.Button;
			if (button != null)
			{
				button.SnapRadius();
			}
		}
		return this.UpdateAtoms(null, true);
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x00077E9C File Offset: 0x0007609C
	private float UpdateAtoms(TimeInterval time, bool forceUpdate = false)
	{
		bool flag = forceUpdate;
		for (int i = 0; i < this.atoms.Count; i++)
		{
			if (this.atoms[i].RequiresUpdate)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return 0f;
		}
		if (time != null)
		{
			for (int j = 0; j < this.atoms.Count; j++)
			{
				this.atoms[j].Update(time);
			}
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = -1;
		float num4 = 0f;
		for (int k = 0; k < this.atoms.Count; k++)
		{
			float width = this.atoms[k].Width;
			bool flag2 = this.atoms[k].Button is LineButton;
			if (this.game.City.Definition.IsUgc && num3 != -1 && k > num3 + 9 && flag2)
			{
				if (k > num3 + 10)
				{
					num4 += width * 0.5f;
				}
				this.atoms[k].Position = num4 * (float)(this.IsHorizontal ? 1 : (-1));
				num4 += width * 0.5f;
				if (width > 0f)
				{
					num2 = width;
				}
			}
			else
			{
				if (num > 0f)
				{
					num += width * 0.5f;
				}
				this.atoms[k].Position = num * (float)(this.IsHorizontal ? 1 : (-1));
				if (num3 == -1 && flag2)
				{
					num3 = k;
					num4 = num;
				}
				num += width * 0.5f;
				if (width > 0f)
				{
					num2 = width;
				}
			}
		}
		float num5 = 0f;
		float num6 = num - num2 * 0.5f;
		if (this.IsHorizontal)
		{
			if (this.visibleLineButtons.Count >= 3)
			{
				if (!this.game.City.Definition.IsUgc)
				{
					num5 = (this.visibleLineButtons[2].x + this.visibleLineButtons[3].x) * 0.5f;
				}
				else
				{
					num5 = (this.visibleLineButtons[0].x + this.visibleLineButtons[Mathf.Min(this.visibleLineButtons.Count - 1, 7)].x) * 0.5f;
				}
				this.body.x = -num5;
			}
			if (num6 > Futile.screen.width * 2f / 3f)
			{
				float num7 = (this.assetButtons[0].x - this.assetButtons[1].x) * -0.5f;
				num6 -= num7;
				for (int l = 0; l < this.assetButtons.Count; l++)
				{
					if (this.assetButtons[l].Type != AssetType.Crossing)
					{
						this.assetButtons[l].x += num7;
					}
				}
			}
		}
		if (this.handle != null)
		{
			this.handle.SetWidth(num5, num6 - num5);
		}
		return num6;
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x000781C4 File Offset: 0x000763C4
	private void AddAction(AssetToolbar.Action action)
	{
		if ((action.Type == AssetToolbar.ActionType.FORCE_LINES_UP_INFO || action.Type == AssetToolbar.ActionType.FORCE_LINES_UP_ERROR) && this.AreLinesForcedUp)
		{
			return;
		}
		if (this.actionTimer < 0f)
		{
			global::Metro.Debug.Assert(this.actions.Count == 0);
			this.actionTimer = 0f;
		}
		this.actions.Add(action);
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x00078224 File Offset: 0x00076424
	private void RemoveAction(AssetToolbar.ActionType actionType, AssetType assetType = AssetType.None)
	{
		int i = 0;
		while (i < this.actions.Count)
		{
			if (this.actions[i].Type == actionType && this.actions[i].Asset == assetType)
			{
				this.actions.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x00078284 File Offset: 0x00076484
	private float DoAction(AssetToolbar.Action action)
	{
		this.buttonContainer.isVisible = true;
		switch (action.Type)
		{
		case AssetToolbar.ActionType.FORCE_LINES_UP_INFO:
		case AssetToolbar.ActionType.FORCE_LINES_UP_ERROR:
		{
			if (this.isDragging || this.IsUp)
			{
				return -1f;
			}
			if (this.lineButtons.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < this.lineButtons.Count; i++)
			{
				this.lineButtons[i].SetIsForcedUp(true, this.dragContainer.y, (float)i * 0.033333335f);
				num = Mathf.Max(num, this.lineButtons[i].TimeUntilForcedUp);
			}
			if (action.Type == AssetToolbar.ActionType.FORCE_LINES_UP_INFO)
			{
				return num + 0.25f;
			}
			return num * 0.5f;
		}
		case AssetToolbar.ActionType.FORCE_ASSET_UP_INFO:
		case AssetToolbar.ActionType.FORCE_ASSET_UP_ERROR:
		{
			if (this.isDragging || this.IsUp)
			{
				return 0f;
			}
			AssetButton button = this.GetButton(action.Asset);
			if (button == null)
			{
				return 0f;
			}
			button.IsForcedUp = true;
			if (action.Type == AssetToolbar.ActionType.FORCE_ASSET_UP_INFO)
			{
				return button.TimeUntilForcedUp + 0.25f;
			}
			return button.TimeUntilForcedUp * 0.5f;
		}
		case AssetToolbar.ActionType.UNLOCK_LINE:
		{
			LineButton button2 = this.GetButton(action.Line);
			if (button2 == null)
			{
				return 0f;
			}
			button2.SetAvailable(true);
			return 0.75f;
		}
		case AssetToolbar.ActionType.OPEN_LINE:
		{
			LineButton button3 = this.GetButton(action.Line);
			if (button3 == null)
			{
				return 0f;
			}
			AudioEvent audioEvent = AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.LineOpened, this.game.City.Clock, 0.5f, 1f, this.game.City.GetLineByIndex(action.Line), -1f);
			AudioSystem.Instance.ScheduleEvent(audioEvent);
			button3.IsActive = true;
			return 0.75f;
		}
		case AssetToolbar.ActionType.CLOSE_LINE:
		{
			LineButton button4 = this.GetButton(action.Line);
			if (button4 == null)
			{
				return 0f;
			}
			if (this.game.City.GetLineByIndex(action.Line) == null && button4.IsActive)
			{
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.LineClosed, this.game.City.Clock, 0.5f, 1f, null, -1f));
				this.GetButton(action.Line).IsActive = false;
			}
			return 0.75f;
		}
		case AssetToolbar.ActionType.ALERT_LINES_EMPTY:
		{
			if (this.lineButtons.Count == 0)
			{
				return 0f;
			}
			for (int j = 0; j < this.lineButtons.Count; j++)
			{
				if (!this.lineButtons[j].IsAvailable)
				{
					this.lineButtons[j].IsAlerting = true;
				}
			}
			return 0.75f;
		}
		case AssetToolbar.ActionType.UPDATE_ASSET:
		{
			AssetButton button5 = this.GetButton(action.Asset);
			if (button5 != null)
			{
				int availableAssets = this.game.AssetDatabase.GetAvailableAssets(action.Asset);
				if (availableAssets > 0)
				{
					this.IsAssetVisible(button5.Type);
				}
				button5.Count = availableAssets;
			}
			return 0f;
		}
		case AssetToolbar.ActionType.SNAP_UPDATE_ASSET:
		{
			AssetButton button6 = this.GetButton(action.Asset);
			if (button6 != null)
			{
				int availableAssets2 = this.game.AssetDatabase.GetAvailableAssets(action.Asset);
				if (availableAssets2 > 0)
				{
					this.IsAssetVisible(button6.Type);
				}
				button6.SnapCount(availableAssets2);
			}
			return 0f;
		}
		case AssetToolbar.ActionType.ALERT_ASSET_EMPTY:
		{
			AssetButton button7 = this.GetButton(action.Asset);
			if (button7 == null)
			{
				return 0f;
			}
			button7.IsAlerting = true;
			return 0.75f;
		}
		default:
			return 0f;
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x00078634 File Offset: 0x00076834
	private void OnAsset(Button button, FTouch touch)
	{
		AssetButton assetButton = button as AssetButton;
		if (assetButton == null)
		{
			return;
		}
		this.game.AssetBuilder.NewAsset(assetButton.Type, this.game.City.Definition.TrainDefinition.Capacity, touch.position, null);
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x00078684 File Offset: 0x00076884
	private void OnLine(Button button, FTouch touch)
	{
		LineButton lineButton = button as LineButton;
		if (lineButton == null)
		{
			return;
		}
		if (!lineButton.IsSelected)
		{
			lineButton.IsSelected = false;
			return;
		}
		if (!lineButton.IsActive)
		{
			return;
		}
		Line line = lineButton.Line;
		if (line != null && line.IsMothballed)
		{
			return;
		}
		for (int i = 0; i < this.lineButtons.Count; i++)
		{
			if (this.lineButtons[i] != lineButton)
			{
				this.lineButtons[i].IsSelected = false;
				this.lineButtons[i].SnapAssetButtons();
			}
		}
		this.IsUp = true;
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x00078717 File Offset: 0x00076917
	private void SetMinDropTimer(float minDropTimer)
	{
		if (this.autoDropTimer > 0f)
		{
			this.autoDropTimer = Mathf.Max(this.autoDropTimer, minDropTimer);
		}
		if (this.manualDropTimer > 0f)
		{
			this.manualDropTimer = Mathf.Max(this.manualDropTimer, minDropTimer);
		}
	}

	// Token: 0x170005B8 RID: 1464
	// (get) Token: 0x06001420 RID: 5152 RVA: 0x00078758 File Offset: 0x00076958
	private bool AreLinesForcedUp
	{
		get
		{
			for (int i = 0; i < this.actions.Count; i++)
			{
				if (this.actions[i].Type == AssetToolbar.ActionType.FORCE_LINES_UP_INFO || this.actions[i].Type == AssetToolbar.ActionType.FORCE_LINES_UP_ERROR)
				{
					return true;
				}
			}
			return this.lineButtons.Count > 0 && this.lineButtons[0].IsForcedUp;
		}
	}

	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x06001421 RID: 5153 RVA: 0x000787D0 File Offset: 0x000769D0
	private bool AreAnyButtonsOver
	{
		get
		{
			if (this.handle != null && this.handle.IsOver)
			{
				return true;
			}
			for (int i = 0; i < this.assetButtons.Count; i++)
			{
				if (this.assetButtons[i].IsOver)
				{
					return true;
				}
			}
			for (int j = 0; j < this.lineButtons.Count; j++)
			{
				if (this.lineButtons[j].IsOver)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x0007884C File Offset: 0x00076A4C
	private bool AreAnyButtonsForcedUp
	{
		get
		{
			for (int i = 0; i < this.assetButtons.Count; i++)
			{
				if (this.assetButtons[i].IsForcedUp)
				{
					return true;
				}
			}
			for (int j = 0; j < this.lineButtons.Count; j++)
			{
				if (this.lineButtons[j].IsForcedUp)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x04000BA5 RID: 2981
	private Game game;

	// Token: 0x04000BA6 RID: 2982
	private AssetToolbarContent content;

	// Token: 0x04000BA7 RID: 2983
	private DragHandle handle;

	// Token: 0x04000BA8 RID: 2984
	private FContainer dragContainer;

	// Token: 0x04000BA9 RID: 2985
	private FContainer buttonContainer;

	// Token: 0x04000BAA RID: 2986
	private float dragOrigin;

	// Token: 0x04000BAB RID: 2987
	private bool isDragging;

	// Token: 0x04000BAC RID: 2988
	private bool isUp;

	// Token: 0x04000BAD RID: 2989
	private bool isForcedUp;

	// Token: 0x04000BAE RID: 2990
	private bool forceUpOnNextLineOpen;

	// Token: 0x04000BAF RID: 2991
	private AbstractGoTween upTween;

	// Token: 0x04000BB0 RID: 2992
	private float manualDropTimer = -1f;

	// Token: 0x04000BB1 RID: 2993
	private static float MANUAL_DROP_DELAY = 8f;

	// Token: 0x04000BB2 RID: 2994
	private static float FORCED_DROP_DELAY = 11f;

	// Token: 0x04000BB3 RID: 2995
	private bool suppressHover;

	// Token: 0x04000BB4 RID: 2996
	private bool ignoreHoverUntilOverLost;

	// Token: 0x04000BB5 RID: 2997
	private float hoverTimer = -1f;

	// Token: 0x04000BB6 RID: 2998
	private static float HOVER_DELAY = 0.5f;

	// Token: 0x04000BB7 RID: 2999
	private List<AssetToolbar.Action> actions = new List<AssetToolbar.Action>();

	// Token: 0x04000BB8 RID: 3000
	private float actionTimer = -1f;

	// Token: 0x04000BB9 RID: 3001
	private float autoDropTimer = -1f;

	// Token: 0x04000BBA RID: 3002
	private static float AUTO_DROP_DELAY = 0.5f;

	// Token: 0x04000BBB RID: 3003
	private List<AssetToolbarAtom> atoms = new List<AssetToolbarAtom>();

	// Token: 0x04000BBC RID: 3004
	private List<AssetButton> assetButtons = new List<AssetButton>();

	// Token: 0x04000BBD RID: 3005
	private List<LineButton> lineButtons = new List<LineButton>();

	// Token: 0x04000BBE RID: 3006
	private bool areLinesVisible = true;

	// Token: 0x04000BBF RID: 3007
	private bool areUnavailableLinesVisible = true;

	// Token: 0x04000BC0 RID: 3008
	private List<AssetType> hiddenAssets = new List<AssetType>();

	// Token: 0x04000BC1 RID: 3009
	private bool isPauseVisible = true;

	// Token: 0x04000BC2 RID: 3010
	private AssetToolbarButton activeButton;

	// Token: 0x04000BC3 RID: 3011
	private Vector2 onPosition;

	// Token: 0x04000BC4 RID: 3012
	private Vector2 offPosition;

	// Token: 0x04000BC5 RID: 3013
	private Vector2 direction;

	// Token: 0x04000BC6 RID: 3014
	private const float ASSET_BUTTON_WIDTH = 68f;

	// Token: 0x04000BC7 RID: 3015
	private const float BUTTON_WIDTH = 52f;

	// Token: 0x04000BC8 RID: 3016
	private float buttonDiameter;

	// Token: 0x04000BC9 RID: 3017
	private float lineButtonDiameter;

	// Token: 0x04000BCA RID: 3018
	private float assetButtonDiameter;

	// Token: 0x04000BCB RID: 3019
	private Vector2 downPosition;

	// Token: 0x04000BCC RID: 3020
	private Vector2 upPosition;

	// Token: 0x04000BCD RID: 3021
	private const float RUBBER_BAND = 80f;

	// Token: 0x04000BCE RID: 3022
	private const float BUTTON_TWEEN_DELAY = 0.033333335f;

	// Token: 0x04000BCF RID: 3023
	private const float TWEEN_DOWN_TIME = 0.25f;

	// Token: 0x04000BD0 RID: 3024
	private const float TWEEN_UP_TIME = 0.6f;

	// Token: 0x04000BD1 RID: 3025
	private const float DefaultSideOffset = 37f;

	// Token: 0x04000BD2 RID: 3026
	private const float BottomOffset = 50f;

	// Token: 0x04000BD3 RID: 3027
	private GoTweenConfig downAnim;

	// Token: 0x04000BD4 RID: 3028
	private GoTweenConfig upAnim;

	// Token: 0x04000BD5 RID: 3029
	private List<LineButton> visibleLineButtons = new List<LineButton>();

	// Token: 0x04000BD6 RID: 3030
	private int additionalButtonOffset;

	// Token: 0x020001B3 RID: 435
	private enum ActionType
	{
		// Token: 0x04000BD8 RID: 3032
		FORCE_LINES_UP_INFO,
		// Token: 0x04000BD9 RID: 3033
		FORCE_LINES_UP_ERROR,
		// Token: 0x04000BDA RID: 3034
		FORCE_ASSET_UP_INFO,
		// Token: 0x04000BDB RID: 3035
		FORCE_ASSET_UP_ERROR,
		// Token: 0x04000BDC RID: 3036
		UNLOCK_LINE,
		// Token: 0x04000BDD RID: 3037
		OPEN_LINE,
		// Token: 0x04000BDE RID: 3038
		CLOSE_LINE,
		// Token: 0x04000BDF RID: 3039
		ALERT_LINES_EMPTY,
		// Token: 0x04000BE0 RID: 3040
		UPDATE_ASSET,
		// Token: 0x04000BE1 RID: 3041
		SNAP_UPDATE_ASSET,
		// Token: 0x04000BE2 RID: 3042
		ALERT_ASSET_EMPTY
	}

	// Token: 0x020001B4 RID: 436
	private struct Action
	{
		// Token: 0x06001424 RID: 5156 RVA: 0x000788DA File Offset: 0x00076ADA
		public Action(AssetToolbar.ActionType type)
		{
			this = default(AssetToolbar.Action);
			this.Type = type;
			this.Line = -1;
			this.Asset = AssetType.None;
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x000788F8 File Offset: 0x00076AF8
		public Action(AssetToolbar.ActionType type, int line)
		{
			this.Type = type;
			this.Line = line;
			this.Asset = AssetType.None;
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0007890F File Offset: 0x00076B0F
		public Action(AssetToolbar.ActionType type, AssetType asset)
		{
			this.Type = type;
			this.Line = -1;
			this.Asset = asset;
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x00078926 File Offset: 0x00076B26
		// (set) Token: 0x06001428 RID: 5160 RVA: 0x0007892E File Offset: 0x00076B2E
		public AssetToolbar.ActionType Type { readonly get; private set; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x00078937 File Offset: 0x00076B37
		// (set) Token: 0x0600142A RID: 5162 RVA: 0x0007893F File Offset: 0x00076B3F
		public int Line { readonly get; private set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x00078948 File Offset: 0x00076B48
		// (set) Token: 0x0600142C RID: 5164 RVA: 0x00078950 File Offset: 0x00076B50
		public AssetType Asset { readonly get; private set; }
	}
}

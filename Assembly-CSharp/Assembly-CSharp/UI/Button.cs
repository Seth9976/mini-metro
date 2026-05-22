using System;
using JetBrains.Annotations;
using UnityEngine;

namespace UI
{
	// Token: 0x02000397 RID: 919
	public abstract class Button : Element, FSingleTouchableInterface, FCapturedTouchableInterface
	{
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060025BA RID: 9658 RVA: 0x000E7D9C File Offset: 0x000E5F9C
		// (remove) Token: 0x060025BB RID: 9659 RVA: 0x000E7DD4 File Offset: 0x000E5FD4
		public event Button.TouchEventDelegate SignalPress;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060025BC RID: 9660 RVA: 0x000E7E0C File Offset: 0x000E600C
		// (remove) Token: 0x060025BD RID: 9661 RVA: 0x000E7E44 File Offset: 0x000E6044
		public event Button.TouchEventDelegate SignalRelease;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060025BE RID: 9662 RVA: 0x000E7E7C File Offset: 0x000E607C
		// (remove) Token: 0x060025BF RID: 9663 RVA: 0x000E7EB4 File Offset: 0x000E60B4
		public event Button.TouchEventDelegate SignalReleaseOutside;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060025C0 RID: 9664 RVA: 0x000E7EEC File Offset: 0x000E60EC
		// (remove) Token: 0x060025C1 RID: 9665 RVA: 0x000E7F24 File Offset: 0x000E6124
		public event Button.TouchEventDelegate SignalMove;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060025C2 RID: 9666 RVA: 0x000E7F5C File Offset: 0x000E615C
		// (remove) Token: 0x060025C3 RID: 9667 RVA: 0x000E7F94 File Offset: 0x000E6194
		public event Button.TouchEventDelegate SignalMouseIn;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060025C4 RID: 9668 RVA: 0x000E7FCC File Offset: 0x000E61CC
		// (remove) Token: 0x060025C5 RID: 9669 RVA: 0x000E8004 File Offset: 0x000E6204
		public event Button.TouchEventDelegate SignalMouseOut;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060025C6 RID: 9670 RVA: 0x000E803C File Offset: 0x000E623C
		// (remove) Token: 0x060025C7 RID: 9671 RVA: 0x000E8074 File Offset: 0x000E6274
		public event Button.ButtonEventDelegate SignalSelection;

		// Token: 0x060025C8 RID: 9672 RVA: 0x000E80AC File Offset: 0x000E62AC
		public Button(ButtonContext context = null)
		{
			if (context != null)
			{
				this.context = context;
				context.AddButton(this);
			}
			else
			{
				base.ListenForUpdate(new Futile.FutileUpdateDelegate(this.HandleUpdate));
			}
			base.EnableSingleTouch();
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000E80F8 File Offset: 0x000E62F8
		public void SetButtonContext([NotNull] ButtonContext newContext)
		{
			if (this.context != null)
			{
				this.context.RemoveButton(this);
			}
			else
			{
				base.RemoveListenForUpdate();
			}
			this.context = newContext;
			this.context.AddButton(this);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000E8129 File Offset: 0x000E6329
		public virtual void Release()
		{
			base.DisableSingleTouch();
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x000E8131 File Offset: 0x000E6331
		public override int touchPriority
		{
			get
			{
				if (this.touchPriorityOverride != -1)
				{
					return this.touchPriorityOverride;
				}
				return base.touchPriority;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x000E8149 File Offset: 0x000E6349
		// (set) Token: 0x060025CD RID: 9677 RVA: 0x000E8151 File Offset: 0x000E6351
		public int TouchPriorityOverride
		{
			get
			{
				return this.touchPriorityOverride;
			}
			set
			{
				this.touchPriorityOverride = value;
			}
		}

		// Token: 0x060025CE RID: 9678
		protected abstract bool ContainsPoint(Vector2 point);

		// Token: 0x060025CF RID: 9679 RVA: 0x000E815A File Offset: 0x000E635A
		public void UpdateOverState()
		{
			this.IsOver = base.isVisible && !base.IsLocked && this.IsEnabled && this.ContainsPoint(base.GetLocalMousePosition());
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000E818C File Offset: 0x000E638C
		public void Click()
		{
			if (this.isEnabled)
			{
				this.HandleClick();
				if (this.IsRadio)
				{
					this.HandleRadioSelect();
				}
				if (this.SignalRelease != null)
				{
					this.SignalRelease(this, null);
				}
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Click, this, null, -1f, GameScreen.None, false));
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void CancelAnimation()
		{
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000E81E4 File Offset: 0x000E63E4
		public virtual bool HandleSingleTouchBegan(FTouch touch)
		{
			if (base.IsLocked)
			{
				return false;
			}
			if (!base.isVisible)
			{
				return false;
			}
			this.IsPressed = false;
			if (!base.IsAncestryVisible())
			{
				return false;
			}
			if (this.context == null)
			{
				this.UpdateOverState();
			}
			else
			{
				this.context.Update();
			}
			if (!this.IsOver || (this.context != null && this.context.OverButton != this))
			{
				return false;
			}
			if (this.isEnabled)
			{
				if (this.SignalPress != null)
				{
					this.SignalPress(this, touch);
				}
				this.IsPressed = true;
			}
			return true;
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000E8276 File Offset: 0x000E6476
		public virtual void HandleSingleTouchMoved(FTouch touch)
		{
			if (base.IsLocked)
			{
				return;
			}
			this.IsPressed = this.IsOver;
			if (this.SignalMove != null)
			{
				this.SignalMove(this, touch);
			}
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000E82A4 File Offset: 0x000E64A4
		public virtual void HandleSingleTouchEnded(FTouch touch)
		{
			if (base.IsLocked)
			{
				return;
			}
			if (this.IsPressed)
			{
				this.HandleClick();
				if (this.IsRadio)
				{
					this.HandleRadioSelect();
				}
				if (this.SignalRelease != null)
				{
					this.SignalRelease(this, touch);
				}
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Click, this, null, -1f, GameScreen.None, false));
			}
			else if (this.SignalReleaseOutside != null)
			{
				this.SignalReleaseOutside(this, touch);
			}
			this.IsPressed = false;
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000E8323 File Offset: 0x000E6523
		public virtual void HandleSingleTouchCanceled(FTouch touch)
		{
			if (base.IsLocked)
			{
				return;
			}
			this.IsPressed = false;
			if (this.SignalReleaseOutside != null)
			{
				this.SignalReleaseOutside(this, touch);
			}
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000E834C File Offset: 0x000E654C
		public virtual void HandleShortcutKeyDown()
		{
			if (base.IsLocked || (!this.IsEnabled && !this.AlwaysListensForShortcutKey))
			{
				return;
			}
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Click, this, null, -1f, GameScreen.None, false));
			this.HandleClick();
			if (this.IsRadio)
			{
				this.HandleRadioSelect();
			}
			if (this.SignalRelease != null)
			{
				this.SignalRelease(this, null);
			}
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleOverButtonChanged(Button overButton)
		{
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleSelectedButtonChanged(Button selectedButton)
		{
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000E83B5 File Offset: 0x000E65B5
		public override string ToString()
		{
			return "[UI.Button]";
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x000E83BC File Offset: 0x000E65BC
		// (set) Token: 0x060025DB RID: 9691 RVA: 0x000E83C4 File Offset: 0x000E65C4
		public bool AlwaysListensForShortcutKey { get; set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x060025DC RID: 9692 RVA: 0x000E83CD File Offset: 0x000E65CD
		// (set) Token: 0x060025DD RID: 9693 RVA: 0x000E83D5 File Offset: 0x000E65D5
		public KeyCode ShortcutKey
		{
			get
			{
				return this.shortcutKey;
			}
			set
			{
				this.shortcutKey = value;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x060025DE RID: 9694 RVA: 0x000E83DE File Offset: 0x000E65DE
		// (set) Token: 0x060025DF RID: 9695 RVA: 0x000E83E6 File Offset: 0x000E65E6
		public KeyCode AlternateShortcutKey
		{
			get
			{
				return this.alternateShortcutKey;
			}
			set
			{
				this.alternateShortcutKey = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x060025E0 RID: 9696 RVA: 0x000E83EF File Offset: 0x000E65EF
		// (set) Token: 0x060025E1 RID: 9697 RVA: 0x000E83F7 File Offset: 0x000E65F7
		public bool IsEnabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				if (this.isEnabled == value)
				{
					return;
				}
				this.isEnabled = value;
				this.HandleEnabledChanged(this.isEnabled);
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000E8416 File Offset: 0x000E6616
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x000E8420 File Offset: 0x000E6620
		public bool IsSelected
		{
			get
			{
				return this.isSelected;
			}
			set
			{
				if (this.isSelected == value)
				{
					return;
				}
				this.isSelected = value;
				if (this.context != null && this.isSelected)
				{
					this.context.OnRadioSelect(this);
				}
				this.HandleSelectedChanged(this.isSelected);
				if (this.SignalSelection != null)
				{
					this.SignalSelection(this);
				}
				if (this.IsRadio && !this.IsToggleable)
				{
					base.IsLocked = this.isSelected;
				}
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x000E8496 File Offset: 0x000E6696
		// (set) Token: 0x060025E5 RID: 9701 RVA: 0x000E849E File Offset: 0x000E669E
		public bool IsRadio
		{
			get
			{
				return this.isRadio;
			}
			set
			{
				this.isRadio = value;
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000E84A7 File Offset: 0x000E66A7
		// (set) Token: 0x060025E7 RID: 9703 RVA: 0x000E84AF File Offset: 0x000E66AF
		public bool IsToggleable
		{
			get
			{
				return this.isToggleable;
			}
			set
			{
				this.isToggleable = value;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x000E84B8 File Offset: 0x000E66B8
		// (set) Token: 0x060025E9 RID: 9705 RVA: 0x000E84C0 File Offset: 0x000E66C0
		public bool IsOver
		{
			get
			{
				return this.isOver;
			}
			set
			{
				if (this.isOver == value)
				{
					return;
				}
				this.isOver = value;
				if (this.isOver && this.SignalMouseIn != null)
				{
					this.SignalMouseIn(this, null);
				}
				else if (!this.isOver && this.SignalMouseOut != null)
				{
					this.SignalMouseOut(this, null);
				}
				if (this.context == null)
				{
					this.HandleOverChanged(this.isOver);
				}
				UIEventType uieventType = (this.isOver ? UIEventType.MouseOver : UIEventType.MouseOut);
				if (!this.IsEventSuppressed(uieventType))
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(uieventType, this, null, -1f, GameScreen.None, false));
				}
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x000E855D File Offset: 0x000E675D
		// (set) Token: 0x060025EB RID: 9707 RVA: 0x000E8565 File Offset: 0x000E6765
		public bool IsPressed
		{
			get
			{
				return this.isPressed;
			}
			set
			{
				if (this.isPressed == value)
				{
					return;
				}
				this.isPressed = value;
				this.HandlePressedChanged(this.isPressed);
				if (this.isPressed)
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.MouseDown, this, null, -1f, GameScreen.None, false));
				}
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x00003D18 File Offset: 0x00001F18
		public virtual bool IsHighPriority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleSelectedChanged(bool isSelected)
		{
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleOverChanged(bool isOver)
		{
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleEnabledChanged(bool isEnabled)
		{
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandlePressedChanged(bool isPressed)
		{
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleClick()
		{
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x00003D18 File Offset: 0x00001F18
		protected virtual bool IsEventSuppressed(UIEventType type)
		{
			return false;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000E85A5 File Offset: 0x000E67A5
		protected override void HandleLockChanged()
		{
			if (!base.IsLocked && this.IsRadio && !this.IsToggleable && this.IsSelected)
			{
				base.IsLocked = true;
			}
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000E85CE File Offset: 0x000E67CE
		private void HandleUpdate()
		{
			if (!base.IsLocked)
			{
				this.UpdateOverState();
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000E85DE File Offset: 0x000E67DE
		private void HandleRadioSelect()
		{
			if (this.IsToggleable)
			{
				this.IsSelected = !this.IsSelected;
				return;
			}
			this.IsSelected = true;
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000E85FF File Offset: 0x000E67FF
		public void CancelTouch()
		{
			this.isPressed = false;
		}

		// Token: 0x0400197F RID: 6527
		protected ButtonContext context;

		// Token: 0x04001980 RID: 6528
		private bool isSelected;

		// Token: 0x04001981 RID: 6529
		private bool isToggleable;

		// Token: 0x04001982 RID: 6530
		private bool isPressed;

		// Token: 0x04001983 RID: 6531
		private bool isOver;

		// Token: 0x04001984 RID: 6532
		private bool isEnabled = true;

		// Token: 0x04001985 RID: 6533
		private bool isRadio;

		// Token: 0x04001986 RID: 6534
		private int touchPriorityOverride = -1;

		// Token: 0x04001987 RID: 6535
		public bool verbose;

		// Token: 0x04001988 RID: 6536
		private KeyCode shortcutKey;

		// Token: 0x04001989 RID: 6537
		private KeyCode alternateShortcutKey;

		// Token: 0x02000398 RID: 920
		// (Invoke) Token: 0x060025F8 RID: 9720
		public delegate void TouchEventDelegate(Button button, FTouch touch);

		// Token: 0x02000399 RID: 921
		// (Invoke) Token: 0x060025FC RID: 9724
		public delegate void ButtonEventDelegate(Button button);
	}
}

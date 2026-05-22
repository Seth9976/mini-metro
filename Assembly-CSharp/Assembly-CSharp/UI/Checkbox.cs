using System;
using UnityEngine;

namespace UI
{
	// Token: 0x0200039C RID: 924
	public class Checkbox : AnimButton
	{
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600260E RID: 9742 RVA: 0x000E8A5C File Offset: 0x000E6C5C
		// (remove) Token: 0x0600260F RID: 9743 RVA: 0x000E8A94 File Offset: 0x000E6C94
		public event Checkbox.SignalDelegate SignalChange;

		// Token: 0x06002610 RID: 9744 RVA: 0x000E8AC9 File Offset: 0x000E6CC9
		public Checkbox(bool isChecked, ButtonContext context = null)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.Checkbox;
			this.isChecked = isChecked;
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x000E8AE4 File Offset: 0x000E6CE4
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x000E8AEC File Offset: 0x000E6CEC
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
			protected set
			{
				this.dimensions = value;
				base.Hitbox = this.Dimensions.CloneWithExpansion(5f);
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x000E8B0B File Offset: 0x000E6D0B
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x000E8B13 File Offset: 0x000E6D13
		public bool IsChecked
		{
			get
			{
				return this.isChecked;
			}
			set
			{
				if (this.isChecked == value)
				{
					return;
				}
				this.isChecked = value;
				this.HandleCheckedChanged(this.isChecked);
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000E8B32 File Offset: 0x000E6D32
		public void UpdateHitbox(Rect newHitbox)
		{
			base.Hitbox = newHitbox;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000E8B3B File Offset: 0x000E6D3B
		protected void HandleSignalChange()
		{
			Checkbox.SignalDelegate signalChange = this.SignalChange;
			if (signalChange == null)
			{
				return;
			}
			signalChange(this);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleCheckedChanged(bool isChecked)
		{
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000E8B50 File Offset: 0x000E6D50
		protected override void HandleClick()
		{
			base.HandleClick();
			this.IsChecked = !this.IsChecked;
			this.HandleSignalChange();
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(this.IsChecked ? UIEventType.CheckboxChecked : UIEventType.CheckboxUnchecked, this, null, -1f, GameScreen.None, false));
		}

		// Token: 0x04001998 RID: 6552
		private bool isChecked;

		// Token: 0x04001999 RID: 6553
		private Rect dimensions;

		// Token: 0x0200039D RID: 925
		// (Invoke) Token: 0x0600261A RID: 9754
		public delegate void SignalDelegate(Checkbox checkbox);
	}
}

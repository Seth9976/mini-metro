using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E5 RID: 997
	public class Togglebox : AnimButton
	{
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600290F RID: 10511 RVA: 0x000FB7E0 File Offset: 0x000F99E0
		// (remove) Token: 0x06002910 RID: 10512 RVA: 0x000FB818 File Offset: 0x000F9A18
		public event Togglebox.SignalDelegate SignalChange;

		// Token: 0x06002911 RID: 10513 RVA: 0x000FB84D File Offset: 0x000F9A4D
		public Togglebox(int initialState, int numberOfStates, ButtonContext context = null)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.Checkbox;
			this.toggleState = initialState;
			this.numberOfStates = numberOfStates;
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x000FB86F File Offset: 0x000F9A6F
		// (set) Token: 0x06002913 RID: 10515 RVA: 0x000FB877 File Offset: 0x000F9A77
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
			protected set
			{
				this.dimensions = value;
				base.Hitbox = this.Dimensions;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x000FB88C File Offset: 0x000F9A8C
		// (set) Token: 0x06002915 RID: 10517 RVA: 0x000FB894 File Offset: 0x000F9A94
		public int State
		{
			get
			{
				return this.toggleState;
			}
			set
			{
				if (this.toggleState == value % this.numberOfStates)
				{
					return;
				}
				this.toggleState = value % this.numberOfStates;
				this.HandleToggleChanged(this.toggleState);
			}
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleToggleChanged(int newState)
		{
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000FB8C4 File Offset: 0x000F9AC4
		protected override void HandleClick()
		{
			base.HandleClick();
			this.State = (this.State + 1) % this.numberOfStates;
			this.SignalChange(this);
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CheckboxChecked, this, null, -1f, GameScreen.None, false));
		}

		// Token: 0x04001C35 RID: 7221
		private int toggleState;

		// Token: 0x04001C36 RID: 7222
		private int numberOfStates;

		// Token: 0x04001C37 RID: 7223
		private Rect dimensions;

		// Token: 0x020003E6 RID: 998
		// (Invoke) Token: 0x06002919 RID: 10521
		public delegate void SignalDelegate(Togglebox togglebox);
	}
}

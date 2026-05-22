using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200046B RID: 1131
	public abstract class AGATPulseClient : MonoBehaviour, IGATPulseClient
	{
		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x0010877A File Offset: 0x0010697A
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x00108782 File Offset: 0x00106982
		public PulseModule Pulse
		{
			get
			{
				return this._pulse;
			}
			set
			{
				if (this._pulse == value)
				{
					return;
				}
				this.UnsubscribeToPulse();
				this._pulse = value;
				if (value != null)
				{
					this.UpdateSubscribedSteps(value.Steps);
					this.SubscribeToPulseIfNeeded();
				}
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x001087BB File Offset: 0x001069BB
		public bool[] SubscribedSteps
		{
			get
			{
				return this._subscribedSteps;
			}
		}

		// Token: 0x06002D31 RID: 11569
		public abstract void OnPulse(IGATPulseInfo pulseInfo);

		// Token: 0x06002D32 RID: 11570 RVA: 0x001087C3 File Offset: 0x001069C3
		protected virtual void Awake()
		{
			if (this._pulse == null)
			{
				this._pulse = base.gameObject.GetComponent<PulseModule>();
			}
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x001087E4 File Offset: 0x001069E4
		protected virtual void OnEnable()
		{
			this._isSubscribed = false;
			this.SubscribeToPulseIfNeeded();
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x001087F3 File Offset: 0x001069F3
		protected virtual void OnDisable()
		{
			this.UnsubscribeToPulse();
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x001087FB File Offset: 0x001069FB
		protected virtual bool CanSubscribeToPulse()
		{
			return !this._isSubscribed && this._pulse != null;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x00108813 File Offset: 0x00106A13
		protected void SubscribeToPulseIfNeeded()
		{
			if (!this.CanSubscribeToPulse())
			{
				return;
			}
			this._pulse.SubscribeToPulse(this);
			this._isSubscribed = true;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x00108831 File Offset: 0x00106A31
		protected void UnsubscribeToPulse()
		{
			if (!this._isSubscribed || this._pulse == null)
			{
				return;
			}
			this._pulse.UnsubscribeToPulse(this);
			this._isSubscribed = false;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x0000F230 File Offset: 0x0000D430
		protected virtual bool NewPulseStepShouldStartChecked(int stepIndex)
		{
			return true;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x0010885D File Offset: 0x00106A5D
		void IGATPulseClient.PulseStepsDidChange(bool[] newSteps)
		{
			this.UpdateSubscribedSteps(newSteps);
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x00108868 File Offset: 0x00106A68
		private void UpdateSubscribedSteps(bool[] newSteps)
		{
			bool[] subscribedSteps = this._subscribedSteps;
			this._subscribedSteps = new bool[newSteps.Length];
			int num = ((newSteps.Length > subscribedSteps.Length) ? subscribedSteps.Length : newSteps.Length);
			for (int i = 0; i < num; i++)
			{
				this._subscribedSteps[i] = subscribedSteps[i];
			}
			if (num >= newSteps.Length)
			{
				return;
			}
			for (int i = num; i < newSteps.Length; i++)
			{
				this._subscribedSteps[i] = this.NewPulseStepShouldStartChecked(i);
			}
		}

		// Token: 0x04001E55 RID: 7765
		[SerializeField]
		protected PulseModule _pulse;

		// Token: 0x04001E56 RID: 7766
		[SerializeField]
		protected bool[] _subscribedSteps = new bool[0];

		// Token: 0x04001E57 RID: 7767
		private bool _isSubscribed;
	}
}

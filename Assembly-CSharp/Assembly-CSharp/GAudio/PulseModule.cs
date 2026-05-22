using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000474 RID: 1140
	public abstract class PulseModule : MonoBehaviour, IGATPulseSender
	{
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x00108C8E File Offset: 0x00106E8E
		// (set) Token: 0x06002D6E RID: 11630 RVA: 0x00108C96 File Offset: 0x00106E96
		public bool Bypass
		{
			get
			{
				return this._Bypass;
			}
			set
			{
				if (this._Bypass == value)
				{
					return;
				}
				this._Bypass = value;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x00108CA9 File Offset: 0x00106EA9
		// (set) Token: 0x06002D70 RID: 11632 RVA: 0x00108CB1 File Offset: 0x00106EB1
		public double Period
		{
			get
			{
				return this._Period;
			}
			set
			{
				if (this._Period == value)
				{
					return;
				}
				this._Period = value;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x00108434 File Offset: 0x00106634
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x00108CC4 File Offset: 0x00106EC4
		public virtual bool[] Steps
		{
			get
			{
				return this._Steps;
			}
			set
			{
				if (this._Steps.Length == value.Length)
				{
					return;
				}
				if (this._pulseInfo != null && this._pulseInfo.NextStepIndex >= value.Length)
				{
					this._pulseInfo.NextStepIndex = 0;
				}
				this._pulseInfo.NbOfSteps = value.Length;
				this._Steps = value;
				if (this._onStepsDidChange != null)
				{
					this._onStepsDidChange(this._Steps);
				}
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x0002987E File Offset: 0x00027A7E
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual PulseModule ParentPulse
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x00108D31 File Offset: 0x00106F31
		// (set) Token: 0x06002D76 RID: 11638 RVA: 0x00108D39 File Offset: 0x00106F39
		public bool RandomBypassStep
		{
			get
			{
				return this._RandomBypassStep;
			}
			set
			{
				if (this._RandomBypassStep == value)
				{
					return;
				}
				this._RandomBypassStep = value;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x00108D4C File Offset: 0x00106F4C
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x00108D54 File Offset: 0x00106F54
		public float StepBypassChance
		{
			get
			{
				return this._StepBypassChance;
			}
			set
			{
				if (this._StepBypassChance == value)
				{
					return;
				}
				this._StepBypassChance = value;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x00108012 File Offset: 0x00106212
		public IGATPulseInfo PulseInfo
		{
			get
			{
				return this._pulseInfo;
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002D7A RID: 11642
		public abstract IGATPulseInfo MasterPulseInfo { get; }

		// Token: 0x06002D7B RID: 11643 RVA: 0x00108D68 File Offset: 0x00106F68
		public void SubscribeToPulse(IGATPulseClient client)
		{
			this._onPulse = (PulseModule.OnPulseHandler)Delegate.Combine(this._onPulse, new PulseModule.OnPulseHandler(client.OnPulse));
			this._onStepsDidChange = (PulseModule.OnStepsDidChangeHandler)Delegate.Combine(this._onStepsDidChange, new PulseModule.OnStepsDidChangeHandler(client.PulseStepsDidChange));
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x00108DBC File Offset: 0x00106FBC
		public void UnsubscribeToPulse(IGATPulseClient client)
		{
			this._onPulse = (PulseModule.OnPulseHandler)Delegate.Remove(this._onPulse, new PulseModule.OnPulseHandler(client.OnPulse));
			this._onStepsDidChange = (PulseModule.OnStepsDidChangeHandler)Delegate.Remove(this._onStepsDidChange, new PulseModule.OnStepsDidChangeHandler(client.PulseStepsDidChange));
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x00108E0F File Offset: 0x0010700F
		public bool RegisterPulseController(IGATPulseController controller)
		{
			if (this._onPulseControl != null)
			{
				return false;
			}
			this._onPulseControl = new PulseModule.OnPulseHandler(controller.OnPulseControl);
			return true;
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x00108E2F File Offset: 0x0010702F
		public void UnregisterPulseController(IGATPulseController controller)
		{
			if (new PulseModule.OnPulseHandler(controller.OnPulseControl) != this._onPulseControl)
			{
				return;
			}
			this._onPulseControl = null;
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x00108E53 File Offset: 0x00107053
		protected virtual void Awake()
		{
			this._pulseInfo = new PulseModule.GATPulseInfo(this);
			if (this._Steps.Length == 0)
			{
				base.enabled = false;
			}
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x00108E71 File Offset: 0x00107071
		protected virtual void OnEnable()
		{
			if (this._pulseInfo == null)
			{
				this._pulseInfo = new PulseModule.GATPulseInfo(this);
			}
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnDisable()
		{
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x00108E88 File Offset: 0x00107088
		protected void Pulse()
		{
			if (this._onPulseControl != null)
			{
				this._onPulseControl(this._pulseInfo);
			}
			this._pulseInfo.WillPulse(this._Period);
			if (this.onWillPulse != null)
			{
				this.onWillPulse(this._pulseInfo);
			}
			if (this._onPulse == null)
			{
				this._pulseInfo.DidPulse();
				return;
			}
			bool flag = this._Bypass;
			if (!this._Steps[this._pulseInfo.StepIndex])
			{
				flag = true;
			}
			if (!flag && this._RandomBypassStep)
			{
				flag = global::UnityEngine.Random.value < this._StepBypassChance;
			}
			if (!flag)
			{
				this._onPulse(this._pulseInfo);
			}
			this._pulseInfo.DidPulse();
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x00108F44 File Offset: 0x00107144
		public void PulseOneShot(int stepIndex)
		{
			if (this._pulseInfo == null)
			{
				return;
			}
			this._pulseInfo.NextStepIndex = stepIndex;
			this._pulseInfo.NextPulseDspTime = AudioSettings.dspTime + GATInfo.PulseLatency;
			this._pulseInfo.WillPulse(this._Period);
			if (this._onPulse != null)
			{
				this._onPulse(this._pulseInfo);
			}
			this._pulseInfo.DidPulse();
		}

		// Token: 0x04001E6E RID: 7790
		public PulseModule.OnPulseHandler onWillPulse;

		// Token: 0x04001E6F RID: 7791
		[SerializeField]
		protected bool _Bypass;

		// Token: 0x04001E70 RID: 7792
		[SerializeField]
		protected double _Period = 1.0;

		// Token: 0x04001E71 RID: 7793
		[SerializeField]
		protected bool[] _Steps = new bool[] { true, true, true, true };

		// Token: 0x04001E72 RID: 7794
		[SerializeField]
		protected bool _RandomBypassStep;

		// Token: 0x04001E73 RID: 7795
		[SerializeField]
		protected float _StepBypassChance;

		// Token: 0x04001E74 RID: 7796
		protected PulseModule.GATPulseInfo _pulseInfo;

		// Token: 0x04001E75 RID: 7797
		protected PulseModule.OnPulseHandler _onPulse;

		// Token: 0x04001E76 RID: 7798
		protected PulseModule.OnPulseHandler _onPulseControl;

		// Token: 0x04001E77 RID: 7799
		protected PulseModule.OnStepsDidChangeHandler _onStepsDidChange;

		// Token: 0x02000475 RID: 1141
		// (Invoke) Token: 0x06002D86 RID: 11654
		public delegate void OnPulseHandler(IGATPulseInfo pulseInfo);

		// Token: 0x02000476 RID: 1142
		// (Invoke) Token: 0x06002D8A RID: 11658
		public delegate void OnStepsDidChangeHandler(bool[] newSteps);

		// Token: 0x02000477 RID: 1143
		protected class GATPulseInfo : IGATPulseInfo
		{
			// Token: 0x17000B21 RID: 2849
			// (get) Token: 0x06002D8D RID: 11661 RVA: 0x00108FDF File Offset: 0x001071DF
			// (set) Token: 0x06002D8E RID: 11662 RVA: 0x00108FE7 File Offset: 0x001071E7
			public double PulseDspTime { get; private set; }

			// Token: 0x17000B22 RID: 2850
			// (get) Token: 0x06002D8F RID: 11663 RVA: 0x00108FF0 File Offset: 0x001071F0
			public double PulseDuration
			{
				get
				{
					return this._pulseDuration;
				}
			}

			// Token: 0x17000B23 RID: 2851
			// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00108FF8 File Offset: 0x001071F8
			// (set) Token: 0x06002D91 RID: 11665 RVA: 0x00109000 File Offset: 0x00107200
			public int StepIndex { get; private set; }

			// Token: 0x17000B24 RID: 2852
			// (get) Token: 0x06002D92 RID: 11666 RVA: 0x00109009 File Offset: 0x00107209
			// (set) Token: 0x06002D93 RID: 11667 RVA: 0x00109011 File Offset: 0x00107211
			public int NbOfSteps { get; set; }

			// Token: 0x17000B25 RID: 2853
			// (get) Token: 0x06002D94 RID: 11668 RVA: 0x0010901A File Offset: 0x0010721A
			// (set) Token: 0x06002D95 RID: 11669 RVA: 0x00109022 File Offset: 0x00107222
			public bool PulseDidChange { get; set; }

			// Token: 0x17000B26 RID: 2854
			// (get) Token: 0x06002D96 RID: 11670 RVA: 0x0010902B File Offset: 0x0010722B
			// (set) Token: 0x06002D97 RID: 11671 RVA: 0x00109033 File Offset: 0x00107233
			public IGATPulseSender PulseSender { get; private set; }

			// Token: 0x17000B27 RID: 2855
			// (get) Token: 0x06002D98 RID: 11672 RVA: 0x0010903C File Offset: 0x0010723C
			// (set) Token: 0x06002D99 RID: 11673 RVA: 0x00109044 File Offset: 0x00107244
			public double NextPulseDspTime { get; set; }

			// Token: 0x17000B28 RID: 2856
			// (get) Token: 0x06002D9A RID: 11674 RVA: 0x0010904D File Offset: 0x0010724D
			// (set) Token: 0x06002D9B RID: 11675 RVA: 0x00109055 File Offset: 0x00107255
			public int NextStepIndex { get; set; }

			// Token: 0x06002D9C RID: 11676 RVA: 0x0010905E File Offset: 0x0010725E
			public GATPulseInfo(IGATPulseSender sender)
			{
				this.PulseSender = sender;
				this.PulseDidChange = true;
			}

			// Token: 0x06002D9D RID: 11677 RVA: 0x00109074 File Offset: 0x00107274
			public void Init(double period, int nbOfSteps)
			{
				this._pulseDuration = period;
				this.PulseDidChange = true;
				this.NbOfSteps = nbOfSteps;
			}

			// Token: 0x06002D9E RID: 11678 RVA: 0x0010908B File Offset: 0x0010728B
			public void SetStart(double dspTime, int stepIndex)
			{
				this.NextPulseDspTime = dspTime;
				this.NextStepIndex = stepIndex;
			}

			// Token: 0x06002D9F RID: 11679 RVA: 0x0010909C File Offset: 0x0010729C
			public void WillPulse(double period)
			{
				if (period != this._pulseDuration)
				{
					this.PulseDidChange = true;
					this._pulseDuration = period;
				}
				this.PulseDspTime = this.NextPulseDspTime;
				this.StepIndex = this.NextStepIndex;
				this.NextPulseDspTime += this._pulseDuration;
				this.NextStepIndex = (this.NextStepIndex + 1) % this.NbOfSteps;
			}

			// Token: 0x06002DA0 RID: 11680 RVA: 0x00109100 File Offset: 0x00107300
			public void DidPulse()
			{
				this.PulseDidChange = false;
			}

			// Token: 0x04001E7F RID: 7807
			private double _pulseDuration;
		}
	}
}

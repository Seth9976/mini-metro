using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000469 RID: 1129
	[ExecuteInEditMode]
	public class SubPulseModule : PulseModule, IGATPulseClient
	{
		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x0010839A File Offset: 0x0010659A
		// (set) Token: 0x06002D18 RID: 11544 RVA: 0x001083A4 File Offset: 0x001065A4
		public override PulseModule ParentPulse
		{
			get
			{
				return this._ParentPulse;
			}
			set
			{
				if (this._ParentPulse == value)
				{
					return;
				}
				if (this._ParentPulse != null)
				{
					this._ParentPulse.UnsubscribeToPulse(this);
				}
				if (value != null)
				{
					value.SubscribeToPulse(this);
					if (this._SubPulseMode != SubPulseModule.PeriodMode.AbsolutePeriod)
					{
						this._shouldUpdatePeriod = true;
					}
					this._SubscribedSteps = new bool[value.Steps.Length];
					value.Steps.CopyTo(this._SubscribedSteps, 0);
				}
				else
				{
					this._SubscribedSteps = new bool[0];
				}
				this._ParentPulse = value;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x00108434 File Offset: 0x00106634
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x0010843C File Offset: 0x0010663C
		public override bool[] Steps
		{
			get
			{
				return this._Steps;
			}
			set
			{
				if (value.Length == this._Steps.Length)
				{
					return;
				}
				this._shouldUpdatePeriod = true;
				base.Steps = value;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x0010845A File Offset: 0x0010665A
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x00108462 File Offset: 0x00106662
		public SubPulseModule.PeriodMode SubPulseMode
		{
			get
			{
				return this._SubPulseMode;
			}
			set
			{
				if (this._SubPulseMode == value)
				{
					return;
				}
				this._SubPulseMode = value;
				this._shouldUpdatePeriod = true;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x0010847C File Offset: 0x0010667C
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x00108484 File Offset: 0x00106684
		public int RatioOfParentPeriod
		{
			get
			{
				return this._RatioOfParentPeriod;
			}
			set
			{
				if (this._RatioOfParentPeriod == value)
				{
					return;
				}
				this._RatioOfParentPeriod = value;
				if (this._SubPulseMode == SubPulseModule.PeriodMode.RatioOfParent)
				{
					this._shouldUpdatePeriod = true;
				}
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x001084A7 File Offset: 0x001066A7
		// (set) Token: 0x06002D20 RID: 11552 RVA: 0x001084AF File Offset: 0x001066AF
		public bool RandomBypassParentPulse
		{
			get
			{
				return this._RandomBypassParentPulse;
			}
			set
			{
				if (this._RandomBypassParentPulse == value)
				{
					return;
				}
				this._RandomBypassParentPulse = value;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x001084C2 File Offset: 0x001066C2
		// (set) Token: 0x06002D22 RID: 11554 RVA: 0x001084CA File Offset: 0x001066CA
		public float ParentPulseBypassChance
		{
			get
			{
				return this._ParentPulseBypassChance;
			}
			set
			{
				if (this._ParentPulseBypassChance == value)
				{
					return;
				}
				this._ParentPulseBypassChance = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x001084DD File Offset: 0x001066DD
		public bool[] SubscribedSteps
		{
			get
			{
				return this._SubscribedSteps;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x001084E8 File Offset: 0x001066E8
		public override IGATPulseInfo MasterPulseInfo
		{
			get
			{
				PulseModule pulseModule = this._ParentPulse;
				while (pulseModule.ParentPulse != null)
				{
					pulseModule = pulseModule.ParentPulse;
				}
				return pulseModule.MasterPulseInfo;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x0010851C File Offset: 0x0010671C
		public MasterPulseModule RootPulse
		{
			get
			{
				PulseModule pulseModule = this._ParentPulse;
				while (pulseModule.ParentPulse != null)
				{
					pulseModule = pulseModule.ParentPulse;
				}
				return pulseModule as MasterPulseModule;
			}
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x00108550 File Offset: 0x00106750
		public void OnPulse(IGATPulseInfo pulseInfo)
		{
			if (this._SubPulseMode != SubPulseModule.PeriodMode.AbsolutePeriod && (pulseInfo.PulseDidChange || this._shouldUpdatePeriod))
			{
				this.UpdatePeriod();
			}
			bool flag = this._Bypass;
			if (!flag)
			{
				if (!this._SubscribedSteps[pulseInfo.StepIndex])
				{
					flag = true;
				}
				else if (!this._oneShot && this._RandomBypassParentPulse && global::UnityEngine.Random.value < this._ParentPulseBypassChance)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			this._pulseInfo.SetStart(pulseInfo.PulseDspTime, 0);
			this._doSubPulse = true;
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x001085D8 File Offset: 0x001067D8
		void IGATPulseClient.PulseStepsDidChange(bool[] newSteps)
		{
			bool[] subscribedSteps = this._SubscribedSteps;
			this._SubscribedSteps = new bool[newSteps.Length];
			int num = ((newSteps.Length > subscribedSteps.Length) ? subscribedSteps.Length : newSteps.Length);
			for (int i = 0; i < num; i++)
			{
				this._SubscribedSteps[i] = subscribedSteps[i];
			}
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x00108622 File Offset: 0x00106822
		public void OneShotNextStep()
		{
			this._oneShot = true;
			this._Bypass = false;
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x00108632 File Offset: 0x00106832
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this._ParentPulse != null)
			{
				this._ParentPulse.SubscribeToPulse(this);
			}
			this._pulseInfo.Init(this._Period, this._Steps.Length);
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x0010866D File Offset: 0x0010686D
		protected override void OnDisable()
		{
			base.OnDisable();
			if (this._ParentPulse != null)
			{
				this._ParentPulse.UnsubscribeToPulse(this);
			}
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x00108690 File Offset: 0x00106890
		protected void UpdatePeriod()
		{
			double num;
			switch (this._SubPulseMode)
			{
			case SubPulseModule.PeriodMode.SubdivideParent:
				num = this._ParentPulse.Period / (double)this._Steps.Length;
				break;
			case SubPulseModule.PeriodMode.RatioOfParent:
				num = this._ParentPulse.Period / (double)this._RatioOfParentPeriod;
				break;
			case SubPulseModule.PeriodMode.AbsolutePeriod:
				num = this._Period;
				break;
			default:
				num = 1.0;
				break;
			}
			this._Period = num;
			this._shouldUpdatePeriod = false;
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x00108708 File Offset: 0x00106908
		private void Update()
		{
			if (!this._doSubPulse)
			{
				return;
			}
			while (AudioSettings.dspTime + GATInfo.PulseLatency > this._pulseInfo.NextPulseDspTime)
			{
				base.Pulse();
				if (this._pulseInfo.NextStepIndex == 0)
				{
					this._doSubPulse = false;
					if (this._oneShot)
					{
						this._Bypass = true;
						this._oneShot = false;
					}
				}
			}
		}

		// Token: 0x04001E48 RID: 7752
		[SerializeField]
		private PulseModule _ParentPulse;

		// Token: 0x04001E49 RID: 7753
		[SerializeField]
		protected SubPulseModule.PeriodMode _SubPulseMode;

		// Token: 0x04001E4A RID: 7754
		[SerializeField]
		protected int _RatioOfParentPeriod;

		// Token: 0x04001E4B RID: 7755
		[SerializeField]
		protected bool _RandomBypassParentPulse;

		// Token: 0x04001E4C RID: 7756
		[SerializeField]
		protected float _ParentPulseBypassChance;

		// Token: 0x04001E4D RID: 7757
		[SerializeField]
		protected bool[] _SubscribedSteps = new bool[0];

		// Token: 0x04001E4E RID: 7758
		protected bool _shouldUpdatePeriod;

		// Token: 0x04001E4F RID: 7759
		private bool _doSubPulse;

		// Token: 0x04001E50 RID: 7760
		private bool _oneShot;

		// Token: 0x0200046A RID: 1130
		public enum PeriodMode
		{
			// Token: 0x04001E52 RID: 7762
			SubdivideParent,
			// Token: 0x04001E53 RID: 7763
			RatioOfParent,
			// Token: 0x04001E54 RID: 7764
			AbsolutePeriod
		}
	}
}

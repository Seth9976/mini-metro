using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000467 RID: 1127
	[ExecuteInEditMode]
	public class MasterPulseModule : PulseModule
	{
		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06002CFD RID: 11517 RVA: 0x00107F8B File Offset: 0x0010618B
		// (set) Token: 0x06002CFE RID: 11518 RVA: 0x00107F93 File Offset: 0x00106193
		public bool StartPulseAuto
		{
			get
			{
				return this._StartPulseAuto;
			}
			set
			{
				if (this._StartPulseAuto == value)
				{
					return;
				}
				this._StartPulseAuto = value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002CFF RID: 11519 RVA: 0x00107FA6 File Offset: 0x001061A6
		// (set) Token: 0x06002D00 RID: 11520 RVA: 0x00107FAE File Offset: 0x001061AE
		public double StartDelay
		{
			get
			{
				return this._StartDelay;
			}
			set
			{
				if (this._StartDelay == value)
				{
					return;
				}
				this._StartDelay = value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x00107FC1 File Offset: 0x001061C1
		public bool IsPulsing
		{
			get
			{
				return this._isPulsing;
			}
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x00107FC9 File Offset: 0x001061C9
		public void StartPulsing(int stepIndex, double dspTime = 0.0)
		{
			if (this._isPulsing)
			{
				return;
			}
			if (dspTime > AudioSettings.dspTime)
			{
				this._pulseInfo.SetStart(dspTime, stepIndex);
			}
			else
			{
				this._pulseInfo.SetStart(AudioSettings.dspTime + GATInfo.PulseLatency, stepIndex);
			}
			this._isPulsing = true;
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x00108009 File Offset: 0x00106209
		public void Stop()
		{
			this._isPulsing = false;
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x00108012 File Offset: 0x00106212
		public override IGATPulseInfo MasterPulseInfo
		{
			get
			{
				return this._pulseInfo;
			}
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x0010801A File Offset: 0x0010621A
		protected override void OnEnable()
		{
			base.OnEnable();
			this._pulseInfo.Init(this._Period, this._Steps.Length);
			if (this._isPulsing)
			{
				this.Stop();
			}
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x00108049 File Offset: 0x00106249
		protected override void OnDisable()
		{
			base.OnDisable();
			if (this._isPulsing)
			{
				this.Stop();
			}
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x0010805F File Offset: 0x0010625F
		private void Start()
		{
			if (this._StartPulseAuto)
			{
				this.StartPulsing(0, GATInfo.SyncDspTime + this._StartDelay);
			}
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x0010807C File Offset: 0x0010627C
		private void Update()
		{
			if (!this._isPulsing)
			{
				return;
			}
			while (AudioSettings.dspTime + GATInfo.PulseLatency > this._pulseInfo.NextPulseDspTime)
			{
				if (this._newPeriodPending)
				{
					base.Period = this.NewPeriod;
					this._newPeriodPending = false;
				}
				base.Pulse();
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x001080CB File Offset: 0x001062CB
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x001080D3 File Offset: 0x001062D3
		public double NewPeriod
		{
			get
			{
				return this._newPeriod;
			}
			set
			{
				this._newPeriod = value;
				this._newPeriodPending = !Mathf.Approximately((float)this._newPeriod, (float)base.Period);
			}
		}

		// Token: 0x04001E41 RID: 7745
		[SerializeField]
		protected bool _StartPulseAuto = true;

		// Token: 0x04001E42 RID: 7746
		[SerializeField]
		protected double _StartDelay = 1.0;

		// Token: 0x04001E43 RID: 7747
		protected bool _isPulsing;

		// Token: 0x04001E44 RID: 7748
		private double _newPeriod;

		// Token: 0x04001E45 RID: 7749
		private bool _newPeriodPending;
	}
}

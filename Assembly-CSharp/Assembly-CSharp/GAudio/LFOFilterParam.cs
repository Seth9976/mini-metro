using System;
using GAudio.Attributes;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000421 RID: 1057
	public class LFOFilterParam : MonoBehaviour
	{
		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002ACC RID: 10956 RVA: 0x00100940 File Offset: 0x000FEB40
		// (set) Token: 0x06002ACD RID: 10957 RVA: 0x00100948 File Offset: 0x000FEB48
		public int TrackNb
		{
			get
			{
				return this._trackNb;
			}
			set
			{
				this._trackNb = value;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002ACE RID: 10958 RVA: 0x00100951 File Offset: 0x000FEB51
		// (set) Token: 0x06002ACF RID: 10959 RVA: 0x00100959 File Offset: 0x000FEB59
		public float Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._phaseIncrement = 6.2831855f * value / (float)GATInfo.OutputSampleRate;
				this._frequency = value;
			}
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x00100978 File Offset: 0x000FEB78
		private void OnEnable()
		{
			this.Frequency = this._frequency;
			if (this.player == null)
			{
				this.player = GATManager.DefaultPlayer;
			}
			if (this.isTrackFilter)
			{
				this._filterParam = new GATFilterParam(this._trackNb, this.filterSlot, this.paramName, this.player);
			}
			else
			{
				this._filterParam = new GATFilterParam(this.filterSlot, this.paramName, this.player);
			}
			GATPlayer gatplayer = this.player;
			gatplayer.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Combine(gatplayer.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.OnPlayerWillMix));
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x00100A1B File Offset: 0x000FEC1B
		private void OnDisable()
		{
			GATPlayer gatplayer = this.player;
			gatplayer.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Remove(gatplayer.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.OnPlayerWillMix));
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x00100A44 File Offset: 0x000FEC44
		private void OnPlayerWillMix()
		{
			float num = (Mathf.Sin(this._phase) + 1f) / 2f;
			float num2 = Mathf.Lerp(this.min, this.max, num);
			this._filterParam.ParamValue = num2;
			this._phase += this._phaseIncrement * (float)GATInfo.AudioBufferSizePerChannel;
			if (this._phase > 6.2831855f)
			{
				this._phase -= 6.2831855f;
			}
		}

		// Token: 0x04001D13 RID: 7443
		public GATPlayer player;

		// Token: 0x04001D14 RID: 7444
		public bool isTrackFilter = true;

		// Token: 0x04001D15 RID: 7445
		[SerializeField]
		[BindedIntProperty("TrackNb", typeof(LFOFilterParam), "isTrackFilter")]
		private int _trackNb;

		// Token: 0x04001D16 RID: 7446
		public int filterSlot;

		// Token: 0x04001D17 RID: 7447
		public string paramName;

		// Token: 0x04001D18 RID: 7448
		public float min;

		// Token: 0x04001D19 RID: 7449
		public float max;

		// Token: 0x04001D1A RID: 7450
		[BindedFloatProperty("Frequency", typeof(LFOFilterParam), null)]
		[SerializeField]
		private float _frequency = 1f;

		// Token: 0x04001D1B RID: 7451
		private GATFilterParam _filterParam;

		// Token: 0x04001D1C RID: 7452
		private float _phase;

		// Token: 0x04001D1D RID: 7453
		private float _phaseIncrement;
	}
}

using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000422 RID: 1058
	public abstract class AGATWrappedSample
	{
		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x00100ADB File Offset: 0x000FECDB
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x00100AE3 File Offset: 0x000FECE3
		public AGATWrappedSample.Status PlayingStatus { get; protected set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x00100AEC File Offset: 0x000FECEC
		// (set) Token: 0x06002AD7 RID: 10967 RVA: 0x00100AF4 File Offset: 0x000FECF4
		public bool StopsEarly { get; set; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x00100AFD File Offset: 0x000FECFD
		// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x00100B05 File Offset: 0x000FED05
		public double MaxDuration { get; set; }

		// Token: 0x06002ADA RID: 10970 RVA: 0x00100B0E File Offset: 0x000FED0E
		public AGATWrappedSample(IGATDataOwner dataOwner, AGATPanInfo ipaninfo = null)
		{
			this.panInfo = ipaninfo;
			this._dataOwner = dataOwner;
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x00100B24 File Offset: 0x000FED24
		public void ElegantStop()
		{
			this._shouldStop = true;
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x00100B30 File Offset: 0x000FED30
		public void PlayPanned(float gain = 1f)
		{
			AGATPanInfo agatpanInfo = this.panInfo;
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			GATManager.DefaultPlayer.PlayData(this._dataOwner.AudioData, this.panInfo, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = AudioSettings.dspTime + this.MaxDuration;
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x00100B90 File Offset: 0x000FED90
		public void PlayPanned(GATPlayer player, float gain = 1f)
		{
			AGATPanInfo agatpanInfo = this.panInfo;
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			player.PlayData(this._dataOwner.AudioData, this.panInfo, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = AudioSettings.dspTime + this.MaxDuration;
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x00100BEC File Offset: 0x000FEDEC
		public void PlayThroughTrack(int trackNb, float gain = 1f)
		{
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			GATManager.DefaultPlayer.PlayData(this._dataOwner.AudioData, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = AudioSettings.dspTime + this.MaxDuration;
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x00100C40 File Offset: 0x000FEE40
		public void PlayThroughTrack(GATPlayer player, int trackNb, float gain = 1f)
		{
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			player.PlayData(this._dataOwner.AudioData, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = AudioSettings.dspTime + this.MaxDuration;
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x00100C90 File Offset: 0x000FEE90
		public void PlayScheduled(double dspTime, float gain = 1f)
		{
			AGATPanInfo agatpanInfo = this.panInfo;
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			GATManager.DefaultPlayer.PlayDataScheduled(this._dataOwner.AudioData, dspTime, this.panInfo, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = dspTime + this.MaxDuration;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x00100CF0 File Offset: 0x000FEEF0
		public void PlayScheduled(GATPlayer player, double dspTime, float gain = 1f)
		{
			AGATPanInfo agatpanInfo = this.panInfo;
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			player.PlayDataScheduled(this._dataOwner.AudioData, dspTime, this.panInfo, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = dspTime + this.MaxDuration;
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x00100D4C File Offset: 0x000FEF4C
		public void PlayScheduledThroughTrack(double dspTime, int trackNb, float gain = 1f)
		{
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			GATManager.DefaultPlayer.PlayDataScheduled(this._dataOwner.AudioData, dspTime, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = dspTime + this.MaxDuration;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x00100DA0 File Offset: 0x000FEFA0
		public void PlayScheduledThroughTrack(GATPlayer player, double dspTime, int trackNb, float gain = 1f)
		{
			if (this.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this.PlayingStatus = AGATWrappedSample.Status.Scheduled;
			player.PlayDataScheduled(this._dataOwner.AudioData, dspTime, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
			this._endDspTime = dspTime + this.MaxDuration;
		}

		// Token: 0x06002AE4 RID: 10980
		protected abstract bool PlayerWillMixSample(IGATBufferedSample sample, int length, float[] audioBuffer);

		// Token: 0x04001D1F RID: 7455
		public readonly AGATPanInfo panInfo;

		// Token: 0x04001D22 RID: 7458
		protected bool _shouldStop;

		// Token: 0x04001D23 RID: 7459
		protected IGATDataOwner _dataOwner;

		// Token: 0x04001D24 RID: 7460
		protected double _endDspTime;

		// Token: 0x02000423 RID: 1059
		public enum Status
		{
			// Token: 0x04001D26 RID: 7462
			ReadyToPlay,
			// Token: 0x04001D27 RID: 7463
			Scheduled,
			// Token: 0x04001D28 RID: 7464
			Playing
		}
	}
}

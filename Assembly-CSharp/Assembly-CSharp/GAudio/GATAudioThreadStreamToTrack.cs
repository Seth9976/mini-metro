using System;

namespace GAudio
{
	// Token: 0x0200044C RID: 1100
	public class GATAudioThreadStreamToTrack : IGATAudioThreadStreamClient, IGATTrackContributor
	{
		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x0010569E File Offset: 0x0010389E
		// (set) Token: 0x06002C39 RID: 11321 RVA: 0x001056A8 File Offset: 0x001038A8
		public GATTrack TargetTrack
		{
			get
			{
				return this._track;
			}
			set
			{
				if (this._track == value)
				{
					return;
				}
				if (this._track != null)
				{
					this._track.UnsubscribeContributor(this);
				}
				this._streamBuffer = null;
				this._track = value;
				if (this._track != null && !this._track.SubscribeContributor(this))
				{
					throw new GATException("track " + value.TrackNb.ToString() + " already has a contributor");
				}
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x0010572C File Offset: 0x0010392C
		// (set) Token: 0x06002C3B RID: 11323 RVA: 0x00105734 File Offset: 0x00103934
		public bool Exclusive
		{
			get
			{
				return this._exclusive;
			}
			set
			{
				if (this._exclusive == value)
				{
					return;
				}
				this._exclusive = value;
			}
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x00105747 File Offset: 0x00103947
		public GATAudioThreadStreamToTrack(GATTrack track, IGATAudioThreadStream stream, bool exclusive)
		{
			this._track = track;
			this._stream = stream;
			this._exclusive = exclusive;
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x00105764 File Offset: 0x00103964
		public void Start()
		{
			if (!this._track.SubscribeContributor(this))
			{
				throw new GATException("Track " + this._track.TrackNb.ToString() + " already has a contributor.");
			}
			this._stream.AddAudioThreadStreamClient(this);
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x001057B3 File Offset: 0x001039B3
		public void Stop()
		{
			this._track.UnsubscribeContributor(this);
			this._stream.RemoveAudioThreadStreamClient(this);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x001057CE File Offset: 0x001039CE
		void IGATAudioThreadStreamClient.HandleAudioThreadStream(float[] data, int offset, bool emptyData, IGATAudioThreadStream stream)
		{
			this._streamBuffer = data;
			this._streamOffset = offset;
			this._streamDataEmpty = emptyData;
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x001057E8 File Offset: 0x001039E8
		bool IGATTrackContributor.MixToTrack(GATData trackMonoBuffer, int trackNb)
		{
			if (this._streamBuffer == null || this._streamDataEmpty)
			{
				return false;
			}
			if (this._exclusive)
			{
				trackMonoBuffer.CopyFrom(this._streamBuffer, 0, this._streamOffset, GATInfo.AudioBufferSizePerChannel);
			}
			else
			{
				trackMonoBuffer.MixFrom(this._streamBuffer, 0, this._streamOffset, GATInfo.AudioBufferSizePerChannel);
			}
			return true;
		}

		// Token: 0x04001DE1 RID: 7649
		private GATTrack _track;

		// Token: 0x04001DE2 RID: 7650
		private IGATAudioThreadStream _stream;

		// Token: 0x04001DE3 RID: 7651
		private float[] _streamBuffer;

		// Token: 0x04001DE4 RID: 7652
		private int _streamOffset;

		// Token: 0x04001DE5 RID: 7653
		private bool _streamDataEmpty;

		// Token: 0x04001DE6 RID: 7654
		private bool _exclusive;
	}
}

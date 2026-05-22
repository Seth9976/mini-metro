using System;

namespace GAudio
{
	// Token: 0x02000437 RID: 1079
	public class StreamToTrackModule : AGATStreamObserver
	{
		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x0010399E File Offset: 0x00101B9E
		// (set) Token: 0x06002BA1 RID: 11169 RVA: 0x001039B5 File Offset: 0x00101BB5
		public GATTrack TargetTrack
		{
			get
			{
				if (this._streamToTrack == null)
				{
					return null;
				}
				return this._streamToTrack.TargetTrack;
			}
			set
			{
				if (this._streamToTrack == null)
				{
					return;
				}
				this._streamToTrack.TargetTrack = value;
			}
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x001039CC File Offset: 0x00101BCC
		private void Awake()
		{
			if (this.player == null)
			{
				this.player = GATManager.DefaultPlayer;
			}
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x001039E8 File Offset: 0x00101BE8
		protected override void Start()
		{
			base.Start();
			if (this._stream == null)
			{
				base.enabled = false;
			}
			if (this._stream.NbOfChannels != 1)
			{
				base.enabled = false;
				throw new GATException("Only mono streams can be routed to a track. You may use GATAudioThreadStreamSplitter to split an interleaved stream in as many mono streams.");
			}
			GATTrack track = this.player.GetTrack(this.trackNumber);
			this._streamToTrack = new GATAudioThreadStreamToTrack(track, this._stream, this.exclusive);
			this._streamToTrack.Start();
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x00103A5F File Offset: 0x00101C5F
		private void OnEnable()
		{
			if (this._streamToTrack != null)
			{
				this._streamToTrack.Start();
			}
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x00103A74 File Offset: 0x00101C74
		private void OnDisable()
		{
			if (this._streamToTrack != null)
			{
				this._streamToTrack.Stop();
			}
		}

		// Token: 0x04001D71 RID: 7537
		public GATPlayer player;

		// Token: 0x04001D72 RID: 7538
		public int trackNumber;

		// Token: 0x04001D73 RID: 7539
		public bool exclusive;

		// Token: 0x04001D74 RID: 7540
		protected GATAudioThreadStreamToTrack _streamToTrack;
	}
}

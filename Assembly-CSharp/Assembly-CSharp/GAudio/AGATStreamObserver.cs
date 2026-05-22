using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200043C RID: 1084
	public abstract class AGATStreamObserver : MonoBehaviour
	{
		// Token: 0x06002BD3 RID: 11219 RVA: 0x0010421C File Offset: 0x0010241C
		protected virtual void Start()
		{
			if (this._stream != null)
			{
				return;
			}
			try
			{
				this.GetStream();
			}
			catch (GATException)
			{
				base.enabled = false;
			}
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x00104258 File Offset: 0x00102458
		protected void GetStream()
		{
			if (this.streamComponent == null)
			{
				this.streamComponent = base.gameObject.GetComponent(typeof(IGATAudioThreadStreamOwner));
			}
			if (this.streamIsTrack)
			{
				GATPlayer gatplayer = this.streamComponent as GATPlayer;
				if (gatplayer == null)
				{
					throw new GATException("Cannot find GATPlayer to observe track stream. ");
				}
				if (this.streamIndex >= gatplayer.NbOfTracks)
				{
					throw new GATException("Track does not exist!");
				}
				GATTrack track = gatplayer.GetTrack(this.streamIndex);
				this._stream = track.GetAudioThreadStream(0);
				return;
			}
			else
			{
				IGATAudioThreadStreamOwner igataudioThreadStreamOwner = this.streamComponent as IGATAudioThreadStreamOwner;
				this._stream = igataudioThreadStreamOwner.GetAudioThreadStream(this.streamIndex);
				if (igataudioThreadStreamOwner == null)
				{
					throw new GATException("Component is not a stream!");
				}
				if (this.streamIndex >= igataudioThreadStreamOwner.NbOfStreams)
				{
					throw new GATException("Requested stream index does not exist.");
				}
				return;
			}
		}

		// Token: 0x04001D8F RID: 7567
		public Component streamComponent;

		// Token: 0x04001D90 RID: 7568
		public bool streamIsTrack;

		// Token: 0x04001D91 RID: 7569
		public int streamIndex;

		// Token: 0x04001D92 RID: 7570
		protected IGATAudioThreadStream _stream;
	}
}

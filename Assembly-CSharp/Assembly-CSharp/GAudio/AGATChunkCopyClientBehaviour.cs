using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x020003FA RID: 1018
	public abstract class AGATChunkCopyClientBehaviour : MonoBehaviour, IGATAudioThreadStreamClient
	{
		// Token: 0x0600298B RID: 10635 RVA: 0x000FD09D File Offset: 0x000FB29D
		protected virtual void Start()
		{
			this.UpdateObservedStream();
		}

		// Token: 0x0600298C RID: 10636
		protected abstract void HandleAudioDataUpdate();

		// Token: 0x0600298D RID: 10637
		protected abstract void HandleNoMoreData();

		// Token: 0x0600298E RID: 10638 RVA: 0x000FD0A5 File Offset: 0x000FB2A5
		private void Awake()
		{
			this._data = new float[GATInfo.AudioBufferSizePerChannel];
			this._needsData = true;
			this._inZeroState = true;
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000FD0C8 File Offset: 0x000FB2C8
		void IGATAudioThreadStreamClient.HandleAudioThreadStream(float[] data, int offset, bool emptyData, IGATAudioThreadStream stream)
		{
			if (!this._needsData)
			{
				return;
			}
			if (!emptyData)
			{
				int nbOfChannels = stream.NbOfChannels;
				int num = stream.BufferSizePerChannel;
				if (nbOfChannels == 1)
				{
					Array.Copy(data, offset, this._data, 0, num);
				}
				else
				{
					int num2 = 0;
					num *= nbOfChannels;
					offset += this.observedChannel;
					while (offset < num)
					{
						this._data[num2] = data[offset];
						offset += nbOfChannels;
						num2++;
					}
				}
			}
			this._receivedZeroData = emptyData;
			this._needsData = false;
			this._dataIsUpdated = true;
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000FD150 File Offset: 0x000FB350
		private void Update()
		{
			if (this._dataIsUpdated)
			{
				if (!this._receivedZeroData)
				{
					this.HandleAudioDataUpdate();
					this._inZeroState = false;
				}
				else if (!this._inZeroState)
				{
					this.HandleNoMoreData();
					this._inZeroState = true;
				}
				this._dataIsUpdated = false;
				this._needsData = true;
			}
			if (this.observedAudioStreamComp != this._cachedStreamComp)
			{
				this.UpdateObservedStream();
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000FD1C0 File Offset: 0x000FB3C0
		private void UpdateObservedStream()
		{
			IGATAudioThreadStream igataudioThreadStream = null;
			if (this.observeTrack)
			{
				GATPlayer gatplayer = this.observedAudioStreamComp as GATPlayer;
				if (gatplayer == null)
				{
					Debug.LogWarning("Could not find Player to observe track " + this.observedAudioStreamComp.name);
					return;
				}
				igataudioThreadStream = ((IGATAudioThreadStreamOwner)gatplayer.GetTrack(this.observedChannel)).GetAudioThreadStream(0);
			}
			else if (this.observedAudioStreamComp != null)
			{
				igataudioThreadStream = this.observedAudioStreamComp as IGATAudioThreadStream;
				if (igataudioThreadStream == null)
				{
					IGATAudioThreadStreamOwner igataudioThreadStreamOwner = this.observedAudioStreamComp as IGATAudioThreadStreamOwner;
					if (igataudioThreadStreamOwner != null)
					{
						igataudioThreadStream = igataudioThreadStreamOwner.GetAudioThreadStream(0);
					}
					if (igataudioThreadStream == null)
					{
						Debug.LogWarning("Could not find IGATAudioThreadStream or IGATAudioThreadStreamOwner on GameObject " + this.observedAudioStreamComp.name);
						this.observedAudioStreamComp = this._cachedStreamComp;
						return;
					}
				}
			}
			if (this._observedStream != null)
			{
				this._observedStream.RemoveAudioThreadStreamClient(this);
			}
			if (igataudioThreadStream != null)
			{
				igataudioThreadStream.AddAudioThreadStreamClient(this);
			}
			else
			{
				this._dataIsUpdated = false;
				this._needsData = true;
				this.HandleNoMoreData();
			}
			this._observedStream = igataudioThreadStream;
			this._cachedStreamComp = this.observedAudioStreamComp;
		}

		// Token: 0x04001C8C RID: 7308
		public Component observedAudioStreamComp;

		// Token: 0x04001C8D RID: 7309
		public bool observeTrack;

		// Token: 0x04001C8E RID: 7310
		public int observedChannel;

		// Token: 0x04001C8F RID: 7311
		protected float[] _data;

		// Token: 0x04001C90 RID: 7312
		protected IGATAudioThreadStream _observedStream;

		// Token: 0x04001C91 RID: 7313
		private Component _cachedStreamComp;

		// Token: 0x04001C92 RID: 7314
		private volatile bool _dataIsUpdated;

		// Token: 0x04001C93 RID: 7315
		private volatile bool _receivedZeroData;

		// Token: 0x04001C94 RID: 7316
		private volatile bool _needsData;

		// Token: 0x04001C95 RID: 7317
		private bool _inZeroState;
	}
}

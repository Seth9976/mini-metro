using System;

namespace GAudio
{
	// Token: 0x02000448 RID: 1096
	public class GATAudioThreadStreamProxy : IGATAudioThreadStream
	{
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x0010502F File Offset: 0x0010322F
		public bool HasClient
		{
			get
			{
				return this._onAudioThreadStream != null;
			}
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x0010503A File Offset: 0x0010323A
		public GATAudioThreadStreamProxy(int bufferSizePerChannel, int nbOfChannels, IntPtr bufferPointer, int bufferOffset, string streamName = null)
		{
			this._bufferSizePerChannel = bufferSizePerChannel;
			this._nbOfChannels = nbOfChannels;
			this._bufferPointer = bufferPointer;
			this._bufferOffset = bufferOffset;
			this._streamName = streamName;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x00105067 File Offset: 0x00103267
		public void BroadcastStream(float[] data, int offset, bool isEmptyData)
		{
			if (this._onAudioThreadStream != null)
			{
				this._onAudioThreadStream(data, offset, isEmptyData, this);
			}
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x00105080 File Offset: 0x00103280
		public void AddAudioThreadStreamClient(IGATAudioThreadStreamClient client)
		{
			this._onAudioThreadStream = (OnAudioThreadStream)Delegate.Combine(this._onAudioThreadStream, new OnAudioThreadStream(client.HandleAudioThreadStream));
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x001050A5 File Offset: 0x001032A5
		public void RemoveAudioThreadStreamClient(IGATAudioThreadStreamClient client)
		{
			if (this._onAudioThreadStream != null)
			{
				this._onAudioThreadStream = (OnAudioThreadStream)Delegate.Remove(this._onAudioThreadStream, new OnAudioThreadStream(client.HandleAudioThreadStream));
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x001050D2 File Offset: 0x001032D2
		int IGATAudioThreadStream.NbOfChannels
		{
			get
			{
				return this._nbOfChannels;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x001050DA File Offset: 0x001032DA
		int IGATAudioThreadStream.BufferSizePerChannel
		{
			get
			{
				return this._bufferSizePerChannel;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002C1E RID: 11294 RVA: 0x001050E2 File Offset: 0x001032E2
		IntPtr IGATAudioThreadStream.BufferPointer
		{
			get
			{
				return this._bufferPointer;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x001050EA File Offset: 0x001032EA
		int IGATAudioThreadStream.BufferOffset
		{
			get
			{
				return this._bufferOffset;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002C20 RID: 11296 RVA: 0x001050F2 File Offset: 0x001032F2
		string IGATAudioThreadStream.StreamName
		{
			get
			{
				return this._streamName;
			}
		}

		// Token: 0x04001DC6 RID: 7622
		private OnAudioThreadStream _onAudioThreadStream;

		// Token: 0x04001DC7 RID: 7623
		private int _nbOfChannels;

		// Token: 0x04001DC8 RID: 7624
		private int _bufferSizePerChannel;

		// Token: 0x04001DC9 RID: 7625
		private IntPtr _bufferPointer;

		// Token: 0x04001DCA RID: 7626
		private int _bufferOffset;

		// Token: 0x04001DCB RID: 7627
		private string _streamName;
	}
}

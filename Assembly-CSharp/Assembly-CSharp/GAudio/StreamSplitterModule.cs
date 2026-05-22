using System;

namespace GAudio
{
	// Token: 0x02000435 RID: 1077
	public class StreamSplitterModule : AGATStreamObserver, IGATAudioThreadStreamOwner
	{
		// Token: 0x06002B8D RID: 11149 RVA: 0x001036E3 File Offset: 0x001018E3
		protected override void Start()
		{
			if (this._initialized)
			{
				return;
			}
			base.Start();
			if (this._stream == null)
			{
				base.enabled = false;
			}
			this._splitter = new GATAudioThreadStreamSplitter(this._stream, GATDataAllocationMode.Fixed);
			this._initialized = true;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x0010371C File Offset: 0x0010191C
		private void OnDestroy()
		{
			this._splitter.Dispose();
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x00103729 File Offset: 0x00101929
		IGATAudioThreadStream IGATAudioThreadStreamOwner.GetAudioThreadStream(int index)
		{
			if (!this._initialized)
			{
				this.Start();
			}
			return this._splitter.GetAudioThreadStream(index);
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06002B90 RID: 11152 RVA: 0x00103745 File Offset: 0x00101945
		int IGATAudioThreadStreamOwner.NbOfStreams
		{
			get
			{
				return this._splitter.NbOfStreams;
			}
		}

		// Token: 0x04001D68 RID: 7528
		private GATAudioThreadStreamSplitter _splitter;

		// Token: 0x04001D69 RID: 7529
		private bool _initialized;
	}
}

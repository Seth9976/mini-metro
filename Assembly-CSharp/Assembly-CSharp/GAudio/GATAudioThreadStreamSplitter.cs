using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000449 RID: 1097
	public class GATAudioThreadStreamSplitter : IGATAudioThreadStreamClient, IGATAudioThreadStreamOwner, IDisposable
	{
		// Token: 0x06002C21 RID: 11297 RVA: 0x001050FC File Offset: 0x001032FC
		public GATAudioThreadStreamSplitter(IGATAudioThreadStream stream, GATDataAllocationMode bufferAllocationMode)
		{
			this._sourceStreamChannels = stream.NbOfChannels;
			if (this._sourceStreamChannels < 2)
			{
				Debug.LogWarning("source stream is mono: " + stream.StreamName);
			}
			IntPtr intPtr = IntPtr.Zero;
			this._sharedBufferSize = stream.BufferSizePerChannel;
			if (bufferAllocationMode == GATDataAllocationMode.Unmanaged)
			{
				this._sharedBufferArray = new float[this._sharedBufferSize];
				this._sharedBuffer = new GATData(this._sharedBufferArray);
			}
			else
			{
				if (bufferAllocationMode == GATDataAllocationMode.Fixed)
				{
					this._sharedBuffer = GATManager.GetFixedDataContainer(this._sharedBufferSize, "StreamSplitter buffer");
				}
				else
				{
					this._sharedBuffer = GATManager.GetDataContainer(this._sharedBufferSize);
				}
				this._sharedBufferArray = this._sharedBuffer.ParentArray;
				intPtr = this._sharedBuffer.GetPointer();
			}
			this._memOffset = this._sharedBuffer.MemOffset;
			this._streamProxies = new GATAudioThreadStreamProxy[this._sourceStreamChannels];
			for (int i = 0; i < this._sourceStreamChannels; i++)
			{
				this._streamProxies[i] = new GATAudioThreadStreamProxy(this._sharedBufferSize, 1, intPtr, this._sharedBuffer.MemOffset, stream.StreamName + " split " + i.ToString());
			}
			stream.AddAudioThreadStreamClient(this);
			this._sourceStream = stream;
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x00105234 File Offset: 0x00103434
		void IGATAudioThreadStreamClient.HandleAudioThreadStream(float[] data, int offset, bool isEmptyData, IGATAudioThreadStream stream)
		{
			for (int i = 0; i < this._sourceStreamChannels; i++)
			{
				GATAudioThreadStreamProxy gataudioThreadStreamProxy = this._streamProxies[i];
				if (gataudioThreadStreamProxy.HasClient && !isEmptyData)
				{
					int num = offset + i;
					int j = this._memOffset;
					int num2 = j + this._sharedBufferSize;
					while (j < num2)
					{
						this._sharedBufferArray[j] = data[num];
						j++;
						num += this._sourceStreamChannels;
					}
				}
				gataudioThreadStreamProxy.BroadcastStream(this._sharedBufferArray, this._memOffset, isEmptyData);
			}
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x001052AE File Offset: 0x001034AE
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x001052BD File Offset: 0x001034BD
		protected void Dispose(bool explicitely)
		{
			if (this._disposed)
			{
				return;
			}
			this._sourceStream.RemoveAudioThreadStreamClient(this);
			this._sourceStream = null;
			this._sharedBuffer.Release();
			this._sharedBuffer = null;
			this._disposed = true;
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x001052F4 File Offset: 0x001034F4
		~GATAudioThreadStreamSplitter()
		{
			this.Dispose(false);
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x00105324 File Offset: 0x00103524
		public IGATAudioThreadStream GetAudioThreadStream(int index = 0)
		{
			if (index >= this._sourceStreamChannels)
			{
				return null;
			}
			return this._streamProxies[index];
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x00105339 File Offset: 0x00103539
		public int NbOfStreams
		{
			get
			{
				return this._sourceStreamChannels;
			}
		}

		// Token: 0x04001DCC RID: 7628
		private GATAudioThreadStreamProxy[] _streamProxies;

		// Token: 0x04001DCD RID: 7629
		private GATData _sharedBuffer;

		// Token: 0x04001DCE RID: 7630
		private float[] _sharedBufferArray;

		// Token: 0x04001DCF RID: 7631
		private IntPtr _sharedBufferPointer;

		// Token: 0x04001DD0 RID: 7632
		private int _memOffset;

		// Token: 0x04001DD1 RID: 7633
		private int _sharedBufferSize;

		// Token: 0x04001DD2 RID: 7634
		private int _sourceStreamChannels;

		// Token: 0x04001DD3 RID: 7635
		private IGATAudioThreadStream _sourceStream;

		// Token: 0x04001DD4 RID: 7636
		private bool _disposed;
	}
}

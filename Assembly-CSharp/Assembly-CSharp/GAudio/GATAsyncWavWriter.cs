using System;
using System.IO;
using System.Threading;

namespace GAudio
{
	// Token: 0x0200043D RID: 1085
	public class GATAsyncWavWriter : IDisposable
	{
		// Token: 0x06002BD6 RID: 11222 RVA: 0x00104330 File Offset: 0x00102530
		public GATAsyncWavWriter(string filePath, int numChannels, bool overwrite)
		{
			int num = GATInfo.AudioBufferSizePerChannel * numChannels;
			this._inputBufferSize = num * 4;
			this._inputBuffer = new float[this._inputBufferSize];
			this._intBuffer = new short[num];
			this._bytesBuffer = new byte[num * 2];
			this._numChannels = numChannels;
			this.WriteChunkFrames = GATInfo.AudioBufferSizePerChannel;
			this._path = filePath;
			this._fs = new FileStream(this._path, FileMode.Create, FileAccess.Write);
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x001043AB File Offset: 0x001025AB
		public void PrepareToWrite()
		{
			this._vDoWrite = true;
			this._thread = new Thread(new ThreadStart(this.AsyncWriteLoop));
			this._thread.Start();
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x001043D8 File Offset: 0x001025D8
		public void WriteStreamAsync(float[] data, int offset, int numFrames)
		{
			if (!this._vDoWrite)
			{
				return;
			}
			int num = numFrames * this._numChannels;
			int num2 = num;
			if (offset + num2 > data.Length)
			{
				throw new GATException("Cannot write, out of range!");
			}
			if (num2 + this._nextInputOffset >= this._inputBufferSize)
			{
				num2 = this._inputBufferSize - this._nextInputOffset;
				Array.Copy(data, offset, this._inputBuffer, this._nextInputOffset, num2);
				offset += num2;
				num2 = num - num2;
				this._nextInputOffset = 0;
			}
			Array.Copy(data, offset, this._inputBuffer, this._nextInputOffset, num2);
			this._vReceivedFrames += numFrames;
			this._nextInputOffset += num2;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x00104484 File Offset: 0x00102684
		public void StopAndFinalize()
		{
			this._vDoWrite = false;
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x0010448F File Offset: 0x0010268F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0010449E File Offset: 0x0010269E
		protected virtual void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			this._vDoWrite = false;
			this._disposed = true;
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x001044BC File Offset: 0x001026BC
		~GATAsyncWavWriter()
		{
			this.Dispose(false);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x001044EC File Offset: 0x001026EC
		private void AsyncWriteLoop()
		{
			this._fs.Seek((long)GATWavHelper.headerSize, SeekOrigin.Begin);
			int i = 0;
			int num = (int)(GATInfo.AudioBufferDuration * 2000.0 / 3.0);
			while (this._vDoWrite)
			{
				i = this._vReceivedFrames;
				if (i >= this._writtenFrames + this.WriteChunkFrames)
				{
					this.ConvertAndWriteChunk(this.WriteChunkFrames);
				}
				else
				{
					Thread.Sleep(num);
				}
			}
			while (i > this._writtenFrames)
			{
				if (i < this.WriteChunkFrames)
				{
					this.ConvertAndWriteChunk(i - this._writtenFrames);
				}
				else
				{
					this.ConvertAndWriteChunk(this.WriteChunkFrames);
				}
			}
			byte[] header = GATWavHelper.GetHeader(this._numChannels, GATInfo.OutputSampleRate, (int)this._fs.Length);
			this._fs.Seek(0L, SeekOrigin.Begin);
			this._fs.Write(header, 0, header.Length);
			this._fs.Close();
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x001045DC File Offset: 0x001027DC
		private void ConvertAndWriteChunk(int numFrames)
		{
			int num = numFrames * this._numChannels;
			int i = 0;
			int num2 = this._nextWriteOffset;
			while (i < num)
			{
				this._intBuffer[i] = (short)(this._inputBuffer[num2] * 32767f);
				i++;
				num2++;
			}
			Buffer.BlockCopy(this._intBuffer, 0, this._bytesBuffer, 0, num * 2);
			this._fs.Write(this._bytesBuffer, 0, num * 2);
			this._nextWriteOffset = (this._nextWriteOffset + num) % this._inputBufferSize;
			this._writtenFrames += numFrames;
		}

		// Token: 0x04001D93 RID: 7571
		public readonly int WriteChunkFrames;

		// Token: 0x04001D94 RID: 7572
		private const int RESCALE_FACTOR = 32767;

		// Token: 0x04001D95 RID: 7573
		private bool _disposed;

		// Token: 0x04001D96 RID: 7574
		private float[] _inputBuffer;

		// Token: 0x04001D97 RID: 7575
		private short[] _intBuffer;

		// Token: 0x04001D98 RID: 7576
		private byte[] _bytesBuffer;

		// Token: 0x04001D99 RID: 7577
		private volatile bool _vDoWrite;

		// Token: 0x04001D9A RID: 7578
		private volatile int _vReceivedFrames;

		// Token: 0x04001D9B RID: 7579
		private int _writtenFrames;

		// Token: 0x04001D9C RID: 7580
		private Thread _thread;

		// Token: 0x04001D9D RID: 7581
		private FileStream _fs;

		// Token: 0x04001D9E RID: 7582
		private int _numChannels;

		// Token: 0x04001D9F RID: 7583
		private string _path;

		// Token: 0x04001DA0 RID: 7584
		private int _nextInputOffset;

		// Token: 0x04001DA1 RID: 7585
		private int _nextWriteOffset;

		// Token: 0x04001DA2 RID: 7586
		private int _inputBufferSize;
	}
}

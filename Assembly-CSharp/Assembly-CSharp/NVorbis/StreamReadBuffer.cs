using System;
using System.Collections.Generic;
using System.IO;

namespace NVorbis
{
	// Token: 0x0200049D RID: 1181
	internal class StreamReadBuffer : IDisposable
	{
		// Token: 0x06002EF2 RID: 12018 RVA: 0x0010D1C8 File Offset: 0x0010B3C8
		internal StreamReadBuffer(Stream source, int initialSize, int maxSize, bool minimalRead)
		{
			StreamReadBuffer.StreamWrapper streamWrapper;
			if (!StreamReadBuffer._lockObjects.TryGetValue(source, out streamWrapper))
			{
				StreamReadBuffer._lockObjects.Add(source, new StreamReadBuffer.StreamWrapper
				{
					Source = source
				});
				streamWrapper = StreamReadBuffer._lockObjects[source];
				if (source.CanSeek)
				{
					streamWrapper.EofOffset = source.Length;
				}
			}
			else
			{
				streamWrapper.RefCount++;
			}
			initialSize = 2 << (int)Math.Log((double)(initialSize - 1), 2.0);
			maxSize = 1 << (int)Math.Log((double)maxSize, 2.0);
			this._wrapper = streamWrapper;
			this._data = new byte[initialSize];
			this._maxSize = maxSize;
			this._minimalRead = minimalRead;
			this._savedBuffers = new List<StreamReadBuffer.SavedBuffer>();
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x0010D290 File Offset: 0x0010B490
		public void Dispose()
		{
			StreamReadBuffer.StreamWrapper wrapper = this._wrapper;
			int num = wrapper.RefCount - 1;
			wrapper.RefCount = num;
			if (num == 0)
			{
				StreamReadBuffer._lockObjects.Remove(this._wrapper.Source);
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002EF4 RID: 12020 RVA: 0x0010D2CB File Offset: 0x0010B4CB
		// (set) Token: 0x06002EF5 RID: 12021 RVA: 0x0010D2D3 File Offset: 0x0010B4D3
		public bool MinimalRead
		{
			get
			{
				return this._minimalRead;
			}
			set
			{
				this._minimalRead = value;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x0010D2DC File Offset: 0x0010B4DC
		// (set) Token: 0x06002EF7 RID: 12023 RVA: 0x0010D2E4 File Offset: 0x0010B4E4
		public int MaxSize
		{
			get
			{
				return this._maxSize;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("Must be greater than zero.");
				}
				int num = 1 << (int)Math.Ceiling(Math.Log((double)value, 2.0));
				if (num < this._end)
				{
					if (num < this._end - this._discardCount)
					{
						throw new ArgumentOutOfRangeException("Must be greater than or equal to the number of bytes currently buffered.");
					}
					this.CommitDiscard();
					byte[] array = new byte[num];
					Buffer.BlockCopy(this._data, 0, array, 0, this._end);
					this._data = array;
				}
				this._maxSize = num;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x0010D36F File Offset: 0x0010B56F
		public long BaseOffset
		{
			get
			{
				return this._baseOffset + (long)this._discardCount;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x0010D37F File Offset: 0x0010B57F
		public int BytesFilled
		{
			get
			{
				return this._end - this._discardCount;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002EFA RID: 12026 RVA: 0x0010D38E File Offset: 0x0010B58E
		public int Length
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x0010D398 File Offset: 0x0010B598
		internal long BufferEndOffset
		{
			get
			{
				if (this._end - this._discardCount > 0)
				{
					return this._baseOffset + (long)this._discardCount + (long)this._maxSize;
				}
				return this._wrapper.Source.Length;
			}
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x0010D3D4 File Offset: 0x0010B5D4
		public int Read(long offset, byte[] buffer, int index, int count)
		{
			if (offset < 0L)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0 || index + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset >= this._wrapper.EofOffset)
			{
				return 0;
			}
			int num = this.EnsureAvailable(offset, ref count, false);
			Buffer.BlockCopy(this._data, num, buffer, index, count);
			return count;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x0010D454 File Offset: 0x0010B654
		internal int ReadByte(long offset)
		{
			if (offset < 0L)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset >= this._wrapper.EofOffset)
			{
				return -1;
			}
			int num = 1;
			int num2 = this.EnsureAvailable(offset, ref num, false);
			if (num == 1)
			{
				return (int)this._data[num2];
			}
			return -1;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x0010D49C File Offset: 0x0010B69C
		private int EnsureAvailable(long offset, ref int count, bool isRecursion)
		{
			if (offset >= this._baseOffset && offset + (long)count < this._baseOffset + (long)this._end)
			{
				return (int)(offset - this._baseOffset);
			}
			if (count > this._maxSize)
			{
				throw new InvalidOperationException("Not enough room in the buffer!  Increase the maximum size and try again.");
			}
			this._versionCounter += 1L;
			if (!isRecursion)
			{
				for (int i = 0; i < this._savedBuffers.Count; i++)
				{
					long num = this._savedBuffers[i].BaseOffset - offset;
					if ((num < 0L && (long)this._savedBuffers[i].End + num > 0L) || (num > 0L && (long)count - num > 0L))
					{
						this.SwapBuffers(this._savedBuffers[i]);
						return this.EnsureAvailable(offset, ref count, true);
					}
				}
			}
			while (this._savedBuffers.Count > 0 && this._savedBuffers[0].VersionSaved + 25L < this._versionCounter)
			{
				this._savedBuffers[0].Buffer = null;
				this._savedBuffers.RemoveAt(0);
			}
			if (offset < this._baseOffset && !this._wrapper.Source.CanSeek)
			{
				throw new InvalidOperationException("Cannot seek before buffer on forward-only streams!");
			}
			int num2;
			int num3;
			this.CalcBuffer(offset, count, out num2, out num3);
			count = this.FillBuffer(offset, count, num2, num3);
			return (int)(offset - this._baseOffset);
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x0010D600 File Offset: 0x0010B800
		private void SaveBuffer()
		{
			this._savedBuffers.Add(new StreamReadBuffer.SavedBuffer
			{
				Buffer = this._data,
				BaseOffset = this._baseOffset,
				End = this._end,
				DiscardCount = this._discardCount,
				VersionSaved = this._versionCounter
			});
			this._data = null;
			this._end = 0;
			this._discardCount = 0;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x0010D66E File Offset: 0x0010B86E
		private void CreateNewBuffer(long offset, int count)
		{
			this.SaveBuffer();
			this._data = new byte[Math.Min(2 << (int)Math.Log((double)(count - 1), 2.0), this._maxSize)];
			this._baseOffset = offset;
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x0010D6AC File Offset: 0x0010B8AC
		private void SwapBuffers(StreamReadBuffer.SavedBuffer savedBuffer)
		{
			this._savedBuffers.Remove(savedBuffer);
			this.SaveBuffer();
			this._data = savedBuffer.Buffer;
			this._baseOffset = savedBuffer.BaseOffset;
			this._end = savedBuffer.End;
			this._discardCount = savedBuffer.DiscardCount;
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x0010D6FC File Offset: 0x0010B8FC
		private void CalcBuffer(long offset, int count, out int readStart, out int readEnd)
		{
			readStart = 0;
			readEnd = 0;
			if (offset < this._baseOffset)
			{
				if (offset + (long)this._maxSize <= this._baseOffset)
				{
					if (this._baseOffset - (offset + (long)this._maxSize) > (long)this._maxSize)
					{
						this.CreateNewBuffer(offset, count);
					}
					else
					{
						this.EnsureBufferSize(count, false, 0);
					}
					this._baseOffset = offset;
					readEnd = count;
					return;
				}
				readEnd = (int)(offset - this._baseOffset);
				this.EnsureBufferSize(Math.Min((int)(offset + (long)this._maxSize - this._baseOffset), this._end) - readEnd, true, readEnd);
				readEnd = (int)(offset - this._baseOffset) - readEnd;
				return;
			}
			else
			{
				if (offset >= this._baseOffset + (long)this._maxSize)
				{
					if (offset - (this._baseOffset + (long)this._maxSize) > (long)this._maxSize)
					{
						this.CreateNewBuffer(offset, count);
					}
					else
					{
						this.EnsureBufferSize(count, false, 0);
					}
					this._baseOffset = offset;
					readEnd = count;
					return;
				}
				readEnd = (int)(offset + (long)count - this._baseOffset);
				int num = Math.Max(readEnd - this._maxSize, 0);
				this.EnsureBufferSize(readEnd - num, true, num);
				readStart = this._end;
				readEnd = (int)(offset + (long)count - this._baseOffset);
				return;
			}
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x0010D83C File Offset: 0x0010BA3C
		private void EnsureBufferSize(int reqSize, bool copyContents, int copyOffset)
		{
			byte[] array = this._data;
			if (reqSize > this._data.Length)
			{
				if (reqSize > this._maxSize)
				{
					if (!this._wrapper.Source.CanSeek && reqSize - this._discardCount > this._maxSize)
					{
						throw new InvalidOperationException("Not enough room in the buffer!  Increase the maximum size and try again.");
					}
					int num = reqSize - this._maxSize;
					copyOffset += num;
					reqSize = this._maxSize;
				}
				else
				{
					int i;
					for (i = this._data.Length; i < reqSize; i *= 2)
					{
					}
					reqSize = i;
				}
				if (reqSize > this._data.Length)
				{
					array = new byte[reqSize];
				}
			}
			if (copyContents)
			{
				if ((copyOffset > 0 && copyOffset < this._end) || (copyOffset == 0 && array != this._data))
				{
					Buffer.BlockCopy(this._data, copyOffset, array, 0, this._end - copyOffset);
					if ((this._discardCount -= copyOffset) < 0)
					{
						this._discardCount = 0;
					}
				}
				else if (copyOffset < 0 && -copyOffset < this._end)
				{
					if (array != this._data || this._end <= -copyOffset)
					{
						Buffer.BlockCopy(this._data, 0, array, -copyOffset, Math.Max(this._end, Math.Min(this._end, this._data.Length + copyOffset)));
					}
					else
					{
						this._end = copyOffset;
					}
					this._discardCount = 0;
				}
				else
				{
					this._end = copyOffset;
					this._discardCount = 0;
				}
				this._baseOffset += (long)copyOffset;
				this._end -= copyOffset;
				if (this._end > array.Length)
				{
					this._end = array.Length;
				}
			}
			else
			{
				this._discardCount = 0;
				this._end = 0;
			}
			this._data = array;
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x0010D9DC File Offset: 0x0010BBDC
		private int FillBuffer(long offset, int count, int readStart, int readEnd)
		{
			long num = this._baseOffset + (long)readStart;
			int num2 = readEnd - readStart;
			object lockObject = this._wrapper.LockObject;
			lock (lockObject)
			{
				num2 = this.PrepareStreamForRead(num2, num);
				this.ReadStream(readStart, num2, num);
				if (this._end < readStart + num2)
				{
					count = Math.Max(0, (int)(this._baseOffset + (long)this._end - offset));
				}
				else if (!this._minimalRead && this._end < this._data.Length)
				{
					num2 = this._data.Length - this._end;
					num2 = this.PrepareStreamForRead(num2, this._baseOffset + (long)this._end);
					this._end += this._wrapper.Source.Read(this._data, this._end, num2);
				}
			}
			return count;
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x0010DACC File Offset: 0x0010BCCC
		private int PrepareStreamForRead(int readCount, long readOffset)
		{
			if (readCount > 0 && this._wrapper.Source.Position != readOffset)
			{
				if (readOffset < this._wrapper.EofOffset)
				{
					if (this._wrapper.Source.CanSeek)
					{
						this._wrapper.Source.Position = readOffset;
					}
					else
					{
						long num = readOffset - this._wrapper.Source.Position;
						if (num < 0L)
						{
							readCount = 0;
						}
						else
						{
							while ((num -= 1L) >= 0L)
							{
								if (this._wrapper.Source.ReadByte() == -1)
								{
									this._wrapper.EofOffset = this._wrapper.Source.Position;
									readCount = 0;
									break;
								}
							}
						}
					}
				}
				else
				{
					readCount = 0;
				}
			}
			return readCount;
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x0010DB8C File Offset: 0x0010BD8C
		private void ReadStream(int readStart, int readCount, long readOffset)
		{
			while (readCount > 0 && readOffset < this._wrapper.EofOffset)
			{
				int num = this._wrapper.Source.Read(this._data, readStart, readCount);
				if (num == 0)
				{
					break;
				}
				readStart += num;
				readOffset += (long)num;
				readCount -= num;
			}
			if (readStart > this._end)
			{
				this._end = readStart;
			}
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x0010DBEC File Offset: 0x0010BDEC
		public void DiscardThrough(long offset)
		{
			int num = (int)(offset - this._baseOffset);
			this._discardCount = Math.Max(num, this._discardCount);
			if (this._discardCount >= this._data.Length)
			{
				this.CommitDiscard();
			}
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x0010DC2C File Offset: 0x0010BE2C
		private void CommitDiscard()
		{
			if (this._discardCount >= this._data.Length || this._discardCount >= this._end)
			{
				this._baseOffset += (long)this._discardCount;
				this._end = 0;
			}
			else
			{
				Buffer.BlockCopy(this._data, this._discardCount, this._data, 0, this._end - this._discardCount);
				this._baseOffset += (long)this._discardCount;
				this._end -= this._discardCount;
			}
			this._discardCount = 0;
		}

		// Token: 0x04001F02 RID: 7938
		private static Dictionary<Stream, StreamReadBuffer.StreamWrapper> _lockObjects = new Dictionary<Stream, StreamReadBuffer.StreamWrapper>();

		// Token: 0x04001F03 RID: 7939
		private StreamReadBuffer.StreamWrapper _wrapper;

		// Token: 0x04001F04 RID: 7940
		private int _maxSize;

		// Token: 0x04001F05 RID: 7941
		private byte[] _data;

		// Token: 0x04001F06 RID: 7942
		private long _baseOffset;

		// Token: 0x04001F07 RID: 7943
		private int _end;

		// Token: 0x04001F08 RID: 7944
		private int _discardCount;

		// Token: 0x04001F09 RID: 7945
		private bool _minimalRead;

		// Token: 0x04001F0A RID: 7946
		private long _versionCounter;

		// Token: 0x04001F0B RID: 7947
		private List<StreamReadBuffer.SavedBuffer> _savedBuffers;

		// Token: 0x0200049E RID: 1182
		private class StreamWrapper
		{
			// Token: 0x04001F0C RID: 7948
			internal Stream Source;

			// Token: 0x04001F0D RID: 7949
			internal object LockObject = new object();

			// Token: 0x04001F0E RID: 7950
			internal long EofOffset = long.MaxValue;

			// Token: 0x04001F0F RID: 7951
			internal int RefCount = 1;
		}

		// Token: 0x0200049F RID: 1183
		private class SavedBuffer
		{
			// Token: 0x04001F10 RID: 7952
			public byte[] Buffer;

			// Token: 0x04001F11 RID: 7953
			public long BaseOffset;

			// Token: 0x04001F12 RID: 7954
			public int End;

			// Token: 0x04001F13 RID: 7955
			public int DiscardCount;

			// Token: 0x04001F14 RID: 7956
			public long VersionSaved;
		}
	}
}

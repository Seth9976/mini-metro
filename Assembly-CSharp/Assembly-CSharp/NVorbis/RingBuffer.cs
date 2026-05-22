using System;

namespace NVorbis
{
	// Token: 0x0200049C RID: 1180
	internal class RingBuffer
	{
		// Token: 0x06002EEB RID: 12011 RVA: 0x0010CE90 File Offset: 0x0010B090
		internal RingBuffer(int size)
		{
			this._buffer = new float[size];
			this._start = (this._end = 0);
			this._bufLen = size;
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x0010CEC8 File Offset: 0x0010B0C8
		internal void EnsureSize(int size)
		{
			size += this.Channels;
			if (this._bufLen < size)
			{
				float[] array = new float[size];
				Array.Copy(this._buffer, this._start, array, 0, this._bufLen - this._start);
				if (this._end < this._start)
				{
					Array.Copy(this._buffer, 0, array, this._bufLen - this._start, this._end);
				}
				int length = this.Length;
				this._start = 0;
				this._end = length;
				this._buffer = array;
				this._bufLen = size;
			}
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x0010CF60 File Offset: 0x0010B160
		internal void CopyTo(float[] buffer, int index, int count)
		{
			if (index < 0 || index + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int start = this._start;
			this.RemoveItems(count);
			int num = (this._end - start + this._bufLen) % this._bufLen;
			if (count > num)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num2 = Math.Min(count, this._bufLen - start);
			Array.Copy(this._buffer, start, buffer, index, num2);
			if (num2 < count)
			{
				Array.Copy(this._buffer, 0, buffer, index + num2, count - num2);
			}
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x0010CFF0 File Offset: 0x0010B1F0
		internal void RemoveItems(int count)
		{
			int num = (count + this._start) % this._bufLen;
			if (this._end > this._start)
			{
				if (num > this._end || num < this._start)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			else if (num < this._start && num > this._end)
			{
				throw new ArgumentOutOfRangeException();
			}
			this._start = num;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x0010D054 File Offset: 0x0010B254
		internal void Clear()
		{
			this._start = (this._end = 0);
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x0010D074 File Offset: 0x0010B274
		internal int Length
		{
			get
			{
				int num = this._end - this._start;
				if (num < 0)
				{
					num += this._bufLen;
				}
				return num;
			}
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x0010D0A0 File Offset: 0x0010B2A0
		internal void Write(int channel, int index, int start, int switchPoint, int end, float[] pcm, float[] window)
		{
			int i;
			for (i = (index + start) * this.Channels + channel + this._start; i >= this._bufLen; i -= this._bufLen)
			{
			}
			if (i < 0)
			{
				start -= index;
				i = channel;
			}
			while (i < this._bufLen && start < switchPoint)
			{
				this._buffer[i] += pcm[start] * window[start];
				i += this.Channels;
				start++;
			}
			if (i >= this._bufLen)
			{
				i -= this._bufLen;
				while (start < switchPoint)
				{
					this._buffer[i] += pcm[start] * window[start];
					i += this.Channels;
					start++;
				}
			}
			while (i < this._bufLen && start < end)
			{
				this._buffer[i] = pcm[start] * window[start];
				i += this.Channels;
				start++;
			}
			if (i >= this._bufLen)
			{
				i -= this._bufLen;
				while (start < end)
				{
					this._buffer[i] = pcm[start] * window[start];
					i += this.Channels;
					start++;
				}
			}
			this._end = i;
		}

		// Token: 0x04001EFD RID: 7933
		private float[] _buffer;

		// Token: 0x04001EFE RID: 7934
		private int _start;

		// Token: 0x04001EFF RID: 7935
		private int _end;

		// Token: 0x04001F00 RID: 7936
		private int _bufLen;

		// Token: 0x04001F01 RID: 7937
		internal int Channels;
	}
}

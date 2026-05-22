using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200044A RID: 1098
	public class GATAudioThreadStreamToCache : IGATAudioThreadStreamClient
	{
		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x00105341 File Offset: 0x00103541
		// (set) Token: 0x06002C29 RID: 11305 RVA: 0x00105349 File Offset: 0x00103549
		public bool Loop { get; set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x00105352 File Offset: 0x00103552
		public int Position
		{
			get
			{
				return this._vPosition;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x0010535C File Offset: 0x0010355C
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x00105364 File Offset: 0x00103564
		public GATData[] Caches
		{
			get
			{
				return this._caches;
			}
			set
			{
				if (this._caches == value)
				{
					return;
				}
				if (this._caches != null)
				{
					if (this._vDoCache)
					{
						this._vDoCache = false;
						this._stream.RemoveAudioThreadStreamClient(this);
					}
					this.ReleaseCache();
				}
				if (this._stream.NbOfChannels != value.Length)
				{
					throw new GATException("The number of caches must match the stream's number of channels ( caches are mono )");
				}
				this._cacheFrames = value[0].Count;
				for (int i = 1; i < value.Length; i++)
				{
					if (value[i].Count != this._cacheFrames)
					{
						throw new GATException("All caches must be of equal length!");
					}
				}
				this._caches = value;
				for (int i = 0; i < this._caches.Length; i++)
				{
					this._caches[i].Retain();
				}
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x00105421 File Offset: 0x00103621
		// (set) Token: 0x06002C2E RID: 11310 RVA: 0x00105429 File Offset: 0x00103629
		public bool Overdub
		{
			get
			{
				return this._overdub;
			}
			set
			{
				this._overdub = value;
			}
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x00105432 File Offset: 0x00103632
		public GATAudioThreadStreamToCache(IGATAudioThreadStream stream, GATData[] caches, GATAudioThreadStreamToCache.AtEndHandler handler = null)
		{
			this._numFramesPerRead = stream.BufferSizePerChannel;
			this.Caches = caches;
			this._stream = stream;
			this._onEnd = handler;
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x0010545B File Offset: 0x0010365B
		public void Start(double targetDspTime = 0.0, GATAudioThreadStreamToCache.AtEndHandler handler = null)
		{
			if (this._vDoCache || this._waiting)
			{
				return;
			}
			this._waiting = true;
			this._vPosition = 0;
			this._onEnd = handler;
			this._targetDspTime = targetDspTime;
			this._stream.AddAudioThreadStreamClient(this);
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0010549A File Offset: 0x0010369A
		public void Stop()
		{
			if (!this._vDoCache)
			{
				return;
			}
			this._vDoCache = false;
			this._stream.RemoveAudioThreadStreamClient(this);
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x001054BC File Offset: 0x001036BC
		public void ReleaseCache()
		{
			if (this._caches == null)
			{
				return;
			}
			for (int i = 0; i < this._caches.Length; i++)
			{
				this._caches[i].Release();
			}
			this._caches = null;
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x001054FC File Offset: 0x001036FC
		void IGATAudioThreadStreamClient.HandleAudioThreadStream(float[] data, int offset, bool emptyData, IGATAudioThreadStream stream)
		{
			int num = this._vPosition;
			int num2 = this._numFramesPerRead;
			int num3 = this._caches.Length;
			double dspTime = AudioSettings.dspTime;
			if (!this._vDoCache)
			{
				if (this._targetDspTime < dspTime)
				{
					this._targetDspTime = dspTime;
				}
				if (this._targetDspTime < dspTime || this._targetDspTime >= dspTime + GATInfo.AudioBufferDuration)
				{
					return;
				}
				if (!this._waiting)
				{
					return;
				}
				this._waiting = false;
				this._vDoCache = true;
				int num4 = (int)((this._targetDspTime - dspTime) * (double)GATInfo.OutputSampleRate);
				num2 = stream.BufferSizePerChannel - num4;
				offset += num4 * stream.NbOfChannels;
			}
			if (num + this._numFramesPerRead >= this._cacheFrames)
			{
				num2 = this._cacheFrames - num;
				if (this.Loop)
				{
					for (int i = 0; i < num3; i++)
					{
						if (this._overdub)
						{
							this._caches[i].MixFromInterlaced(data, offset, num2, num, i, num3);
						}
						else
						{
							this._caches[i].CopyFromInterlaced(data, offset, num2, num, i, num3);
						}
					}
					num = 0;
					offset += num2 * stream.NbOfChannels;
					num2 = this._numFramesPerRead - num2;
				}
				else
				{
					this._vDoCache = false;
					this._stream.RemoveAudioThreadStreamClient(this);
				}
				if (this._onEnd != null)
				{
					this._onEnd(this._caches, this.Loop);
				}
			}
			for (int i = 0; i < num3; i++)
			{
				if (this._overdub)
				{
					this._caches[i].MixFromInterlaced(data, offset, num2, num, i, num3);
				}
				else
				{
					this._caches[i].CopyFromInterlaced(data, offset, num2, num, i, num3);
				}
			}
			num += num2;
			this._vPosition = num;
		}

		// Token: 0x04001DD6 RID: 7638
		private GATAudioThreadStreamToCache.AtEndHandler _onEnd;

		// Token: 0x04001DD7 RID: 7639
		private GATData[] _caches;

		// Token: 0x04001DD8 RID: 7640
		private IGATAudioThreadStream _stream;

		// Token: 0x04001DD9 RID: 7641
		private volatile bool _vDoCache;

		// Token: 0x04001DDA RID: 7642
		private volatile int _vPosition;

		// Token: 0x04001DDB RID: 7643
		private bool _overdub;

		// Token: 0x04001DDC RID: 7644
		private bool _atEnd;

		// Token: 0x04001DDD RID: 7645
		private bool _waiting;

		// Token: 0x04001DDE RID: 7646
		private int _numFramesPerRead;

		// Token: 0x04001DDF RID: 7647
		private int _cacheFrames;

		// Token: 0x04001DE0 RID: 7648
		private double _targetDspTime;

		// Token: 0x0200044B RID: 1099
		// (Invoke) Token: 0x06002C35 RID: 11317
		public delegate void AtEndHandler(GATData[] caches, bool willLoop);
	}
}

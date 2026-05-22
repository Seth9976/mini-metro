using System;

namespace GAudio
{
	// Token: 0x02000436 RID: 1078
	public class StreamToCacheModule : AGATStreamObserver
	{
		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x0010375A File Offset: 0x0010195A
		// (set) Token: 0x06002B93 RID: 11155 RVA: 0x00103771 File Offset: 0x00101971
		public GATData[] Caches
		{
			get
			{
				if (this._streamToCache == null)
				{
					return null;
				}
				return this._streamToCache.Caches;
			}
			set
			{
				if (this._streamToCache == null)
				{
					return;
				}
				this._streamToCache.Caches = value;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x00103788 File Offset: 0x00101988
		// (set) Token: 0x06002B95 RID: 11157 RVA: 0x00103795 File Offset: 0x00101995
		public bool Overdub
		{
			get
			{
				return this._streamToCache.Overdub;
			}
			set
			{
				if (this._streamToCache.Overdub == value)
				{
					return;
				}
				this._streamToCache.Overdub = value;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002B96 RID: 11158 RVA: 0x001037B2 File Offset: 0x001019B2
		public int RecPosition
		{
			get
			{
				if (this._streamToCache == null)
				{
					return 0;
				}
				return this._streamToCache.Position;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x001037C9 File Offset: 0x001019C9
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x001037D1 File Offset: 0x001019D1
		public bool LoopedRec
		{
			get
			{
				return this._loopedCaching;
			}
			set
			{
				this._loopedCaching = value;
				if (this._streamToCache != null)
				{
					this._streamToCache.Loop = value;
				}
			}
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x001037F0 File Offset: 0x001019F0
		protected override void Start()
		{
			if (this._isInited)
			{
				return;
			}
			base.Start();
			if (this._stream == null)
			{
				base.enabled = false;
				return;
			}
			this._streamToCache = new GATAudioThreadStreamToCache(this._stream, null, null);
			this._isInited = true;
			if (this.allocateCacheInStart)
			{
				this.AllocateCaches(this.cacheDuration, this.useManagedData);
			}
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x00103850 File Offset: 0x00101A50
		private void OnDestroy()
		{
			this.ReleaseCache();
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x00103858 File Offset: 0x00101A58
		public void AllocateCaches(double duration, bool managedData)
		{
			if (!this._isInited)
			{
				this.Start();
			}
			if (this._streamToCache != null && this.Caches != null)
			{
				this._streamToCache.ReleaseCache();
			}
			this.cacheDuration = duration;
			this._cacheNumFrames = (int)(this.cacheDuration * (double)GATInfo.OutputSampleRate);
			this.useManagedData = managedData;
			GATData[] array = new GATData[this._stream.NbOfChannels];
			for (int i = 0; i < array.Length; i++)
			{
				if (this.useManagedData)
				{
					if (this._cacheNumFrames > GATManager.DefaultDataAllocator.LargestFreeChunkSize)
					{
						for (int j = 0; j < i; j++)
						{
							array[i].Release();
						}
						throw new GATException("Chunk is too large to be allocated in managed memory, consider using unmanaged setting");
					}
					array[i] = GATManager.GetDataContainer(this._cacheNumFrames);
				}
				else
				{
					array[i] = new GATData(new float[this._cacheNumFrames]);
				}
			}
			this._streamToCache.Loop = this._loopedCaching;
			this._streamToCache.Caches = array;
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x00103948 File Offset: 0x00101B48
		public void StartCaching(double dspTime = 0.0, GATAudioThreadStreamToCache.AtEndHandler onAtEnd = null)
		{
			if (this._streamToCache == null || this.Caches == null)
			{
				throw new GATException("No cache is setup.");
			}
			this._streamToCache.Start(dspTime, onAtEnd);
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x00103972 File Offset: 0x00101B72
		public void StopCaching()
		{
			if (this._streamToCache == null)
			{
				return;
			}
			this._streamToCache.Stop();
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x00103988 File Offset: 0x00101B88
		public void ReleaseCache()
		{
			if (this._streamToCache == null)
			{
				return;
			}
			this._streamToCache.ReleaseCache();
		}

		// Token: 0x04001D6A RID: 7530
		public bool allocateCacheInStart;

		// Token: 0x04001D6B RID: 7531
		public double cacheDuration;

		// Token: 0x04001D6C RID: 7532
		public bool useManagedData;

		// Token: 0x04001D6D RID: 7533
		private GATAudioThreadStreamToCache _streamToCache;

		// Token: 0x04001D6E RID: 7534
		private int _cacheNumFrames;

		// Token: 0x04001D6F RID: 7535
		private bool _loopedCaching;

		// Token: 0x04001D70 RID: 7536
		private bool _isInited;
	}
}

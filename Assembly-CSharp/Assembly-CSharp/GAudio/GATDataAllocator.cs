using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000428 RID: 1064
	public sealed class GATDataAllocator : IDisposable
	{
		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x00101C90 File Offset: 0x000FFE90
		public int LargestFreeChunkSize
		{
			get
			{
				if (this._unallocatedCursor.MaxSize >= this._maxBinSize)
				{
					return this._maxBinSize;
				}
				for (int i = this._nbOfBins - 1; i >= 0; i--)
				{
					if (this._freeChunksBins[i].Count > 0)
					{
						return this._binWidth + i * this._binWidth;
					}
				}
				return 0;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x00101CEB File Offset: 0x000FFEEB
		public int TotalSize
		{
			get
			{
				return this._totalSize;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002B25 RID: 11045 RVA: 0x00101CF3 File Offset: 0x000FFEF3
		public int BinWidth
		{
			get
			{
				return this._binWidth;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x00101CFB File Offset: 0x000FFEFB
		public int NbOfBins
		{
			get
			{
				return this._freeChunksBins.Length;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x00101D05 File Offset: 0x000FFF05
		public int UnfragmentedSize
		{
			get
			{
				return this._unallocatedCursor.MaxSize;
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x00101D14 File Offset: 0x000FFF14
		public int NbOfAvailableChunksForSize(int size)
		{
			int i = this.GetBinIndexForSize(size);
			int num = 0;
			while (i < this._nbOfBins)
			{
				num += this._freeChunksBins[i].Count;
				i++;
			}
			return num + this._unallocatedCursor.MaxSize / size;
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002B29 RID: 11049 RVA: 0x00101D5B File Offset: 0x000FFF5B
		public int FixedAllocationsSize
		{
			get
			{
				return this._fixedAllocationsSize;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x00101D63 File Offset: 0x000FFF63
		public int TotalNonFixedSize
		{
			get
			{
				return this._totalSize - this._fixedAllocationsSize;
			}
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x00101D74 File Offset: 0x000FFF74
		public GATDataAllocator(GATDataAllocator.InitializationSettings initSettings)
		{
			this._totalSize = (int)(initSettings.preAllocatedAudioDuration * (float)GATInfo.OutputSampleRate);
			this._mainBuffer = new float[this._totalSize];
			this._pool = new Stack<GATDataAllocator.GATManagedData>(initSettings.maxConcurrentSamples);
			this._binWidth = initSettings.binWidth;
			this._nbOfBins = initSettings.nbOfBins;
			for (int i = 0; i < initSettings.maxConcurrentSamples; i++)
			{
				GATDataAllocator.GATManagedData gatmanagedData = new GATDataAllocator.GATManagedData(this);
				this._pool.Push(gatmanagedData);
			}
			this._freeChunksBins = new Stack<GATDataAllocator.GATManagedData>[this._nbOfBins];
			for (int i = 0; i < this._nbOfBins; i++)
			{
				this._freeChunksBins[i] = new Stack<GATDataAllocator.GATManagedData>(20);
			}
			this.InitCursors();
			this._maxBinSize = this._nbOfBins * this._binWidth;
			this._mainBufferHandle = GCHandle.Alloc(this._mainBuffer, GCHandleType.Pinned);
			this._mainBufferPointer = this._mainBufferHandle.AddrOfPinnedObject();
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x00101E68 File Offset: 0x00100068
		public GATData GetDataContainer(int size)
		{
			GATDataAllocator.GATManagedData gatmanagedData = null;
			int binIndexForSize = this.GetBinIndexForSize(size);
			int num = this._binWidth + binIndexForSize * this._binWidth;
			if (this._freeChunksBins[binIndexForSize].Count != 0)
			{
				gatmanagedData = this._freeChunksBins[binIndexForSize].Pop();
			}
			else if (this._unallocatedCursor.MaxSize >= num)
			{
				gatmanagedData = this._unallocatedCursor;
				gatmanagedData.allocatedSize = size;
				this._unallocatedCursor = this.GetOrMakeChunk();
				this._unallocatedCursor.AllocateFree(gatmanagedData.MemOffset + num, this._endCursor);
				gatmanagedData.next = this._unallocatedCursor;
			}
			else if (!this.TryFragmentBins(binIndexForSize + 1, num, ref gatmanagedData))
			{
				this.Defragment();
				if (this._freeChunksBins[binIndexForSize].Count != 0)
				{
					gatmanagedData = this._freeChunksBins[binIndexForSize].Pop();
				}
				else if (this._unallocatedCursor.MaxSize >= num)
				{
					gatmanagedData = this._unallocatedCursor;
					gatmanagedData.allocatedSize = size;
					this._unallocatedCursor = this.GetOrMakeChunk();
					this._unallocatedCursor.AllocateFree(gatmanagedData.MemOffset + num, this._endCursor);
					gatmanagedData.next = this._unallocatedCursor;
				}
				else if (!this.TryFragmentBins(binIndexForSize + 1, num, ref gatmanagedData))
				{
					throw new GATException("Out of memory!");
				}
			}
			gatmanagedData.allocatedSize = size;
			return gatmanagedData;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x00101FAC File Offset: 0x001001AC
		public GATData GetFixedDataContainer(int size, string description)
		{
			if (this._unallocatedCursor.MaxSize < size)
			{
				throw new GATException("Out of fixed memory!");
			}
			int num = this._endCursor.MemOffset - size;
			GATDataAllocator.GATFixedData gatfixedData = new GATDataAllocator.GATFixedData(this, description);
			gatfixedData.AllocateFree(num, this._endCursor.next);
			gatfixedData.allocatedSize = size;
			this._endCursor.AllocateFree(num, gatfixedData);
			this._fixedAllocationsSize += size;
			return gatfixedData;
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x00102020 File Offset: 0x00100220
		public void Defragment()
		{
			GATDataAllocator.GATManagedData gatmanagedData = this._firstCursor.next;
			if (gatmanagedData == this._unallocatedCursor)
			{
				return;
			}
			GATDataAllocator.GATManagedData gatmanagedData2 = gatmanagedData.next;
			for (int i = 0; i < this._freeChunksBins.Length; i++)
			{
				this._freeChunksBins[i].Clear();
			}
			while (gatmanagedData2 != this._unallocatedCursor)
			{
				if (gatmanagedData.allocatedSize == 0)
				{
					if (gatmanagedData2.allocatedSize == 0)
					{
						gatmanagedData.next = gatmanagedData2.next;
						this._pool.Push(gatmanagedData2);
						gatmanagedData2 = gatmanagedData.next;
					}
					else
					{
						while (gatmanagedData.MaxSize > this._maxBinSize)
						{
							GATDataAllocator.GATManagedData orMakeChunk = this.GetOrMakeChunk();
							orMakeChunk.AllocateFree(gatmanagedData.MemOffset + this._maxBinSize, gatmanagedData2);
							gatmanagedData.next = orMakeChunk;
							this.AddToFreeChunksBins(gatmanagedData);
							gatmanagedData = orMakeChunk;
						}
						if (gatmanagedData.MaxSize != 0)
						{
							this.AddToFreeChunksBins(gatmanagedData);
						}
						else
						{
							this._pool.Push(gatmanagedData);
						}
						gatmanagedData = gatmanagedData2;
						gatmanagedData2 = gatmanagedData2.next;
					}
				}
				else
				{
					gatmanagedData = gatmanagedData2;
					gatmanagedData2 = gatmanagedData2.next;
				}
			}
			if (gatmanagedData.allocatedSize == 0)
			{
				this._pool.Push(this._unallocatedCursor);
				this._unallocatedCursor = gatmanagedData;
				this._unallocatedCursor.next = this._endCursor;
			}
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x0010214A File Offset: 0x0010034A
		public void CleanUp()
		{
			if (this._mainBufferHandle.IsAllocated)
			{
				this._mainBufferHandle.Free();
				this._mainBufferPointer = IntPtr.Zero;
			}
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x00102170 File Offset: 0x00100370
		public List<GATMemDebugInfo> GetDebugInfo()
		{
			int num = 0;
			List<GATMemDebugInfo> list = new List<GATMemDebugInfo>();
			GATDataAllocator.GATManagedData gatmanagedData = this._firstCursor.next;
			while (gatmanagedData.next != this._endCursor)
			{
				list.Add(new GATMemDebugInfo(num, gatmanagedData.allocatedSize, gatmanagedData.MaxSize));
				num++;
				gatmanagedData = gatmanagedData.next;
			}
			return list;
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x001021C8 File Offset: 0x001003C8
		public List<GATFixedMemDebugInfo> GetFixedDebugInfo()
		{
			int num = 0;
			List<GATFixedMemDebugInfo> list = new List<GATFixedMemDebugInfo>();
			for (GATDataAllocator.GATManagedData gatmanagedData = this._endCursor.next; gatmanagedData != null; gatmanagedData = gatmanagedData.next)
			{
				GATDataAllocator.GATFixedData gatfixedData = gatmanagedData as GATDataAllocator.GATFixedData;
				list.Add(new GATFixedMemDebugInfo(num, gatfixedData.allocatedSize, gatfixedData.Description));
				num++;
			}
			return list;
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x0010221C File Offset: 0x0010041C
		private void InitCursors()
		{
			this._endCursor = new GATDataAllocator.GATFixedData(this, "");
			this._endCursor.AllocateFree(this._mainBuffer.Length, null);
			this._unallocatedCursor = new GATDataAllocator.GATManagedData(this);
			this._unallocatedCursor.AllocateFree(0, this._endCursor);
			this._firstCursor = new GATDataAllocator.GATManagedData(this);
			this._firstCursor.AllocateFree(0, this._unallocatedCursor);
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0010228A File Offset: 0x0010048A
		private GATDataAllocator.GATManagedData GetOrMakeChunk()
		{
			if (this._pool.Count != 0)
			{
				return this._pool.Pop();
			}
			return new GATDataAllocator.GATManagedData(this);
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x001022AC File Offset: 0x001004AC
		private int GetBinIndexForSize(int size)
		{
			if (size <= this._binWidth)
			{
				return 0;
			}
			int num = (size - this._binWidth - 1) / this._binWidth + 1;
			if (num >= this._nbOfBins)
			{
				Debug.LogError("no such bin");
				return -1;
			}
			return num;
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x001022F0 File Offset: 0x001004F0
		private void AddToFreeChunksBins(GATDataAllocator.GATManagedData chunk)
		{
			int num = (chunk.MaxSize - this._binWidth) / this._binWidth;
			this._freeChunksBins[num].Push(chunk);
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x00102320 File Offset: 0x00100520
		private bool TryFragmentBins(int fromBinIndex, int binSize, ref GATDataAllocator.GATManagedData chunk)
		{
			for (int i = fromBinIndex; i < this._nbOfBins; i++)
			{
				if (this._freeChunksBins[i].Count != 0)
				{
					chunk = this._freeChunksBins[i].Pop();
					GATDataAllocator.GATManagedData orMakeChunk = this.GetOrMakeChunk();
					orMakeChunk.AllocateFree(chunk.MemOffset + binSize, chunk.next);
					chunk.next = orMakeChunk;
					this.AddToFreeChunksBins(orMakeChunk);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0010238B File Offset: 0x0010058B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0010239A File Offset: 0x0010059A
		private void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			this.CleanUp();
			this._disposed = true;
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x001023B4 File Offset: 0x001005B4
		~GATDataAllocator()
		{
			this.Dispose(false);
		}

		// Token: 0x04001D31 RID: 7473
		private int _fixedAllocationsSize;

		// Token: 0x04001D32 RID: 7474
		private readonly float[] _mainBuffer;

		// Token: 0x04001D33 RID: 7475
		private GATDataAllocator.GATManagedData _firstCursor;

		// Token: 0x04001D34 RID: 7476
		private GATDataAllocator.GATManagedData _unallocatedCursor;

		// Token: 0x04001D35 RID: 7477
		private GATDataAllocator.GATManagedData _endCursor;

		// Token: 0x04001D36 RID: 7478
		private readonly Stack<GATDataAllocator.GATManagedData> _pool;

		// Token: 0x04001D37 RID: 7479
		private readonly Stack<GATDataAllocator.GATManagedData>[] _freeChunksBins;

		// Token: 0x04001D38 RID: 7480
		private readonly int _binWidth;

		// Token: 0x04001D39 RID: 7481
		private readonly int _nbOfBins;

		// Token: 0x04001D3A RID: 7482
		private readonly int _maxBinSize;

		// Token: 0x04001D3B RID: 7483
		private readonly int _totalSize;

		// Token: 0x04001D3C RID: 7484
		private GCHandle _mainBufferHandle;

		// Token: 0x04001D3D RID: 7485
		private IntPtr _mainBufferPointer;

		// Token: 0x04001D3E RID: 7486
		private bool _disposed;

		// Token: 0x02000429 RID: 1065
		public class GATManagedData : GATData
		{
			// Token: 0x17000A7D RID: 2685
			// (get) Token: 0x06002B3A RID: 11066 RVA: 0x001023E4 File Offset: 0x001005E4
			public virtual int MaxSize
			{
				get
				{
					return this.next.MemOffset - this._offset;
				}
			}

			// Token: 0x06002B3B RID: 11067 RVA: 0x001023F8 File Offset: 0x001005F8
			public GATManagedData(GATDataAllocator manager)
				: base(manager._mainBuffer)
			{
				this._manager = manager;
			}

			// Token: 0x06002B3C RID: 11068 RVA: 0x0010240D File Offset: 0x0010060D
			protected override void Discard()
			{
				this.allocatedSize = 0;
				this._manager.AddToFreeChunksBins(this);
			}

			// Token: 0x06002B3D RID: 11069 RVA: 0x00102422 File Offset: 0x00100622
			public void AllocateFree(int offset, GATDataAllocator.GATManagedData inext)
			{
				this.next = inext;
				this._offset = offset;
				this.allocatedSize = 0;
				this._retainCount = 0;
			}

			// Token: 0x17000A7E RID: 2686
			// (get) Token: 0x06002B3E RID: 11070 RVA: 0x00102440 File Offset: 0x00100640
			public override int Count
			{
				get
				{
					return this.allocatedSize;
				}
			}

			// Token: 0x06002B3F RID: 11071 RVA: 0x00102448 File Offset: 0x00100648
			public override IntPtr GetPointer()
			{
				return this._manager._mainBufferPointer;
			}

			// Token: 0x04001D3F RID: 7487
			protected readonly GATDataAllocator _manager;

			// Token: 0x04001D40 RID: 7488
			public GATDataAllocator.GATManagedData next;

			// Token: 0x04001D41 RID: 7489
			public int allocatedSize;
		}

		// Token: 0x0200042A RID: 1066
		public class GATFixedData : GATDataAllocator.GATManagedData
		{
			// Token: 0x17000A7F RID: 2687
			// (get) Token: 0x06002B40 RID: 11072 RVA: 0x00102440 File Offset: 0x00100640
			public override int MaxSize
			{
				get
				{
					return this.allocatedSize;
				}
			}

			// Token: 0x17000A80 RID: 2688
			// (get) Token: 0x06002B41 RID: 11073 RVA: 0x00102455 File Offset: 0x00100655
			// (set) Token: 0x06002B42 RID: 11074 RVA: 0x0010245D File Offset: 0x0010065D
			public string Description { get; protected set; }

			// Token: 0x06002B43 RID: 11075 RVA: 0x00102466 File Offset: 0x00100666
			public GATFixedData(GATDataAllocator manager, string description)
				: base(manager)
			{
				this.Description = description;
			}

			// Token: 0x06002B44 RID: 11076 RVA: 0x00004B87 File Offset: 0x00002D87
			protected override void Discard()
			{
			}
		}

		// Token: 0x0200042B RID: 1067
		[Serializable]
		public class InitializationSettings
		{
			// Token: 0x04001D43 RID: 7491
			public float preAllocatedAudioDuration = 100f;

			// Token: 0x04001D44 RID: 7492
			public int maxConcurrentSamples = 50;

			// Token: 0x04001D45 RID: 7493
			public int binWidth = 16384;

			// Token: 0x04001D46 RID: 7494
			public int nbOfBins = 20;
		}
	}
}

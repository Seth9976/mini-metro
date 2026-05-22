using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace NVorbis.Ogg
{
	// Token: 0x020004BC RID: 1212
	[DebuggerTypeProxy(typeof(PacketReader.DebugView))]
	internal class PacketReader : IPacketProvider, IDisposable
	{
		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06002FDD RID: 12253 RVA: 0x00112820 File Offset: 0x00110A20
		// (remove) Token: 0x06002FDE RID: 12254 RVA: 0x00112858 File Offset: 0x00110A58
		public event EventHandler<ParameterChangeEventArgs> ParameterChange;

		// Token: 0x06002FDF RID: 12255 RVA: 0x0011288D File Offset: 0x00110A8D
		internal PacketReader(ContainerReader container, int streamSerial)
		{
			this._container = container;
			this._streamSerial = streamSerial;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x001128B0 File Offset: 0x00110AB0
		public void Dispose()
		{
			this._eosFound = true;
			this._container.DisposePacketReader(this);
			this._container = null;
			this._current = null;
			if (this._first != null)
			{
				Packet packet = this._first;
				this._first = null;
				while (packet.Next != null)
				{
					Packet next = packet.Next;
					packet.Next = null;
					packet = next;
					packet.Prev = null;
				}
			}
			this._last = null;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x00112920 File Offset: 0x00110B20
		internal void AddPacket(Packet packet)
		{
			object packetLock = this._packetLock;
			lock (packetLock)
			{
				if (!this._eosFound)
				{
					if (packet.IsResync)
					{
						packet.IsContinuation = false;
						if (this._last != null)
						{
							this._last.IsContinued = false;
						}
					}
					if (packet.IsContinuation)
					{
						if (this._last == null)
						{
							throw new InvalidDataException();
						}
						if (!this._last.IsContinued)
						{
							throw new InvalidDataException();
						}
						this._last.MergeWith(packet);
						this._last.IsContinued = packet.IsContinued;
					}
					else
					{
						if (packet == null)
						{
							throw new ArgumentException("Wrong packet datatype", "packet");
						}
						if (this._first == null)
						{
							this._first = packet;
							this._last = packet;
						}
						else
						{
							(packet.Prev = this._last).Next = packet;
							this._last = packet;
						}
					}
					if (packet.IsEndOfStream)
					{
						this.SetEndOfStream();
					}
				}
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x00112A30 File Offset: 0x00110C30
		internal bool HasEndOfStream
		{
			get
			{
				return this._eosFound;
			}
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x00112A38 File Offset: 0x00110C38
		internal void SetEndOfStream()
		{
			object packetLock = this._packetLock;
			lock (packetLock)
			{
				this._eosFound = true;
				if (this._last.IsContinued)
				{
					this._last = this._last.Prev;
					this._last.Next.Prev = null;
					this._last.Next = null;
				}
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00112AB4 File Offset: 0x00110CB4
		public int StreamSerial
		{
			get
			{
				return this._streamSerial;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x00112ABC File Offset: 0x00110CBC
		// (set) Token: 0x06002FE6 RID: 12262 RVA: 0x00112AC4 File Offset: 0x00110CC4
		public long ContainerBits { get; set; }

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x00112ACD File Offset: 0x00110CCD
		public bool CanSeek
		{
			get
			{
				return this._container.CanSeek;
			}
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x00112ADC File Offset: 0x00110CDC
		public DataPacket GetNextPacket()
		{
			return this._current = this.PeekNextPacketInternal();
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x00112AF8 File Offset: 0x00110CF8
		public DataPacket PeekNextPacket()
		{
			return this.PeekNextPacketInternal();
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x00112B00 File Offset: 0x00110D00
		private Packet PeekNextPacketInternal()
		{
			Packet packet;
			if (this._current == null)
			{
				packet = this._first;
			}
			else
			{
				for (;;)
				{
					object packetLock = this._packetLock;
					lock (packetLock)
					{
						packet = this._current.Next;
						if ((packet != null && !packet.IsContinued) || this._eosFound)
						{
							break;
						}
					}
					this._container.GatherNextPage(this._streamSerial);
				}
			}
			if (packet != null)
			{
				if (packet.IsContinued)
				{
					throw new InvalidDataException("Packet is incomplete!");
				}
				packet.Reset();
			}
			return packet;
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x00112B9C File Offset: 0x00110D9C
		internal void ReadAllPages()
		{
			if (!this.CanSeek)
			{
				throw new InvalidOperationException();
			}
			while (!this._eosFound)
			{
				this._container.GatherNextPage(this._streamSerial);
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x00112BC5 File Offset: 0x00110DC5
		internal DataPacket GetLastPacket()
		{
			this.ReadAllPages();
			return this._last;
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x00112BD4 File Offset: 0x00110DD4
		public int GetTotalPageCount()
		{
			this.ReadAllPages();
			int num = 0;
			int num2 = 0;
			for (Packet packet = this._first; packet != null; packet = packet.Next)
			{
				if (packet.PageSequenceNumber != num2)
				{
					num++;
					num2 = packet.PageSequenceNumber;
				}
			}
			return num;
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x00112C14 File Offset: 0x00110E14
		public DataPacket GetPacket(int packetIndex)
		{
			if (!this.CanSeek)
			{
				throw new InvalidOperationException();
			}
			if (packetIndex < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._first == null)
			{
				throw new InvalidOperationException("Packet reader has no packets!");
			}
			Packet packet = this._first;
			while (--packetIndex >= 0)
			{
				while (packet.Next == null)
				{
					if (this._eosFound)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					this._container.GatherNextPage(this._streamSerial);
				}
				packet = packet.Next;
			}
			packet.Reset();
			return packet;
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00112CA0 File Offset: 0x00110EA0
		private Packet GetLastPacketInPage(Packet packet)
		{
			if (packet != null)
			{
				int pageSequenceNumber = packet.PageSequenceNumber;
				while (packet.Next != null)
				{
					if (packet.Next.PageSequenceNumber != pageSequenceNumber)
					{
						break;
					}
					packet = packet.Next;
				}
				while (packet != null && packet.IsContinued)
				{
					if (this._eosFound)
					{
						packet = null;
					}
					else
					{
						this._container.GatherNextPage(this._streamSerial);
						if (this._eosFound)
						{
							packet = null;
						}
					}
				}
			}
			return packet;
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x00112D10 File Offset: 0x00110F10
		private Packet FindPacketInPage(Packet pagePacket, long targetGranulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback)
		{
			Packet lastPacketInPage = this.GetLastPacketInPage(pagePacket);
			if (lastPacketInPage == null)
			{
				return null;
			}
			Packet packet = lastPacketInPage;
			for (;;)
			{
				if (packet.GranuleCount == null)
				{
					if (packet == lastPacketInPage)
					{
						packet.GranulePosition = packet.PageGranulePosition;
					}
					else
					{
						packet.GranulePosition = packet.Next.GranulePosition - (long)packet.Next.GranuleCount.Value;
					}
					if (packet == this._last && this._eosFound && packet.Prev.PageSequenceNumber < packet.PageSequenceNumber)
					{
						packet.GranuleCount = new int?((int)(packet.GranulePosition - packet.Prev.PageGranulePosition));
					}
					else if (packet.Prev != null)
					{
						packet.Prev.Reset();
						packet.Reset();
						packet.GranuleCount = new int?(packetGranuleCountCallback(packet, packet.Prev));
					}
					else
					{
						long granulePosition = packet.GranulePosition;
						long num = packet.Next.GranulePosition;
						int? num2 = packet.Next.GranuleCount;
						long? num3 = num - ((num2 != null) ? new long?((long)num2.GetValueOrDefault()) : null);
						if ((granulePosition > num3.GetValueOrDefault()) & (num3 != null))
						{
							break;
						}
						packet.GranuleCount = new int?((int)packet.GranulePosition);
					}
				}
				if (targetGranulePos <= packet.GranulePosition)
				{
					long num = packet.GranulePosition;
					int? num2 = packet.GranuleCount;
					long? num3 = num - ((num2 != null) ? new long?((long)num2.GetValueOrDefault()) : null);
					if ((targetGranulePos > num3.GetValueOrDefault()) & (num3 != null))
					{
						goto Block_14;
					}
				}
				packet = packet.Prev;
				if (packet == null || packet.PageSequenceNumber != lastPacketInPage.PageSequenceNumber)
				{
					goto IL_0242;
				}
			}
			throw new InvalidOperationException("First data packet size mismatch");
			Block_14:
			if (packet.Prev != null && packet.Prev.GranuleCount == null)
			{
				packet.Prev.GranulePosition = packet.GranulePosition - (long)packet.GranuleCount.Value;
			}
			return packet;
			IL_0242:
			if (packet != null && packet.PageGranulePosition < targetGranulePos)
			{
				packet.GranulePosition = packet.PageGranulePosition;
				return packet.Next;
			}
			return null;
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x00112F80 File Offset: 0x00111180
		public DataPacket FindPacket(long granulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback)
		{
			if (granulePos < 0L)
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			Packet packet = this._current ?? this._first;
			Packet packet2;
			if (granulePos > packet.PageGranulePosition)
			{
				while (granulePos > packet.PageGranulePosition)
				{
					if ((packet.Next == null || packet.IsContinued) && !this._eosFound)
					{
						this._container.GatherNextPage(this._streamSerial);
						if (this._eosFound)
						{
							packet = null;
							break;
						}
					}
					packet = packet.Next;
				}
				packet2 = this.FindPacketInPage(packet, granulePos, packetGranuleCountCallback);
			}
			else
			{
				while (packet.Prev != null && (granulePos < packet.Prev.PageGranulePosition || packet.Prev.PageGranulePosition == -1L))
				{
					packet = packet.Prev;
				}
				packet2 = this.FindPacketInPage(packet, granulePos, packetGranuleCountCallback);
			}
			return packet2;
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x00113044 File Offset: 0x00111244
		public void SeekToPacket(DataPacket packet, int preRoll)
		{
			if (preRoll < 0)
			{
				throw new ArgumentOutOfRangeException("preRoll");
			}
			if (packet == null)
			{
				throw new ArgumentNullException("granulePos");
			}
			Packet packet2 = packet as Packet;
			if (packet2 == null)
			{
				throw new ArgumentException("Incorrect packet type!", "packet");
			}
			while (--preRoll >= 0)
			{
				packet2 = packet2.Prev;
				if (packet2 == null)
				{
					throw new ArgumentOutOfRangeException("preRoll");
				}
			}
			this._current = packet2.Prev;
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x001130B2 File Offset: 0x001112B2
		public long GetGranuleCount()
		{
			return this.GetLastPacket().PageGranulePosition;
		}

		// Token: 0x04001FC2 RID: 8130
		private ContainerReader _container;

		// Token: 0x04001FC3 RID: 8131
		private int _streamSerial;

		// Token: 0x04001FC4 RID: 8132
		private bool _eosFound;

		// Token: 0x04001FC5 RID: 8133
		private Packet _first;

		// Token: 0x04001FC6 RID: 8134
		private Packet _current;

		// Token: 0x04001FC7 RID: 8135
		private Packet _last;

		// Token: 0x04001FC8 RID: 8136
		private object _packetLock = new object();

		// Token: 0x020004BD RID: 1213
		private class DebugView
		{
			// Token: 0x06002FF4 RID: 12276 RVA: 0x001130BF File Offset: 0x001112BF
			public DebugView(PacketReader reader)
			{
				if (reader == null)
				{
					throw new ArgumentNullException("reader");
				}
				this._reader = reader;
			}

			// Token: 0x17000BBE RID: 3006
			// (get) Token: 0x06002FF5 RID: 12277 RVA: 0x001130E8 File Offset: 0x001112E8
			public ContainerReader Container
			{
				get
				{
					return this._reader._container;
				}
			}

			// Token: 0x17000BBF RID: 3007
			// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x001130F5 File Offset: 0x001112F5
			public int StreamSerial
			{
				get
				{
					return this._reader._streamSerial;
				}
			}

			// Token: 0x17000BC0 RID: 3008
			// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x00113102 File Offset: 0x00111302
			public bool EndOfStreamFound
			{
				get
				{
					return this._reader._eosFound;
				}
			}

			// Token: 0x17000BC1 RID: 3009
			// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x0011310F File Offset: 0x0011130F
			public int CurrentPacketIndex
			{
				get
				{
					if (this._reader._current == null)
					{
						return -1;
					}
					return Array.IndexOf<Packet>(this.Packets, this._reader._current);
				}
			}

			// Token: 0x17000BC2 RID: 3010
			// (get) Token: 0x06002FF9 RID: 12281 RVA: 0x00113138 File Offset: 0x00111338
			public Packet[] Packets
			{
				get
				{
					if (this._reader._last == this._last && this._reader._first == this._first)
					{
						return this._packetList;
					}
					this._last = this._reader._last;
					this._first = this._reader._first;
					List<Packet> list = new List<Packet>();
					for (Packet packet = this._first; packet != null; packet = packet.Next)
					{
						list.Add(packet);
					}
					this._packetList = list.ToArray();
					return this._packetList;
				}
			}

			// Token: 0x04001FCA RID: 8138
			private PacketReader _reader;

			// Token: 0x04001FCB RID: 8139
			private Packet _last;

			// Token: 0x04001FCC RID: 8140
			private Packet _first;

			// Token: 0x04001FCD RID: 8141
			private Packet[] _packetList = new Packet[0];
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NVorbis.Ogg
{
	// Token: 0x020004B8 RID: 1208
	public class ContainerReader : IContainerReader, IDisposable
	{
		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x00111BE6 File Offset: 0x0010FDE6
		public int[] StreamSerials
		{
			get
			{
				return this._packetReaders.Keys.ToArray<int>();
			}
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002FA6 RID: 12198 RVA: 0x00111BF8 File Offset: 0x0010FDF8
		// (remove) Token: 0x06002FA7 RID: 12199 RVA: 0x00111C30 File Offset: 0x0010FE30
		public event EventHandler<NewStreamEventArgs> NewStream;

		// Token: 0x06002FA8 RID: 12200 RVA: 0x00111C65 File Offset: 0x0010FE65
		public ContainerReader(string path)
			: this(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read), true)
		{
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00111C78 File Offset: 0x0010FE78
		public ContainerReader(Stream stream, bool closeOnDispose)
		{
			this._packetReaders = new Dictionary<int, PacketReader>();
			this._disposedStreamSerials = new List<int>();
			BufferedReadStream bufferedReadStream;
			if ((bufferedReadStream = stream as BufferedReadStream) == null)
			{
				(bufferedReadStream = new BufferedReadStream(stream)).CloseBaseStream = closeOnDispose;
			}
			this._stream = bufferedReadStream;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x00111CDC File Offset: 0x0010FEDC
		public bool Init()
		{
			this._stream.TakeLock();
			bool flag;
			try
			{
				flag = this.GatherNextPage() != -1;
			}
			finally
			{
				this._stream.ReleaseLock();
			}
			return flag;
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x00111D20 File Offset: 0x0010FF20
		public void Dispose()
		{
			foreach (int num in this.StreamSerials)
			{
				this._packetReaders[num].Dispose();
			}
			this._nextPageOffset = 0L;
			this._containerBits = 0L;
			this._wasteBits = 0L;
			this._stream.Dispose();
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x00111D7C File Offset: 0x0010FF7C
		public IPacketProvider GetStream(int streamSerial)
		{
			PacketReader packetReader;
			if (!this._packetReaders.TryGetValue(streamSerial, out packetReader))
			{
				throw new ArgumentOutOfRangeException("streamSerial");
			}
			return packetReader;
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x00111DA8 File Offset: 0x0010FFA8
		public bool FindNextStream()
		{
			if (!this.CanSeek)
			{
				throw new InvalidOperationException();
			}
			int count = this._packetReaders.Count;
			while (this._packetReaders.Count == count)
			{
				this._stream.TakeLock();
				try
				{
					if (this.GatherNextPage() == -1)
					{
						break;
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
			}
			return count > this._packetReaders.Count;
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x00111E24 File Offset: 0x00110024
		public int PagesRead
		{
			get
			{
				return this._pageCount;
			}
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x00111E2C File Offset: 0x0011002C
		public int GetTotalPageCount()
		{
			if (!this.CanSeek)
			{
				throw new InvalidOperationException();
			}
			for (;;)
			{
				this._stream.TakeLock();
				try
				{
					if (this.GatherNextPage() != -1)
					{
						continue;
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
				break;
			}
			return this._pageCount;
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x00111E84 File Offset: 0x00110084
		public bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x00111E91 File Offset: 0x00110091
		public long WasteBits
		{
			get
			{
				return this._wasteBits;
			}
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x00111E9C File Offset: 0x0011009C
		private ContainerReader.PageHeader ReadPageHeader(long position)
		{
			this._stream.Seek(position, SeekOrigin.Begin);
			if (this._stream.Read(this._readBuffer, 0, 27) != 27)
			{
				return null;
			}
			if (this._readBuffer[0] != 79 || this._readBuffer[1] != 103 || this._readBuffer[2] != 103 || this._readBuffer[3] != 83)
			{
				return null;
			}
			if (this._readBuffer[4] != 0)
			{
				return null;
			}
			ContainerReader.PageHeader pageHeader = new ContainerReader.PageHeader();
			pageHeader.Flags = (PageFlags)this._readBuffer[5];
			pageHeader.GranulePosition = BitConverter.ToInt64(this._readBuffer, 6);
			pageHeader.StreamSerial = BitConverter.ToInt32(this._readBuffer, 14);
			pageHeader.SequenceNumber = BitConverter.ToInt32(this._readBuffer, 18);
			uint num = BitConverter.ToUInt32(this._readBuffer, 22);
			this._crc.Reset();
			for (int i = 0; i < 22; i++)
			{
				this._crc.Update((int)this._readBuffer[i]);
			}
			this._crc.Update(0);
			this._crc.Update(0);
			this._crc.Update(0);
			this._crc.Update(0);
			this._crc.Update((int)this._readBuffer[26]);
			int num2 = (int)this._readBuffer[26];
			if (this._stream.Read(this._readBuffer, 0, num2) != num2)
			{
				return null;
			}
			List<int> list = new List<int>(num2);
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < num2; j++)
			{
				byte b = this._readBuffer[j];
				this._crc.Update((int)b);
				if (num4 == list.Count)
				{
					list.Add(0);
				}
				List<int> list2 = list;
				int num5 = num4;
				list2[num5] += (int)b;
				if (b < 255)
				{
					num4++;
					pageHeader.LastPacketContinues = false;
				}
				else
				{
					pageHeader.LastPacketContinues = true;
				}
				num3 += (int)b;
			}
			pageHeader.PacketSizes = list.ToArray();
			pageHeader.DataOffset = position + 27L + (long)num2;
			if (this._stream.Read(this._readBuffer, 0, num3) != num3)
			{
				return null;
			}
			for (int k = 0; k < num3; k++)
			{
				this._crc.Update((int)this._readBuffer[k]);
			}
			if (this._crc.Test(num))
			{
				this._containerBits += (long)(8 * (27 + num2));
				this._pageCount++;
				return pageHeader;
			}
			return null;
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x00112114 File Offset: 0x00110314
		private ContainerReader.PageHeader FindNextPageHeader()
		{
			long num = this._nextPageOffset;
			bool flag = false;
			ContainerReader.PageHeader pageHeader;
			while ((pageHeader = this.ReadPageHeader(num)) == null)
			{
				flag = true;
				this._wasteBits += 8L;
				num = (this._stream.Position = num + 1L);
				int num2 = 0;
				do
				{
					int num3 = this._stream.ReadByte();
					if (num3 == 79)
					{
						if (this._stream.ReadByte() == 103 && this._stream.ReadByte() == 103 && this._stream.ReadByte() == 83)
						{
							goto Block_4;
						}
						this._stream.Seek(-3L, SeekOrigin.Current);
					}
					else if (num3 == -1)
					{
						goto Block_5;
					}
					this._wasteBits += 8L;
				}
				while (++num2 < 65536);
				IL_00AD:
				if (num2 == 65536)
				{
					return null;
				}
				continue;
				Block_4:
				num += (long)num2;
				goto IL_00AD;
				Block_5:
				return null;
			}
			pageHeader.IsResync = flag;
			this._nextPageOffset = pageHeader.DataOffset;
			for (int i = 0; i < pageHeader.PacketSizes.Length; i++)
			{
				this._nextPageOffset += (long)pageHeader.PacketSizes[i];
			}
			return pageHeader;
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x00112228 File Offset: 0x00110428
		private bool AddPage(ContainerReader.PageHeader hdr)
		{
			PacketReader packetReader;
			if (!this._packetReaders.TryGetValue(hdr.StreamSerial, out packetReader))
			{
				packetReader = new PacketReader(this, hdr.StreamSerial);
			}
			packetReader.ContainerBits += this._containerBits;
			this._containerBits = 0L;
			bool flag = false;
			bool flag2 = (hdr.Flags & PageFlags.ContinuesPacket) == PageFlags.ContinuesPacket;
			bool flag3 = false;
			bool flag4 = hdr.IsResync;
			long num = hdr.DataOffset;
			int num2 = hdr.PacketSizes.Length;
			foreach (int num3 in hdr.PacketSizes)
			{
				Packet packet = new Packet(this, num, num3)
				{
					PageGranulePosition = hdr.GranulePosition,
					IsEndOfStream = flag3,
					PageSequenceNumber = hdr.SequenceNumber,
					IsContinued = flag,
					IsContinuation = flag2,
					IsResync = flag4
				};
				packetReader.AddPacket(packet);
				num += (long)num3;
				flag2 = false;
				flag4 = false;
				if (--num2 == 1)
				{
					flag = hdr.LastPacketContinues;
					flag3 = (hdr.Flags & PageFlags.EndOfStream) == PageFlags.EndOfStream;
				}
			}
			if (!this._packetReaders.ContainsKey(hdr.StreamSerial))
			{
				this._packetReaders.Add(hdr.StreamSerial, packetReader);
				return true;
			}
			return false;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x00112360 File Offset: 0x00110560
		private int GatherNextPage()
		{
			ContainerReader.PageHeader pageHeader;
			for (;;)
			{
				pageHeader = this.FindNextPageHeader();
				if (pageHeader == null)
				{
					break;
				}
				if (!this._disposedStreamSerials.Contains(pageHeader.StreamSerial))
				{
					if (!this.AddPage(pageHeader))
					{
						goto IL_0071;
					}
					EventHandler<NewStreamEventArgs> newStream = this.NewStream;
					if (newStream == null)
					{
						goto IL_0071;
					}
					NewStreamEventArgs newStreamEventArgs = new NewStreamEventArgs(this._packetReaders[pageHeader.StreamSerial]);
					newStream(this, newStreamEventArgs);
					if (!newStreamEventArgs.IgnoreStream)
					{
						goto IL_0071;
					}
					this._packetReaders[pageHeader.StreamSerial].Dispose();
				}
			}
			return -1;
			IL_0071:
			return pageHeader.StreamSerial;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x001123E4 File Offset: 0x001105E4
		internal void DisposePacketReader(PacketReader packetReader)
		{
			this._disposedStreamSerials.Add(packetReader.StreamSerial);
			this._packetReaders.Remove(packetReader.StreamSerial);
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x0011240C File Offset: 0x0011060C
		internal int PacketReadByte(long offset)
		{
			this._stream.TakeLock();
			int num;
			try
			{
				this._stream.Position = offset;
				num = this._stream.ReadByte();
			}
			finally
			{
				this._stream.ReleaseLock();
			}
			return num;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x0011245C File Offset: 0x0011065C
		internal void PacketDiscardThrough(long offset)
		{
			this._stream.TakeLock();
			try
			{
				this._stream.DiscardThrough(offset);
			}
			finally
			{
				this._stream.ReleaseLock();
			}
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x001124A0 File Offset: 0x001106A0
		internal void GatherNextPage(int streamSerial)
		{
			if (!this._packetReaders.ContainsKey(streamSerial))
			{
				throw new ArgumentOutOfRangeException("streamSerial");
			}
			int num;
			do
			{
				this._stream.TakeLock();
				try
				{
					if (this._packetReaders[streamSerial].HasEndOfStream)
					{
						break;
					}
					num = this.GatherNextPage();
					if (num == -1)
					{
						using (Dictionary<int, PacketReader>.Enumerator enumerator = this._packetReaders.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<int, PacketReader> keyValuePair = enumerator.Current;
								if (!keyValuePair.Value.HasEndOfStream)
								{
									keyValuePair.Value.SetEndOfStream();
								}
							}
							break;
						}
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
			}
			while (num != streamSerial);
		}

		// Token: 0x04001FA5 RID: 8101
		private Crc _crc = new Crc();

		// Token: 0x04001FA6 RID: 8102
		private BufferedReadStream _stream;

		// Token: 0x04001FA7 RID: 8103
		private Dictionary<int, PacketReader> _packetReaders;

		// Token: 0x04001FA8 RID: 8104
		private List<int> _disposedStreamSerials;

		// Token: 0x04001FA9 RID: 8105
		private long _nextPageOffset;

		// Token: 0x04001FAA RID: 8106
		private int _pageCount;

		// Token: 0x04001FAB RID: 8107
		private byte[] _readBuffer = new byte[65025];

		// Token: 0x04001FAC RID: 8108
		private long _containerBits;

		// Token: 0x04001FAD RID: 8109
		private long _wasteBits;

		// Token: 0x020004B9 RID: 1209
		private class PageHeader
		{
			// Token: 0x17000BAE RID: 2990
			// (get) Token: 0x06002FBA RID: 12218 RVA: 0x0011256C File Offset: 0x0011076C
			// (set) Token: 0x06002FBB RID: 12219 RVA: 0x00112574 File Offset: 0x00110774
			public int StreamSerial { get; set; }

			// Token: 0x17000BAF RID: 2991
			// (get) Token: 0x06002FBC RID: 12220 RVA: 0x0011257D File Offset: 0x0011077D
			// (set) Token: 0x06002FBD RID: 12221 RVA: 0x00112585 File Offset: 0x00110785
			public PageFlags Flags { get; set; }

			// Token: 0x17000BB0 RID: 2992
			// (get) Token: 0x06002FBE RID: 12222 RVA: 0x0011258E File Offset: 0x0011078E
			// (set) Token: 0x06002FBF RID: 12223 RVA: 0x00112596 File Offset: 0x00110796
			public long GranulePosition { get; set; }

			// Token: 0x17000BB1 RID: 2993
			// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x0011259F File Offset: 0x0011079F
			// (set) Token: 0x06002FC1 RID: 12225 RVA: 0x001125A7 File Offset: 0x001107A7
			public int SequenceNumber { get; set; }

			// Token: 0x17000BB2 RID: 2994
			// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x001125B0 File Offset: 0x001107B0
			// (set) Token: 0x06002FC3 RID: 12227 RVA: 0x001125B8 File Offset: 0x001107B8
			public long DataOffset { get; set; }

			// Token: 0x17000BB3 RID: 2995
			// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x001125C1 File Offset: 0x001107C1
			// (set) Token: 0x06002FC5 RID: 12229 RVA: 0x001125C9 File Offset: 0x001107C9
			public int[] PacketSizes { get; set; }

			// Token: 0x17000BB4 RID: 2996
			// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x001125D2 File Offset: 0x001107D2
			// (set) Token: 0x06002FC7 RID: 12231 RVA: 0x001125DA File Offset: 0x001107DA
			public bool LastPacketContinues { get; set; }

			// Token: 0x17000BB5 RID: 2997
			// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x001125E3 File Offset: 0x001107E3
			// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x001125EB File Offset: 0x001107EB
			public bool IsResync { get; set; }
		}
	}
}

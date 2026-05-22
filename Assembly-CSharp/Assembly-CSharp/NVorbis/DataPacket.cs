using System;
using System.Collections.Generic;

namespace NVorbis
{
	// Token: 0x02000492 RID: 1170
	public abstract class DataPacket
	{
		// Token: 0x06002E90 RID: 11920 RVA: 0x0010B3EF File Offset: 0x001095EF
		protected bool GetFlag(DataPacket.PacketFlags flag)
		{
			return (this._packetFlags & flag) == flag;
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x0010B3FC File Offset: 0x001095FC
		protected void SetFlag(DataPacket.PacketFlags flag, bool value)
		{
			if (value)
			{
				this._packetFlags |= flag;
				return;
			}
			this._packetFlags &= ~flag;
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x0010B420 File Offset: 0x00109620
		protected DataPacket(int length)
		{
			this.Length = length;
		}

		// Token: 0x06002E93 RID: 11923
		protected abstract int ReadNextByte();

		// Token: 0x06002E94 RID: 11924 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void Done()
		{
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x0010B430 File Offset: 0x00109630
		public ulong TryPeekBits(int count, out int bitsRead)
		{
			if (count < 0 || count > 64)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0)
			{
				bitsRead = 0;
				return 0UL;
			}
			ulong num2;
			while (this._bitCount < count)
			{
				int num = this.ReadNextByte();
				if (num == -1)
				{
					bitsRead = this._bitCount;
					num2 = this._bitBucket;
					this._bitBucket = 0UL;
					this._bitCount = 0;
					this.IsShort = true;
					return num2;
				}
				this._bitBucket = (ulong)(((long)(num & 255) << this._bitCount) | (long)this._bitBucket);
				this._bitCount += 8;
				if (this._bitCount > 64)
				{
					this._overflowBits = (byte)(num >> 72 - this._bitCount);
				}
			}
			num2 = this._bitBucket;
			if (count < 64)
			{
				num2 &= (1UL << count) - 1UL;
			}
			bitsRead = count;
			return num2;
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x0010B508 File Offset: 0x00109708
		public void SkipBits(int count)
		{
			if (count != 0)
			{
				if (this._bitCount > count)
				{
					if (count > 63)
					{
						this._bitBucket = 0UL;
					}
					else
					{
						this._bitBucket >>= count;
					}
					if (this._bitCount > 64)
					{
						int num = this._bitCount - 64;
						this._bitBucket |= (ulong)this._overflowBits << this._bitCount - count - num;
						if (num > count)
						{
							this._overflowBits = (byte)(this._overflowBits >> count);
						}
					}
					this._bitCount -= count;
					this._readBits += count;
					return;
				}
				if (this._bitCount == count)
				{
					this._bitBucket = 0UL;
					this._bitCount = 0;
					this._readBits += count;
					return;
				}
				count -= this._bitCount;
				this._readBits += this._bitCount;
				this._bitCount = 0;
				this._bitBucket = 0UL;
				while (count > 8)
				{
					if (this.ReadNextByte() == -1)
					{
						count = 0;
						this.IsShort = true;
						break;
					}
					count -= 8;
					this._readBits += 8;
				}
				if (count > 0)
				{
					int num2 = this.ReadNextByte();
					if (num2 == -1)
					{
						this.IsShort = true;
						return;
					}
					this._bitBucket = (ulong)((long)(num2 >> count));
					this._bitCount = 8 - count;
					this._readBits += count;
				}
			}
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x0010B66C File Offset: 0x0010986C
		protected void ResetBitReader()
		{
			this._bitBucket = 0UL;
			this._bitCount = 0;
			this._readBits = 0;
			this.IsShort = false;
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x0010B68B File Offset: 0x0010988B
		// (set) Token: 0x06002E99 RID: 11929 RVA: 0x0010B694 File Offset: 0x00109894
		public bool IsResync
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsResync);
			}
			internal set
			{
				this.SetFlag(DataPacket.PacketFlags.IsResync, value);
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x0010B69E File Offset: 0x0010989E
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x0010B6A6 File Offset: 0x001098A6
		public long GranulePosition
		{
			get
			{
				return this._granulePosition;
			}
			set
			{
				this._granulePosition = value;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002E9C RID: 11932 RVA: 0x0010B6AF File Offset: 0x001098AF
		// (set) Token: 0x06002E9D RID: 11933 RVA: 0x0010B6B7 File Offset: 0x001098B7
		public long PageGranulePosition
		{
			get
			{
				return this._pageGranulePosition;
			}
			internal set
			{
				this._pageGranulePosition = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002E9E RID: 11934 RVA: 0x0010B6C0 File Offset: 0x001098C0
		// (set) Token: 0x06002E9F RID: 11935 RVA: 0x0010B6C8 File Offset: 0x001098C8
		public int Length
		{
			get
			{
				return this._length;
			}
			protected set
			{
				this._length = value;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x0010B6D1 File Offset: 0x001098D1
		// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x0010B6DA File Offset: 0x001098DA
		public bool IsEndOfStream
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsEndOfStream);
			}
			internal set
			{
				this.SetFlag(DataPacket.PacketFlags.IsEndOfStream, value);
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x0010B6E4 File Offset: 0x001098E4
		public long BitsRead
		{
			get
			{
				return (long)this._readBits;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x0010B6F0 File Offset: 0x001098F0
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x0010B71B File Offset: 0x0010991B
		public int? GranuleCount
		{
			get
			{
				if (this.GetFlag(DataPacket.PacketFlags.HasGranuleCount))
				{
					return new int?(this._granuleCount);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this._granuleCount = value.Value;
					this.SetFlag(DataPacket.PacketFlags.HasGranuleCount, true);
					return;
				}
				this.SetFlag(DataPacket.PacketFlags.HasGranuleCount, false);
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x0010B744 File Offset: 0x00109944
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x0010B74C File Offset: 0x0010994C
		internal int PageSequenceNumber
		{
			get
			{
				return this._pageSequenceNumber;
			}
			set
			{
				this._pageSequenceNumber = value;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x0010B755 File Offset: 0x00109955
		// (set) Token: 0x06002EA8 RID: 11944 RVA: 0x0010B75E File Offset: 0x0010995E
		internal bool IsShort
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsShort);
			}
			private set
			{
				this.SetFlag(DataPacket.PacketFlags.IsShort, value);
			}
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x0010B768 File Offset: 0x00109968
		public ulong ReadBits(int count)
		{
			if (count == 0)
			{
				return 0UL;
			}
			int num2;
			ulong num = this.TryPeekBits(count, out num2);
			this.SkipBits(count);
			return num;
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x0010B78C File Offset: 0x0010998C
		public byte PeekByte()
		{
			int num;
			return (byte)this.TryPeekBits(8, out num);
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x0010B7A3 File Offset: 0x001099A3
		public byte ReadByte()
		{
			return (byte)this.ReadBits(8);
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x0010B7B0 File Offset: 0x001099B0
		public byte[] ReadBytes(int count)
		{
			List<byte> list = new List<byte>(count);
			while (list.Count < count)
			{
				list.Add(this.ReadByte());
			}
			return list.ToArray();
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x0010B7E4 File Offset: 0x001099E4
		public int Read(byte[] buffer, int index, int count)
		{
			if (index < 0 || index + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			for (int i = 0; i < count; i++)
			{
				int num;
				byte b = (byte)this.TryPeekBits(8, out num);
				if (num == 0)
				{
					return i;
				}
				buffer[index++] = b;
				this.SkipBits(8);
			}
			return count;
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x0010B835 File Offset: 0x00109A35
		public bool ReadBit()
		{
			return this.ReadBits(1) == 1UL;
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x0010B842 File Offset: 0x00109A42
		public short ReadInt16()
		{
			return (short)this.ReadBits(16);
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x0010B84D File Offset: 0x00109A4D
		public int ReadInt32()
		{
			return (int)this.ReadBits(32);
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x0010B858 File Offset: 0x00109A58
		public long ReadInt64()
		{
			return (long)this.ReadBits(64);
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x0010B862 File Offset: 0x00109A62
		public ushort ReadUInt16()
		{
			return (ushort)this.ReadBits(16);
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x0010B86D File Offset: 0x00109A6D
		public uint ReadUInt32()
		{
			return (uint)this.ReadBits(32);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x0010B858 File Offset: 0x00109A58
		public ulong ReadUInt64()
		{
			return this.ReadBits(64);
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x0010B878 File Offset: 0x00109A78
		public void SkipBytes(int count)
		{
			this.SkipBits(count * 8);
		}

		// Token: 0x04001ED5 RID: 7893
		private ulong _bitBucket;

		// Token: 0x04001ED6 RID: 7894
		private int _bitCount;

		// Token: 0x04001ED7 RID: 7895
		private int _readBits;

		// Token: 0x04001ED8 RID: 7896
		private byte _overflowBits;

		// Token: 0x04001ED9 RID: 7897
		private DataPacket.PacketFlags _packetFlags;

		// Token: 0x04001EDA RID: 7898
		private long _granulePosition;

		// Token: 0x04001EDB RID: 7899
		private long _pageGranulePosition;

		// Token: 0x04001EDC RID: 7900
		private int _length;

		// Token: 0x04001EDD RID: 7901
		private int _granuleCount;

		// Token: 0x04001EDE RID: 7902
		private int _pageSequenceNumber;

		// Token: 0x02000493 RID: 1171
		[Flags]
		protected enum PacketFlags : byte
		{
			// Token: 0x04001EE0 RID: 7904
			IsResync = 1,
			// Token: 0x04001EE1 RID: 7905
			IsEndOfStream = 2,
			// Token: 0x04001EE2 RID: 7906
			IsShort = 4,
			// Token: 0x04001EE3 RID: 7907
			HasGranuleCount = 8,
			// Token: 0x04001EE4 RID: 7908
			User1 = 16,
			// Token: 0x04001EE5 RID: 7909
			User2 = 32,
			// Token: 0x04001EE6 RID: 7910
			User3 = 64,
			// Token: 0x04001EE7 RID: 7911
			User4 = 128
		}
	}
}

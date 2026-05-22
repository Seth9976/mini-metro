using System;

namespace NVorbis.Ogg
{
	// Token: 0x020004BB RID: 1211
	internal class Packet : DataPacket
	{
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x00112695 File Offset: 0x00110895
		// (set) Token: 0x06002FD1 RID: 12241 RVA: 0x0011269D File Offset: 0x0011089D
		internal Packet Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x001126A6 File Offset: 0x001108A6
		// (set) Token: 0x06002FD3 RID: 12243 RVA: 0x001126AE File Offset: 0x001108AE
		internal Packet Prev
		{
			get
			{
				return this._prev;
			}
			set
			{
				this._prev = value;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x001126B7 File Offset: 0x001108B7
		// (set) Token: 0x06002FD5 RID: 12245 RVA: 0x001126C1 File Offset: 0x001108C1
		internal bool IsContinued
		{
			get
			{
				return base.GetFlag(DataPacket.PacketFlags.User1);
			}
			set
			{
				base.SetFlag(DataPacket.PacketFlags.User1, value);
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x001126CC File Offset: 0x001108CC
		// (set) Token: 0x06002FD7 RID: 12247 RVA: 0x001126D6 File Offset: 0x001108D6
		internal bool IsContinuation
		{
			get
			{
				return base.GetFlag(DataPacket.PacketFlags.User2);
			}
			set
			{
				base.SetFlag(DataPacket.PacketFlags.User2, value);
			}
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x001126E1 File Offset: 0x001108E1
		internal Packet(ContainerReader containerReader, long streamOffset, int length)
			: base(length)
		{
			this._containerReader = containerReader;
			this._offset = streamOffset;
			this._length = length;
			this._curOfs = 0;
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x00112708 File Offset: 0x00110908
		internal void MergeWith(DataPacket continuation)
		{
			Packet packet = continuation as Packet;
			if (packet == null)
			{
				throw new ArgumentException("Incorrect packet type!");
			}
			base.Length += continuation.Length;
			if (this._mergedPacket == null)
			{
				this._mergedPacket = packet;
			}
			else
			{
				this._mergedPacket.MergeWith(continuation);
			}
			base.PageGranulePosition = continuation.PageGranulePosition;
			base.PageSequenceNumber = continuation.PageSequenceNumber;
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x00112772 File Offset: 0x00110972
		internal void Reset()
		{
			this._curOfs = 0;
			base.ResetBitReader();
			if (this._mergedPacket != null)
			{
				this._mergedPacket.Reset();
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x00112794 File Offset: 0x00110994
		protected override int ReadNextByte()
		{
			if (this._curOfs != this._length)
			{
				int num = this._containerReader.PacketReadByte(this._offset + (long)this._curOfs);
				if (num != -1)
				{
					this._curOfs++;
				}
				return num;
			}
			if (this._mergedPacket == null)
			{
				return -1;
			}
			return this._mergedPacket.ReadNextByte();
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x001127F0 File Offset: 0x001109F0
		public override void Done()
		{
			if (this._mergedPacket != null)
			{
				this._mergedPacket.Done();
				return;
			}
			this._containerReader.PacketDiscardThrough(this._offset + (long)this._length);
		}

		// Token: 0x04001FBA RID: 8122
		private long _offset;

		// Token: 0x04001FBB RID: 8123
		private int _length;

		// Token: 0x04001FBC RID: 8124
		private int _curOfs;

		// Token: 0x04001FBD RID: 8125
		private Packet _mergedPacket;

		// Token: 0x04001FBE RID: 8126
		private Packet _next;

		// Token: 0x04001FBF RID: 8127
		private Packet _prev;

		// Token: 0x04001FC0 RID: 8128
		private ContainerReader _containerReader;
	}
}

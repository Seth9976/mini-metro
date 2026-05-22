using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace NVorbis
{
	// Token: 0x020004B5 RID: 1205
	internal class VorbisStreamDecoder : IVorbisStreamStatus, IDisposable
	{
		// Token: 0x06002F7B RID: 12155 RVA: 0x001105BC File Offset: 0x0010E7BC
		internal VorbisStreamDecoder(IPacketProvider packetProvider)
		{
			this._packetProvider = packetProvider;
			this._packetProvider.ParameterChange += this.SetParametersChanging;
			this._pagesSeen = new List<int>();
			this._lastPageSeen = -1;
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x00110618 File Offset: 0x0010E818
		internal bool TryInit()
		{
			if (!this.ProcessStreamHeader(this._packetProvider.PeekNextPacket()))
			{
				return false;
			}
			this._packetProvider.GetNextPacket().Done();
			DataPacket dataPacket = this._packetProvider.GetNextPacket();
			if (!this.LoadComments(dataPacket))
			{
				throw new InvalidDataException("Comment header was not readable!");
			}
			dataPacket.Done();
			dataPacket = this._packetProvider.GetNextPacket();
			if (!this.LoadBooks(dataPacket))
			{
				throw new InvalidDataException("Book header was not readable!");
			}
			dataPacket.Done();
			this.InitDecoder();
			return true;
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x0011069D File Offset: 0x0010E89D
		private void SetParametersChanging(object sender, ParameterChangeEventArgs e)
		{
			this._parameterChangePacket = e.FirstPacket;
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x001106AB File Offset: 0x0010E8AB
		public void Dispose()
		{
			if (this._packetProvider != null)
			{
				IPacketProvider packetProvider = this._packetProvider;
				this._packetProvider = null;
				packetProvider.ParameterChange -= this.SetParametersChanging;
				packetProvider.Dispose();
			}
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x001106DC File Offset: 0x0010E8DC
		private void ProcessParameterChange(DataPacket packet)
		{
			this._parameterChangePacket = null;
			bool flag = false;
			bool flag2 = false;
			if (this.ProcessStreamHeader(packet))
			{
				packet.Done();
				flag = true;
				flag2 = true;
				packet = this._packetProvider.PeekNextPacket();
				if (packet == null)
				{
					throw new InvalidDataException("Couldn't get next packet!");
				}
			}
			if (this.LoadComments(packet))
			{
				if (flag)
				{
					this._packetProvider.GetNextPacket().Done();
				}
				else
				{
					packet.Done();
				}
				flag = true;
				packet = this._packetProvider.PeekNextPacket();
				if (packet == null)
				{
					throw new InvalidDataException("Couldn't get next packet!");
				}
			}
			if (this.LoadBooks(packet))
			{
				if (flag)
				{
					this._packetProvider.GetNextPacket().Done();
				}
				else
				{
					packet.Done();
				}
			}
			this.ResetDecoder(flag2);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x00110790 File Offset: 0x0010E990
		private bool ProcessStreamHeader(DataPacket packet)
		{
			if (!packet.ReadBytes(7).SequenceEqual(new byte[] { 1, 118, 111, 114, 98, 105, 115 }))
			{
				this._glueBits += (long)(packet.Length * 8);
				return false;
			}
			if (!this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber))
			{
				this._pagesSeen.Add(this._lastPageSeen);
			}
			this._glueBits += 56L;
			long bitsRead = packet.BitsRead;
			if (packet.ReadInt32() != 0)
			{
				throw new InvalidDataException("Only Vorbis stream version 0 is supported.");
			}
			this._channels = (int)packet.ReadByte();
			this._sampleRate = packet.ReadInt32();
			this._upperBitrate = packet.ReadInt32();
			this._nominalBitrate = packet.ReadInt32();
			this._lowerBitrate = packet.ReadInt32();
			this.Block0Size = 1 << (int)packet.ReadBits(4);
			this.Block1Size = 1 << (int)packet.ReadBits(4);
			if (this._nominalBitrate == 0 && this._upperBitrate > 0 && this._lowerBitrate > 0)
			{
				this._nominalBitrate = (this._upperBitrate + this._lowerBitrate) / 2;
			}
			this._metaBits += packet.BitsRead - bitsRead + 8L;
			this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
			return true;
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x001108F4 File Offset: 0x0010EAF4
		private bool LoadComments(DataPacket packet)
		{
			if (!packet.ReadBytes(7).SequenceEqual(new byte[] { 3, 118, 111, 114, 98, 105, 115 }))
			{
				return false;
			}
			if (!this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber))
			{
				this._pagesSeen.Add(this._lastPageSeen);
			}
			this._glueBits += 56L;
			this._vendor = Encoding.UTF8.GetString(packet.ReadBytes(packet.ReadInt32()));
			this._comments = new string[packet.ReadInt32()];
			for (int i = 0; i < this._comments.Length; i++)
			{
				this._comments[i] = Encoding.UTF8.GetString(packet.ReadBytes(packet.ReadInt32()));
			}
			this._metaBits += packet.BitsRead - 56L;
			this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
			return true;
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x001109F4 File Offset: 0x0010EBF4
		private bool LoadBooks(DataPacket packet)
		{
			if (!packet.ReadBytes(7).SequenceEqual(new byte[] { 5, 118, 111, 114, 98, 105, 115 }))
			{
				return false;
			}
			if (!this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber))
			{
				this._pagesSeen.Add(this._lastPageSeen);
			}
			long num = packet.BitsRead;
			this._glueBits += packet.BitsRead;
			this.Books = new VorbisCodebook[(int)(packet.ReadByte() + 1)];
			for (int i = 0; i < this.Books.Length; i++)
			{
				this.Books[i] = VorbisCodebook.Init(this, packet, i);
			}
			this._bookBits += packet.BitsRead - num;
			num = packet.BitsRead;
			this.Times = new VorbisTime[(int)packet.ReadBits(6) + 1];
			for (int j = 0; j < this.Times.Length; j++)
			{
				this.Times[j] = VorbisTime.Init(this, packet);
			}
			this._timeHdrBits += packet.BitsRead - num;
			num = packet.BitsRead;
			this.Floors = new VorbisFloor[(int)packet.ReadBits(6) + 1];
			for (int k = 0; k < this.Floors.Length; k++)
			{
				this.Floors[k] = VorbisFloor.Init(this, packet);
			}
			this._floorHdrBits += packet.BitsRead - num;
			num = packet.BitsRead;
			this.Residues = new VorbisResidue[(int)packet.ReadBits(6) + 1];
			for (int l = 0; l < this.Residues.Length; l++)
			{
				this.Residues[l] = VorbisResidue.Init(this, packet);
			}
			this._resHdrBits += packet.BitsRead - num;
			num = packet.BitsRead;
			this.Maps = new VorbisMapping[(int)packet.ReadBits(6) + 1];
			for (int m = 0; m < this.Maps.Length; m++)
			{
				this.Maps[m] = VorbisMapping.Init(this, packet);
			}
			this._mapHdrBits += packet.BitsRead - num;
			num = packet.BitsRead;
			this.Modes = new VorbisMode[(int)packet.ReadBits(6) + 1];
			for (int n = 0; n < this.Modes.Length; n++)
			{
				this.Modes[n] = VorbisMode.Init(this, packet);
			}
			this._modeHdrBits += packet.BitsRead - num;
			if (!packet.ReadBit())
			{
				throw new InvalidDataException();
			}
			this._glueBits += 1L;
			this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
			this._modeFieldBits = Utils.ilog(this.Modes.Length - 1);
			return true;
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x00110CB7 File Offset: 0x0010EEB7
		private void InitDecoder()
		{
			this._currentPosition = 0L;
			this._resyncQueue = new Stack<DataPacket>();
			this._bitsPerPacketHistory = new Queue<int>();
			this._sampleCountHistory = new Queue<int>();
			this.ResetDecoder(true);
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x00110CEC File Offset: 0x0010EEEC
		private void ResetDecoder(bool isFullReset)
		{
			if (this._preparedLength > 0)
			{
				this.SaveBuffer();
			}
			if (isFullReset)
			{
				this._noExecuteChannel = new bool[this._channels];
				this._floorData = new VorbisFloor.PacketData[this._channels];
				this._residue = new float[this._channels][];
				for (int i = 0; i < this._channels; i++)
				{
					this._residue[i] = new float[this.Block1Size];
				}
				this._outputBuffer = new RingBuffer(this.Block1Size * 2 * this._channels);
				this._outputBuffer.Channels = this._channels;
			}
			else
			{
				this._outputBuffer.Clear();
			}
			this._preparedLength = 0;
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x00110DA4 File Offset: 0x0010EFA4
		private void SaveBuffer()
		{
			float[] array = new float[this._preparedLength * this._channels];
			this.ReadSamples(array, 0, array.Length);
			this._prevBuffer = array;
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x00110DD8 File Offset: 0x0010EFD8
		private bool UnpackPacket(DataPacket packet)
		{
			if (packet.ReadBit())
			{
				return false;
			}
			int num = this._modeFieldBits;
			this._mode = this.Modes[(int)packet.ReadBits(this._modeFieldBits)];
			if (this._mode.BlockFlag)
			{
				this._prevFlag = packet.ReadBit();
				this._nextFlag = packet.ReadBit();
				num += 2;
			}
			else
			{
				this._prevFlag = (this._nextFlag = false);
			}
			if (packet.IsShort)
			{
				return false;
			}
			long num2 = packet.BitsRead;
			int num3 = this._mode.BlockSize / 2;
			for (int i = 0; i < this._channels; i++)
			{
				this._floorData[i] = this._mode.Mapping.ChannelSubmap[i].Floor.UnpackPacket(packet, this._mode.BlockSize, i);
				this._noExecuteChannel[i] = !this._floorData[i].ExecuteChannel;
				Array.Clear(this._residue[i], 0, num3);
			}
			foreach (VorbisMapping.CouplingStep couplingStep in this._mode.Mapping.CouplingSteps)
			{
				if (this._floorData[couplingStep.Angle].ExecuteChannel || this._floorData[couplingStep.Magnitude].ExecuteChannel)
				{
					this._floorData[couplingStep.Angle].ForceEnergy = true;
					this._floorData[couplingStep.Magnitude].ForceEnergy = true;
				}
			}
			long num4 = packet.BitsRead - num2;
			num2 = packet.BitsRead;
			foreach (VorbisMapping.Submap submap in this._mode.Mapping.Submaps)
			{
				for (int k = 0; k < this._channels; k++)
				{
					if (this._mode.Mapping.ChannelSubmap[k] != submap)
					{
						this._floorData[k].ForceNoEnergy = true;
					}
				}
				float[][] array = submap.Residue.Decode(packet, this._noExecuteChannel, this._channels, this._mode.BlockSize);
				for (int l = 0; l < this._channels; l++)
				{
					float[] array2 = this._residue[l];
					float[] array3 = array[l];
					for (int m = 0; m < num3; m++)
					{
						array2[m] += array3[m];
					}
				}
			}
			this._glueBits += 1L;
			this._modeBits += (long)num;
			this._floorBits += num4;
			this._resBits += packet.BitsRead - num2;
			this._wasteBits += (long)(8 * packet.Length) - packet.BitsRead;
			this._packetCount++;
			return true;
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x001110B8 File Offset: 0x0010F2B8
		private void DecodePacket()
		{
			VorbisMapping.CouplingStep[] couplingSteps = this._mode.Mapping.CouplingSteps;
			int num = this._mode.BlockSize / 2;
			for (int i = couplingSteps.Length - 1; i >= 0; i--)
			{
				if (this._floorData[couplingSteps[i].Angle].ExecuteChannel || this._floorData[couplingSteps[i].Magnitude].ExecuteChannel)
				{
					float[] array = this._residue[couplingSteps[i].Magnitude];
					float[] array2 = this._residue[couplingSteps[i].Angle];
					for (int j = 0; j < num; j++)
					{
						float num2;
						float num3;
						if (array[j] > 0f)
						{
							if (array2[j] > 0f)
							{
								num2 = array[j];
								num3 = array[j] - array2[j];
							}
							else
							{
								num3 = array[j];
								num2 = array[j] + array2[j];
							}
						}
						else if (array2[j] > 0f)
						{
							num2 = array[j];
							num3 = array[j] + array2[j];
						}
						else
						{
							num3 = array[j];
							num2 = array[j] - array2[j];
						}
						array[j] = num2;
						array2[j] = num3;
					}
				}
			}
			for (int k = 0; k < this._channels; k++)
			{
				VorbisFloor.PacketData packetData = this._floorData[k];
				float[] array3 = this._residue[k];
				if (packetData.ExecuteChannel)
				{
					this._mode.Mapping.ChannelSubmap[k].Floor.Apply(packetData, array3);
					Mdct.Reverse(array3, this._mode.BlockSize);
				}
				else
				{
					Array.Clear(array3, num, num);
				}
			}
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x00111250 File Offset: 0x0010F450
		private int OverlapSamples()
		{
			float[] window = this._mode.GetWindow(this._prevFlag, this._nextFlag);
			int blockSize = this._mode.BlockSize;
			int num = blockSize;
			int num2 = num >> 1;
			int num3 = 0;
			int num4 = -num2;
			int num5 = num2;
			if (this._mode.BlockFlag)
			{
				if (!this._prevFlag)
				{
					num3 = this.Block1Size / 4 - this.Block0Size / 4;
					num2 = num3 + this.Block0Size / 2;
					num4 = this.Block0Size / -2 - num3;
				}
				if (!this._nextFlag)
				{
					num -= blockSize / 4 - this.Block0Size / 4;
					num5 = blockSize / 4 + this.Block0Size / 4;
				}
			}
			int num6 = this._outputBuffer.Length / this._channels + num4;
			for (int i = 0; i < this._channels; i++)
			{
				this._outputBuffer.Write(i, num6, num3, num2, num, this._residue[i], window);
			}
			int num7 = this._outputBuffer.Length / this._channels - num5;
			int num8 = num7 - this._preparedLength;
			this._preparedLength = num7;
			return num8;
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x0011136C File Offset: 0x0010F56C
		private void UpdatePosition(int samplesDecoded, DataPacket packet)
		{
			this._samples += (long)samplesDecoded;
			if (packet.IsResync)
			{
				this._currentPosition = -packet.PageGranulePosition;
				this._resyncQueue.Push(packet);
				return;
			}
			if (samplesDecoded > 0)
			{
				this._currentPosition += (long)samplesDecoded;
				packet.GranulePosition = this._currentPosition;
				if (this._currentPosition < 0L)
				{
					if (packet.PageGranulePosition > -this._currentPosition)
					{
						long num = this._currentPosition - (long)samplesDecoded;
						while (this._resyncQueue.Count > 0)
						{
							DataPacket dataPacket = this._resyncQueue.Pop();
							long num2 = dataPacket.GranulePosition + num;
							dataPacket.GranulePosition = num;
							num = num2;
						}
						return;
					}
					packet.GranulePosition = (long)(-(long)samplesDecoded);
					this._resyncQueue.Push(packet);
					return;
				}
				else if (packet.IsEndOfStream && this._currentPosition > packet.PageGranulePosition)
				{
					int num3 = (int)(this._currentPosition - packet.PageGranulePosition);
					if (num3 >= 0)
					{
						this._preparedLength -= num3;
						this._currentPosition -= (long)num3;
					}
					else
					{
						this._preparedLength = 0;
					}
					packet.GranulePosition = packet.PageGranulePosition;
					this._eosFound = true;
				}
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00111494 File Offset: 0x0010F694
		private void DecodeNextPacket()
		{
			this._sw.Start();
			DataPacket dataPacket = null;
			try
			{
				IPacketProvider packetProvider = this._packetProvider;
				if (packetProvider != null)
				{
					dataPacket = packetProvider.GetNextPacket();
				}
				if (dataPacket == null)
				{
					this._eosFound = true;
				}
				else
				{
					if (!this._pagesSeen.Contains(this._lastPageSeen = dataPacket.PageSequenceNumber))
					{
						this._pagesSeen.Add(this._lastPageSeen);
					}
					if (dataPacket.IsResync)
					{
						this.ResetDecoder(false);
					}
					if (dataPacket == this._parameterChangePacket)
					{
						this._isParameterChange = true;
						this.ProcessParameterChange(dataPacket);
					}
					else if (!this.UnpackPacket(dataPacket))
					{
						dataPacket.Done();
						this._wasteBits += (long)(8 * dataPacket.Length);
					}
					else
					{
						dataPacket.Done();
						this.DecodePacket();
						int num = this.OverlapSamples();
						if (dataPacket.GranuleCount == null)
						{
							dataPacket.GranuleCount = new int?(num);
						}
						this.UpdatePosition(num, dataPacket);
						int i = Utils.Sum(this._sampleCountHistory) + num;
						this._bitsPerPacketHistory.Enqueue((int)dataPacket.BitsRead);
						this._sampleCountHistory.Enqueue(num);
						while (i > this._sampleRate)
						{
							this._bitsPerPacketHistory.Dequeue();
							i -= this._sampleCountHistory.Dequeue();
						}
					}
				}
			}
			catch
			{
				if (dataPacket != null)
				{
					dataPacket.Done();
				}
				throw;
			}
			finally
			{
				this._sw.Stop();
			}
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x0011162C File Offset: 0x0010F82C
		internal int GetPacketLength(DataPacket curPacket, DataPacket lastPacket)
		{
			if (lastPacket == null || curPacket.IsResync)
			{
				return 0;
			}
			if (curPacket.ReadBit())
			{
				return 0;
			}
			if (lastPacket.ReadBit())
			{
				return 0;
			}
			int num = (int)curPacket.ReadBits(this._modeFieldBits);
			if (num < 0 || num >= this.Modes.Length)
			{
				return 0;
			}
			VorbisMode vorbisMode = this.Modes[num];
			num = (int)lastPacket.ReadBits(this._modeFieldBits);
			if (num < 0 || num >= this.Modes.Length)
			{
				return 0;
			}
			VorbisMode vorbisMode2 = this.Modes[num];
			return vorbisMode.BlockSize / 4 + vorbisMode2.BlockSize / 4;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x001116BC File Offset: 0x0010F8BC
		internal int ReadSamples(float[] buffer, int offset, int count)
		{
			int num = 0;
			object seekLock = this._seekLock;
			lock (seekLock)
			{
				if (this._prevBuffer != null)
				{
					int num2 = Math.Min(count, this._prevBuffer.Length);
					Buffer.BlockCopy(this._prevBuffer, 0, buffer, offset, num2 * 4);
					if (num2 < this._prevBuffer.Length)
					{
						float[] array = new float[this._prevBuffer.Length - num2];
						Buffer.BlockCopy(this._prevBuffer, num2 * 4, array, 0, (this._prevBuffer.Length - num2) * 4);
						this._prevBuffer = array;
					}
					else
					{
						this._prevBuffer = null;
					}
					count -= num2;
					offset += num2;
					num = num2;
				}
				else if (this._isParameterChange)
				{
					throw new InvalidOperationException("Currently pending a parameter change.  Read new parameters before requesting further samples!");
				}
				int num3 = count + this.Block1Size * this._channels;
				this._outputBuffer.EnsureSize(num3);
				while (this._preparedLength * this._channels < count && !this._eosFound && !this._isParameterChange)
				{
					this.DecodeNextPacket();
					if (this._prevBuffer != null)
					{
						return this.ReadSamples(buffer, offset, this._prevBuffer.Length);
					}
				}
				if (this._preparedLength * this._channels < count)
				{
					count = this._preparedLength * this._channels;
				}
				this._outputBuffer.CopyTo(buffer, offset, count);
				this._preparedLength -= count / this._channels;
				this._reportedPosition = this._currentPosition - (long)this._preparedLength;
			}
			return num + count;
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x00111864 File Offset: 0x0010FA64
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x0011186C File Offset: 0x0010FA6C
		internal bool IsParameterChange
		{
			get
			{
				return this._isParameterChange;
			}
			set
			{
				if (value)
				{
					throw new InvalidOperationException("Only clearing is supported!");
				}
				this._isParameterChange = value;
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x00111883 File Offset: 0x0010FA83
		internal bool CanSeek
		{
			get
			{
				return this._packetProvider.CanSeek;
			}
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00111890 File Offset: 0x0010FA90
		internal void SeekTo(long granulePos)
		{
			if (!this._packetProvider.CanSeek)
			{
				throw new NotSupportedException();
			}
			if (granulePos < 0L)
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			DataPacket dataPacket;
			if (granulePos > 0L)
			{
				dataPacket = this._packetProvider.FindPacket(granulePos, new Func<DataPacket, DataPacket, int>(this.GetPacketLength));
				if (dataPacket == null)
				{
					throw new ArgumentOutOfRangeException("granulePos");
				}
			}
			else
			{
				dataPacket = this._packetProvider.GetPacket(4);
			}
			object seekLock = this._seekLock;
			lock (seekLock)
			{
				this._packetProvider.SeekToPacket(dataPacket, 1);
				DataPacket dataPacket2 = this._packetProvider.PeekNextPacket();
				this.CurrentPosition = dataPacket2.GranulePosition;
				int i = (int)((granulePos - this.CurrentPosition) * (long)this._channels);
				if (i > 0)
				{
					float[] array = new float[i];
					while (i > 0)
					{
						int num = this.ReadSamples(array, 0, i);
						if (num == 0)
						{
							break;
						}
						i -= num;
					}
				}
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x00111990 File Offset: 0x0010FB90
		// (set) Token: 0x06002F92 RID: 12178 RVA: 0x00111998 File Offset: 0x0010FB98
		internal long CurrentPosition
		{
			get
			{
				return this._reportedPosition;
			}
			private set
			{
				this._reportedPosition = value;
				this._currentPosition = value;
				this._preparedLength = 0;
				this._eosFound = false;
				this.ResetDecoder(false);
				this._prevBuffer = null;
			}
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x001119C4 File Offset: 0x0010FBC4
		internal long GetLastGranulePos()
		{
			return this._packetProvider.GetGranuleCount();
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x001119D1 File Offset: 0x0010FBD1
		internal long ContainerBits
		{
			get
			{
				return this._packetProvider.ContainerBits;
			}
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x001119E0 File Offset: 0x0010FBE0
		public void ResetStats()
		{
			this._clipped = false;
			this._packetCount = 0;
			this._floorBits = 0L;
			this._glueBits = 0L;
			this._modeBits = 0L;
			this._resBits = 0L;
			this._wasteBits = 0L;
			this._samples = 0L;
			this._sw.Reset();
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x00111A38 File Offset: 0x0010FC38
		public int EffectiveBitRate
		{
			get
			{
				if (this._samples == 0L)
				{
					return 0;
				}
				double num = (double)(this._currentPosition - (long)this._preparedLength) / (double)this._sampleRate;
				return (int)((double)this.AudioBits / num);
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00111A74 File Offset: 0x0010FC74
		public int InstantBitRate
		{
			get
			{
				int num = this._sampleCountHistory.Sum();
				if (num > 0)
				{
					return (int)((long)this._bitsPerPacketHistory.Sum() * (long)this._sampleRate / (long)num);
				}
				return -1;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x00111AAB File Offset: 0x0010FCAB
		public TimeSpan PageLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / (long)this.PagesRead);
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x00111AC5 File Offset: 0x0010FCC5
		public TimeSpan PacketLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / (long)this._packetCount);
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06002F9A RID: 12186 RVA: 0x00111ADF File Offset: 0x0010FCDF
		public TimeSpan SecondLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / this._samples * (long)this._sampleRate);
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x00111B00 File Offset: 0x0010FD00
		public long OverheadBits
		{
			get
			{
				return this._glueBits + this._metaBits + this._timeHdrBits + this._wasteHdrBits + this._wasteBits + this._packetProvider.ContainerBits;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002F9C RID: 12188 RVA: 0x00111B30 File Offset: 0x0010FD30
		public long AudioBits
		{
			get
			{
				return this._bookBits + this._floorHdrBits + this._resHdrBits + this._mapHdrBits + this._modeHdrBits + this._modeBits + this._floorBits + this._resBits;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x00111B69 File Offset: 0x0010FD69
		public int PagesRead
		{
			get
			{
				return this._pagesSeen.IndexOf(this._lastPageSeen) + 1;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06002F9E RID: 12190 RVA: 0x00111B7E File Offset: 0x0010FD7E
		public int TotalPages
		{
			get
			{
				return this._packetProvider.GetTotalPageCount();
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x00111B8B File Offset: 0x0010FD8B
		public bool Clipped
		{
			get
			{
				return this._clipped;
			}
		}

		// Token: 0x04001F6E RID: 8046
		internal int _upperBitrate;

		// Token: 0x04001F6F RID: 8047
		internal int _nominalBitrate;

		// Token: 0x04001F70 RID: 8048
		internal int _lowerBitrate;

		// Token: 0x04001F71 RID: 8049
		internal string _vendor;

		// Token: 0x04001F72 RID: 8050
		internal string[] _comments;

		// Token: 0x04001F73 RID: 8051
		internal int _channels;

		// Token: 0x04001F74 RID: 8052
		internal int _sampleRate;

		// Token: 0x04001F75 RID: 8053
		internal int Block0Size;

		// Token: 0x04001F76 RID: 8054
		internal int Block1Size;

		// Token: 0x04001F77 RID: 8055
		internal VorbisCodebook[] Books;

		// Token: 0x04001F78 RID: 8056
		internal VorbisTime[] Times;

		// Token: 0x04001F79 RID: 8057
		internal VorbisFloor[] Floors;

		// Token: 0x04001F7A RID: 8058
		internal VorbisResidue[] Residues;

		// Token: 0x04001F7B RID: 8059
		internal VorbisMapping[] Maps;

		// Token: 0x04001F7C RID: 8060
		internal VorbisMode[] Modes;

		// Token: 0x04001F7D RID: 8061
		private int _modeFieldBits;

		// Token: 0x04001F7E RID: 8062
		internal long _glueBits;

		// Token: 0x04001F7F RID: 8063
		internal long _metaBits;

		// Token: 0x04001F80 RID: 8064
		internal long _bookBits;

		// Token: 0x04001F81 RID: 8065
		internal long _timeHdrBits;

		// Token: 0x04001F82 RID: 8066
		internal long _floorHdrBits;

		// Token: 0x04001F83 RID: 8067
		internal long _resHdrBits;

		// Token: 0x04001F84 RID: 8068
		internal long _mapHdrBits;

		// Token: 0x04001F85 RID: 8069
		internal long _modeHdrBits;

		// Token: 0x04001F86 RID: 8070
		internal long _wasteHdrBits;

		// Token: 0x04001F87 RID: 8071
		internal long _modeBits;

		// Token: 0x04001F88 RID: 8072
		internal long _floorBits;

		// Token: 0x04001F89 RID: 8073
		internal long _resBits;

		// Token: 0x04001F8A RID: 8074
		internal long _wasteBits;

		// Token: 0x04001F8B RID: 8075
		internal long _samples;

		// Token: 0x04001F8C RID: 8076
		internal int _packetCount;

		// Token: 0x04001F8D RID: 8077
		internal Stopwatch _sw = new Stopwatch();

		// Token: 0x04001F8E RID: 8078
		private IPacketProvider _packetProvider;

		// Token: 0x04001F8F RID: 8079
		private DataPacket _parameterChangePacket;

		// Token: 0x04001F90 RID: 8080
		private List<int> _pagesSeen;

		// Token: 0x04001F91 RID: 8081
		private int _lastPageSeen;

		// Token: 0x04001F92 RID: 8082
		private bool _eosFound;

		// Token: 0x04001F93 RID: 8083
		private object _seekLock = new object();

		// Token: 0x04001F94 RID: 8084
		private float[] _prevBuffer;

		// Token: 0x04001F95 RID: 8085
		private RingBuffer _outputBuffer;

		// Token: 0x04001F96 RID: 8086
		private Queue<int> _bitsPerPacketHistory;

		// Token: 0x04001F97 RID: 8087
		private Queue<int> _sampleCountHistory;

		// Token: 0x04001F98 RID: 8088
		private int _preparedLength;

		// Token: 0x04001F99 RID: 8089
		internal bool _clipped;

		// Token: 0x04001F9A RID: 8090
		private Stack<DataPacket> _resyncQueue;

		// Token: 0x04001F9B RID: 8091
		private long _currentPosition;

		// Token: 0x04001F9C RID: 8092
		private long _reportedPosition;

		// Token: 0x04001F9D RID: 8093
		private VorbisMode _mode;

		// Token: 0x04001F9E RID: 8094
		private bool _prevFlag;

		// Token: 0x04001F9F RID: 8095
		private bool _nextFlag;

		// Token: 0x04001FA0 RID: 8096
		private bool[] _noExecuteChannel;

		// Token: 0x04001FA1 RID: 8097
		private VorbisFloor.PacketData[] _floorData;

		// Token: 0x04001FA2 RID: 8098
		private float[][] _residue;

		// Token: 0x04001FA3 RID: 8099
		private bool _isParameterChange;
	}
}

using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net
{
	// Token: 0x020003F5 RID: 1013
	internal sealed class Base64Stream : DelegatedStream, IEncodableStream
	{
		// Token: 0x06001A06 RID: 6662 RVA: 0x00068E91 File Offset: 0x00067091
		internal Base64Stream(Stream stream, Base64WriteStateInfo writeStateInfo)
			: base(stream)
		{
			this._writeState = new Base64WriteStateInfo();
			this._lineLength = writeStateInfo.MaxLineLength;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00068EB1 File Offset: 0x000670B1
		internal Base64Stream(Base64WriteStateInfo writeStateInfo)
			: base(new MemoryStream())
		{
			this._lineLength = writeStateInfo.MaxLineLength;
			this._writeState = writeStateInfo;
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x00068ED4 File Offset: 0x000670D4
		private Base64Stream.ReadStateInfo ReadState
		{
			get
			{
				Base64Stream.ReadStateInfo readStateInfo;
				if ((readStateInfo = this._readState) == null)
				{
					readStateInfo = (this._readState = new Base64Stream.ReadStateInfo());
				}
				return readStateInfo;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x00068EF9 File Offset: 0x000670F9
		internal Base64WriteStateInfo WriteState
		{
			get
			{
				return this._writeState;
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00068F04 File Offset: 0x00067104
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			Base64Stream.ReadAsyncResult readAsyncResult = new Base64Stream.ReadAsyncResult(this, buffer, offset, count, callback, state);
			readAsyncResult.Read();
			return readAsyncResult;
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00068F5C File Offset: 0x0006715C
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			Base64Stream.WriteAsyncResult writeAsyncResult = new Base64Stream.WriteAsyncResult(this, buffer, offset, count, callback, state);
			writeAsyncResult.Write();
			return writeAsyncResult;
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00068FB4 File Offset: 0x000671B4
		public override void Close()
		{
			if (this._writeState != null && this.WriteState.Length > 0)
			{
				int padding = this.WriteState.Padding;
				if (padding != 1)
				{
					if (padding == 2)
					{
						this.WriteState.Append(new byte[]
						{
							Base64Stream.s_base64EncodeMap[(int)this.WriteState.LastBits],
							Base64Stream.s_base64EncodeMap[64],
							Base64Stream.s_base64EncodeMap[64]
						});
					}
				}
				else
				{
					this.WriteState.Append(new byte[]
					{
						Base64Stream.s_base64EncodeMap[(int)this.WriteState.LastBits],
						Base64Stream.s_base64EncodeMap[64]
					});
				}
				this.WriteState.Padding = 0;
				this.FlushInternal();
			}
			base.Close();
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00069078 File Offset: 0x00067278
		public unsafe int DecodeBytes(byte[] buffer, int offset, int count)
		{
			byte* ptr;
			if (buffer == null || buffer.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &buffer[0];
			}
			byte* ptr2 = ptr + offset;
			byte* ptr3 = ptr2;
			byte* ptr4 = ptr2;
			byte* ptr5 = ptr2 + count;
			while (ptr3 < ptr5)
			{
				if (*ptr3 == 13 || *ptr3 == 10 || *ptr3 == 61 || *ptr3 == 32 || *ptr3 == 9)
				{
					ptr3++;
				}
				else
				{
					byte b = Base64Stream.s_base64DecodeMap[(int)(*ptr3)];
					if (b == 255)
					{
						throw new FormatException("An invalid character was found in the Base-64 stream.");
					}
					switch (this.ReadState.Pos)
					{
					case 0:
					{
						this.ReadState.Val = (byte)(b << 2);
						Base64Stream.ReadStateInfo readState = this.ReadState;
						byte b2 = readState.Pos;
						readState.Pos = b2 + 1;
						break;
					}
					case 1:
					{
						*(ptr4++) = (byte)((int)this.ReadState.Val + (b >> 4));
						this.ReadState.Val = (byte)(b << 4);
						Base64Stream.ReadStateInfo readState2 = this.ReadState;
						byte b2 = readState2.Pos;
						readState2.Pos = b2 + 1;
						break;
					}
					case 2:
					{
						*(ptr4++) = (byte)((int)this.ReadState.Val + (b >> 2));
						this.ReadState.Val = (byte)(b << 6);
						Base64Stream.ReadStateInfo readState3 = this.ReadState;
						byte b2 = readState3.Pos;
						readState3.Pos = b2 + 1;
						break;
					}
					case 3:
						*(ptr4++) = this.ReadState.Val + b;
						this.ReadState.Pos = 0;
						break;
					}
					ptr3++;
				}
			}
			return (int)((long)(ptr4 - ptr2));
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00069208 File Offset: 0x00067408
		public int EncodeBytes(byte[] buffer, int offset, int count)
		{
			return this.EncodeBytes(buffer, offset, count, true, true);
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00069218 File Offset: 0x00067418
		internal int EncodeBytes(byte[] buffer, int offset, int count, bool dontDeferFinalBytes, bool shouldAppendSpaceToCRLF)
		{
			this.WriteState.AppendHeader();
			int i = offset;
			int num = this.WriteState.Padding;
			if (num != 1)
			{
				if (num == 2)
				{
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)this.WriteState.LastBits | ((buffer[i] & 240) >> 4)]);
					if (count == 1)
					{
						this.WriteState.LastBits = (byte)((buffer[i] & 15) << 2);
						this.WriteState.Padding = 1;
						i++;
						return i - offset;
					}
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[((int)(buffer[i] & 15) << 2) | ((buffer[i + 1] & 192) >> 6)]);
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)(buffer[i + 1] & 63)]);
					i += 2;
					count -= 2;
					this.WriteState.Padding = 0;
				}
			}
			else
			{
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)this.WriteState.LastBits | ((buffer[i] & 192) >> 6)]);
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)(buffer[i] & 63)]);
				i++;
				count--;
				this.WriteState.Padding = 0;
			}
			int num2 = i + (count - count % 3);
			while (i < num2)
			{
				if (this._lineLength != -1 && this.WriteState.CurrentLineLength + 4 + this._writeState.FooterLength > this._lineLength)
				{
					this.WriteState.AppendCRLF(shouldAppendSpaceToCRLF);
				}
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[(buffer[i] & 252) >> 2]);
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[((int)(buffer[i] & 3) << 4) | ((buffer[i + 1] & 240) >> 4)]);
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[((int)(buffer[i + 1] & 15) << 2) | ((buffer[i + 2] & 192) >> 6)]);
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)(buffer[i + 2] & 63)]);
				i += 3;
			}
			i = num2;
			if (count % 3 != 0 && this._lineLength != -1 && this.WriteState.CurrentLineLength + 4 + this._writeState.FooterLength >= this._lineLength)
			{
				this.WriteState.AppendCRLF(shouldAppendSpaceToCRLF);
			}
			num = count % 3;
			if (num != 1)
			{
				if (num == 2)
				{
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[(buffer[i] & 252) >> 2]);
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[((int)(buffer[i] & 3) << 4) | ((buffer[i + 1] & 240) >> 4)]);
					if (dontDeferFinalBytes)
					{
						this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)(buffer[i + 1] & 15) << 2]);
						this.WriteState.Append(Base64Stream.s_base64EncodeMap[64]);
						this.WriteState.Padding = 0;
					}
					else
					{
						this.WriteState.LastBits = (byte)((buffer[i + 1] & 15) << 2);
						this.WriteState.Padding = 1;
					}
					i += 2;
				}
			}
			else
			{
				this.WriteState.Append(Base64Stream.s_base64EncodeMap[(buffer[i] & 252) >> 2]);
				if (dontDeferFinalBytes)
				{
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[(int)((byte)((buffer[i] & 3) << 4))]);
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[64]);
					this.WriteState.Append(Base64Stream.s_base64EncodeMap[64]);
					this.WriteState.Padding = 0;
				}
				else
				{
					this.WriteState.LastBits = (byte)((buffer[i] & 3) << 4);
					this.WriteState.Padding = 2;
				}
				i++;
			}
			this.WriteState.AppendFooter();
			return i - offset;
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x0001B3AF File Offset: 0x000195AF
		public Stream GetStream()
		{
			return this;
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x000695B9 File Offset: 0x000677B9
		public string GetEncodedString()
		{
			return Encoding.ASCII.GetString(this.WriteState.Buffer, 0, this.WriteState.Length);
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000695DC File Offset: 0x000677DC
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			return Base64Stream.ReadAsyncResult.End(asyncResult);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000695F2 File Offset: 0x000677F2
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			Base64Stream.WriteAsyncResult.End(asyncResult);
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00069608 File Offset: 0x00067808
		public override void Flush()
		{
			if (this._writeState != null && this.WriteState.Length > 0)
			{
				this.FlushInternal();
			}
			base.Flush();
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x0006962C File Offset: 0x0006782C
		private void FlushInternal()
		{
			base.Write(this.WriteState.Buffer, 0, this.WriteState.Length);
			this.WriteState.Reset();
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00069658 File Offset: 0x00067858
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			for (;;)
			{
				int num = base.Read(buffer, offset, count);
				if (num == 0)
				{
					break;
				}
				num = this.DecodeBytes(buffer, offset, num);
				if (num > 0)
				{
					return num;
				}
			}
			return 0;
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x000696BC File Offset: 0x000678BC
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num = 0;
			for (;;)
			{
				num += this.EncodeBytes(buffer, offset + num, count - num, false, false);
				if (num >= count)
				{
					break;
				}
				this.FlushInternal();
			}
		}

		// Token: 0x04000F16 RID: 3862
		private static readonly byte[] s_base64DecodeMap = new byte[]
		{
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, 62, byte.MaxValue, byte.MaxValue, byte.MaxValue, 63, 52, 53,
			54, 55, 56, 57, 58, 59, 60, 61, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 0, 1, 2, 3, 4,
			5, 6, 7, 8, 9, 10, 11, 12, 13, 14,
			15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
			25, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 26, 27, 28,
			29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
			39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
			49, 50, 51, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
			byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue
		};

		// Token: 0x04000F17 RID: 3863
		private static readonly byte[] s_base64EncodeMap = new byte[]
		{
			65, 66, 67, 68, 69, 70, 71, 72, 73, 74,
			75, 76, 77, 78, 79, 80, 81, 82, 83, 84,
			85, 86, 87, 88, 89, 90, 97, 98, 99, 100,
			101, 102, 103, 104, 105, 106, 107, 108, 109, 110,
			111, 112, 113, 114, 115, 116, 117, 118, 119, 120,
			121, 122, 48, 49, 50, 51, 52, 53, 54, 55,
			56, 57, 43, 47, 61
		};

		// Token: 0x04000F18 RID: 3864
		private readonly int _lineLength;

		// Token: 0x04000F19 RID: 3865
		private readonly Base64WriteStateInfo _writeState;

		// Token: 0x04000F1A RID: 3866
		private Base64Stream.ReadStateInfo _readState;

		// Token: 0x04000F1B RID: 3867
		private const int SizeOfBase64EncodedChar = 4;

		// Token: 0x04000F1C RID: 3868
		private const byte InvalidBase64Value = 255;

		// Token: 0x020003F6 RID: 1014
		private sealed class ReadAsyncResult : LazyAsyncResult
		{
			// Token: 0x06001A19 RID: 6681 RVA: 0x00069752 File Offset: 0x00067952
			internal ReadAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state)
				: base(null, state, callback)
			{
				this._parent = parent;
				this._buffer = buffer;
				this._offset = offset;
				this._count = count;
			}

			// Token: 0x06001A1A RID: 6682 RVA: 0x0006977C File Offset: 0x0006797C
			private bool CompleteRead(IAsyncResult result)
			{
				this._read = this._parent.BaseStream.EndRead(result);
				if (this._read == 0)
				{
					base.InvokeCallback();
					return true;
				}
				this._read = this._parent.DecodeBytes(this._buffer, this._offset, this._read);
				if (this._read > 0)
				{
					base.InvokeCallback();
					return true;
				}
				return false;
			}

			// Token: 0x06001A1B RID: 6683 RVA: 0x000697E8 File Offset: 0x000679E8
			internal void Read()
			{
				IAsyncResult asyncResult;
				do
				{
					asyncResult = this._parent.BaseStream.BeginRead(this._buffer, this._offset, this._count, Base64Stream.ReadAsyncResult.s_onRead, this);
				}
				while (asyncResult.CompletedSynchronously && !this.CompleteRead(asyncResult));
			}

			// Token: 0x06001A1C RID: 6684 RVA: 0x00069830 File Offset: 0x00067A30
			private static void OnRead(IAsyncResult result)
			{
				if (!result.CompletedSynchronously)
				{
					Base64Stream.ReadAsyncResult readAsyncResult = (Base64Stream.ReadAsyncResult)result.AsyncState;
					try
					{
						if (!readAsyncResult.CompleteRead(result))
						{
							readAsyncResult.Read();
						}
					}
					catch (Exception ex)
					{
						if (readAsyncResult.IsCompleted)
						{
							throw;
						}
						readAsyncResult.InvokeCallback(ex);
					}
				}
			}

			// Token: 0x06001A1D RID: 6685 RVA: 0x00069888 File Offset: 0x00067A88
			internal static int End(IAsyncResult result)
			{
				Base64Stream.ReadAsyncResult readAsyncResult = (Base64Stream.ReadAsyncResult)result;
				readAsyncResult.InternalWaitForCompletion();
				return readAsyncResult._read;
			}

			// Token: 0x04000F1D RID: 3869
			private readonly Base64Stream _parent;

			// Token: 0x04000F1E RID: 3870
			private readonly byte[] _buffer;

			// Token: 0x04000F1F RID: 3871
			private readonly int _offset;

			// Token: 0x04000F20 RID: 3872
			private readonly int _count;

			// Token: 0x04000F21 RID: 3873
			private int _read;

			// Token: 0x04000F22 RID: 3874
			private static readonly AsyncCallback s_onRead = new AsyncCallback(Base64Stream.ReadAsyncResult.OnRead);
		}

		// Token: 0x020003F7 RID: 1015
		private sealed class WriteAsyncResult : LazyAsyncResult
		{
			// Token: 0x06001A1F RID: 6687 RVA: 0x000698AF File Offset: 0x00067AAF
			internal WriteAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state)
				: base(null, state, callback)
			{
				this._parent = parent;
				this._buffer = buffer;
				this._offset = offset;
				this._count = count;
			}

			// Token: 0x06001A20 RID: 6688 RVA: 0x000698DC File Offset: 0x00067ADC
			internal void Write()
			{
				for (;;)
				{
					this._written += this._parent.EncodeBytes(this._buffer, this._offset + this._written, this._count - this._written, false, false);
					if (this._written >= this._count)
					{
						break;
					}
					IAsyncResult asyncResult = this._parent.BaseStream.BeginWrite(this._parent.WriteState.Buffer, 0, this._parent.WriteState.Length, Base64Stream.WriteAsyncResult.s_onWrite, this);
					if (!asyncResult.CompletedSynchronously)
					{
						return;
					}
					this.CompleteWrite(asyncResult);
				}
				base.InvokeCallback();
			}

			// Token: 0x06001A21 RID: 6689 RVA: 0x00069983 File Offset: 0x00067B83
			private void CompleteWrite(IAsyncResult result)
			{
				this._parent.BaseStream.EndWrite(result);
				this._parent.WriteState.Reset();
			}

			// Token: 0x06001A22 RID: 6690 RVA: 0x000699A8 File Offset: 0x00067BA8
			private static void OnWrite(IAsyncResult result)
			{
				if (!result.CompletedSynchronously)
				{
					Base64Stream.WriteAsyncResult writeAsyncResult = (Base64Stream.WriteAsyncResult)result.AsyncState;
					try
					{
						writeAsyncResult.CompleteWrite(result);
						writeAsyncResult.Write();
					}
					catch (Exception ex)
					{
						if (writeAsyncResult.IsCompleted)
						{
							throw;
						}
						writeAsyncResult.InvokeCallback(ex);
					}
				}
			}

			// Token: 0x06001A23 RID: 6691 RVA: 0x000699FC File Offset: 0x00067BFC
			internal static void End(IAsyncResult result)
			{
				((Base64Stream.WriteAsyncResult)result).InternalWaitForCompletion();
			}

			// Token: 0x04000F23 RID: 3875
			private static readonly AsyncCallback s_onWrite = new AsyncCallback(Base64Stream.WriteAsyncResult.OnWrite);

			// Token: 0x04000F24 RID: 3876
			private readonly Base64Stream _parent;

			// Token: 0x04000F25 RID: 3877
			private readonly byte[] _buffer;

			// Token: 0x04000F26 RID: 3878
			private readonly int _offset;

			// Token: 0x04000F27 RID: 3879
			private readonly int _count;

			// Token: 0x04000F28 RID: 3880
			private int _written;
		}

		// Token: 0x020003F8 RID: 1016
		private sealed class ReadStateInfo
		{
			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x06001A25 RID: 6693 RVA: 0x00069A1D File Offset: 0x00067C1D
			// (set) Token: 0x06001A26 RID: 6694 RVA: 0x00069A25 File Offset: 0x00067C25
			internal byte Val { get; set; }

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x06001A27 RID: 6695 RVA: 0x00069A2E File Offset: 0x00067C2E
			// (set) Token: 0x06001A28 RID: 6696 RVA: 0x00069A36 File Offset: 0x00067C36
			internal byte Pos { get; set; }
		}
	}
}

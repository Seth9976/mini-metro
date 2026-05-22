using System;
using System.Threading;

namespace System.Text
{
	// Token: 0x020002CC RID: 716
	internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x0005F660 File Offset: 0x0005D860
		private static object InternalSyncObject
		{
			get
			{
				if (InternalDecoderBestFitFallbackBuffer.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange<object>(ref InternalDecoderBestFitFallbackBuffer.s_InternalSyncObject, obj, null);
				}
				return InternalDecoderBestFitFallbackBuffer.s_InternalSyncObject;
			}
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0005F68C File Offset: 0x0005D88C
		public InternalDecoderBestFitFallbackBuffer(InternalDecoderBestFitFallback fallback)
		{
			this._oFallback = fallback;
			if (this._oFallback._arrayBestFit == null)
			{
				object internalSyncObject = InternalDecoderBestFitFallbackBuffer.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (this._oFallback._arrayBestFit == null)
					{
						this._oFallback._arrayBestFit = fallback._encoding.GetBestFitBytesToUnicodeData();
					}
				}
			}
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0005F70C File Offset: 0x0005D90C
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			this._cBestFit = this.TryBestFit(bytesUnknown);
			if (this._cBestFit == '\0')
			{
				this._cBestFit = this._oFallback._cReplacement;
			}
			this._iCount = (this._iSize = 1);
			return true;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0005F750 File Offset: 0x0005D950
		public override char GetNextChar()
		{
			this._iCount--;
			if (this._iCount < 0)
			{
				return '\0';
			}
			if (this._iCount == 2147483647)
			{
				this._iCount = -1;
				return '\0';
			}
			return this._cBestFit;
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0005F787 File Offset: 0x0005D987
		public override int Remaining
		{
			get
			{
				if (this._iCount <= 0)
				{
					return 0;
				}
				return this._iCount;
			}
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0005F79A File Offset: 0x0005D99A
		public override void Reset()
		{
			this._iCount = -1;
			this.byteStart = null;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return 1;
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0005F7AC File Offset: 0x0005D9AC
		private char TryBestFit(byte[] bytesCheck)
		{
			int num = 0;
			int num2 = this._oFallback._arrayBestFit.Length;
			if (num2 == 0)
			{
				return '\0';
			}
			if (bytesCheck.Length == 0 || bytesCheck.Length > 2)
			{
				return '\0';
			}
			char c;
			if (bytesCheck.Length == 1)
			{
				c = (char)bytesCheck[0];
			}
			else
			{
				c = (char)(((int)bytesCheck[0] << 8) + (int)bytesCheck[1]);
			}
			if (c < this._oFallback._arrayBestFit[0] || c > this._oFallback._arrayBestFit[num2 - 2])
			{
				return '\0';
			}
			int num3;
			while ((num3 = num2 - num) > 6)
			{
				int i = (num3 / 2 + num) & 65534;
				char c2 = this._oFallback._arrayBestFit[i];
				if (c2 == c)
				{
					return this._oFallback._arrayBestFit[i + 1];
				}
				if (c2 < c)
				{
					num = i;
				}
				else
				{
					num2 = i;
				}
			}
			for (int i = num; i < num2; i += 2)
			{
				if (this._oFallback._arrayBestFit[i] == c)
				{
					return this._oFallback._arrayBestFit[i + 1];
				}
			}
			return '\0';
		}

		// Token: 0x04000C7E RID: 3198
		private char _cBestFit;

		// Token: 0x04000C7F RID: 3199
		private int _iCount = -1;

		// Token: 0x04000C80 RID: 3200
		private int _iSize;

		// Token: 0x04000C81 RID: 3201
		private InternalDecoderBestFitFallback _oFallback;

		// Token: 0x04000C82 RID: 3202
		private static object s_InternalSyncObject;
	}
}

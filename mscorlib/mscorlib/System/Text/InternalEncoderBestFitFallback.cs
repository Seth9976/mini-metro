using System;

namespace System.Text
{
	// Token: 0x020002D6 RID: 726
	[Serializable]
	internal class InternalEncoderBestFitFallback : EncoderFallback
	{
		// Token: 0x06001966 RID: 6502 RVA: 0x00060530 File Offset: 0x0005E730
		internal InternalEncoderBestFitFallback(Encoding encoding)
		{
			this._encoding = encoding;
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0006053F File Offset: 0x0005E73F
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalEncoderBestFitFallbackBuffer(this);
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00060548 File Offset: 0x0005E748
		public override bool Equals(object value)
		{
			InternalEncoderBestFitFallback internalEncoderBestFitFallback = value as InternalEncoderBestFitFallback;
			return internalEncoderBestFitFallback != null && this._encoding.CodePage == internalEncoderBestFitFallback._encoding.CodePage;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00060579 File Offset: 0x0005E779
		public override int GetHashCode()
		{
			return this._encoding.CodePage;
		}

		// Token: 0x04000C93 RID: 3219
		internal Encoding _encoding;

		// Token: 0x04000C94 RID: 3220
		internal char[] _arrayBestFit;
	}
}

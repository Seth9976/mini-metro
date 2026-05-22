using System;

namespace System.Text
{
	// Token: 0x020002CB RID: 715
	[Serializable]
	internal sealed class InternalDecoderBestFitFallback : DecoderFallback
	{
		// Token: 0x06001916 RID: 6422 RVA: 0x0005F600 File Offset: 0x0005D800
		internal InternalDecoderBestFitFallback(Encoding encoding)
		{
			this._encoding = encoding;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0005F617 File Offset: 0x0005D817
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalDecoderBestFitFallbackBuffer(this);
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0005F620 File Offset: 0x0005D820
		public override bool Equals(object value)
		{
			InternalDecoderBestFitFallback internalDecoderBestFitFallback = value as InternalDecoderBestFitFallback;
			return internalDecoderBestFitFallback != null && this._encoding.CodePage == internalDecoderBestFitFallback._encoding.CodePage;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0005F651 File Offset: 0x0005D851
		public override int GetHashCode()
		{
			return this._encoding.CodePage;
		}

		// Token: 0x04000C7B RID: 3195
		internal Encoding _encoding;

		// Token: 0x04000C7C RID: 3196
		internal char[] _arrayBestFit;

		// Token: 0x04000C7D RID: 3197
		internal char _cReplacement = '?';
	}
}

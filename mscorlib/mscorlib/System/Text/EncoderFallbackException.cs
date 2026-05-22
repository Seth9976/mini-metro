using System;
using System.Runtime.Serialization;

namespace System.Text
{
	/// <summary>The exception that is thrown when an encoder fallback operation fails. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002DA RID: 730
	[Serializable]
	public sealed class EncoderFallbackException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderFallbackException" /> class.</summary>
		// Token: 0x0600197F RID: 6527 RVA: 0x0005F943 File Offset: 0x0005DB43
		public EncoderFallbackException()
			: base("Value does not fall within the expected range.")
		{
			base.HResult = -2147024809;
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00060901 File Offset: 0x0005EB01
		internal EncoderFallbackException(string message, char charUnknown, int index)
			: base(message)
		{
			this._charUnknown = charUnknown;
			this._index = index;
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00060918 File Offset: 0x0005EB18
		internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index)
			: base(message)
		{
			if (!char.IsHighSurrogate(charUnknownHigh))
			{
				throw new ArgumentOutOfRangeException("charUnknownHigh", SR.Format("Valid values are between {0} and {1}, inclusive.", 55296, 56319));
			}
			if (!char.IsLowSurrogate(charUnknownLow))
			{
				throw new ArgumentOutOfRangeException("CharUnknownLow", SR.Format("Valid values are between {0} and {1}, inclusive.", 56320, 57343));
			}
			this._charUnknownHigh = charUnknownHigh;
			this._charUnknownLow = charUnknownLow;
			this._index = index;
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0001918E File Offset: 0x0001738E
		private EncoderFallbackException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x04000C9A RID: 3226
		private char _charUnknown;

		// Token: 0x04000C9B RID: 3227
		private char _charUnknownHigh;

		// Token: 0x04000C9C RID: 3228
		private char _charUnknownLow;

		// Token: 0x04000C9D RID: 3229
		private int _index;
	}
}

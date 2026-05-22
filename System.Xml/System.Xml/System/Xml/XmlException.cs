using System;
using System.Globalization;
using System.Resources;
using System.Runtime.Serialization;

namespace System.Xml
{
	/// <summary>Returns detailed information about the last exception.</summary>
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class XmlException : SystemException
	{
		/// <summary>Initializes a new instance of the XmlException class using the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">The SerializationInfo object containing all the properties of an XmlException. </param>
		/// <param name="context">The StreamingContext object containing the context information. </param>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00036384 File Offset: 0x00034584
		protected XmlException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.res = (string)info.GetValue("res", typeof(string));
			this.args = (string[])info.GetValue("args", typeof(string[]));
			this.lineNumber = (int)info.GetValue("lineNumber", typeof(int));
			this.linePosition = (int)info.GetValue("linePosition", typeof(int));
			this.sourceUri = string.Empty;
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				string name = serializationEntry.Name;
				if (!(name == "sourceUri"))
				{
					if (name == "version")
					{
						text = (string)serializationEntry.Value;
					}
				}
				else
				{
					this.sourceUri = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this.message = XmlException.CreateMessage(this.res, this.args, this.lineNumber, this.linePosition);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the XmlException properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the given <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The SerializationInfo object. </param>
		/// <param name="context">The StreamingContext object. </param>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x000364B4 File Offset: 0x000346B4
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this.res);
			info.AddValue("args", this.args);
			info.AddValue("lineNumber", this.lineNumber);
			info.AddValue("linePosition", this.linePosition);
			info.AddValue("sourceUri", this.sourceUri);
			info.AddValue("version", "2.0");
		}

		/// <summary>Initializes a new instance of the XmlException class.</summary>
		// Token: 0x06000BE9 RID: 3049 RVA: 0x0003652E File Offset: 0x0003472E
		public XmlException()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the XmlException class with a specified error message.</summary>
		/// <param name="message">The error description. </param>
		// Token: 0x06000BEA RID: 3050 RVA: 0x00036537 File Offset: 0x00034737
		public XmlException(string message)
			: this(message, null, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the XmlException class with the specified message, inner exception, line number, and line position.</summary>
		/// <param name="message">The error description. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. This value can be null. </param>
		/// <param name="lineNumber">The line number indicating where the error occurred. </param>
		/// <param name="linePosition">The line position indicating where the error occurred. </param>
		// Token: 0x06000BEB RID: 3051 RVA: 0x00036543 File Offset: 0x00034743
		public XmlException(string message, Exception innerException, int lineNumber, int linePosition)
			: this(message, innerException, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00036554 File Offset: 0x00034754
		internal XmlException(string message, Exception innerException, int lineNumber, int linePosition, string sourceUri)
			: base(XmlException.FormatUserMessage(message, lineNumber, linePosition), innerException)
		{
			base.HResult = -2146232000;
			this.res = ((message == null) ? "An XML error has occurred." : "{0}");
			this.args = new string[] { message };
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x000365B8 File Offset: 0x000347B8
		internal XmlException(string res, string[] args)
			: this(res, args, null, 0, 0, null)
		{
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000365C6 File Offset: 0x000347C6
		internal XmlException(string res, string arg)
			: this(res, new string[] { arg }, null, 0, 0, null)
		{
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000365DD File Offset: 0x000347DD
		internal XmlException(string res, string arg, string sourceUri)
			: this(res, new string[] { arg }, null, 0, 0, sourceUri)
		{
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000365F4 File Offset: 0x000347F4
		internal XmlException(string res, string arg, IXmlLineInfo lineInfo)
			: this(res, new string[] { arg }, lineInfo, null)
		{
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00036609 File Offset: 0x00034809
		internal XmlException(string res, string arg, Exception innerException, IXmlLineInfo lineInfo)
			: this(res, new string[] { arg }, innerException, (lineInfo == null) ? 0 : lineInfo.LineNumber, (lineInfo == null) ? 0 : lineInfo.LinePosition, null)
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003663A File Offset: 0x0003483A
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo)
			: this(res, args, lineInfo, null)
		{
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00036646 File Offset: 0x00034846
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo, string sourceUri)
			: this(res, args, null, (lineInfo == null) ? 0 : lineInfo.LineNumber, (lineInfo == null) ? 0 : lineInfo.LinePosition, sourceUri)
		{
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0003666B File Offset: 0x0003486B
		internal XmlException(string res, string arg, int lineNumber, int linePosition)
			: this(res, new string[] { arg }, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00036683 File Offset: 0x00034883
		internal XmlException(string res, string arg, int lineNumber, int linePosition, string sourceUri)
			: this(res, new string[] { arg }, null, lineNumber, linePosition, sourceUri)
		{
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0003669C File Offset: 0x0003489C
		internal XmlException(string res, string[] args, int lineNumber, int linePosition)
			: this(res, args, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x000366AB File Offset: 0x000348AB
		internal XmlException(string res, string[] args, int lineNumber, int linePosition, string sourceUri)
			: this(res, args, null, lineNumber, linePosition, sourceUri)
		{
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000366BB File Offset: 0x000348BB
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition)
			: this(res, args, innerException, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000366CC File Offset: 0x000348CC
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition, string sourceUri)
			: base(XmlException.CreateMessage(res, args, lineNumber, linePosition), innerException)
		{
			base.HResult = -2146232000;
			this.res = res;
			this.args = args;
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0003671C File Offset: 0x0003491C
		private static string FormatUserMessage(string message, int lineNumber, int linePosition)
		{
			if (message == null)
			{
				return XmlException.CreateMessage("An XML error has occurred.", null, lineNumber, linePosition);
			}
			if (lineNumber == 0 && linePosition == 0)
			{
				return message;
			}
			return XmlException.CreateMessage("{0}", new string[] { message }, lineNumber, linePosition);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00036750 File Offset: 0x00034950
		private static string CreateMessage(string res, string[] args, int lineNumber, int linePosition)
		{
			string text5;
			try
			{
				string text;
				if (lineNumber == 0)
				{
					text = Res.GetString(res, args);
				}
				else
				{
					string text2 = lineNumber.ToString(CultureInfo.InvariantCulture);
					string text3 = linePosition.ToString(CultureInfo.InvariantCulture);
					text = Res.GetString(res, args);
					string text4 = "{0} Line {1}, position {2}.";
					object[] array = new string[] { text, text2, text3 };
					text = Res.GetString(text4, array);
				}
				text5 = text;
			}
			catch (MissingManifestResourceException)
			{
				text5 = "UNKNOWN(" + res + ")";
			}
			return text5;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000367DC File Offset: 0x000349DC
		internal static string[] BuildCharExceptionArgs(string data, int invCharIndex)
		{
			return XmlException.BuildCharExceptionArgs(data[invCharIndex], (invCharIndex + 1 < data.Length) ? data[invCharIndex + 1] : '\0');
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00036801 File Offset: 0x00034A01
		internal static string[] BuildCharExceptionArgs(char[] data, int length, int invCharIndex)
		{
			return XmlException.BuildCharExceptionArgs(data[invCharIndex], (invCharIndex + 1 < length) ? data[invCharIndex + 1] : '\0');
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0003681C File Offset: 0x00034A1C
		internal static string[] BuildCharExceptionArgs(char invChar, char nextChar)
		{
			string[] array = new string[2];
			if (XmlCharType.IsHighSurrogate((int)invChar) && nextChar != '\0')
			{
				int num = XmlCharType.CombineSurrogateChar((int)nextChar, (int)invChar);
				array[0] = new string(new char[] { invChar, nextChar });
				array[1] = string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", num);
			}
			else
			{
				if (invChar == '\0')
				{
					array[0] = ".";
				}
				else
				{
					array[0] = invChar.ToString(CultureInfo.InvariantCulture);
				}
				array[1] = string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", (int)invChar);
			}
			return array;
		}

		/// <summary>Gets the line number indicating where the error occurred.</summary>
		/// <returns>The line number indicating where the error occurred.</returns>
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x000368A8 File Offset: 0x00034AA8
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred.</summary>
		/// <returns>The line position indicating where the error occurred.</returns>
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x000368B0 File Offset: 0x00034AB0
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets a message describing the current exception.</summary>
		/// <returns>The error message that explains the reason for the exception.</returns>
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x000368B8 File Offset: 0x00034AB8
		public override string Message
		{
			get
			{
				if (this.message != null)
				{
					return this.message;
				}
				return base.Message;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x000368CF File Offset: 0x00034ACF
		internal string ResString
		{
			get
			{
				return this.res;
			}
		}

		// Token: 0x040004F5 RID: 1269
		private string res;

		// Token: 0x040004F6 RID: 1270
		private string[] args;

		// Token: 0x040004F7 RID: 1271
		private int lineNumber;

		// Token: 0x040004F8 RID: 1272
		private int linePosition;

		// Token: 0x040004F9 RID: 1273
		[OptionalField]
		private string sourceUri;

		// Token: 0x040004FA RID: 1274
		private string message;
	}
}

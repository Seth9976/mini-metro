using System;
using System.Resources;
using System.Runtime.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information about the schema exception.</summary>
	// Token: 0x02000271 RID: 625
	[Serializable]
	public class XmlSchemaException : SystemException
	{
		/// <summary>Constructs a new XmlSchemaException object with the given SerializationInfo and StreamingContext information that contains all the properties of the XmlSchemaException.</summary>
		/// <param name="info">SerializationInfo.</param>
		/// <param name="context">StreamingContext.</param>
		// Token: 0x06001D7F RID: 7551 RVA: 0x000A6320 File Offset: 0x000A4520
		protected XmlSchemaException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.res = (string)info.GetValue("res", typeof(string));
			this.args = (string[])info.GetValue("args", typeof(string[]));
			this.sourceUri = (string)info.GetValue("sourceUri", typeof(string));
			this.lineNumber = (int)info.GetValue("lineNumber", typeof(int));
			this.linePosition = (int)info.GetValue("linePosition", typeof(int));
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "version")
				{
					text = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this.message = XmlSchemaException.CreateMessage(this.res, this.args);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the XmlSchemaException properties into the SerializationInfo class for the given StreamingContext.</summary>
		/// <param name="info">The SerializationInfo. </param>
		/// <param name="context">The StreamingContext information. </param>
		// Token: 0x06001D80 RID: 7552 RVA: 0x000A6434 File Offset: 0x000A4634
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this.res);
			info.AddValue("args", this.args);
			info.AddValue("sourceUri", this.sourceUri);
			info.AddValue("lineNumber", this.lineNumber);
			info.AddValue("linePosition", this.linePosition);
			info.AddValue("version", "2.0");
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class.</summary>
		// Token: 0x06001D81 RID: 7553 RVA: 0x000A64AE File Offset: 0x000A46AE
		public XmlSchemaException()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified.</summary>
		/// <param name="message">A string description of the error condition.</param>
		// Token: 0x06001D82 RID: 7554 RVA: 0x000A64B7 File Offset: 0x000A46B7
		public XmlSchemaException(string message)
			: this(message, null, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message and original <see cref="T:System.Exception" /> object that caused this exception specified.</summary>
		/// <param name="message">A string description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		// Token: 0x06001D83 RID: 7555 RVA: 0x000A64C3 File Offset: 0x000A46C3
		public XmlSchemaException(string message, Exception innerException)
			: this(message, innerException, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified, and the original <see cref="T:System.Exception" /> object, line number, and line position of the XML that cause this exception specified.</summary>
		/// <param name="message">A string description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		/// <param name="lineNumber">The line number of the XML that caused this exception.</param>
		/// <param name="linePosition">The line position of the XML that caused this exception.</param>
		// Token: 0x06001D84 RID: 7556 RVA: 0x000A64CF File Offset: 0x000A46CF
		public XmlSchemaException(string message, Exception innerException, int lineNumber, int linePosition)
			: this((message == null) ? "A schema error occurred." : "{0}", new string[] { message }, innerException, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000A64F6 File Offset: 0x000A46F6
		internal XmlSchemaException(string res, string[] args)
			: this(res, args, null, null, 0, 0, null)
		{
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x000A6505 File Offset: 0x000A4705
		internal XmlSchemaException(string res, string arg)
			: this(res, new string[] { arg }, null, null, 0, 0, null)
		{
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x000A651D File Offset: 0x000A471D
		internal XmlSchemaException(string res, string arg, string sourceUri, int lineNumber, int linePosition)
			: this(res, new string[] { arg }, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000A6537 File Offset: 0x000A4737
		internal XmlSchemaException(string res, string sourceUri, int lineNumber, int linePosition)
			: this(res, null, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000A6547 File Offset: 0x000A4747
		internal XmlSchemaException(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
			: this(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x000A6558 File Offset: 0x000A4758
		internal XmlSchemaException(string res, XmlSchemaObject source)
			: this(res, null, source)
		{
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000A6563 File Offset: 0x000A4763
		internal XmlSchemaException(string res, string arg, XmlSchemaObject source)
			: this(res, new string[] { arg }, source)
		{
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x000A6577 File Offset: 0x000A4777
		internal XmlSchemaException(string res, string[] args, XmlSchemaObject source)
			: this(res, args, null, source.SourceUri, source.LineNumber, source.LinePosition, source)
		{
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x000A6598 File Offset: 0x000A4798
		internal XmlSchemaException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source)
			: base(XmlSchemaException.CreateMessage(res, args), innerException)
		{
			base.HResult = -2146231999;
			this.res = res;
			this.args = args;
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
			this.sourceSchemaObject = source;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x000A65EC File Offset: 0x000A47EC
		internal static string CreateMessage(string res, string[] args)
		{
			string text;
			try
			{
				text = Res.GetString(res, args);
			}
			catch (MissingManifestResourceException)
			{
				text = "UNKNOWN(" + res + ")";
			}
			return text;
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x000A662C File Offset: 0x000A482C
		internal string GetRes
		{
			get
			{
				return this.res;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x000A6634 File Offset: 0x000A4834
		internal string[] Args
		{
			get
			{
				return this.args;
			}
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) location of the schema that caused the exception.</summary>
		/// <returns>The URI location of the schema that caused the exception.</returns>
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x000A663C File Offset: 0x000A483C
		public string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
		}

		/// <summary>Gets the line number indicating where the error occurred.</summary>
		/// <returns>The line number indicating where the error occurred.</returns>
		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000A6644 File Offset: 0x000A4844
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred.</summary>
		/// <returns>The line position indicating where the error occurred.</returns>
		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x000A664C File Offset: 0x000A484C
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>The XmlSchemaObject that produced the XmlSchemaException.</summary>
		/// <returns>A valid object instance represents a structural validation error in the XML Schema Object Model (SOM).</returns>
		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x000A6654 File Offset: 0x000A4854
		public XmlSchemaObject SourceSchemaObject
		{
			get
			{
				return this.sourceSchemaObject;
			}
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000A665C File Offset: 0x000A485C
		internal void SetSource(string sourceUri, int lineNumber, int linePosition)
		{
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x000A6673 File Offset: 0x000A4873
		internal void SetSchemaObject(XmlSchemaObject source)
		{
			this.sourceSchemaObject = source;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000A667C File Offset: 0x000A487C
		internal void SetSource(XmlSchemaObject source)
		{
			this.sourceSchemaObject = source;
			this.sourceUri = source.SourceUri;
			this.lineNumber = source.LineNumber;
			this.linePosition = source.LinePosition;
		}

		/// <summary>Gets the description of the error condition of this exception.</summary>
		/// <returns>The description of the error condition of this exception.</returns>
		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x000A66A9 File Offset: 0x000A48A9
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

		// Token: 0x04000CE6 RID: 3302
		private string res;

		// Token: 0x04000CE7 RID: 3303
		private string[] args;

		// Token: 0x04000CE8 RID: 3304
		private string sourceUri;

		// Token: 0x04000CE9 RID: 3305
		private int lineNumber;

		// Token: 0x04000CEA RID: 3306
		private int linePosition;

		// Token: 0x04000CEB RID: 3307
		[NonSerialized]
		private XmlSchemaObject sourceSchemaObject;

		// Token: 0x04000CEC RID: 3308
		private string message;
	}
}

using System;
using System.Resources;
using System.Runtime.Serialization;

namespace System.Xml.XPath
{
	/// <summary>Provides the exception thrown when an error occurs while processing an XPath expression. </summary>
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class XPathException : SystemException
	{
		/// <summary>Uses the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects to initialize a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains all the properties of an <see cref="T:System.Xml.XPath.XPathException" />. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object. </param>
		// Token: 0x06000C3F RID: 3135 RVA: 0x00037500 File Offset: 0x00035700
		protected XPathException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.res = (string)info.GetValue("res", typeof(string));
			this.args = (string[])info.GetValue("args", typeof(string[]));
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
				this.message = XPathException.CreateMessage(this.res, this.args);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the <see cref="T:System.Xml.XPath.XPathException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the specified <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x06000C40 RID: 3136 RVA: 0x000375B1 File Offset: 0x000357B1
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this.res);
			info.AddValue("args", this.args);
			info.AddValue("version", "2.0");
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		// Token: 0x06000C41 RID: 3137 RVA: 0x000375ED File Offset: 0x000357ED
		public XPathException()
			: this(string.Empty, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class using the specified exception message and <see cref="T:System.Exception" /> object.</summary>
		/// <param name="message">The description of the error condition. </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that threw the <see cref="T:System.Xml.XPath.XPathException" />, if any. This value can be null. </param>
		// Token: 0x06000C42 RID: 3138 RVA: 0x000375FB File Offset: 0x000357FB
		public XPathException(string message, Exception innerException)
			: this("{0}", new string[] { message }, innerException)
		{
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00037613 File Offset: 0x00035813
		internal static XPathException Create(string res)
		{
			return new XPathException(res, null);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0003761C File Offset: 0x0003581C
		internal static XPathException Create(string res, string arg)
		{
			return new XPathException(res, new string[] { arg });
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0003762E File Offset: 0x0003582E
		internal static XPathException Create(string res, string arg, string arg2)
		{
			return new XPathException(res, new string[] { arg, arg2 });
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00037644 File Offset: 0x00035844
		private XPathException(string res, string[] args)
			: this(res, args, null)
		{
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0003764F File Offset: 0x0003584F
		private XPathException(string res, string[] args, Exception inner)
			: base(XPathException.CreateMessage(res, args), inner)
		{
			base.HResult = -2146231997;
			this.res = res;
			this.args = args;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00037678 File Offset: 0x00035878
		private static string CreateMessage(string res, string[] args)
		{
			string text2;
			try
			{
				string text = Res.GetString(res, args);
				if (text == null)
				{
					text = "UNKNOWN(" + res + ")";
				}
				text2 = text;
			}
			catch (MissingManifestResourceException)
			{
				text2 = "UNKNOWN(" + res + ")";
			}
			return text2;
		}

		/// <summary>Gets the description of the error condition for this exception.</summary>
		/// <returns>The string description of the error condition for this exception.</returns>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x000376CC File Offset: 0x000358CC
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

		// Token: 0x04000532 RID: 1330
		private string res;

		// Token: 0x04000533 RID: 1331
		private string[] args;

		// Token: 0x04000534 RID: 1332
		private string message;
	}
}

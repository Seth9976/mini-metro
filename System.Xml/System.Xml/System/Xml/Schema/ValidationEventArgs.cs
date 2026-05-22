using System;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information related to the ValidationEventHandler.</summary>
	// Token: 0x02000243 RID: 579
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x06001B80 RID: 7040 RVA: 0x000A00BB File Offset: 0x0009E2BB
		internal ValidationEventArgs(XmlSchemaException ex)
		{
			this.ex = ex;
			this.severity = XmlSeverityType.Error;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000A00D1 File Offset: 0x0009E2D1
		internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
		{
			this.ex = ex;
			this.severity = severity;
		}

		/// <summary>Gets the severity of the validation event.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSeverityType" /> value representing the severity of the validation event.</returns>
		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x000A00E7 File Offset: 0x0009E2E7
		public XmlSeverityType Severity
		{
			get
			{
				return this.severity;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaException" /> associated with the validation event.</summary>
		/// <returns>The XmlSchemaException associated with the validation event.</returns>
		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000A00EF File Offset: 0x0009E2EF
		public XmlSchemaException Exception
		{
			get
			{
				return this.ex;
			}
		}

		/// <summary>Gets the text description corresponding to the validation event.</summary>
		/// <returns>The text description.</returns>
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x000A00F7 File Offset: 0x0009E2F7
		public string Message
		{
			get
			{
				return this.ex.Message;
			}
		}

		// Token: 0x04000BCB RID: 3019
		private XmlSchemaException ex;

		// Token: 0x04000BCC RID: 3020
		private XmlSeverityType severity;
	}
}

using System;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event.</summary>
	// Token: 0x02000192 RID: 402
	public class XmlAttributeEventArgs : EventArgs
	{
		// Token: 0x060015FA RID: 5626 RVA: 0x00080C94 File Offset: 0x0007EE94
		internal XmlAttributeEventArgs(XmlAttribute attr, int lineNumber, int linePosition, object o, string qnames)
		{
			this.attr = attr;
			this.o = o;
			this.qnames = qnames;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object being deserialized.</summary>
		/// <returns>The object being deserialized.</returns>
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x00080CC1 File Offset: 0x0007EEC1
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets an object that represents the unknown XML attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlAttribute" /> that represents the unknown XML attribute.</returns>
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x00080CC9 File Offset: 0x0007EEC9
		public XmlAttribute Attr
		{
			get
			{
				return this.attr;
			}
		}

		/// <summary>Gets the line number of the unknown XML attribute.</summary>
		/// <returns>The line number of the unknown XML attribute.</returns>
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x00080CD1 File Offset: 0x0007EED1
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the position in the line of the unknown XML attribute.</summary>
		/// <returns>The position number of the unknown XML attribute.</returns>
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00080CD9 File Offset: 0x0007EED9
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets a comma-delimited list of XML attribute names expected to be in an XML document instance.</summary>
		/// <returns>A comma-delimited list of XML attribute names. Each name is in the following format: <paramref name="namespace" />:<paramref name="name" />.</returns>
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00080CE1 File Offset: 0x0007EEE1
		public string ExpectedAttributes
		{
			get
			{
				if (this.qnames != null)
				{
					return this.qnames;
				}
				return string.Empty;
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlAttributeEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400084B RID: 2123
		private object o;

		// Token: 0x0400084C RID: 2124
		private XmlAttribute attr;

		// Token: 0x0400084D RID: 2125
		private string qnames;

		// Token: 0x0400084E RID: 2126
		private int lineNumber;

		// Token: 0x0400084F RID: 2127
		private int linePosition;
	}
}

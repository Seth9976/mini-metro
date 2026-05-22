using System;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event.</summary>
	// Token: 0x02000194 RID: 404
	public class XmlElementEventArgs : EventArgs
	{
		// Token: 0x06001605 RID: 5637 RVA: 0x00080CF7 File Offset: 0x0007EEF7
		internal XmlElementEventArgs(XmlElement elem, int lineNumber, int linePosition, object o, string qnames)
		{
			this.elem = elem;
			this.o = o;
			this.qnames = qnames;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is deserializing.</summary>
		/// <returns>The object that is being deserialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00080D24 File Offset: 0x0007EF24
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the object that represents the unknown XML element.</summary>
		/// <returns>The object that represents the unknown XML element.</returns>
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x00080D2C File Offset: 0x0007EF2C
		public XmlElement Element
		{
			get
			{
				return this.elem;
			}
		}

		/// <summary>Gets the line number where the unknown element was encountered if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />.</summary>
		/// <returns>The line number where the unknown element was encountered if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />; otherwise, -1.</returns>
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x00080D34 File Offset: 0x0007EF34
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the place in the line where the unknown element occurs if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />.</summary>
		/// <returns>The number in the line where the unknown element occurs if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />; otherwise, -1.</returns>
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00080D3C File Offset: 0x0007EF3C
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets a comma-delimited list of XML element names expected to be in an XML document instance.</summary>
		/// <returns>A comma-delimited list of XML element names. Each name is in the following format: <paramref name="namespace" />:<paramref name="name" />.</returns>
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x00080D44 File Offset: 0x0007EF44
		public string ExpectedElements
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

		// Token: 0x0600160B RID: 5643 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlElementEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000850 RID: 2128
		private object o;

		// Token: 0x04000851 RID: 2129
		private XmlElement elem;

		// Token: 0x04000852 RID: 2130
		private string qnames;

		// Token: 0x04000853 RID: 2131
		private int lineNumber;

		// Token: 0x04000854 RID: 2132
		private int linePosition;
	}
}

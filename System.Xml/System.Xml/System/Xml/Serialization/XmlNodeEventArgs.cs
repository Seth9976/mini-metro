using System;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event.</summary>
	// Token: 0x02000196 RID: 406
	public class XmlNodeEventArgs : EventArgs
	{
		// Token: 0x06001610 RID: 5648 RVA: 0x00080D5A File Offset: 0x0007EF5A
		internal XmlNodeEventArgs(XmlNode xmlNode, int lineNumber, int linePosition, object o)
		{
			this.o = o;
			this.xmlNode = xmlNode;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object being deserialized.</summary>
		/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00080D7F File Offset: 0x0007EF7F
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the type of the XML node being deserialized.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNodeType" /> that represents the XML node being deserialized.</returns>
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00080D87 File Offset: 0x0007EF87
		public XmlNodeType NodeType
		{
			get
			{
				return this.xmlNode.NodeType;
			}
		}

		/// <summary>Gets the name of the XML node being deserialized.</summary>
		/// <returns>The name of the node being deserialized.</returns>
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x00080D94 File Offset: 0x0007EF94
		public string Name
		{
			get
			{
				return this.xmlNode.Name;
			}
		}

		/// <summary>Gets the XML local name of the XML node being deserialized.</summary>
		/// <returns>The XML local name of the node being deserialized.</returns>
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x00080DA1 File Offset: 0x0007EFA1
		public string LocalName
		{
			get
			{
				return this.xmlNode.LocalName;
			}
		}

		/// <summary>Gets the namespace URI that is associated with the XML node being deserialized.</summary>
		/// <returns>The namespace URI that is associated with the XML node being deserialized.</returns>
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x00080DAE File Offset: 0x0007EFAE
		public string NamespaceURI
		{
			get
			{
				return this.xmlNode.NamespaceURI;
			}
		}

		/// <summary>Gets the text of the XML node being deserialized.</summary>
		/// <returns>The text of the XML node being deserialized.</returns>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x00080DBB File Offset: 0x0007EFBB
		public string Text
		{
			get
			{
				return this.xmlNode.Value;
			}
		}

		/// <summary>Gets the line number of the unknown XML node.</summary>
		/// <returns>The line number of the unknown XML node.</returns>
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x00080DC8 File Offset: 0x0007EFC8
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the position in the line of the unknown XML node.</summary>
		/// <returns>The position number of the unknown XML node.</returns>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x00080DD0 File Offset: 0x0007EFD0
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlNodeEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000855 RID: 2133
		private object o;

		// Token: 0x04000856 RID: 2134
		private XmlNode xmlNode;

		// Token: 0x04000857 RID: 2135
		private int lineNumber;

		// Token: 0x04000858 RID: 2136
		private int linePosition;
	}
}

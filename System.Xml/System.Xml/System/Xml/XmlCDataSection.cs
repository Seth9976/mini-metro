using System;

namespace System.Xml
{
	/// <summary>Represents a CDATA section.</summary>
	// Token: 0x02000089 RID: 137
	public class XmlCDataSection : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlCDataSection" /> class.</summary>
		/// <param name="data">
		///   <see cref="T:System.String" /> that contains character data.</param>
		/// <param name="doc">
		///   <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x0600080C RID: 2060 RVA: 0x000261A8 File Offset: 0x000243A8
		protected internal XmlCDataSection(string data, XmlDocument doc)
			: base(data, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For CDATA nodes, the name is #cdata-section.</returns>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x000261B2 File Offset: 0x000243B2
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For CDATA nodes, the local name is #cdata-section.</returns>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x000261B2 File Offset: 0x000243B2
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type. For CDATA nodes, the value is XmlNodeType.CDATA.</returns>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x000261BF File Offset: 0x000243BF
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.CDATA;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000261C4 File Offset: 0x000243C4
		public override XmlNode ParentNode
		{
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return null;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode xmlNode = this.parentNode.parentNode;
				while (xmlNode.IsText)
				{
					xmlNode = xmlNode.parentNode;
				}
				return xmlNode;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. Because CDATA nodes do not have children, regardless of the parameter setting, the cloned node will always include the data content. </param>
		// Token: 0x06000811 RID: 2065 RVA: 0x00026218 File Offset: 0x00024418
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateCDataSection(this.Data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000812 RID: 2066 RVA: 0x0002622B File Offset: 0x0002442B
		public override void WriteTo(XmlWriter w)
		{
			w.WriteCData(this.Data);
		}

		/// <summary>Saves the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000813 RID: 2067 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}
	}
}

using System;

namespace System.Xml
{
	/// <summary>Represents white space in element content.</summary>
	// Token: 0x020000AB RID: 171
	public class XmlWhitespace : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlWhitespace" /> class.</summary>
		/// <param name="strData">The white space characters of the node.</param>
		/// <param name="doc">The <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x06000A52 RID: 2642 RVA: 0x0002D835 File Offset: 0x0002BA35
		protected internal XmlWhitespace(string strData, XmlDocument doc)
			: base(strData, doc)
		{
			if (!doc.IsLoading && !base.CheckOnData(strData))
			{
				throw new ArgumentException(Res.GetString("The string for white space contains an invalid character."));
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For XmlWhitespace nodes, this property returns #whitespace.</returns>
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0002DA99 File Offset: 0x0002BC99
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For XmlWhitespace nodes, this property returns #whitespace.</returns>
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0002DA99 File Offset: 0x0002BC99
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>For XmlWhitespace nodes, the value is <see cref="F:System.Xml.XmlNodeType.Whitespace" />.</returns>
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0002DAA6 File Offset: 0x0002BCA6
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Whitespace;
			}
		}

		/// <summary>Gets the parent of the current node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> parent node of the current node.</returns>
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0002DAAC File Offset: 0x0002BCAC
		public override XmlNode ParentNode
		{
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return base.ParentNode;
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

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The white space characters found in the node.</returns>
		/// <exception cref="T:System.ArgumentException">Setting <see cref="P:System.Xml.XmlWhitespace.Value" /> to invalid white space characters. </exception>
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00026249 File Offset: 0x00024449
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0002D8E0 File Offset: 0x0002BAE0
		public override string Value
		{
			get
			{
				return this.Data;
			}
			set
			{
				if (base.CheckOnData(value))
				{
					this.Data = value;
					return;
				}
				throw new ArgumentException(Res.GetString("The string for white space contains an invalid character."));
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. For white space nodes, the cloned node always includes the data value, regardless of the parameter setting. </param>
		// Token: 0x06000A59 RID: 2649 RVA: 0x0002DB05 File Offset: 0x0002BD05
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateWhitespace(this.Data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see cref="T:System.Xml.XmlWriter" /> to which you want to save.</param>
		// Token: 0x06000A5A RID: 2650 RVA: 0x0002DB18 File Offset: 0x0002BD18
		public override void WriteTo(XmlWriter w)
		{
			w.WriteWhitespace(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see cref="T:System.Xml.XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A5B RID: 2651 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}
	}
}

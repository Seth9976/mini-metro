using System;

namespace System.Xml
{
	/// <summary>Represents white space between markup in a mixed content node or white space within an xml:space= 'preserve' scope. This is also referred to as significant white space.</summary>
	// Token: 0x020000A8 RID: 168
	public class XmlSignificantWhitespace : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlSignificantWhitespace" /> class.</summary>
		/// <param name="strData">The white space characters of the node.</param>
		/// <param name="doc">The <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x06000A31 RID: 2609 RVA: 0x0002D835 File Offset: 0x0002BA35
		protected internal XmlSignificantWhitespace(string strData, XmlDocument doc)
			: base(strData, doc)
		{
			if (!doc.IsLoading && !base.CheckOnData(strData))
			{
				throw new ArgumentException(Res.GetString("The string for white space contains an invalid character."));
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For XmlSignificantWhitespace nodes, this property returns #significant-whitespace.</returns>
		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0002D860 File Offset: 0x0002BA60
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strSignificantWhitespaceName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For XmlSignificantWhitespace nodes, this property returns #significant-whitespace.</returns>
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0002D860 File Offset: 0x0002BA60
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strSignificantWhitespaceName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For XmlSignificantWhitespace nodes, this value is XmlNodeType.SignificantWhitespace.</returns>
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002D86D File Offset: 0x0002BA6D
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.SignificantWhitespace;
			}
		}

		/// <summary>Gets the parent of the current node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> parent node of the current node.</returns>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0002D874 File Offset: 0x0002BA74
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

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. For significant white space nodes, the cloned node always includes the data value, regardless of the parameter setting. </param>
		// Token: 0x06000A36 RID: 2614 RVA: 0x0002D8CD File Offset: 0x0002BACD
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateSignificantWhitespace(this.Data);
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The white space characters found in the node.</returns>
		/// <exception cref="T:System.ArgumentException">Setting Value to invalid white space characters. </exception>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00026249 File Offset: 0x00024449
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0002D8E0 File Offset: 0x0002BAE0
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

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A39 RID: 2617 RVA: 0x0002D902 File Offset: 0x0002BB02
		public override void WriteTo(XmlWriter w)
		{
			w.WriteString(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A3A RID: 2618 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}
	}
}

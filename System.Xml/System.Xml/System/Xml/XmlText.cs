using System;

namespace System.Xml
{
	/// <summary>Represents the text content of an element or attribute.</summary>
	// Token: 0x020000A9 RID: 169
	public class XmlText : XmlCharacterData
	{
		// Token: 0x06000A3C RID: 2620 RVA: 0x0002D910 File Offset: 0x0002BB10
		internal XmlText(string strData)
			: this(strData, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlText" /> class.</summary>
		/// <param name="strData">The content of the node; see the <see cref="P:System.Xml.XmlText.Value" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06000A3D RID: 2621 RVA: 0x000261A8 File Offset: 0x000243A8
		protected internal XmlText(string strData, XmlDocument doc)
			: base(strData, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For text nodes, this property returns #text.</returns>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0002D91A File Offset: 0x0002BB1A
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For text nodes, this property returns #text.</returns>
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0002D91A File Offset: 0x0002BB1A
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For text nodes, this value is XmlNodeType.Text.</returns>
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Text;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0002D92C File Offset: 0x0002BB2C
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
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. </param>
		// Token: 0x06000A42 RID: 2626 RVA: 0x0002D980 File Offset: 0x0002BB80
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateTextNode(this.Data);
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The content of the text node.</returns>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00026249 File Offset: 0x00024449
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x0002D994 File Offset: 0x0002BB94
		public override string Value
		{
			get
			{
				return this.Data;
			}
			set
			{
				this.Data = value;
				XmlNode parentNode = this.parentNode;
				if (parentNode != null && parentNode.NodeType == XmlNodeType.Attribute)
				{
					XmlUnspecifiedAttribute xmlUnspecifiedAttribute = parentNode as XmlUnspecifiedAttribute;
					if (xmlUnspecifiedAttribute != null && !xmlUnspecifiedAttribute.Specified)
					{
						xmlUnspecifiedAttribute.SetSpecified(true);
					}
				}
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A45 RID: 2629 RVA: 0x0002D902 File Offset: 0x0002BB02
		public override void WriteTo(XmlWriter w)
		{
			w.WriteString(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. XmlText nodes do not have children, so this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A46 RID: 2630 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}
	}
}

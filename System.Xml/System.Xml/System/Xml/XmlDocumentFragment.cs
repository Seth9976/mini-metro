using System;

namespace System.Xml
{
	/// <summary>Represents a lightweight object that is useful for tree insert operations.</summary>
	// Token: 0x02000090 RID: 144
	public class XmlDocumentFragment : XmlNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlDocumentFragment" /> class.</summary>
		/// <param name="ownerDocument">The XML document that is the source of the fragment.</param>
		// Token: 0x0600089D RID: 2205 RVA: 0x00027A48 File Offset: 0x00025C48
		protected internal XmlDocumentFragment(XmlDocument ownerDocument)
		{
			if (ownerDocument == null)
			{
				throw new ArgumentException(Res.GetString("Cannot create a node without an owner document."));
			}
			this.parentNode = ownerDocument;
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For XmlDocumentFragment, the name is #document-fragment.</returns>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00027A6A File Offset: 0x00025C6A
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For XmlDocumentFragment nodes, the local name is #document-fragment.</returns>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00027A6A File Offset: 0x00025C6A
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For XmlDocumentFragment nodes, this value is XmlNodeType.DocumentFragment.</returns>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00027A77 File Offset: 0x00025C77
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentFragment;
			}
		}

		/// <summary>Gets the parent of this node (for nodes that can have parents).</summary>
		/// <returns>The parent of this node.For XmlDocumentFragment nodes, this property is always null.</returns>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public override XmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlDocument" /> to which this node belongs.</summary>
		/// <returns>The XmlDocument to which this node belongs.</returns>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00027A7B File Offset: 0x00025C7B
		public override XmlDocument OwnerDocument
		{
			get
			{
				return (XmlDocument)this.parentNode;
			}
		}

		/// <summary>Gets or sets the markup representing the children of this node.</summary>
		/// <returns>The markup of the children of this node.</returns>
		/// <exception cref="T:System.Xml.XmlException">The XML specified when setting this property is not well-formed. </exception>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x000275D9 File Offset: 0x000257D9
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00027A88 File Offset: 0x00025C88
		public override string InnerXml
		{
			get
			{
				return base.InnerXml;
			}
			set
			{
				this.RemoveAll();
				new XmlLoader().ParsePartialContent(this, value, XmlNodeType.Element);
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. </param>
		// Token: 0x060008A5 RID: 2213 RVA: 0x00027AA0 File Offset: 0x00025CA0
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlDocumentFragment xmlDocumentFragment = ownerDocument.CreateDocumentFragment();
			if (deep)
			{
				xmlDocumentFragment.CopyChildren(ownerDocument, this, deep);
			}
			return xmlDocumentFragment;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00027AC8 File Offset: 0x00025CC8
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00027AD0 File Offset: 0x00025CD0
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00027ADC File Offset: 0x00025CDC
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			case XmlNodeType.XmlDeclaration:
			{
				XmlNode firstChild = this.FirstChild;
				return firstChild == null || firstChild.NodeType != XmlNodeType.XmlDeclaration;
			}
			}
			return false;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00027B52 File Offset: 0x00025D52
		internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || (refChild == null && this.LastNode == null);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00027B6E File Offset: 0x00025D6E
		internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || refChild == null || refChild == this.FirstChild;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008AC RID: 2220 RVA: 0x000275EA File Offset: 0x000257EA
		public override void WriteTo(XmlWriter w)
		{
			this.WriteContentTo(w);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008AD RID: 2221 RVA: 0x00027B8C File Offset: 0x00025D8C
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				((XmlNode)obj).WriteTo(w);
			}
		}

		// Token: 0x040003D9 RID: 985
		private XmlLinkedNode lastChild;
	}
}

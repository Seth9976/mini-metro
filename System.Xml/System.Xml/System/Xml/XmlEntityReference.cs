using System;

namespace System.Xml
{
	/// <summary>Represents an entity reference node.</summary>
	// Token: 0x02000095 RID: 149
	public class XmlEntityReference : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlEntityReference" /> class.</summary>
		/// <param name="name">The name of the entity reference; see the <see cref="P:System.Xml.XmlEntityReference.Name" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x060008FD RID: 2301 RVA: 0x00028484 File Offset: 0x00026684
		protected internal XmlEntityReference(string name, XmlDocument doc)
			: base(doc)
		{
			if (!doc.IsLoading && name.Length > 0 && name[0] == '#')
			{
				throw new ArgumentException(Res.GetString("Cannot create an 'EntityReference' node with a name starting with '#'."));
			}
			this.name = doc.NameTable.Add(name);
			doc.fEntRefNodesPresent = true;
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity referenced.</returns>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x000284DD File Offset: 0x000266DD
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For XmlEntityReference nodes, this property returns the name of the entity referenced.</returns>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x000284DD File Offset: 0x000266DD
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value of the node. For XmlEntityReference nodes, this property returns null.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">Setting the property. </exception>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0000A0F7 File Offset: 0x000082F7
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x000284E5 File Offset: 0x000266E5
		public override string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("'EntityReference' nodes have no support for setting value."));
			}
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For XmlEntityReference nodes, the value is XmlNodeType.EntityReference.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x000284F6 File Offset: 0x000266F6
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.EntityReference;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. For XmlEntityReference nodes, this method always returns an entity reference node with no children. The replacement text is set when the node is inserted into a parent. </param>
		// Token: 0x06000903 RID: 2307 RVA: 0x000284F9 File Offset: 0x000266F9
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateEntityReference(this.name);
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>true if the node is read-only; otherwise false.Because XmlEntityReference nodes are read-only, this property always returns true.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0002850C File Offset: 0x0002670C
		internal override void SetParent(XmlNode node)
		{
			base.SetParent(node);
			if (this.LastNode == null && node != null && node != this.OwnerDocument)
			{
				new XmlLoader().ExpandEntityReference(this);
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00028534 File Offset: 0x00026734
		internal override void SetParentForLoad(XmlNode node)
		{
			this.SetParent(node);
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002853D File Offset: 0x0002673D
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x00028545 File Offset: 0x00026745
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

		// Token: 0x0600090A RID: 2314 RVA: 0x00028550 File Offset: 0x00026750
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
			}
			return false;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x0600090B RID: 2315 RVA: 0x000285A2 File Offset: 0x000267A2
		public override void WriteTo(XmlWriter w)
		{
			w.WriteEntityRef(this.name);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x0600090C RID: 2316 RVA: 0x000285B0 File Offset: 0x000267B0
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				((XmlNode)obj).WriteTo(w);
			}
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00028604 File Offset: 0x00026804
		public override string BaseURI
		{
			get
			{
				return this.OwnerDocument.BaseURI;
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00028614 File Offset: 0x00026814
		private string ConstructBaseURI(string baseURI, string systemId)
		{
			if (baseURI == null)
			{
				return systemId;
			}
			int num = baseURI.LastIndexOf('/') + 1;
			string text = baseURI;
			if (num > 0 && num < baseURI.Length)
			{
				text = baseURI.Substring(0, num);
			}
			else if (num == 0)
			{
				text += "\\";
			}
			return text + systemId.Replace('\\', '/');
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0002866C File Offset: 0x0002686C
		internal string ChildBaseURI
		{
			get
			{
				XmlEntity entityNode = this.OwnerDocument.GetEntityNode(this.name);
				if (entityNode == null)
				{
					return string.Empty;
				}
				if (entityNode.SystemId != null && entityNode.SystemId.Length > 0)
				{
					return this.ConstructBaseURI(entityNode.BaseURI, entityNode.SystemId);
				}
				return entityNode.BaseURI;
			}
		}

		// Token: 0x040003ED RID: 1005
		private string name;

		// Token: 0x040003EE RID: 1006
		private XmlLinkedNode lastChild;
	}
}

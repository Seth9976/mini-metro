using System;

namespace System.Xml
{
	/// <summary>Represents an entity declaration, such as &lt;!ENTITY... &gt;.</summary>
	// Token: 0x02000094 RID: 148
	public class XmlEntity : XmlNode
	{
		// Token: 0x060008E9 RID: 2281 RVA: 0x00028384 File Offset: 0x00026584
		internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc)
			: base(doc)
		{
			this.name = doc.NameTable.Add(name);
			this.publicId = publicId;
			this.systemId = systemId;
			this.notationName = notationName;
			this.unparsedReplacementStr = strdata;
			this.childrenFoliating = false;
		}

		/// <summary>Creates a duplicate of this node. Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</summary>
		/// <returns>Returns a copy of the <see cref="T:System.Xml.XmlNode" /> from which the method is called.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself.</param>
		/// <exception cref="T:System.InvalidOperationException">Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</exception>
		// Token: 0x060008EA RID: 2282 RVA: 0x000283D1 File Offset: 0x000265D1
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(Res.GetString("'Entity' and 'Notation' nodes cannot be cloned."));
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>true if the node is read-only; otherwise false.Because XmlEntity nodes are read-only, this property always returns true.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity.</returns>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x000283E2 File Offset: 0x000265E2
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the name of the node without the namespace prefix.</summary>
		/// <returns>For XmlEntity nodes, this property returns the name of the entity.</returns>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x000283E2 File Offset: 0x000265E2
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the concatenated values of the entity node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x0002830E File Offset: 0x0002650E
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x000283EA File Offset: 0x000265EA
		public override string InnerText
		{
			get
			{
				return base.InnerText;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("The 'InnerText' of an 'Entity' node is read-only and cannot be set."));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x000283FB File Offset: 0x000265FB
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00028425 File Offset: 0x00026625
		internal override XmlLinkedNode LastNode
		{
			get
			{
				if (this.lastChild == null && !this.childrenFoliating)
				{
					this.childrenFoliating = true;
					new XmlLoader().ExpandEntity(this);
				}
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0002842E File Offset: 0x0002662E
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return type == XmlNodeType.Text || type == XmlNodeType.Element || type == XmlNodeType.ProcessingInstruction || type == XmlNodeType.Comment || type == XmlNodeType.CDATA || type == XmlNodeType.Whitespace || type == XmlNodeType.SignificantWhitespace || type == XmlNodeType.EntityReference;
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For XmlEntity nodes, the value is XmlNodeType.Entity.</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00028454 File Offset: 0x00026654
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Entity;
			}
		}

		/// <summary>Gets the value of the system identifier on the entity declaration.</summary>
		/// <returns>The system identifier on the entity. If there is no system identifier, null is returned.</returns>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00028457 File Offset: 0x00026657
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		/// <summary>Gets the markup representing this node and all its children.</summary>
		/// <returns>For XmlEntity nodes, String.Empty is returned.</returns>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0000A142 File Offset: 0x00008342
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets the markup representing the children of this node.</summary>
		/// <returns>For XmlEntity nodes, String.Empty is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0000A142 File Offset: 0x00008342
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0002845F File Offset: 0x0002665F
		public override string InnerXml
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Cannot set the 'InnerXml' for the current node because it is either read-only or cannot have children."));
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />. For XmlEntity nodes, this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008F9 RID: 2297 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For XmlEntity nodes, this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008FA RID: 2298 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00028470 File Offset: 0x00026670
		public override string BaseURI
		{
			get
			{
				return this.baseURI;
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00028478 File Offset: 0x00026678
		internal void SetBaseURI(string inBaseURI)
		{
			this.baseURI = inBaseURI;
		}

		// Token: 0x040003E5 RID: 997
		private string publicId;

		// Token: 0x040003E6 RID: 998
		private string systemId;

		// Token: 0x040003E7 RID: 999
		private string notationName;

		// Token: 0x040003E8 RID: 1000
		private string name;

		// Token: 0x040003E9 RID: 1001
		private string unparsedReplacementStr;

		// Token: 0x040003EA RID: 1002
		private string baseURI;

		// Token: 0x040003EB RID: 1003
		private XmlLinkedNode lastChild;

		// Token: 0x040003EC RID: 1004
		private bool childrenFoliating;
	}
}

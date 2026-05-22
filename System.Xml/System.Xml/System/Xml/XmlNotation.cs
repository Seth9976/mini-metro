using System;

namespace System.Xml
{
	/// <summary>Represents a notation declaration, such as &lt;!NOTATION... &gt;.</summary>
	// Token: 0x020000A6 RID: 166
	public class XmlNotation : XmlNode
	{
		// Token: 0x06000A1A RID: 2586 RVA: 0x0002D753 File Offset: 0x0002B953
		internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc)
			: base(doc)
		{
			this.name = doc.NameTable.Add(name);
			this.publicId = publicId;
			this.systemId = systemId;
		}

		/// <summary>Gets the name of the current node.</summary>
		/// <returns>The name of the notation.</returns>
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0002D77E File Offset: 0x0002B97E
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the name of the current node without the namespace prefix.</summary>
		/// <returns>For XmlNotation nodes, this property returns the name of the notation.</returns>
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002D77E File Offset: 0x0002B97E
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type. For XmlNotation nodes, the value is XmlNodeType.Notation.</returns>
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00002E04 File Offset: 0x00001004
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Notation;
			}
		}

		/// <summary>Creates a duplicate of this node. Notation nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlNotation" /> object throws an exception.</summary>
		/// <returns>Returns a <see cref="T:System.Xml.XmlNode" /> copy of the node from which the method is called.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself.</param>
		/// <exception cref="T:System.InvalidOperationException">Notation nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlNotation" /> object throws an exception.</exception>
		// Token: 0x06000A1E RID: 2590 RVA: 0x000283D1 File Offset: 0x000265D1
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(Res.GetString("'Entity' and 'Notation' nodes cannot be cloned."));
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>true if the node is read-only; otherwise false.Because XmlNotation nodes are read-only, this property always returns true.</returns>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the markup representing this node and all its children.</summary>
		/// <returns>For XmlNotation nodes, String.Empty is returned.</returns>
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0000A142 File Offset: 0x00008342
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets the markup representing the children of this node.</summary>
		/// <returns>For XmlNotation nodes, String.Empty is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0000A142 File Offset: 0x00008342
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0002845F File Offset: 0x0002665F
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

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />. This method has no effect on XmlNotation nodes.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A23 RID: 2595 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. This method has no effect on XmlNotation nodes.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06000A24 RID: 2596 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x0400042B RID: 1067
		private string publicId;

		// Token: 0x0400042C RID: 1068
		private string systemId;

		// Token: 0x0400042D RID: 1069
		private string name;
	}
}

using System;
using System.Xml.Schema;

namespace System.Xml
{
	/// <summary>Represents the document type declaration.</summary>
	// Token: 0x02000091 RID: 145
	public class XmlDocumentType : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlDocumentType" /> class.</summary>
		/// <param name="name">The qualified name; see the <see cref="P:System.Xml.XmlDocumentType.Name" /> property.</param>
		/// <param name="publicId">The public identifier; see the <see cref="P:System.Xml.XmlDocumentType.PublicId" /> property.</param>
		/// <param name="systemId">The system identifier; see the <see cref="P:System.Xml.XmlDocumentType.SystemId" /> property.</param>
		/// <param name="internalSubset">The DTD internal subset; see the <see cref="P:System.Xml.XmlDocumentType.InternalSubset" /> property.</param>
		/// <param name="doc">The parent document.</param>
		// Token: 0x060008AE RID: 2222 RVA: 0x00027BE0 File Offset: 0x00025DE0
		protected internal XmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc)
			: base(doc)
		{
			this.name = name;
			this.publicId = publicId;
			this.systemId = systemId;
			this.namespaces = true;
			this.internalSubset = internalSubset;
			if (!doc.IsLoading)
			{
				doc.IsLoading = true;
				new XmlLoader().ParseDocumentType(this);
				doc.IsLoading = false;
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00027C3D File Offset: 0x00025E3D
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00027C3D File Offset: 0x00025E3D
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For DocumentType nodes, this value is XmlNodeType.DocumentType.</returns>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00027C45 File Offset: 0x00025E45
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentType;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. For document type nodes, the cloned node always includes the subtree, regardless of the parameter setting. </param>
		// Token: 0x060008B2 RID: 2226 RVA: 0x00027C49 File Offset: 0x00025E49
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateDocumentType(this.name, this.publicId, this.systemId, this.internalSubset);
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>true if the node is read-only; otherwise false.Because DocumentType nodes are read-only, this property always returns true.</returns>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlEntity" /> nodes declared in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the XmlEntity nodes. The returned XmlNamedNodeMap is read-only.</returns>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00027C6E File Offset: 0x00025E6E
		public XmlNamedNodeMap Entities
		{
			get
			{
				if (this.entities == null)
				{
					this.entities = new XmlNamedNodeMap(this);
				}
				return this.entities;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlNotation" /> nodes present in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the XmlNotation nodes. The returned XmlNamedNodeMap is read-only.</returns>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00027C8A File Offset: 0x00025E8A
		public XmlNamedNodeMap Notations
		{
			get
			{
				if (this.notations == null)
				{
					this.notations = new XmlNamedNodeMap(this);
				}
				return this.notations;
			}
		}

		/// <summary>Gets the value of the public identifier on the DOCTYPE declaration.</summary>
		/// <returns>The public identifier on the DOCTYPE. If there is no public identifier, null is returned.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00027CA6 File Offset: 0x00025EA6
		public string PublicId
		{
			get
			{
				return this.publicId;
			}
		}

		/// <summary>Gets the value of the system identifier on the DOCTYPE declaration.</summary>
		/// <returns>The system identifier on the DOCTYPE. If there is no system identifier, null is returned.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00027CAE File Offset: 0x00025EAE
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		/// <summary>Gets the value of the document type definition (DTD) internal subset on the DOCTYPE declaration.</summary>
		/// <returns>The DTD internal subset on the DOCTYPE. If there is no DTD internal subset, String.Empty is returned.</returns>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00027CB6 File Offset: 0x00025EB6
		public string InternalSubset
		{
			get
			{
				return this.internalSubset;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00027CBE File Offset: 0x00025EBE
		internal bool ParseWithNamespaces
		{
			get
			{
				return this.namespaces;
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008BA RID: 2234 RVA: 0x00027CC6 File Offset: 0x00025EC6
		public override void WriteTo(XmlWriter w)
		{
			w.WriteDocType(this.name, this.publicId, this.systemId, this.internalSubset);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For XmlDocumentType nodes, this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x060008BB RID: 2235 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x00027CE6 File Offset: 0x00025EE6
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x00027CEE File Offset: 0x00025EEE
		internal SchemaInfo DtdSchemaInfo
		{
			get
			{
				return this.schemaInfo;
			}
			set
			{
				this.schemaInfo = value;
			}
		}

		// Token: 0x040003DA RID: 986
		private string name;

		// Token: 0x040003DB RID: 987
		private string publicId;

		// Token: 0x040003DC RID: 988
		private string systemId;

		// Token: 0x040003DD RID: 989
		private string internalSubset;

		// Token: 0x040003DE RID: 990
		private bool namespaces;

		// Token: 0x040003DF RID: 991
		private XmlNamedNodeMap entities;

		// Token: 0x040003E0 RID: 992
		private XmlNamedNodeMap notations;

		// Token: 0x040003E1 RID: 993
		private SchemaInfo schemaInfo;
	}
}

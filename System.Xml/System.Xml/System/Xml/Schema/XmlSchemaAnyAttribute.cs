using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) anyAttribute element.</summary>
	// Token: 0x0200025B RID: 603
	public class XmlSchemaAnyAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the namespaces containing the attributes that can be used.</summary>
		/// <returns>Namespaces for attributes that are available for use. The default is ##any.Optional.</returns>
		// Token: 0x17000724 RID: 1828
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x000A48E3 File Offset: 0x000A2AE3
		[XmlAttribute("namespace")]
		public string Namespace
		{
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the attributes specified by the anyAttribute element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no processContents attribute is specified, the default is Strict.</returns>
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000A48EC File Offset: 0x000A2AEC
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x000A48F4 File Offset: 0x000A2AF4
		[XmlAttribute("processContents")]
		[DefaultValue(XmlSchemaContentProcessing.None)]
		public XmlSchemaContentProcessing ProcessContents
		{
			get
			{
				return this.processContents;
			}
			set
			{
				this.processContents = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x000A48FD File Offset: 0x000A2AFD
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this.namespaceList;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x000A4905 File Offset: 0x000A2B05
		[XmlIgnore]
		internal XmlSchemaContentProcessing ProcessContentsCorrect
		{
			get
			{
				if (this.processContents != XmlSchemaContentProcessing.None)
				{
					return this.processContents;
				}
				return XmlSchemaContentProcessing.Strict;
			}
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x000A4917 File Offset: 0x000A2B17
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceList(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x000A493F File Offset: 0x000A2B3F
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceListV1Compat(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x000A4967 File Offset: 0x000A2B67
		internal bool Allows(XmlQualifiedName qname)
		{
			return this.namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x000A497A File Offset: 0x000A2B7A
		internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super)
		{
			return NamespaceList.IsSubset(sub.NamespaceList, super.NamespaceList);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x000A4990 File Offset: 0x000A2B90
		internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Intersection(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					namespaceList = namespaceList,
					ProcessContents = o1.ProcessContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000A49DC File Offset: 0x000A2BDC
		internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Union(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					namespaceList = namespaceList,
					processContents = o1.processContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x04000C7A RID: 3194
		private string ns;

		// Token: 0x04000C7B RID: 3195
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000C7C RID: 3196
		private NamespaceList namespaceList;
	}
}

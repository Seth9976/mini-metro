using System;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) any element.</summary>
	// Token: 0x0200025A RID: 602
	public class XmlSchemaAny : XmlSchemaParticle
	{
		/// <summary>Gets or sets the namespaces containing the elements that can be used.</summary>
		/// <returns>Namespaces for elements that are available for use. The default is ##any.Optional.</returns>
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000A4744 File Offset: 0x000A2944
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x000A474C File Offset: 0x000A294C
		[XmlAttribute("namespace")]
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the elements specified by the any element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no processContents attribute is specified, the default is Strict.</returns>
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x000A4755 File Offset: 0x000A2955
		// (set) Token: 0x06001C75 RID: 7285 RVA: 0x000A475D File Offset: 0x000A295D
		[DefaultValue(XmlSchemaContentProcessing.None)]
		[XmlAttribute("processContents")]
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

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000A4766 File Offset: 0x000A2966
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this.namespaceList;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x000A476E File Offset: 0x000A296E
		[XmlIgnore]
		internal string ResolvedNamespace
		{
			get
			{
				if (this.ns == null || this.ns.Length == 0)
				{
					return "##any";
				}
				return this.ns;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000A4791 File Offset: 0x000A2991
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

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x000A47A4 File Offset: 0x000A29A4
		internal override string NameString
		{
			get
			{
				switch (this.namespaceList.Type)
				{
				case NamespaceList.ListType.Any:
					return "##any:*";
				case NamespaceList.ListType.Other:
					return "##other:*";
				case NamespaceList.ListType.Set:
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 1;
					foreach (object obj in this.namespaceList.Enumerate)
					{
						string text = (string)obj;
						stringBuilder.Append(text + ":*");
						if (num < this.namespaceList.Enumerate.Count)
						{
							stringBuilder.Append(" ");
						}
						num++;
					}
					return stringBuilder.ToString();
				}
				default:
					return string.Empty;
				}
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000A4878 File Offset: 0x000A2A78
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceList(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000A48A0 File Offset: 0x000A2AA0
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceListV1Compat(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000A48C8 File Offset: 0x000A2AC8
		internal bool Allows(XmlQualifiedName qname)
		{
			return this.namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x04000C77 RID: 3191
		private string ns;

		// Token: 0x04000C78 RID: 3192
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000C79 RID: 3193
		private NamespaceList namespaceList;
	}
}

using System;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Contains a mapping of one type to another.</summary>
	// Token: 0x0200018F RID: 399
	public class XmlTypeMapping : XmlMapping
	{
		// Token: 0x060015D2 RID: 5586 RVA: 0x00080345 File Offset: 0x0007E545
		internal XmlTypeMapping(TypeScope scope, ElementAccessor accessor)
			: base(scope, accessor)
		{
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x0008034F File Offset: 0x0007E54F
		internal TypeMapping Mapping
		{
			get
			{
				return base.Accessor.Mapping;
			}
		}

		/// <summary>Gets the type name of the mapped object.</summary>
		/// <returns>The type name of the mapped object.</returns>
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x0008035C File Offset: 0x0007E55C
		public string TypeName
		{
			get
			{
				return this.Mapping.TypeDesc.Name;
			}
		}

		/// <summary>The fully qualified type name that includes the namespace (or namespaces) and type.</summary>
		/// <returns>The fully qualified type name.</returns>
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x0008036E File Offset: 0x0007E56E
		public string TypeFullName
		{
			get
			{
				return this.Mapping.TypeDesc.FullName;
			}
		}

		/// <summary>Gets the XML element name of the mapped object.</summary>
		/// <returns>The XML element name of the mapped object. The default is the class name of the object.</returns>
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00080380 File Offset: 0x0007E580
		public string XsdTypeName
		{
			get
			{
				return this.Mapping.TypeName;
			}
		}

		/// <summary>Gets the XML namespace of the mapped object.</summary>
		/// <returns>The XML namespace of the mapped object. The default is an empty string ("").</returns>
		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x0008038D File Offset: 0x0007E58D
		public string XsdTypeNamespace
		{
			get
			{
				return this.Mapping.Namespace;
			}
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlTypeMapping()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}

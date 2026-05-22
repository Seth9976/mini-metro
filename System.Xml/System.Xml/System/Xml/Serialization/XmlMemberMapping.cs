using System;
using System.CodeDom.Compiler;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Maps a code entity in a .NET Framework Web service method to an element in a Web Services Description Language (WSDL) message.</summary>
	// Token: 0x0200015C RID: 348
	public class XmlMemberMapping
	{
		// Token: 0x06001189 RID: 4489 RVA: 0x0004DFC9 File Offset: 0x0004C1C9
		internal XmlMemberMapping(MemberMapping mapping)
		{
			this.mapping = mapping;
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x0004DFD8 File Offset: 0x0004C1D8
		internal MemberMapping Mapping
		{
			get
			{
				return this.mapping;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0004DFE0 File Offset: 0x0004C1E0
		internal Accessor Accessor
		{
			get
			{
				return this.mapping.Accessor;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the .NET Framework type maps to an XML element or attribute of any type. </summary>
		/// <returns>true, if the type maps to an XML any element or attribute; otherwise, false.</returns>
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0004DFED File Offset: 0x0004C1ED
		public bool Any
		{
			get
			{
				return this.Accessor.Any;
			}
		}

		/// <summary>Gets the unqualified name of the XML element declaration that applies to this mapping. </summary>
		/// <returns>The unqualified name of the XML element declaration that applies to this mapping.</returns>
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0004DFFA File Offset: 0x0004C1FA
		public string ElementName
		{
			get
			{
				return Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		/// <summary>Gets the XML element name as it appears in the service description document.</summary>
		/// <returns>The XML element name.</returns>
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0004E00C File Offset: 0x0004C20C
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		/// <summary>Gets the XML namespace that applies to this mapping. </summary>
		/// <returns>The XML namespace that applies to this mapping.</returns>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0004E019 File Offset: 0x0004C219
		public string Namespace
		{
			get
			{
				return this.Accessor.Namespace;
			}
		}

		/// <summary>Gets the name of the Web service method member that is represented by this mapping. </summary>
		/// <returns>The name of the Web service method member represented by this mapping.</returns>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x0004E026 File Offset: 0x0004C226
		public string MemberName
		{
			get
			{
				return this.mapping.Name;
			}
		}

		/// <summary>Gets the type name of the .NET Framework type for this mapping. </summary>
		/// <returns>The type name of the .NET Framework type for this mapping.</returns>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0004E033 File Offset: 0x0004C233
		public string TypeName
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return string.Empty;
				}
				return this.Accessor.Mapping.TypeName;
			}
		}

		/// <summary>Gets the namespace of the .NET Framework type for this mapping.</summary>
		/// <returns>The namespace of the .NET Framework type for this mapping.</returns>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0004E058 File Offset: 0x0004C258
		public string TypeNamespace
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return null;
				}
				return this.Accessor.Mapping.Namespace;
			}
		}

		/// <summary>Gets the fully qualified type name of the .NET Framework type for this mapping. </summary>
		/// <returns>The fully qualified type name of the .NET Framework type for this mapping.</returns>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0004E079 File Offset: 0x0004C279
		public string TypeFullName
		{
			get
			{
				return this.mapping.TypeDesc.FullName;
			}
		}

		/// <summary>Gets a value that indicates whether the accompanying field in the .NET Framework type has a value specified.</summary>
		/// <returns>true, if the accompanying field has a value specified; otherwise, false.</returns>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x0004E08B File Offset: 0x0004C28B
		public bool CheckSpecified
		{
			get
			{
				return this.mapping.CheckSpecified > SpecifiedAccessor.None;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x0004E09B File Offset: 0x0004C29B
		internal bool IsNullable
		{
			get
			{
				return this.mapping.IsNeedNullable;
			}
		}

		/// <summary>Returns the name of the type associated with the specified <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />.</summary>
		/// <returns>The name of the type.</returns>
		/// <param name="codeProvider">A <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />  that contains the name of the type.</param>
		// Token: 0x06001196 RID: 4502 RVA: 0x0004E0A8 File Offset: 0x0004C2A8
		public string GenerateTypeName(CodeDomProvider codeProvider)
		{
			return this.mapping.GetTypeName(codeProvider);
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlMemberMapping()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400071C RID: 1820
		private MemberMapping mapping;
	}
}

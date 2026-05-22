using System;
using System.Text;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Provides mappings between .NET Framework Web service methods and Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
	// Token: 0x0200015D RID: 349
	public class XmlMembersMapping : XmlMapping
	{
		// Token: 0x06001198 RID: 4504 RVA: 0x0004E0B8 File Offset: 0x0004C2B8
		internal XmlMembersMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access)
			: base(scope, accessor, access)
		{
			MembersMapping membersMapping = (MembersMapping)accessor.Mapping;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(":");
			this.mappings = new XmlMemberMapping[membersMapping.Members.Length];
			for (int i = 0; i < this.mappings.Length; i++)
			{
				if (membersMapping.Members[i].TypeDesc.Type != null)
				{
					stringBuilder.Append(XmlMapping.GenerateKey(membersMapping.Members[i].TypeDesc.Type, null, null));
					stringBuilder.Append(":");
				}
				this.mappings[i] = new XmlMemberMapping(membersMapping.Members[i]);
			}
			base.SetKeyInternal(stringBuilder.ToString());
		}

		/// <summary>Gets the name of the .NET Framework type being mapped to the data type of an XML Schema element that represents a SOAP message.</summary>
		/// <returns>The name of the .NET Framework type.</returns>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0004E179 File Offset: 0x0004C379
		public string TypeName
		{
			get
			{
				return base.Accessor.Mapping.TypeName;
			}
		}

		/// <summary>Gets the namespace of the .NET Framework type being mapped to the data type of an XML Schema element that represents a SOAP message.</summary>
		/// <returns>The .NET Framework namespace of the mapping.</returns>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0004E18B File Offset: 0x0004C38B
		public string TypeNamespace
		{
			get
			{
				return base.Accessor.Mapping.Namespace;
			}
		}

		/// <summary>Gets an item that contains internal type mapping information for a .NET Framework code entity that belongs to a Web service method being mapped to a SOAP message.</summary>
		/// <returns>The requested <see cref="T:System.Xml.Serialization.XmlMemberMapping" />.</returns>
		/// <param name="index">The index of the mapping to return.</param>
		// Token: 0x170004A9 RID: 1193
		public XmlMemberMapping this[int index]
		{
			get
			{
				return this.mappings[index];
			}
		}

		/// <summary>Gets the number of .NET Framework code entities that belong to a Web service method to which a SOAP message is being mapped. </summary>
		/// <returns>The number of mappings in the collection.</returns>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x0004E1A7 File Offset: 0x0004C3A7
		public int Count
		{
			get
			{
				return this.mappings.Length;
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlMembersMapping()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400071D RID: 1821
		private XmlMemberMapping[] mappings;
	}
}

using System;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Supports mappings between .NET Framework types and XML Schema data types. </summary>
	// Token: 0x0200015B RID: 347
	public abstract class XmlMapping
	{
		// Token: 0x06001175 RID: 4469 RVA: 0x0004DE4E File Offset: 0x0004C04E
		internal XmlMapping(TypeScope scope, ElementAccessor accessor)
			: this(scope, accessor, XmlMappingAccess.Read | XmlMappingAccess.Write)
		{
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0004DE59 File Offset: 0x0004C059
		internal XmlMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access)
		{
			this.scope = scope;
			this.accessor = accessor;
			this.access = access;
			this.shallow = scope == null;
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x0004DE80 File Offset: 0x0004C080
		internal ElementAccessor Accessor
		{
			get
			{
				return this.accessor;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x0004DE88 File Offset: 0x0004C088
		internal TypeScope Scope
		{
			get
			{
				return this.scope;
			}
		}

		/// <summary>Get the name of the mapped element.</summary>
		/// <returns>The name of the mapped element.</returns>
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x0004DE90 File Offset: 0x0004C090
		public string ElementName
		{
			get
			{
				return global::System.Xml.Serialization.Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		/// <summary>Gets the name of the XSD element of the mapping.</summary>
		/// <returns>The XSD element name.</returns>
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x0004DEA2 File Offset: 0x0004C0A2
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		/// <summary>Gets the namespace of the mapped element.</summary>
		/// <returns>The namespace of the mapped element.</returns>
		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0004DEAF File Offset: 0x0004C0AF
		public string Namespace
		{
			get
			{
				return this.accessor.Namespace;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0004DEBC File Offset: 0x0004C0BC
		// (set) Token: 0x0600117D RID: 4477 RVA: 0x0004DEC4 File Offset: 0x0004C0C4
		internal bool GenerateSerializer
		{
			get
			{
				return this.generateSerializer;
			}
			set
			{
				this.generateSerializer = value;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0004DECD File Offset: 0x0004C0CD
		internal bool IsReadable
		{
			get
			{
				return (this.access & XmlMappingAccess.Read) > XmlMappingAccess.None;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0004DEDA File Offset: 0x0004C0DA
		internal bool IsWriteable
		{
			get
			{
				return (this.access & XmlMappingAccess.Write) > XmlMappingAccess.None;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0004DEE7 File Offset: 0x0004C0E7
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x0004DEEF File Offset: 0x0004C0EF
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		/// <summary>Sets the key used to look up the mapping.</summary>
		/// <param name="key">A <see cref="T:System.String" /> that contains the lookup key.</param>
		// Token: 0x06001182 RID: 4482 RVA: 0x0004DEF8 File Offset: 0x0004C0F8
		public void SetKey(string key)
		{
			this.SetKeyInternal(key);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x0004DF01 File Offset: 0x0004C101
		internal void SetKeyInternal(string key)
		{
			this.key = key;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0004DF0C File Offset: 0x0004C10C
		internal static string GenerateKey(Type type, XmlRootAttribute root, string ns)
		{
			if (root == null)
			{
				root = (XmlRootAttribute)XmlAttributes.GetAttr(type, typeof(XmlRootAttribute));
			}
			return string.Concat(new string[]
			{
				type.FullName,
				":",
				(root == null) ? string.Empty : root.Key,
				":",
				(ns == null) ? string.Empty : ns
			});
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0004DF78 File Offset: 0x0004C178
		internal string Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0004DF80 File Offset: 0x0004C180
		internal void CheckShallow()
		{
			if (this.shallow)
			{
				throw new InvalidOperationException(Res.GetString("This mapping was not crated by reflection importer and cannot be used in this context."));
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0004DF9C File Offset: 0x0004C19C
		internal static bool IsShallow(XmlMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i] == null || mappings[i].shallow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal XmlMapping()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000715 RID: 1813
		private TypeScope scope;

		// Token: 0x04000716 RID: 1814
		private bool generateSerializer;

		// Token: 0x04000717 RID: 1815
		private bool isSoap;

		// Token: 0x04000718 RID: 1816
		private ElementAccessor accessor;

		// Token: 0x04000719 RID: 1817
		private string key;

		// Token: 0x0400071A RID: 1818
		private bool shallow;

		// Token: 0x0400071B RID: 1819
		private XmlMappingAccess access;
	}
}

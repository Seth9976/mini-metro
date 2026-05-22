using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Configuration;
using System.Xml.Serialization.Advanced;
using System.Xml.Serialization.Configuration;
using Microsoft.CSharp;
using Unity;

namespace System.Xml.Serialization
{
	/// <summary>Describes a schema importer.</summary>
	// Token: 0x02000129 RID: 297
	public abstract class SchemaImporter
	{
		// Token: 0x06000EDB RID: 3803 RVA: 0x00040F6C File Offset: 0x0003F16C
		internal SchemaImporter(XmlSchemas schemas, CodeGenerationOptions options, CodeDomProvider codeProvider, ImportContext context)
		{
			if (!schemas.Contains("http://www.w3.org/2001/XMLSchema"))
			{
				schemas.AddReference(XmlSchemas.XsdSchema);
				schemas.SchemaSet.Add(XmlSchemas.XsdSchema);
			}
			if (!schemas.Contains("http://www.w3.org/XML/1998/namespace"))
			{
				schemas.AddReference(XmlSchemas.XmlSchema);
				schemas.SchemaSet.Add(XmlSchemas.XmlSchema);
			}
			this.schemas = schemas;
			this.options = options;
			this.codeProvider = codeProvider;
			this.context = context;
			this.Schemas.SetCache(this.Context.Cache, this.Context.ShareTypes);
			SchemaImporterExtensionsSection schemaImporterExtensionsSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.SchemaImporterExtensionsSectionPath) as SchemaImporterExtensionsSection;
			if (schemaImporterExtensionsSection != null)
			{
				this.extensions = schemaImporterExtensionsSection.SchemaImporterExtensionsInternal;
				return;
			}
			this.extensions = new SchemaImporterExtensionCollection();
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0004103A File Offset: 0x0003F23A
		internal ImportContext Context
		{
			get
			{
				if (this.context == null)
				{
					this.context = new ImportContext();
				}
				return this.context;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00041055 File Offset: 0x0003F255
		internal CodeDomProvider CodeProvider
		{
			get
			{
				if (this.codeProvider == null)
				{
					this.codeProvider = new CSharpCodeProvider();
				}
				return this.codeProvider;
			}
		}

		/// <summary>Gets a collection of schema importer extensions.</summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElementCollection" /> containing a collection of schema importer extensions.</returns>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00041070 File Offset: 0x0003F270
		public SchemaImporterExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new SchemaImporterExtensionCollection();
				}
				return this.extensions;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0004108B File Offset: 0x0003F28B
		internal Hashtable ImportedElements
		{
			get
			{
				return this.Context.Elements;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00041098 File Offset: 0x0003F298
		internal Hashtable ImportedMappings
		{
			get
			{
				return this.Context.Mappings;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000410A5 File Offset: 0x0003F2A5
		internal CodeIdentifiers TypeIdentifiers
		{
			get
			{
				return this.Context.TypeIdentifiers;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x000410B2 File Offset: 0x0003F2B2
		internal XmlSchemas Schemas
		{
			get
			{
				if (this.schemas == null)
				{
					this.schemas = new XmlSchemas();
				}
				return this.schemas;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x000410CD File Offset: 0x0003F2CD
		internal TypeScope Scope
		{
			get
			{
				if (this.scope == null)
				{
					this.scope = new TypeScope();
				}
				return this.scope;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x000410E8 File Offset: 0x0003F2E8
		internal NameTable GroupsInUse
		{
			get
			{
				if (this.groupsInUse == null)
				{
					this.groupsInUse = new NameTable();
				}
				return this.groupsInUse;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00041103 File Offset: 0x0003F303
		internal NameTable TypesInUse
		{
			get
			{
				if (this.typesInUse == null)
				{
					this.typesInUse = new NameTable();
				}
				return this.typesInUse;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x0004111E File Offset: 0x0003F31E
		internal CodeGenerationOptions Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00041128 File Offset: 0x0003F328
		internal void MakeDerived(StructMapping structMapping, Type baseType, bool baseTypeCanBeIndirect)
		{
			structMapping.ReferencedByTopLevelElement = true;
			if (baseType != null)
			{
				TypeDesc typeDesc = this.Scope.GetTypeDesc(baseType);
				if (typeDesc != null)
				{
					TypeDesc typeDesc2 = structMapping.TypeDesc;
					if (baseTypeCanBeIndirect)
					{
						while (typeDesc2.BaseTypeDesc != null && typeDesc2.BaseTypeDesc != typeDesc)
						{
							typeDesc2 = typeDesc2.BaseTypeDesc;
						}
					}
					if (typeDesc2.BaseTypeDesc != null && typeDesc2.BaseTypeDesc != typeDesc)
					{
						throw new InvalidOperationException(Res.GetString("Type {0} cannot derive from {1} because it already has base type {2}.", new object[]
						{
							structMapping.TypeDesc.FullName,
							baseType.FullName,
							typeDesc2.BaseTypeDesc.FullName
						}));
					}
					typeDesc2.BaseTypeDesc = typeDesc;
				}
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000411CF File Offset: 0x0003F3CF
		internal string GenerateUniqueTypeName(string typeName)
		{
			typeName = CodeIdentifier.MakeValid(typeName);
			return this.TypeIdentifiers.AddUnique(typeName, typeName);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x000411E8 File Offset: 0x0003F3E8
		private StructMapping CreateRootMapping()
		{
			TypeDesc typeDesc = this.Scope.GetTypeDesc(typeof(object));
			return new StructMapping
			{
				TypeDesc = typeDesc,
				Members = new MemberMapping[0],
				IncludeInSchema = false,
				TypeName = "anyType",
				Namespace = "http://www.w3.org/2001/XMLSchema"
			};
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00041240 File Offset: 0x0003F440
		internal StructMapping GetRootMapping()
		{
			if (this.root == null)
			{
				this.root = this.CreateRootMapping();
			}
			return this.root;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0004125C File Offset: 0x0003F45C
		internal StructMapping ImportRootMapping()
		{
			if (!this.rootImported)
			{
				this.rootImported = true;
				this.ImportDerivedTypes(XmlQualifiedName.Empty);
			}
			return this.GetRootMapping();
		}

		// Token: 0x06000EEC RID: 3820
		internal abstract void ImportDerivedTypes(XmlQualifiedName baseName);

		// Token: 0x06000EED RID: 3821 RVA: 0x00041280 File Offset: 0x0003F480
		internal void AddReference(XmlQualifiedName name, NameTable references, string error)
		{
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return;
			}
			if (references[name] != null)
			{
				throw new InvalidOperationException(Res.GetString(error, new object[] { name.Name, name.Namespace }));
			}
			references[name] = name;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000412D5 File Offset: 0x0003F4D5
		internal void RemoveReference(XmlQualifiedName name, NameTable references)
		{
			references[name] = null;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x000412DF File Offset: 0x0003F4DF
		internal void AddReservedIdentifiersForDataBinding(CodeIdentifiers scope)
		{
			if ((this.options & CodeGenerationOptions.EnableDataBinding) != CodeGenerationOptions.None)
			{
				scope.AddReserved(CodeExporter.PropertyChangedEvent.Name);
				scope.AddReserved(CodeExporter.RaisePropertyChangedEventMethod.Name);
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00038AAA File Offset: 0x00036CAA
		internal SchemaImporter()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400064D RID: 1613
		private XmlSchemas schemas;

		// Token: 0x0400064E RID: 1614
		private StructMapping root;

		// Token: 0x0400064F RID: 1615
		private CodeGenerationOptions options;

		// Token: 0x04000650 RID: 1616
		private CodeDomProvider codeProvider;

		// Token: 0x04000651 RID: 1617
		private TypeScope scope;

		// Token: 0x04000652 RID: 1618
		private ImportContext context;

		// Token: 0x04000653 RID: 1619
		private bool rootImported;

		// Token: 0x04000654 RID: 1620
		private NameTable typesInUse;

		// Token: 0x04000655 RID: 1621
		private NameTable groupsInUse;

		// Token: 0x04000656 RID: 1622
		private SchemaImporterExtensionCollection extensions;
	}
}

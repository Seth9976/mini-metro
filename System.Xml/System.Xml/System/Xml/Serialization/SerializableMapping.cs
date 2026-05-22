using System;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000119 RID: 281
	internal class SerializableMapping : SpecialMapping
	{
		// Token: 0x06000E64 RID: 3684 RVA: 0x0003EE42 File Offset: 0x0003D042
		internal SerializableMapping()
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0003EE51 File Offset: 0x0003D051
		internal SerializableMapping(MethodInfo getSchemaMethod, bool any, string ns)
		{
			this.getSchemaMethod = getSchemaMethod;
			this.any = any;
			base.Namespace = ns;
			this.needSchema = getSchemaMethod != null;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0003EE82 File Offset: 0x0003D082
		internal SerializableMapping(XmlQualifiedName xsiType, XmlSchemaSet schemas)
		{
			this.xsiType = xsiType;
			this.schemas = schemas;
			base.TypeName = xsiType.Name;
			base.Namespace = xsiType.Namespace;
			this.needSchema = false;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0003EEC0 File Offset: 0x0003D0C0
		internal void SetBaseMapping(SerializableMapping mapping)
		{
			this.baseMapping = mapping;
			if (this.baseMapping != null)
			{
				this.nextDerivedMapping = this.baseMapping.derivedMappings;
				this.baseMapping.derivedMappings = this;
				if (this == this.nextDerivedMapping)
				{
					throw new InvalidOperationException(Res.GetString("Circular reference in derivation of IXmlSerializable type '{0}'.", new object[] { base.TypeDesc.FullName }));
				}
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0003EF28 File Offset: 0x0003D128
		internal bool IsAny
		{
			get
			{
				if (this.any)
				{
					return true;
				}
				if (this.getSchemaMethod == null)
				{
					return false;
				}
				if (this.needSchema && typeof(XmlSchemaType).IsAssignableFrom(this.getSchemaMethod.ReturnType))
				{
					return false;
				}
				this.RetrieveSerializableSchema();
				return this.any;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0003EF84 File Offset: 0x0003D184
		internal string NamespaceList
		{
			get
			{
				this.RetrieveSerializableSchema();
				if (this.namespaces == null)
				{
					if (this.schemas != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj in this.schemas.Schemas())
						{
							XmlSchema xmlSchema = (XmlSchema)obj;
							if (xmlSchema.TargetNamespace != null && xmlSchema.TargetNamespace.Length > 0)
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder.Append(" ");
								}
								stringBuilder.Append(xmlSchema.TargetNamespace);
							}
						}
						this.namespaces = stringBuilder.ToString();
					}
					else
					{
						this.namespaces = string.Empty;
					}
				}
				return this.namespaces;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0003F054 File Offset: 0x0003D254
		internal SerializableMapping DerivedMappings
		{
			get
			{
				return this.derivedMappings;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x0003F05C File Offset: 0x0003D25C
		internal SerializableMapping NextDerivedMapping
		{
			get
			{
				return this.nextDerivedMapping;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0003F064 File Offset: 0x0003D264
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x0003F06C File Offset: 0x0003D26C
		internal SerializableMapping Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0003F075 File Offset: 0x0003D275
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x0003F07D File Offset: 0x0003D27D
		internal Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0003F086 File Offset: 0x0003D286
		internal XmlSchemaSet Schemas
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this.schemas;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x0003F094 File Offset: 0x0003D294
		internal XmlSchema Schema
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this.schema;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x0003F0A4 File Offset: 0x0003D2A4
		internal XmlQualifiedName XsiType
		{
			get
			{
				if (!this.needSchema)
				{
					return this.xsiType;
				}
				if (this.getSchemaMethod == null)
				{
					return null;
				}
				if (typeof(XmlSchemaType).IsAssignableFrom(this.getSchemaMethod.ReturnType))
				{
					return null;
				}
				this.RetrieveSerializableSchema();
				return this.xsiType;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0003F0FA File Offset: 0x0003D2FA
		internal XmlSchemaType XsdType
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this.xsdType;
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0003F108 File Offset: 0x0003D308
		internal static void ValidationCallbackWithErrorCode(object sender, ValidationEventArgs args)
		{
			if (args.Severity == XmlSeverityType.Error)
			{
				throw new InvalidOperationException(Res.GetString("Schema type information provided by {0} is invalid: {1}", new object[]
				{
					typeof(IXmlSerializable).Name,
					args.Message
				}));
			}
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0003F144 File Offset: 0x0003D344
		internal void CheckDuplicateElement(XmlSchemaElement element, string elementNs)
		{
			if (element == null)
			{
				return;
			}
			if (element.Parent == null || !(element.Parent is XmlSchema))
			{
				return;
			}
			XmlSchemaObjectTable xmlSchemaObjectTable;
			if (this.Schema != null && this.Schema.TargetNamespace == elementNs)
			{
				XmlSchemas.Preprocess(this.Schema);
				xmlSchemaObjectTable = this.Schema.Elements;
			}
			else
			{
				if (this.Schemas == null)
				{
					return;
				}
				xmlSchemaObjectTable = this.Schemas.GlobalElements;
			}
			foreach (object obj in xmlSchemaObjectTable.Values)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)obj;
				if (xmlSchemaElement.Name == element.Name && xmlSchemaElement.QualifiedName.Namespace == elementNs)
				{
					if (this.Match(xmlSchemaElement, element))
					{
						break;
					}
					throw new InvalidOperationException(Res.GetString("Cannot reconcile schema for '{0}'. Please use [XmlRoot] attribute to change default name or namespace of the top-level element to avoid duplicate element declarations: element name='{1}' namespace='{2}'.", new object[]
					{
						this.getSchemaMethod.DeclaringType.FullName,
						xmlSchemaElement.Name,
						elementNs
					}));
				}
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0003F268 File Offset: 0x0003D468
		private bool Match(XmlSchemaElement e1, XmlSchemaElement e2)
		{
			return e1.IsNillable == e2.IsNillable && !(e1.RefName != e2.RefName) && e1.SchemaType == e2.SchemaType && !(e1.SchemaTypeName != e2.SchemaTypeName) && !(e1.MinOccurs != e2.MinOccurs) && !(e1.MaxOccurs != e2.MaxOccurs) && e1.IsAbstract == e2.IsAbstract && !(e1.DefaultValue != e2.DefaultValue) && !(e1.SubstitutionGroup != e2.SubstitutionGroup);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0003F324 File Offset: 0x0003D524
		private void RetrieveSerializableSchema()
		{
			if (this.needSchema)
			{
				this.needSchema = false;
				if (this.getSchemaMethod != null)
				{
					if (this.schemas == null)
					{
						this.schemas = new XmlSchemaSet();
					}
					object obj = this.getSchemaMethod.Invoke(null, new object[] { this.schemas });
					this.xsiType = XmlQualifiedName.Empty;
					if (obj != null)
					{
						if (typeof(XmlSchemaType).IsAssignableFrom(this.getSchemaMethod.ReturnType))
						{
							this.xsdType = (XmlSchemaType)obj;
							this.xsiType = this.xsdType.QualifiedName;
						}
						else
						{
							if (!typeof(XmlQualifiedName).IsAssignableFrom(this.getSchemaMethod.ReturnType))
							{
								throw new InvalidOperationException(Res.GetString("Method {0}.{1}() specified by {2} has invalid signature: return type must be compatible with {3}.", new object[]
								{
									this.type.Name,
									this.getSchemaMethod.Name,
									typeof(XmlSchemaProviderAttribute).Name,
									typeof(XmlQualifiedName).FullName
								}));
							}
							this.xsiType = (XmlQualifiedName)obj;
							if (this.xsiType.IsEmpty)
							{
								throw new InvalidOperationException(Res.GetString("{0}.{1}() must return a valid type name.", new object[]
								{
									this.type.FullName,
									this.getSchemaMethod.Name
								}));
							}
						}
					}
					else
					{
						this.any = true;
					}
					this.schemas.ValidationEventHandler += SerializableMapping.ValidationCallbackWithErrorCode;
					this.schemas.Compile();
					if (!this.xsiType.IsEmpty && this.xsiType.Namespace != "http://www.w3.org/2001/XMLSchema")
					{
						ArrayList arrayList = (ArrayList)this.schemas.Schemas(this.xsiType.Namespace);
						if (arrayList.Count == 0)
						{
							throw new InvalidOperationException(Res.GetString("Missing schema targetNamespace=\"{0}\".", new object[] { this.xsiType.Namespace }));
						}
						if (arrayList.Count > 1)
						{
							throw new InvalidOperationException(Res.GetString("Multiple schemas with targetNamespace='{0}' returned by {1}.{2}().  Please use only the main (parent) schema, and add the others to the schema Includes.", new object[]
							{
								this.xsiType.Namespace,
								this.getSchemaMethod.DeclaringType.FullName,
								this.getSchemaMethod.Name
							}));
						}
						XmlSchema xmlSchema = (XmlSchema)arrayList[0];
						if (xmlSchema == null)
						{
							throw new InvalidOperationException(Res.GetString("Missing schema targetNamespace=\"{0}\".", new object[] { this.xsiType.Namespace }));
						}
						this.xsdType = (XmlSchemaType)xmlSchema.SchemaTypes[this.xsiType];
						if (this.xsdType == null)
						{
							throw new InvalidOperationException(Res.GetString("{0}.{1}() must return a valid type name. Type '{2}' cannot be found in the targetNamespace='{3}'.", new object[]
							{
								this.getSchemaMethod.DeclaringType.FullName,
								this.getSchemaMethod.Name,
								this.xsiType.Name,
								this.xsiType.Namespace
							}));
						}
						this.xsdType = ((this.xsdType.Redefined != null) ? this.xsdType.Redefined : this.xsdType);
						return;
					}
				}
				else
				{
					IXmlSerializable xmlSerializable = (IXmlSerializable)Activator.CreateInstance(this.type);
					this.schema = xmlSerializable.GetSchema();
					if (this.schema != null && (this.schema.Id == null || this.schema.Id.Length == 0))
					{
						throw new InvalidOperationException(Res.GetString("Schema Id is missing. The schema returned from {0}.GetSchema() must have an Id.", new object[] { this.type.FullName }));
					}
				}
			}
		}

		// Token: 0x04000612 RID: 1554
		private XmlSchema schema;

		// Token: 0x04000613 RID: 1555
		private Type type;

		// Token: 0x04000614 RID: 1556
		private bool needSchema = true;

		// Token: 0x04000615 RID: 1557
		private MethodInfo getSchemaMethod;

		// Token: 0x04000616 RID: 1558
		private XmlQualifiedName xsiType;

		// Token: 0x04000617 RID: 1559
		private XmlSchemaType xsdType;

		// Token: 0x04000618 RID: 1560
		private XmlSchemaSet schemas;

		// Token: 0x04000619 RID: 1561
		private bool any;

		// Token: 0x0400061A RID: 1562
		private string namespaces;

		// Token: 0x0400061B RID: 1563
		private SerializableMapping baseMapping;

		// Token: 0x0400061C RID: 1564
		private SerializableMapping derivedMappings;

		// Token: 0x0400061D RID: 1565
		private SerializableMapping nextDerivedMapping;

		// Token: 0x0400061E RID: 1566
		private SerializableMapping next;
	}
}

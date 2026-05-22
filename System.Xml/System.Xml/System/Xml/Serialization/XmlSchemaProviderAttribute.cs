using System;

namespace System.Xml.Serialization
{
	/// <summary>When applied to a type, stores the name of a static method of the type that returns an XML schema and a <see cref="T:System.Xml.XmlQualifiedName" /> (or <see cref="T:System.Xml.Schema.XmlSchemaType" /> for anonymous types) that controls the serialization of the type.</summary>
	// Token: 0x0200016A RID: 362
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSchemaProviderAttribute" /> class, taking the name of the static method that supplies the type's XML schema.</summary>
		/// <param name="methodName">The name of the static method that must be implemented.</param>
		// Token: 0x06001284 RID: 4740 RVA: 0x000594B9 File Offset: 0x000576B9
		public XmlSchemaProviderAttribute(string methodName)
		{
			this.methodName = methodName;
		}

		/// <summary>Gets the name of the static method that supplies the type's XML schema and the name of its XML Schema data type.</summary>
		/// <returns>The name of the method that is invoked by the XML infrastructure to return an XML schema.</returns>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x000594C8 File Offset: 0x000576C8
		public string MethodName
		{
			get
			{
				return this.methodName;
			}
		}

		/// <summary>Gets or sets a value that determines whether the target class is a wildcard, or that the schema for the class has contains only an xs:any element.</summary>
		/// <returns>true, if the class is a wildcard, or if the schema contains only the xs:any element; otherwise, false.</returns>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x000594D0 File Offset: 0x000576D0
		// (set) Token: 0x06001287 RID: 4743 RVA: 0x000594D8 File Offset: 0x000576D8
		public bool IsAny
		{
			get
			{
				return this.any;
			}
			set
			{
				this.any = value;
			}
		}

		// Token: 0x04000752 RID: 1874
		private string methodName;

		// Token: 0x04000753 RID: 1875
		private bool any;
	}
}

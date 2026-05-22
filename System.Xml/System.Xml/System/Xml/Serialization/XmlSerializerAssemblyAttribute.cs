using System;

namespace System.Xml.Serialization
{
	/// <summary>Applied to a Web service client proxy, enables you to specify an assembly that contains custom-made serializers. </summary>
	// Token: 0x02000189 RID: 393
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class XmlSerializerAssemblyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class. </summary>
		// Token: 0x0600159A RID: 5530 RVA: 0x0007FDF0 File Offset: 0x0007DFF0
		public XmlSerializerAssemblyAttribute()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class with the specified assembly name.</summary>
		/// <param name="assemblyName">The simple, unencrypted name of the assembly. </param>
		// Token: 0x0600159B RID: 5531 RVA: 0x0007FDFA File Offset: 0x0007DFFA
		public XmlSerializerAssemblyAttribute(string assemblyName)
			: this(assemblyName, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class with the specified assembly name and location of the assembly.</summary>
		/// <param name="assemblyName">The simple, unencrypted name of the assembly. </param>
		/// <param name="codeBase">A string that is the URL location of the assembly.</param>
		// Token: 0x0600159C RID: 5532 RVA: 0x0007FE04 File Offset: 0x0007E004
		public XmlSerializerAssemblyAttribute(string assemblyName, string codeBase)
		{
			this.assemblyName = assemblyName;
			this.codeBase = codeBase;
		}

		/// <summary>Gets or sets the location of the assembly that contains the serializers.</summary>
		/// <returns>A location, such as a path or URI, that points to the assembly.</returns>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x0007FE1A File Offset: 0x0007E01A
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x0007FE22 File Offset: 0x0007E022
		public string CodeBase
		{
			get
			{
				return this.codeBase;
			}
			set
			{
				this.codeBase = value;
			}
		}

		/// <summary>Gets or sets the name of the assembly that contains serializers for a specific set of types.</summary>
		/// <returns>The simple, unencrypted name of the assembly. </returns>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x0007FE2B File Offset: 0x0007E02B
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x0007FE33 File Offset: 0x0007E033
		public string AssemblyName
		{
			get
			{
				return this.assemblyName;
			}
			set
			{
				this.assemblyName = value;
			}
		}

		// Token: 0x04000839 RID: 2105
		private string assemblyName;

		// Token: 0x0400083A RID: 2106
		private string codeBase;
	}
}

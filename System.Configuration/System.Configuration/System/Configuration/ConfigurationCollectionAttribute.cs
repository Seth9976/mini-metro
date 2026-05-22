using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to create an instance of a configuration element collection. This class cannot be inherited.</summary>
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class ConfigurationCollectionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" /> class.</summary>
		/// <param name="itemType">The type of the property collection to create.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="itemType" /> is null.</exception>
		// Token: 0x06000042 RID: 66 RVA: 0x00002DE0 File Offset: 0x00000FE0
		public ConfigurationCollectionAttribute(Type itemType)
		{
			this.itemType = itemType;
		}

		/// <summary>Gets or sets the name of the &lt;add&gt; configuration element.</summary>
		/// <returns>The name that substitutes the standard name "add" for the configuration item.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002E10 File Offset: 0x00001010
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002E18 File Offset: 0x00001018
		public string AddItemName
		{
			get
			{
				return this.addItemName;
			}
			set
			{
				this.addItemName = value;
			}
		}

		/// <summary>Gets or sets the name for the &lt;clear&gt; configuration element.</summary>
		/// <returns>The name that replaces the standard name "clear" for the configuration item.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002E21 File Offset: 0x00001021
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002E29 File Offset: 0x00001029
		public string ClearItemsName
		{
			get
			{
				return this.clearItemsName;
			}
			set
			{
				this.clearItemsName = value;
			}
		}

		/// <summary>Gets or sets the name for the &lt;remove&gt; configuration element.</summary>
		/// <returns>The name that replaces the standard name "remove" for the configuration element.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002E32 File Offset: 0x00001032
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002E3A File Offset: 0x0000103A
		public string RemoveItemName
		{
			get
			{
				return this.removeItemName;
			}
			set
			{
				this.removeItemName = value;
			}
		}

		/// <summary>Gets or sets the type of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" /> attribute.</summary>
		/// <returns>The type of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" />.</returns>
		// Token: 0x17000013 RID: 19
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002E43 File Offset: 0x00001043
		public ConfigurationElementCollectionType CollectionType
		{
			set
			{
				this.collectionType = value;
			}
		}

		// Token: 0x04000023 RID: 35
		private string addItemName = "add";

		// Token: 0x04000024 RID: 36
		private string clearItemsName = "clear";

		// Token: 0x04000025 RID: 37
		private string removeItemName = "remove";

		// Token: 0x04000026 RID: 38
		private ConfigurationElementCollectionType collectionType;

		// Token: 0x04000027 RID: 39
		private Type itemType;
	}
}

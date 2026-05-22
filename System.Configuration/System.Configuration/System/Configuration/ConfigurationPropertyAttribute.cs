using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to instantiate a configuration property. This class cannot be inherited.</summary>
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ConfigurationPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Configuration.ConfigurationPropertyAttribute" /> class.</summary>
		/// <param name="name">Name of the <see cref="T:System.Configuration.ConfigurationProperty" /> object defined.</param>
		// Token: 0x060000F5 RID: 245 RVA: 0x00005764 File Offset: 0x00003964
		public ConfigurationPropertyAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets or sets a value indicating whether this is a key property for the decorated element property.</summary>
		/// <returns>true if the property is a key property for an element of the collection; otherwise, false. The default is false.</returns>
		// Token: 0x17000047 RID: 71
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000577E File Offset: 0x0000397E
		public bool IsKey
		{
			set
			{
				if (value)
				{
					this.flags |= ConfigurationPropertyOptions.IsKey;
					return;
				}
				this.flags &= ~ConfigurationPropertyOptions.IsKey;
			}
		}

		/// <summary>Gets or sets a value indicating whether this is the default property collection for the decorated configuration property. </summary>
		/// <returns>true if the property represents the default collection of an element; otherwise, false. The default is false.</returns>
		// Token: 0x17000048 RID: 72
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x000057A1 File Offset: 0x000039A1
		public bool IsDefaultCollection
		{
			set
			{
				if (value)
				{
					this.flags |= ConfigurationPropertyOptions.IsDefaultCollection;
					return;
				}
				this.flags &= ~ConfigurationPropertyOptions.IsDefaultCollection;
			}
		}

		/// <summary>Gets or sets the default value for the decorated property.</summary>
		/// <returns>The object representing the default value of the decorated configuration-element property.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x000057C4 File Offset: 0x000039C4
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x000057CC File Offset: 0x000039CC
		public object DefaultValue
		{
			get
			{
				return this.default_value;
			}
			set
			{
				this.default_value = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> for the decorated configuration-element property.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> enumeration values associated with the property.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000057D5 File Offset: 0x000039D5
		// (set) Token: 0x060000FB RID: 251 RVA: 0x000057DD File Offset: 0x000039DD
		public ConfigurationPropertyOptions Options
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		/// <summary>Gets the name of the decorated configuration-element property.</summary>
		/// <returns>The name of the decorated configuration-element property.</returns>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000057E6 File Offset: 0x000039E6
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets or sets a value indicating whether the decorated element property is required.</summary>
		/// <returns>true if the property is required; otherwise, false. The default is false.</returns>
		// Token: 0x1700004C RID: 76
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000057EE File Offset: 0x000039EE
		public bool IsRequired
		{
			set
			{
				if (value)
				{
					this.flags |= ConfigurationPropertyOptions.IsRequired;
					return;
				}
				this.flags &= ~ConfigurationPropertyOptions.IsRequired;
			}
		}

		// Token: 0x0400006F RID: 111
		private string name;

		// Token: 0x04000070 RID: 112
		private object default_value = ConfigurationProperty.NoDefaultValue;

		// Token: 0x04000071 RID: 113
		private ConfigurationPropertyOptions flags;
	}
}

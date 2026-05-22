using System;

namespace System.Configuration
{
	/// <summary>Contains meta-information on an individual property within the configuration. This type cannot be inherited.</summary>
	// Token: 0x02000037 RID: 55
	public sealed class PropertyInformation
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00006A2C File Offset: 0x00004C2C
		internal PropertyInformation(ConfigurationElement owner, ConfigurationProperty property)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this.owner = owner;
			this.property = property;
		}

		/// <summary>Gets an object containing the default value related to a configuration attribute.</summary>
		/// <returns>An object containing the default value of the configuration attribute.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00006A5E File Offset: 0x00004C5E
		public object DefaultValue
		{
			get
			{
				return this.property.DefaultValue;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute is a key.</summary>
		/// <returns>true if the configuration attribute is a key; otherwise, false.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00006A6B File Offset: 0x00004C6B
		public bool IsKey
		{
			get
			{
				return this.property.IsKey;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute has been modified.</summary>
		/// <returns>true if the <see cref="T:System.Configuration.PropertyInformation" /> object has been modified; otherwise, false.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00006A78 File Offset: 0x00004C78
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00006A80 File Offset: 0x00004C80
		public bool IsModified
		{
			get
			{
				return this.isModified;
			}
			internal set
			{
				this.isModified = value;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute is required.</summary>
		/// <returns>true if the <see cref="T:System.Configuration.PropertyInformation" /> object is required; otherwise, false.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006A89 File Offset: 0x00004C89
		public bool IsRequired
		{
			get
			{
				return this.property.IsRequired;
			}
		}

		/// <summary>Gets the line number in the configuration file related to the configuration attribute.</summary>
		/// <returns>A line number of the configuration file.</returns>
		// Token: 0x17000078 RID: 120
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00006A96 File Offset: 0x00004C96
		internal int LineNumber
		{
			set
			{
				this.lineNumber = value;
			}
		}

		/// <summary>Gets the name of the object that corresponds to a configuration attribute.</summary>
		/// <returns>The name of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00006A9F File Offset: 0x00004C9F
		public string Name
		{
			get
			{
				return this.property.Name;
			}
		}

		/// <summary>Gets the source file that corresponds to a configuration attribute.</summary>
		/// <returns>The source file of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00006AAC File Offset: 0x00004CAC
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public string Source
		{
			get
			{
				return this.source;
			}
			internal set
			{
				this.source = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the object that corresponds to a configuration attribute.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00006ABD File Offset: 0x00004CBD
		public Type Type
		{
			get
			{
				return this.property.Type;
			}
		}

		/// <summary>Gets or sets an object containing the value related to a configuration attribute.</summary>
		/// <returns>An object containing the value for the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00006ACC File Offset: 0x00004CCC
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00006B3F File Offset: 0x00004D3F
		public object Value
		{
			get
			{
				if (this.origin == PropertyValueOrigin.Default)
				{
					if (!this.property.IsElement)
					{
						return this.DefaultValue;
					}
					ConfigurationElement configurationElement = (ConfigurationElement)Activator.CreateInstance(this.Type, true);
					configurationElement.InitFromProperty(this);
					if (this.owner != null && this.owner.IsReadOnly())
					{
						configurationElement.SetReadOnly();
					}
					this.val = configurationElement;
					this.origin = PropertyValueOrigin.Inherited;
				}
				return this.val;
			}
			set
			{
				this.val = value;
				this.isModified = true;
				this.origin = PropertyValueOrigin.SetHere;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006B58 File Offset: 0x00004D58
		internal void Reset(PropertyInformation parentProperty)
		{
			if (parentProperty == null)
			{
				this.origin = PropertyValueOrigin.Default;
				return;
			}
			if (this.property.IsElement)
			{
				((ConfigurationElement)this.Value).Reset((ConfigurationElement)parentProperty.Value);
				return;
			}
			this.val = parentProperty.Value;
			this.origin = PropertyValueOrigin.Inherited;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00006BAC File Offset: 0x00004DAC
		internal bool IsElement
		{
			get
			{
				return this.property.IsElement;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.PropertyValueOrigin" /> object related to the configuration attribute. </summary>
		/// <returns>A <see cref="T:System.Configuration.PropertyValueOrigin" /> object.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00006BB9 File Offset: 0x00004DB9
		public PropertyValueOrigin ValueOrigin
		{
			get
			{
				return this.origin;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006BC1 File Offset: 0x00004DC1
		internal string GetStringValue()
		{
			return this.property.ConvertToString(this.Value);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00006BD4 File Offset: 0x00004DD4
		internal void SetStringValue(string value)
		{
			this.val = this.property.ConvertFromString(value);
			if (!object.Equals(this.val, this.DefaultValue))
			{
				this.origin = PropertyValueOrigin.SetHere;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00006C02 File Offset: 0x00004E02
		internal ConfigurationProperty Property
		{
			get
			{
				return this.property;
			}
		}

		// Token: 0x040000B4 RID: 180
		private bool isModified;

		// Token: 0x040000B5 RID: 181
		private int lineNumber;

		// Token: 0x040000B6 RID: 182
		private string source;

		// Token: 0x040000B7 RID: 183
		private object val;

		// Token: 0x040000B8 RID: 184
		private PropertyValueOrigin origin;

		// Token: 0x040000B9 RID: 185
		private readonly ConfigurationElement owner;

		// Token: 0x040000BA RID: 186
		private readonly ConfigurationProperty property;
	}
}

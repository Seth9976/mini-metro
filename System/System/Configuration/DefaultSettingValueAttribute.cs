using System;

namespace System.Configuration
{
	/// <summary>Specifies the default value for an application settings property.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200013D RID: 317
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class DefaultSettingValueAttribute : Attribute
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Configuration.DefaultSettingValueAttribute" /> class.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that represents the default value for the property. </param>
		// Token: 0x0600066D RID: 1645 RVA: 0x000205DE File Offset: 0x0001E7DE
		public DefaultSettingValueAttribute(string value)
		{
			this.value = value;
		}

		/// <summary>Gets the default value for the application settings property.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the default value for the property.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000205ED File Offset: 0x0001E7ED
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0400058C RID: 1420
		private string value;
	}
}

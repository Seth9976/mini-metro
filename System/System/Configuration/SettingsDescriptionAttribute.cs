using System;

namespace System.Configuration
{
	/// <summary>Provides a string that describes an individual configuration property. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000155 RID: 341
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsDescriptionAttribute : Attribute
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Configuration.SettingsDescriptionAttribute" /> class.</summary>
		/// <param name="description">The <see cref="T:System.String" /> used as descriptive text.</param>
		// Token: 0x060006E6 RID: 1766 RVA: 0x0002121C File Offset: 0x0001F41C
		public SettingsDescriptionAttribute(string description)
		{
			this.desc = description;
		}

		/// <summary>Gets the descriptive text for the associated configuration property.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the descriptive text for the associated configuration property.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0002122B File Offset: 0x0001F42B
		public string Description
		{
			get
			{
				return this.desc;
			}
		}

		// Token: 0x040005A3 RID: 1443
		private string desc;
	}
}

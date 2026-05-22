using System;

namespace System.Resources
{
	/// <summary>Informs the resource manager of an app's default culture. This class cannot be inherited.</summary>
	// Token: 0x020005BD RID: 1469
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public sealed class NeutralResourcesLanguageAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.NeutralResourcesLanguageAttribute" /> class.</summary>
		/// <param name="cultureName">The name of the culture that the current assembly's neutral resources were written in. </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="cultureName" /> parameter is null. </exception>
		// Token: 0x06002C16 RID: 11286 RVA: 0x000ABEE2 File Offset: 0x000AA0E2
		public NeutralResourcesLanguageAttribute(string cultureName)
		{
			if (cultureName == null)
			{
				throw new ArgumentNullException("cultureName");
			}
			this.CultureName = cultureName;
			this.Location = UltimateResourceFallbackLocation.MainAssembly;
		}

		/// <summary>Gets the culture name.</summary>
		/// <returns>The name of the default culture for the main assembly.</returns>
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x000ABF06 File Offset: 0x000AA106
		public string CultureName { get; }

		/// <summary>Gets the location for the <see cref="T:System.Resources.ResourceManager" /> class to use to retrieve neutral resources by using the resource fallback process.</summary>
		/// <returns>One of the enumeration values that indicates the location (main assembly or satellite) from which to retrieve neutral resources.</returns>
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06002C18 RID: 11288 RVA: 0x000ABF0E File Offset: 0x000AA10E
		public UltimateResourceFallbackLocation Location { get; }
	}
}

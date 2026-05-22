using System;

namespace System.Configuration
{
	/// <summary>Specifies the special setting category of a application settings property.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200016A RID: 362
	public enum SpecialSetting
	{
		/// <summary>The configuration property represents a connection string, typically for a data store or network resource. </summary>
		// Token: 0x040005C7 RID: 1479
		ConnectionString,
		/// <summary>The configuration property represents a Uniform Resource Locator (URL) to a Web service.</summary>
		// Token: 0x040005C8 RID: 1480
		WebServiceUrl
	}
}

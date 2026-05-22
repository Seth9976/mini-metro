using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Provides a collection of static methods that return information about the common language runtime environment.</summary>
	// Token: 0x02000542 RID: 1346
	[ComVisible(true)]
	public class RuntimeEnvironment
	{
		/// <summary>Gets the path to the system configuration file.</summary>
		/// <returns>The path to the system configuration file.</returns>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x000A7CBE File Offset: 0x000A5EBE
		public static string SystemConfigurationFile
		{
			get
			{
				return Environment.GetMachineConfigPath();
			}
		}
	}
}

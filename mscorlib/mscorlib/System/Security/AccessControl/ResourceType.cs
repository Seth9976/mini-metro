using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies the defined native object types.</summary>
	// Token: 0x02000411 RID: 1041
	public enum ResourceType
	{
		/// <summary>An unknown object type.</summary>
		// Token: 0x040011BA RID: 4538
		Unknown,
		/// <summary>A file or directory.</summary>
		// Token: 0x040011BB RID: 4539
		FileObject,
		/// <summary>A Windows service.</summary>
		// Token: 0x040011BC RID: 4540
		Service,
		/// <summary>A printer.</summary>
		// Token: 0x040011BD RID: 4541
		Printer,
		/// <summary>A registry key.</summary>
		// Token: 0x040011BE RID: 4542
		RegistryKey,
		/// <summary>A network share.</summary>
		// Token: 0x040011BF RID: 4543
		LMShare,
		/// <summary>A local kernel object.</summary>
		// Token: 0x040011C0 RID: 4544
		KernelObject,
		/// <summary>A window station or desktop object on the local computer.</summary>
		// Token: 0x040011C1 RID: 4545
		WindowObject,
		/// <summary>A directory service (DS) object or a property set or property of a directory service object.</summary>
		// Token: 0x040011C2 RID: 4546
		DSObject,
		/// <summary>A directory service object and all of its property sets and properties.</summary>
		// Token: 0x040011C3 RID: 4547
		DSObjectAll,
		/// <summary>An object defined by a provider.</summary>
		// Token: 0x040011C4 RID: 4548
		ProviderDefined,
		/// <summary>A Windows Management Instrumentation (WMI) object.</summary>
		// Token: 0x040011C5 RID: 4549
		WmiGuidObject,
		/// <summary>An object for a registry entry under WOW64.</summary>
		// Token: 0x040011C6 RID: 4550
		RegistryWow6432Key
	}
}

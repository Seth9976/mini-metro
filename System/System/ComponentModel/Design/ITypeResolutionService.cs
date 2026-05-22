using System;
using System.Reflection;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface to retrieve an assembly or type by name.</summary>
	// Token: 0x02000369 RID: 873
	public interface ITypeResolutionService
	{
		/// <summary>Loads a type with the specified name.</summary>
		/// <returns>An instance of <see cref="T:System.Type" /> that corresponds to the specified name, or null if no type can be found.</returns>
		/// <param name="name">The name of the type. If the type name is not a fully qualified name that indicates an assembly, this service will search its internal set of referenced assemblies. </param>
		// Token: 0x06001632 RID: 5682
		Type GetType(string name);

		/// <summary>Gets the path to the file from which the assembly was loaded.</summary>
		/// <returns>The path to the file from which the assembly was loaded.</returns>
		/// <param name="name">The name of the assembly. </param>
		// Token: 0x06001633 RID: 5683
		string GetPathOfAssembly(AssemblyName name);
	}
}

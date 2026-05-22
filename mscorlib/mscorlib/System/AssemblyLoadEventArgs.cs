using System;
using System.Reflection;

namespace System
{
	/// <summary>Provides data for the <see cref="E:System.AppDomain.AssemblyLoad" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000BD RID: 189
	public class AssemblyLoadEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AssemblyLoadEventArgs" /> class using the specified <see cref="T:System.Reflection.Assembly" />.</summary>
		/// <param name="loadedAssembly">An instance that represents the currently loaded assembly. </param>
		// Token: 0x060004D2 RID: 1234 RVA: 0x000195BF File Offset: 0x000177BF
		public AssemblyLoadEventArgs(Assembly loadedAssembly)
		{
			this.<LoadedAssembly>k__BackingField = loadedAssembly;
		}
	}
}

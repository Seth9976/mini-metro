using System;
using System.Reflection;

namespace System
{
	/// <summary>Provides data for loader resolution events, such as the <see cref="E:System.AppDomain.TypeResolve" />, <see cref="E:System.AppDomain.ResourceResolve" />, <see cref="E:System.AppDomain.ReflectionOnlyAssemblyResolve" />, and <see cref="E:System.AppDomain.AssemblyResolve" /> events.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200012E RID: 302
	public class ResolveEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ResolveEventArgs" /> class, specifying the name of the item to resolve.</summary>
		/// <param name="name">The name of an item to resolve. </param>
		// Token: 0x06000A29 RID: 2601 RVA: 0x0002F26E File Offset: 0x0002D46E
		public ResolveEventArgs(string name)
		{
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ResolveEventArgs" /> class, specifying the name of the item to resolve and the assembly whose dependency is being resolved.</summary>
		/// <param name="name">The name of an item to resolve. </param>
		/// <param name="requestingAssembly">The assembly whose dependency is being resolved.</param>
		// Token: 0x06000A2A RID: 2602 RVA: 0x0002F27D File Offset: 0x0002D47D
		public ResolveEventArgs(string name, Assembly requestingAssembly)
		{
			this.Name = name;
			this.<RequestingAssembly>k__BackingField = requestingAssembly;
		}

		/// <summary>Gets the name of the item to resolve.</summary>
		/// <returns>The name of the item to resolve.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0002F293 File Offset: 0x0002D493
		public string Name { get; }
	}
}

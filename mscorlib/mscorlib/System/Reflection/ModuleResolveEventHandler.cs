using System;

namespace System.Reflection
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Reflection.Assembly.ModuleResolve" /> event of an <see cref="T:System.Reflection.Assembly" />.</summary>
	/// <returns>The module that satisfies the request.</returns>
	/// <param name="sender">The assembly that was the source of the event. </param>
	/// <param name="e">The arguments supplied by the object describing the event. </param>
	// Token: 0x02000607 RID: 1543
	// (Invoke) Token: 0x06002DA7 RID: 11687
	public delegate Module ModuleResolveEventHandler(object sender, ResolveEventArgs e);
}

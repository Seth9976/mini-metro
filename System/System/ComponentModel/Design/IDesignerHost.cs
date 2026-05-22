using System;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface for managing designer transactions and components.</summary>
	// Token: 0x02000363 RID: 867
	public interface IDesignerHost : IServiceProvider
	{
		/// <summary>Gets the instance of the base class used as the root component for the current design.</summary>
		/// <returns>The instance of the root component class.</returns>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001627 RID: 5671
		IComponent RootComponent { get; }

		/// <summary>Gets the designer instance that contains the specified component.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.Design.IDesigner" />, or null if there is no designer for the specified component.</returns>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to retrieve the designer for. </param>
		// Token: 0x06001628 RID: 5672
		IDesigner GetDesigner(IComponent component);
	}
}

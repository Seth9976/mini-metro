using System;

namespace System.ComponentModel
{
	/// <summary>Provides the base class for a custom component editor.</summary>
	// Token: 0x020002A2 RID: 674
	public abstract class ComponentEditor
	{
		/// <summary>Edits the component and returns a value indicating whether the component was modified.</summary>
		/// <returns>true if the component was modified; otherwise, false.</returns>
		/// <param name="component">The component to be edited. </param>
		// Token: 0x06001015 RID: 4117 RVA: 0x00043A83 File Offset: 0x00041C83
		public bool EditComponent(object component)
		{
			return this.EditComponent(null, component);
		}

		/// <summary>Edits the component and returns a value indicating whether the component was modified based upon a given context.</summary>
		/// <returns>true if the component was modified; otherwise, false.</returns>
		/// <param name="context">An optional context object that can be used to obtain further information about the edit. </param>
		/// <param name="component">The component to be edited. </param>
		// Token: 0x06001016 RID: 4118
		public abstract bool EditComponent(ITypeDescriptorContext context, object component);
	}
}

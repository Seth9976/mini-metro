using System;

namespace System.ComponentModel
{
	/// <summary>Allows coordination of initialization for a component and its dependent properties.</summary>
	// Token: 0x020002DD RID: 733
	public interface ISupportInitializeNotification : ISupportInitialize
	{
		/// <summary>Gets a value indicating whether the component is initialized.</summary>
		/// <returns>true to indicate the component has completed initialization; otherwise, false. </returns>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060011BB RID: 4539
		bool IsInitialized { get; }

		/// <summary>Occurs when initialization of the component is completed.</summary>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060011BC RID: 4540
		// (remove) Token: 0x060011BD RID: 4541
		event EventHandler Initialized;
	}
}

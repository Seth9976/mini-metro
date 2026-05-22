using System;

namespace System.ComponentModel
{
	/// <summary>Specifies that this object supports a simple, transacted notification for batch initialization.</summary>
	// Token: 0x02000292 RID: 658
	public interface ISupportInitialize
	{
		/// <summary>Signals the object that initialization is starting.</summary>
		// Token: 0x06000FBB RID: 4027
		void BeginInit();

		/// <summary>Signals the object that initialization is complete.</summary>
		// Token: 0x06000FBC RID: 4028
		void EndInit();
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	/// <summary>Provides display instructions for the debugger.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020006DA RID: 1754
	[ComVisible(true)]
	public enum DebuggerBrowsableState
	{
		/// <summary>Never show the element.</summary>
		// Token: 0x04001F1A RID: 7962
		Never,
		/// <summary>Show the element as collapsed.</summary>
		// Token: 0x04001F1B RID: 7963
		Collapsed = 2,
		/// <summary>Do not display the root element; display the child elements if the element is a collection or array of items.</summary>
		// Token: 0x04001F1C RID: 7964
		RootHidden
	}
}

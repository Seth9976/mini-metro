using System;

namespace System.Diagnostics
{
	/// <summary>Specifies what messages to output for the <see cref="T:System.Diagnostics.Debug" />, <see cref="T:System.Diagnostics.Trace" /> and <see cref="T:System.Diagnostics.TraceSwitch" /> classes.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001AB RID: 427
	public enum TraceLevel
	{
		/// <summary>Output no tracing and debugging messages.</summary>
		// Token: 0x04000763 RID: 1891
		Off,
		/// <summary>Output error-handling messages.</summary>
		// Token: 0x04000764 RID: 1892
		Error,
		/// <summary>Output warnings and error-handling messages.</summary>
		// Token: 0x04000765 RID: 1893
		Warning,
		/// <summary>Output informational messages, warnings, and error-handling messages.</summary>
		// Token: 0x04000766 RID: 1894
		Info,
		/// <summary>Output all debugging and tracing messages.</summary>
		// Token: 0x04000767 RID: 1895
		Verbose
	}
}

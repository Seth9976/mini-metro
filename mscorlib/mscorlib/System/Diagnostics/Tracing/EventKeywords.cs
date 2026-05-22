using System;

namespace System.Diagnostics.Tracing
{
	/// <summary>Defines the standard keywords that apply to events.</summary>
	// Token: 0x020006E9 RID: 1769
	[Flags]
	public enum EventKeywords : long
	{
		/// <summary>No filtering on keywords is performed when the event is published.</summary>
		// Token: 0x04001F53 RID: 8019
		None = 0L,
		// Token: 0x04001F54 RID: 8020
		All = -1L,
		// Token: 0x04001F55 RID: 8021
		MicrosoftTelemetry = 562949953421312L,
		/// <summary>Attached to all Windows Diagnostics Infrastructure (WDI) context events.</summary>
		// Token: 0x04001F56 RID: 8022
		WdiContext = 562949953421312L,
		/// <summary>Attached to all Windows Diagnostics Infrastructure (WDI) diagnostic events.</summary>
		// Token: 0x04001F57 RID: 8023
		WdiDiagnostic = 1125899906842624L,
		/// <summary>Attached to all Service Quality Mechanism (SQM) events.</summary>
		// Token: 0x04001F58 RID: 8024
		Sqm = 2251799813685248L,
		/// <summary>Attached to all failed security audit events. Use this keyword only  for events in the security log.</summary>
		// Token: 0x04001F59 RID: 8025
		AuditFailure = 4503599627370496L,
		/// <summary>Attached to all successful security audit events. Use this keyword only for events in the security log.</summary>
		// Token: 0x04001F5A RID: 8026
		AuditSuccess = 9007199254740992L,
		/// <summary>Attached to transfer events where the related activity ID (correlation ID) is a computed value and is not guaranteed to be unique (that is, it is not a real GUID).</summary>
		// Token: 0x04001F5B RID: 8027
		CorrelationHint = 4503599627370496L,
		/// <summary>Attached to events that are raised by using the RaiseEvent function.</summary>
		// Token: 0x04001F5C RID: 8028
		EventLogClassic = 36028797018963968L
	}
}

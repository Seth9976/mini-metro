using System;
using System.Diagnostics;

namespace System.ComponentModel
{
	// Token: 0x0200032E RID: 814
	internal static class CompModSwitches
	{
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0004D3B7 File Offset: 0x0004B5B7
		public static BooleanSwitch CommonDesignerServices
		{
			get
			{
				if (CompModSwitches.commonDesignerServices == null)
				{
					CompModSwitches.commonDesignerServices = new BooleanSwitch("CommonDesignerServices", "Assert if any common designer service is not found.");
				}
				return CompModSwitches.commonDesignerServices;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x0004D3DF File Offset: 0x0004B5DF
		public static TraceSwitch EventLog
		{
			get
			{
				if (CompModSwitches.eventLog == null)
				{
					CompModSwitches.eventLog = new TraceSwitch("EventLog", "Enable tracing for the EventLog component.");
				}
				return CompModSwitches.eventLog;
			}
		}

		// Token: 0x04000C0C RID: 3084
		private static volatile BooleanSwitch commonDesignerServices;

		// Token: 0x04000C0D RID: 3085
		private static volatile TraceSwitch eventLog;
	}
}

using System;
using System.Diagnostics;

namespace System.Xml
{
	// Token: 0x02000085 RID: 133
	internal static class DiagnosticsSwitches
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x000254E4 File Offset: 0x000236E4
		public static BooleanSwitch KeepTempFiles
		{
			get
			{
				if (DiagnosticsSwitches.keepTempFiles == null)
				{
					DiagnosticsSwitches.keepTempFiles = new BooleanSwitch("XmlSerialization.Compilation", "Keep XmlSerialization generated (temp) files.");
				}
				return DiagnosticsSwitches.keepTempFiles;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0002550C File Offset: 0x0002370C
		public static BooleanSwitch PregenEventLog
		{
			get
			{
				if (DiagnosticsSwitches.pregenEventLog == null)
				{
					DiagnosticsSwitches.pregenEventLog = new BooleanSwitch("XmlSerialization.PregenEventLog", "Log failures while loading pre-generated XmlSerialization assembly.");
				}
				return DiagnosticsSwitches.pregenEventLog;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00025534 File Offset: 0x00023734
		public static BooleanSwitch NonRecursiveTypeLoading
		{
			get
			{
				if (DiagnosticsSwitches.nonRecursiveTypeLoading == null)
				{
					DiagnosticsSwitches.nonRecursiveTypeLoading = new BooleanSwitch("XmlSerialization.NonRecursiveTypeLoading", "Turn on non-recursive algorithm generating XmlMappings for CLR types.");
				}
				return DiagnosticsSwitches.nonRecursiveTypeLoading;
			}
		}

		// Token: 0x0400039B RID: 923
		private static volatile BooleanSwitch keepTempFiles;

		// Token: 0x0400039C RID: 924
		private static volatile BooleanSwitch pregenEventLog;

		// Token: 0x0400039D RID: 925
		private static volatile BooleanSwitch nonRecursiveTypeLoading;
	}
}

using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200019A RID: 410
	internal static class DiagnosticsConfiguration
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x000303FC File Offset: 0x0002E5FC
		internal static SwitchElementsCollection SwitchSettings
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				if (systemDiagnosticsSection != null)
				{
					return systemDiagnosticsSection.Switches;
				}
				return null;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x00030424 File Offset: 0x0002E624
		internal static string ConfigFilePath
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				if (systemDiagnosticsSection != null)
				{
					return systemDiagnosticsSection.ElementInformation.Source;
				}
				return string.Empty;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00030454 File Offset: 0x0002E654
		internal static bool AutoFlush
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				return systemDiagnosticsSection != null && systemDiagnosticsSection.Trace != null && systemDiagnosticsSection.Trace.AutoFlush;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00030488 File Offset: 0x0002E688
		internal static bool UseGlobalLock
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				return systemDiagnosticsSection == null || systemDiagnosticsSection.Trace == null || systemDiagnosticsSection.Trace.UseGlobalLock;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x000304BC File Offset: 0x0002E6BC
		internal static int IndentSize
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				if (systemDiagnosticsSection != null && systemDiagnosticsSection.Trace != null)
				{
					return systemDiagnosticsSection.Trace.IndentSize;
				}
				return 4;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000304F0 File Offset: 0x0002E6F0
		internal static ListenerElementsCollection SharedListeners
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.configSection;
				if (systemDiagnosticsSection != null)
				{
					return systemDiagnosticsSection.SharedListeners;
				}
				return null;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00030515 File Offset: 0x0002E715
		internal static SystemDiagnosticsSection SystemDiagnosticsSection
		{
			get
			{
				DiagnosticsConfiguration.Initialize();
				return DiagnosticsConfiguration.configSection;
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00030524 File Offset: 0x0002E724
		private static SystemDiagnosticsSection GetConfigSection()
		{
			object section = PrivilegedConfigurationManager.GetSection("system.diagnostics");
			if (section is SystemDiagnosticsSection)
			{
				return (SystemDiagnosticsSection)section;
			}
			return null;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0003054C File Offset: 0x0002E74C
		internal static bool IsInitializing()
		{
			return DiagnosticsConfiguration.initState == InitState.Initializing;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00030558 File Offset: 0x0002E758
		internal static bool IsInitialized()
		{
			return DiagnosticsConfiguration.initState == InitState.Initialized;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00030564 File Offset: 0x0002E764
		internal static bool CanInitialize()
		{
			return DiagnosticsConfiguration.initState != InitState.Initializing && !ConfigurationManagerInternalFactory.Instance.SetConfigurationSystemInProgress;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0003057C File Offset: 0x0002E77C
		internal static void Initialize()
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				if (DiagnosticsConfiguration.initState == InitState.NotInitialized && !ConfigurationManagerInternalFactory.Instance.SetConfigurationSystemInProgress)
				{
					DiagnosticsConfiguration.initState = InitState.Initializing;
					try
					{
						DiagnosticsConfiguration.configSection = DiagnosticsConfiguration.GetConfigSection();
					}
					finally
					{
						DiagnosticsConfiguration.initState = InitState.Initialized;
					}
				}
			}
		}

		// Token: 0x04000725 RID: 1829
		private static volatile SystemDiagnosticsSection configSection;

		// Token: 0x04000726 RID: 1830
		private static volatile InitState initState;
	}
}

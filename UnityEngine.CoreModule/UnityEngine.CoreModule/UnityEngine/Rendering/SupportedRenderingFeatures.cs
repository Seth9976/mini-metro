using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000277 RID: 631
	public class SupportedRenderingFeatures
	{
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x000158B8 File Offset: 0x00013AB8
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x000158E5 File Offset: 0x00013AE5
		public static SupportedRenderingFeatures active
		{
			get
			{
				bool flag = SupportedRenderingFeatures.s_Active == null;
				if (flag)
				{
					SupportedRenderingFeatures.s_Active = new SupportedRenderingFeatures();
				}
				return SupportedRenderingFeatures.s_Active;
			}
			set
			{
				SupportedRenderingFeatures.s_Active = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x000158EE File Offset: 0x00013AEE
		public SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes { get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x000158F6 File Offset: 0x00013AF6
		public SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes { get; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x000158FE File Offset: 0x00013AFE
		public LightmapBakeType lightmapBakeTypes { get; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00015906 File Offset: 0x00013B06
		public LightmapsMode lightmapsModes { get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0001590E File Offset: 0x00013B0E
		[Obsolete("Bake with the Progressive Lightmapper. The backend that uses Enlighten to bake is deprecated.", false)]
		public bool enlightenLightmapper { get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00015916 File Offset: 0x00013B16
		public bool enlighten { get; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0001591E File Offset: 0x00013B1E
		public bool rendersUIOverlay { get; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00015926 File Offset: 0x00013B26
		public bool autoAmbientProbeBaking { get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0001592E File Offset: 0x00013B2E
		public bool autoDefaultReflectionProbeBaking { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00015936 File Offset: 0x00013B36
		public bool overridesLightProbeSystem { get; }

		// Token: 0x0600094D RID: 2381 RVA: 0x00015940 File Offset: 0x00013B40
		[RequiredByNativeCode]
		internal unsafe static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr)
		{
			MixedLightingMode* ptr = (MixedLightingMode*)(void*)fallbackModePtr;
			bool flag = SupportedRenderingFeatures.active.defaultMixedLightingModes != SupportedRenderingFeatures.LightmapMixedBakeModes.None && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.active.defaultMixedLightingModes) == SupportedRenderingFeatures.active.defaultMixedLightingModes;
			if (flag)
			{
				SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes = SupportedRenderingFeatures.active.defaultMixedLightingModes;
				SupportedRenderingFeatures.LightmapMixedBakeModes lightmapMixedBakeModes = defaultMixedLightingModes;
				if (lightmapMixedBakeModes != SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive)
				{
					if (lightmapMixedBakeModes != SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask)
					{
						*ptr = MixedLightingMode.IndirectOnly;
					}
					else
					{
						*ptr = MixedLightingMode.Shadowmask;
					}
				}
				else
				{
					*ptr = MixedLightingMode.Subtractive;
				}
			}
			else
			{
				bool flag2 = SupportedRenderingFeatures.IsMixedLightingModeSupported(MixedLightingMode.Shadowmask);
				if (flag2)
				{
					*ptr = MixedLightingMode.Shadowmask;
				}
				else
				{
					bool flag3 = SupportedRenderingFeatures.IsMixedLightingModeSupported(MixedLightingMode.Subtractive);
					if (flag3)
					{
						*ptr = MixedLightingMode.Subtractive;
					}
					else
					{
						*ptr = MixedLightingMode.IndirectOnly;
					}
				}
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000159DC File Offset: 0x00013BDC
		internal unsafe static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode)
		{
			bool flag;
			SupportedRenderingFeatures.IsMixedLightingModeSupportedByRef(mixedMode, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00015A00 File Offset: 0x00013C00
		[RequiredByNativeCode]
		internal unsafe static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			bool flag = !SupportedRenderingFeatures.IsLightmapBakeTypeSupported(LightmapBakeType.Mixed);
			if (flag)
			{
				*ptr = false;
			}
			else
			{
				*ptr = (mixedMode == MixedLightingMode.IndirectOnly && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly) == SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly) || (mixedMode == MixedLightingMode.Subtractive && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive) == SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive) || (mixedMode == MixedLightingMode.Shadowmask && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask) == SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask);
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00015A68 File Offset: 0x00013C68
		internal unsafe static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapBakeTypeSupportedByRef(bakeType, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00015A8C File Offset: 0x00013C8C
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			bool flag = bakeType == LightmapBakeType.Mixed;
			if (flag)
			{
				bool flag2 = SupportedRenderingFeatures.IsLightmapBakeTypeSupported(LightmapBakeType.Baked);
				bool flag3 = !flag2 || SupportedRenderingFeatures.active.mixedLightingModes == SupportedRenderingFeatures.LightmapMixedBakeModes.None;
				if (flag3)
				{
					*ptr = false;
					return;
				}
			}
			*ptr = (SupportedRenderingFeatures.active.lightmapBakeTypes & bakeType) == bakeType;
			bool flag4 = bakeType == LightmapBakeType.Realtime && !SupportedRenderingFeatures.active.enlighten;
			if (flag4)
			{
				*ptr = false;
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00015B00 File Offset: 0x00013D00
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = (SupportedRenderingFeatures.active.lightmapsModes & mode) == mode;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00015B28 File Offset: 0x00013D28
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = lightmapper != 0 || SupportedRenderingFeatures.active.enlightenLightmapper;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00015B50 File Offset: 0x00013D50
		[RequiredByNativeCode]
		internal unsafe static void IsUIOverlayRenderedBySRP(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.rendersUIOverlay;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00015B74 File Offset: 0x00013D74
		[RequiredByNativeCode]
		internal unsafe static void IsAutoAmbientProbeBakingSupported(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.autoAmbientProbeBaking;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00015B98 File Offset: 0x00013D98
		[RequiredByNativeCode]
		internal unsafe static void IsAutoDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.autoDefaultReflectionProbeBaking;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00015BBC File Offset: 0x00013DBC
		[RequiredByNativeCode]
		internal unsafe static void OverridesLightProbeSystem(IntPtr overridesPtr)
		{
			bool* ptr = (bool*)(void*)overridesPtr;
			*ptr = SupportedRenderingFeatures.active.overridesLightProbeSystem;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00015BE0 File Offset: 0x00013DE0
		[RequiredByNativeCode]
		internal unsafe static void FallbackLightmapperByRef(IntPtr lightmapperPtr)
		{
			int* ptr = (int*)(void*)lightmapperPtr;
			*ptr = 1;
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00015BF8 File Offset: 0x00013DF8
		public SupportedRenderingFeatures()
		{
			this.<reflectionProbeModes>k__BackingField = SupportedRenderingFeatures.ReflectionProbeModes.None;
			this.defaultMixedLightingModes = SupportedRenderingFeatures.LightmapMixedBakeModes.None;
			this.mixedLightingModes = SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly | SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive | SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask;
			this.lightmapBakeTypes = LightmapBakeType.Realtime | LightmapBakeType.Baked | LightmapBakeType.Mixed;
			this.lightmapsModes = LightmapsMode.CombinedDirectional;
			this.enlightenLightmapper = true;
			this.enlighten = true;
			this.<lightProbeProxyVolumes>k__BackingField = true;
			this.<motionVectors>k__BackingField = true;
			this.<receiveShadows>k__BackingField = true;
			this.<reflectionProbes>k__BackingField = true;
			this.<reflectionProbesBlendDistance>k__BackingField = true;
			this.<rendererPriority>k__BackingField = false;
			this.rendersUIOverlay = false;
			this.<overridesEnvironmentLighting>k__BackingField = false;
			this.<overridesFog>k__BackingField = false;
			this.<overridesRealtimeReflectionProbes>k__BackingField = false;
			this.<overridesOtherLightingSettings>k__BackingField = false;
			this.<editableMaterialRenderQueue>k__BackingField = true;
			this.<overridesLODBias>k__BackingField = false;
			this.<overridesMaximumLODLevel>k__BackingField = false;
			this.<overridesEnableLODCrossFade>k__BackingField = false;
			this.<rendererProbes>k__BackingField = true;
			this.<particleSystemInstancing>k__BackingField = true;
			this.autoAmbientProbeBaking = true;
			this.autoDefaultReflectionProbeBaking = true;
			this.<overridesShadowmask>k__BackingField = false;
			this.overridesLightProbeSystem = false;
			this.<supportsHDR>k__BackingField = false;
			this.<overridesLightProbeSystemWarningMessage>k__BackingField = "The rendering pipeline used has an alternative method to handle light probes. Please consult the documentation for the used SRP to setup the alternative.";
			base..ctor();
		}

		// Token: 0x0400071A RID: 1818
		private static SupportedRenderingFeatures s_Active = new SupportedRenderingFeatures();

		// Token: 0x02000278 RID: 632
		[Flags]
		public enum ReflectionProbeModes
		{
			// Token: 0x0400073A RID: 1850
			None = 0,
			// Token: 0x0400073B RID: 1851
			Rotation = 1
		}

		// Token: 0x02000279 RID: 633
		[Flags]
		public enum LightmapMixedBakeModes
		{
			// Token: 0x0400073D RID: 1853
			None = 0,
			// Token: 0x0400073E RID: 1854
			IndirectOnly = 1,
			// Token: 0x0400073F RID: 1855
			Subtractive = 2,
			// Token: 0x04000740 RID: 1856
			Shadowmask = 4
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x02000306 RID: 774
	public class PanelTextSettings : TextSettings
	{
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x0005CBC0 File Offset: 0x0005ADC0
		internal static PanelTextSettings defaultPanelTextSettings
		{
			get
			{
				bool flag = PanelTextSettings.s_DefaultPanelTextSettings == null;
				if (flag)
				{
					bool flag2 = PanelTextSettings.s_DefaultPanelTextSettings == null;
					if (flag2)
					{
						PanelTextSettings.s_DefaultPanelTextSettings = ScriptableObject.CreateInstance<PanelTextSettings>();
					}
				}
				return PanelTextSettings.s_DefaultPanelTextSettings;
			}
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0005CC04 File Offset: 0x0005AE04
		internal static void UpdateLocalizationFontAsset()
		{
			string text = " - Linux";
			Dictionary<SystemLanguage, string> dictionary = new Dictionary<SystemLanguage, string>
			{
				{
					SystemLanguage.English,
					Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/Localization/English" + text + ".asset")
				},
				{
					SystemLanguage.Japanese,
					Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/Localization/Japanese" + text + ".asset")
				},
				{
					SystemLanguage.ChineseSimplified,
					Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/Localization/ChineseSimplified" + text + ".asset")
				},
				{
					SystemLanguage.ChineseTraditional,
					Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/Localization/ChineseTraditional" + text + ".asset")
				},
				{
					SystemLanguage.Korean,
					Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/Localization/Korean" + text + ".asset")
				}
			};
			string text2 = Path.Combine(UIElementsPackageUtility.EditorResourcesBasePath, "UIPackageResources/FontAssets/DynamicOSFontAssets/GlobalFallback/GlobalFallback" + text + ".asset");
			FontAsset fontAsset = PanelTextSettings.EditorGUIUtilityLoad(dictionary[PanelTextSettings.GetCurrentLanguage()]) as FontAsset;
			FontAsset fontAsset2 = PanelTextSettings.EditorGUIUtilityLoad(text2) as FontAsset;
			PanelTextSettings.defaultPanelTextSettings.fallbackFontAssets[0] = fontAsset;
			PanelTextSettings.defaultPanelTextSettings.fallbackFontAssets[PanelTextSettings.defaultPanelTextSettings.fallbackFontAssets.Count - 1] = fontAsset2;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0005CD50 File Offset: 0x0005AF50
		internal FontAsset GetCachedFontAsset(Font font)
		{
			return base.GetCachedFontAssetInternal(font);
		}

		// Token: 0x04000AD4 RID: 2772
		private static PanelTextSettings s_DefaultPanelTextSettings;

		// Token: 0x04000AD5 RID: 2773
		internal static Func<string, Object> EditorGUIUtilityLoad;

		// Token: 0x04000AD6 RID: 2774
		internal static Func<SystemLanguage> GetCurrentLanguage;

		// Token: 0x04000AD7 RID: 2775
		internal static readonly string s_DefaultEditorPanelTextSettingPath = "UIPackageResources/Default Editor Text Settings.asset";
	}
}

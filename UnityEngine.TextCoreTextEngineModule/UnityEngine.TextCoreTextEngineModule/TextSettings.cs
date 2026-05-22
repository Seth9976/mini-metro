using System;
using System.Collections.Generic;
using UnityEngine.Serialization;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003E RID: 62
	[ExcludeFromPreset]
	[ExcludeFromObjectFactory]
	[Serializable]
	public class TextSettings : ScriptableObject
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00020EFF File Offset: 0x0001F0FF
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00020F07 File Offset: 0x0001F107
		public string version
		{
			get
			{
				return this.m_Version;
			}
			internal set
			{
				this.m_Version = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00020F10 File Offset: 0x0001F110
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00020F18 File Offset: 0x0001F118
		public FontAsset defaultFontAsset
		{
			get
			{
				return this.m_DefaultFontAsset;
			}
			set
			{
				this.m_DefaultFontAsset = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00020F21 File Offset: 0x0001F121
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00020F29 File Offset: 0x0001F129
		public string defaultFontAssetPath
		{
			get
			{
				return this.m_DefaultFontAssetPath;
			}
			set
			{
				this.m_DefaultFontAssetPath = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00020F32 File Offset: 0x0001F132
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00020F3A File Offset: 0x0001F13A
		public List<FontAsset> fallbackFontAssets
		{
			get
			{
				return this.m_FallbackFontAssets;
			}
			set
			{
				this.m_FallbackFontAssets = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00020F43 File Offset: 0x0001F143
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00020F4B File Offset: 0x0001F14B
		public bool matchMaterialPreset
		{
			get
			{
				return this.m_MatchMaterialPreset;
			}
			set
			{
				this.m_MatchMaterialPreset = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00020F54 File Offset: 0x0001F154
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00020F5C File Offset: 0x0001F15C
		public int missingCharacterUnicode
		{
			get
			{
				return this.m_MissingCharacterUnicode;
			}
			set
			{
				this.m_MissingCharacterUnicode = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00020F65 File Offset: 0x0001F165
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00020F6D File Offset: 0x0001F16D
		public bool clearDynamicDataOnBuild
		{
			get
			{
				return this.m_ClearDynamicDataOnBuild;
			}
			set
			{
				this.m_ClearDynamicDataOnBuild = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00020F76 File Offset: 0x0001F176
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00020F7E File Offset: 0x0001F17E
		public SpriteAsset defaultSpriteAsset
		{
			get
			{
				return this.m_DefaultSpriteAsset;
			}
			set
			{
				this.m_DefaultSpriteAsset = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00020F87 File Offset: 0x0001F187
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00020F8F File Offset: 0x0001F18F
		public string defaultSpriteAssetPath
		{
			get
			{
				return this.m_DefaultSpriteAssetPath;
			}
			set
			{
				this.m_DefaultSpriteAssetPath = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00020F98 File Offset: 0x0001F198
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00020FA0 File Offset: 0x0001F1A0
		public List<SpriteAsset> fallbackSpriteAssets
		{
			get
			{
				return this.m_FallbackSpriteAssets;
			}
			set
			{
				this.m_FallbackSpriteAssets = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00020FA9 File Offset: 0x0001F1A9
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00020FB1 File Offset: 0x0001F1B1
		public uint missingSpriteCharacterUnicode
		{
			get
			{
				return this.m_MissingSpriteCharacterUnicode;
			}
			set
			{
				this.m_MissingSpriteCharacterUnicode = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00020FBA File Offset: 0x0001F1BA
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00020FC2 File Offset: 0x0001F1C2
		public TextStyleSheet defaultStyleSheet
		{
			get
			{
				return this.m_DefaultStyleSheet;
			}
			set
			{
				this.m_DefaultStyleSheet = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00020FCB File Offset: 0x0001F1CB
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00020FD3 File Offset: 0x0001F1D3
		public string styleSheetsResourcePath
		{
			get
			{
				return this.m_StyleSheetsResourcePath;
			}
			set
			{
				this.m_StyleSheetsResourcePath = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00020FDC File Offset: 0x0001F1DC
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		public string defaultColorGradientPresetsPath
		{
			get
			{
				return this.m_DefaultColorGradientPresetsPath;
			}
			set
			{
				this.m_DefaultColorGradientPresetsPath = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00020FF0 File Offset: 0x0001F1F0
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0002102E File Offset: 0x0001F22E
		public UnicodeLineBreakingRules lineBreakingRules
		{
			get
			{
				bool flag = this.m_UnicodeLineBreakingRules == null;
				if (flag)
				{
					this.m_UnicodeLineBreakingRules = new UnicodeLineBreakingRules();
					this.m_UnicodeLineBreakingRules.LoadLineBreakingRules();
				}
				return this.m_UnicodeLineBreakingRules;
			}
			set
			{
				this.m_UnicodeLineBreakingRules = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00021038 File Offset: 0x0001F238
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00021050 File Offset: 0x0001F250
		public bool useModernHangulLineBreakingRules
		{
			get
			{
				return this.m_UseModernHangulLineBreakingRules;
			}
			set
			{
				this.m_UseModernHangulLineBreakingRules = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0002105A File Offset: 0x0001F25A
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00021062 File Offset: 0x0001F262
		public bool displayWarnings
		{
			get
			{
				return this.m_DisplayWarnings;
			}
			set
			{
				this.m_DisplayWarnings = value;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0002106B File Offset: 0x0001F26B
		private void OnEnable()
		{
			this.lineBreakingRules.LoadLineBreakingRules();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0002107C File Offset: 0x0001F27C
		protected void InitializeFontReferenceLookup()
		{
			bool flag = this.m_FontReferences == null;
			if (flag)
			{
				this.m_FontReferences = new List<TextSettings.FontReferenceMap>();
			}
			for (int i = 0; i < this.m_FontReferences.Count; i++)
			{
				TextSettings.FontReferenceMap fontReferenceMap = this.m_FontReferences[i];
				bool flag2 = fontReferenceMap.font == null || fontReferenceMap.fontAsset == null;
				if (flag2)
				{
					Debug.Log("Deleting invalid font reference.");
					this.m_FontReferences.RemoveAt(i);
					i--;
				}
				else
				{
					int instanceID = fontReferenceMap.font.GetInstanceID();
					bool flag3 = !this.m_FontLookup.ContainsKey(instanceID);
					if (flag3)
					{
						this.m_FontLookup.Add(instanceID, fontReferenceMap.fontAsset);
					}
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0002114C File Offset: 0x0001F34C
		protected FontAsset GetCachedFontAssetInternal(Font font)
		{
			bool flag = this.m_FontLookup == null;
			if (flag)
			{
				this.m_FontLookup = new Dictionary<int, FontAsset>();
				this.InitializeFontReferenceLookup();
			}
			int instanceID = font.GetInstanceID();
			bool flag2 = this.m_FontLookup.ContainsKey(instanceID);
			FontAsset fontAsset;
			if (flag2)
			{
				fontAsset = this.m_FontLookup[instanceID];
			}
			else
			{
				bool flag3 = font.name == "System Normal";
				FontAsset fontAsset2;
				if (flag3)
				{
					fontAsset2 = FontAsset.CreateFontAsset("Lucida Grande", "Regular", 90);
				}
				else
				{
					fontAsset2 = FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
				}
				bool flag4 = fontAsset2 != null;
				if (flag4)
				{
					fontAsset2.hideFlags = HideFlags.DontSave;
					fontAsset2.atlasTextures[0].hideFlags = HideFlags.DontSave;
					fontAsset2.material.hideFlags = HideFlags.DontSave;
					fontAsset2.isMultiAtlasTexturesEnabled = true;
					this.m_FontReferences.Add(new TextSettings.FontReferenceMap(font, fontAsset2));
					this.m_FontLookup.Add(instanceID, fontAsset2);
				}
				fontAsset = fontAsset2;
			}
			return fontAsset;
		}

		// Token: 0x0400032D RID: 813
		[SerializeField]
		protected string m_Version;

		// Token: 0x0400032E RID: 814
		[SerializeField]
		[FormerlySerializedAs("m_defaultFontAsset")]
		protected FontAsset m_DefaultFontAsset;

		// Token: 0x0400032F RID: 815
		[SerializeField]
		[FormerlySerializedAs("m_defaultFontAssetPath")]
		protected string m_DefaultFontAssetPath = "Fonts & Materials/";

		// Token: 0x04000330 RID: 816
		[FormerlySerializedAs("m_fallbackFontAssets")]
		[SerializeField]
		protected List<FontAsset> m_FallbackFontAssets;

		// Token: 0x04000331 RID: 817
		[SerializeField]
		[FormerlySerializedAs("m_matchMaterialPreset")]
		protected bool m_MatchMaterialPreset;

		// Token: 0x04000332 RID: 818
		[FormerlySerializedAs("m_missingGlyphCharacter")]
		[SerializeField]
		protected int m_MissingCharacterUnicode;

		// Token: 0x04000333 RID: 819
		[SerializeField]
		protected bool m_ClearDynamicDataOnBuild = true;

		// Token: 0x04000334 RID: 820
		[SerializeField]
		[FormerlySerializedAs("m_defaultSpriteAsset")]
		protected SpriteAsset m_DefaultSpriteAsset;

		// Token: 0x04000335 RID: 821
		[FormerlySerializedAs("m_defaultSpriteAssetPath")]
		[SerializeField]
		protected string m_DefaultSpriteAssetPath = "Sprite Assets/";

		// Token: 0x04000336 RID: 822
		[SerializeField]
		protected List<SpriteAsset> m_FallbackSpriteAssets;

		// Token: 0x04000337 RID: 823
		[SerializeField]
		protected uint m_MissingSpriteCharacterUnicode;

		// Token: 0x04000338 RID: 824
		[SerializeField]
		[FormerlySerializedAs("m_defaultStyleSheet")]
		protected TextStyleSheet m_DefaultStyleSheet;

		// Token: 0x04000339 RID: 825
		[SerializeField]
		protected string m_StyleSheetsResourcePath = "Text Style Sheets/";

		// Token: 0x0400033A RID: 826
		[SerializeField]
		[FormerlySerializedAs("m_defaultColorGradientPresetsPath")]
		protected string m_DefaultColorGradientPresetsPath = "Text Color Gradients/";

		// Token: 0x0400033B RID: 827
		[SerializeField]
		protected UnicodeLineBreakingRules m_UnicodeLineBreakingRules;

		// Token: 0x0400033C RID: 828
		[SerializeField]
		private bool m_UseModernHangulLineBreakingRules;

		// Token: 0x0400033D RID: 829
		[FormerlySerializedAs("m_warningsDisabled")]
		[SerializeField]
		protected bool m_DisplayWarnings = false;

		// Token: 0x0400033E RID: 830
		internal Dictionary<int, FontAsset> m_FontLookup;

		// Token: 0x0400033F RID: 831
		private List<TextSettings.FontReferenceMap> m_FontReferences = new List<TextSettings.FontReferenceMap>();

		// Token: 0x0200003F RID: 63
		[Serializable]
		private struct FontReferenceMap
		{
			// Token: 0x060001BC RID: 444 RVA: 0x000212B1 File Offset: 0x0001F4B1
			public FontReferenceMap(Font font, FontAsset fontAsset)
			{
				this.font = font;
				this.fontAsset = fontAsset;
			}

			// Token: 0x04000340 RID: 832
			public Font font;

			// Token: 0x04000341 RID: 833
			public FontAsset fontAsset;
		}
	}
}

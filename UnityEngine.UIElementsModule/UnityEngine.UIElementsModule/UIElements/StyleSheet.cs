using System;
using System.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F4 RID: 756
	[HelpURL("UIE-USS")]
	[Serializable]
	public class StyleSheet : ScriptableObject
	{
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x0005B5FC File Offset: 0x000597FC
		// (set) Token: 0x0600153F RID: 5439 RVA: 0x0005B614 File Offset: 0x00059814
		public bool importedWithErrors
		{
			get
			{
				return this.m_ImportedWithErrors;
			}
			internal set
			{
				this.m_ImportedWithErrors = value;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x0005B620 File Offset: 0x00059820
		// (set) Token: 0x06001541 RID: 5441 RVA: 0x0005B638 File Offset: 0x00059838
		public bool importedWithWarnings
		{
			get
			{
				return this.m_ImportedWithWarnings;
			}
			internal set
			{
				this.m_ImportedWithWarnings = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x0005B644 File Offset: 0x00059844
		// (set) Token: 0x06001543 RID: 5443 RVA: 0x0005B65C File Offset: 0x0005985C
		internal StyleRule[] rules
		{
			get
			{
				return this.m_Rules;
			}
			set
			{
				this.m_Rules = value;
				this.SetupReferences();
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x0005B670 File Offset: 0x00059870
		// (set) Token: 0x06001545 RID: 5445 RVA: 0x0005B688 File Offset: 0x00059888
		internal StyleComplexSelector[] complexSelectors
		{
			get
			{
				return this.m_ComplexSelectors;
			}
			set
			{
				this.m_ComplexSelectors = value;
				this.SetupReferences();
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x0005B69C File Offset: 0x0005989C
		internal List<StyleSheet> flattenedRecursiveImports
		{
			get
			{
				return this.m_FlattenedImportedStyleSheets;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0005B6B4 File Offset: 0x000598B4
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x0005B6CC File Offset: 0x000598CC
		public int contentHash
		{
			get
			{
				return this.m_ContentHash;
			}
			set
			{
				this.m_ContentHash = value;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0005B6D8 File Offset: 0x000598D8
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x0005B6F0 File Offset: 0x000598F0
		internal bool isDefaultStyleSheet
		{
			get
			{
				return this.m_IsDefaultStyleSheet;
			}
			set
			{
				this.m_IsDefaultStyleSheet = value;
				bool flag = this.flattenedRecursiveImports != null;
				if (flag)
				{
					foreach (StyleSheet styleSheet in this.flattenedRecursiveImports)
					{
						styleSheet.isDefaultStyleSheet = value;
					}
				}
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0005B760 File Offset: 0x00059960
		private bool TryCheckAccess<T>(T[] list, StyleValueType type, StyleValueHandle handle, out T value)
		{
			bool flag = false;
			value = default(T);
			bool flag2 = handle.valueType == type && handle.valueIndex >= 0 && handle.valueIndex < list.Length;
			if (flag2)
			{
				value = list[handle.valueIndex];
				flag = true;
			}
			else
			{
				Debug.LogErrorFormat(this, "Trying to read value of type {0} while reading a value of type {1}", new object[] { type, handle.valueType });
			}
			return flag;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0005B7E8 File Offset: 0x000599E8
		private T CheckAccess<T>(T[] list, StyleValueType type, StyleValueHandle handle)
		{
			T t = default(T);
			bool flag = handle.valueType != type;
			if (flag)
			{
				Debug.LogErrorFormat(this, "Trying to read value of type {0} while reading a value of type {1}", new object[] { type, handle.valueType });
			}
			else
			{
				bool flag2 = list == null || handle.valueIndex < 0 || handle.valueIndex >= list.Length;
				if (flag2)
				{
					Debug.LogError("Accessing invalid property", this);
				}
				else
				{
					t = list[handle.valueIndex];
				}
			}
			return t;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0005B882 File Offset: 0x00059A82
		internal virtual void OnEnable()
		{
			this.SetupReferences();
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0005B88C File Offset: 0x00059A8C
		internal void FlattenImportedStyleSheetsRecursive()
		{
			this.m_FlattenedImportedStyleSheets = new List<StyleSheet>();
			this.FlattenImportedStyleSheetsRecursive(this);
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0005B8A4 File Offset: 0x00059AA4
		private void FlattenImportedStyleSheetsRecursive(StyleSheet sheet)
		{
			bool flag = sheet.imports == null;
			if (!flag)
			{
				for (int i = 0; i < sheet.imports.Length; i++)
				{
					StyleSheet styleSheet = sheet.imports[i].styleSheet;
					bool flag2 = styleSheet == null;
					if (!flag2)
					{
						styleSheet.isDefaultStyleSheet = this.isDefaultStyleSheet;
						this.FlattenImportedStyleSheetsRecursive(styleSheet);
						this.m_FlattenedImportedStyleSheets.Add(styleSheet);
					}
				}
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0005B920 File Offset: 0x00059B20
		private void SetupReferences()
		{
			bool flag = this.complexSelectors == null || this.rules == null;
			if (!flag)
			{
				foreach (StyleRule styleRule in this.rules)
				{
					foreach (StyleProperty styleProperty in styleRule.properties)
					{
						bool flag2 = StyleSheet.CustomStartsWith(styleProperty.name, StyleSheet.kCustomPropertyMarker);
						if (flag2)
						{
							styleRule.customPropertiesCount++;
							styleProperty.isCustomProperty = true;
						}
						foreach (StyleValueHandle styleValueHandle in styleProperty.values)
						{
							bool flag3 = styleValueHandle.IsVarFunction();
							if (flag3)
							{
								styleProperty.requireVariableResolve = true;
								break;
							}
						}
					}
				}
				int l = 0;
				int num = this.complexSelectors.Length;
				while (l < num)
				{
					this.complexSelectors[l].CachePseudoStateMasks();
					l++;
				}
				this.orderedClassSelectors = new Dictionary<string, StyleComplexSelector>(StringComparer.Ordinal);
				this.orderedNameSelectors = new Dictionary<string, StyleComplexSelector>(StringComparer.Ordinal);
				this.orderedTypeSelectors = new Dictionary<string, StyleComplexSelector>(StringComparer.Ordinal);
				int m = 0;
				while (m < this.complexSelectors.Length)
				{
					StyleComplexSelector styleComplexSelector = this.complexSelectors[m];
					bool flag4 = styleComplexSelector.ruleIndex < this.rules.Length;
					if (flag4)
					{
						styleComplexSelector.rule = this.rules[styleComplexSelector.ruleIndex];
					}
					styleComplexSelector.CalculateHashes();
					styleComplexSelector.orderInStyleSheet = m;
					StyleSelector styleSelector = styleComplexSelector.selectors[styleComplexSelector.selectors.Length - 1];
					StyleSelectorPart styleSelectorPart = styleSelector.parts[0];
					string text = styleSelectorPart.value;
					Dictionary<string, StyleComplexSelector> dictionary = null;
					switch (styleSelectorPart.type)
					{
					case StyleSelectorType.Wildcard:
					case StyleSelectorType.Type:
						text = styleSelectorPart.value ?? "*";
						dictionary = this.orderedTypeSelectors;
						break;
					case StyleSelectorType.Class:
						dictionary = this.orderedClassSelectors;
						break;
					case StyleSelectorType.PseudoClass:
						text = "*";
						dictionary = this.orderedTypeSelectors;
						break;
					case StyleSelectorType.RecursivePseudoClass:
						goto IL_0233;
					case StyleSelectorType.ID:
						dictionary = this.orderedNameSelectors;
						break;
					default:
						goto IL_0233;
					}
					IL_0252:
					bool flag5 = dictionary != null;
					if (flag5)
					{
						StyleComplexSelector styleComplexSelector2;
						bool flag6 = dictionary.TryGetValue(text, out styleComplexSelector2);
						if (flag6)
						{
							styleComplexSelector.nextInTable = styleComplexSelector2;
						}
						dictionary[text] = styleComplexSelector;
					}
					m++;
					continue;
					IL_0233:
					Debug.LogError(string.Format("Invalid first part type {0}", styleSelectorPart.type), this);
					goto IL_0252;
				}
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0005BBD0 File Offset: 0x00059DD0
		internal StyleValueKeyword ReadKeyword(StyleValueHandle handle)
		{
			return (StyleValueKeyword)handle.valueIndex;
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0005BBE8 File Offset: 0x00059DE8
		internal float ReadFloat(StyleValueHandle handle)
		{
			bool flag = handle.valueType == StyleValueType.Dimension;
			float num;
			if (flag)
			{
				Dimension dimension = this.CheckAccess<Dimension>(this.dimensions, StyleValueType.Dimension, handle);
				num = dimension.value;
			}
			else
			{
				num = this.CheckAccess<float>(this.floats, StyleValueType.Float, handle);
			}
			return num;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0005BC30 File Offset: 0x00059E30
		internal bool TryReadFloat(StyleValueHandle handle, out float value)
		{
			bool flag = this.TryCheckAccess<float>(this.floats, StyleValueType.Float, handle, out value);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Dimension dimension;
				bool flag3 = this.TryCheckAccess<Dimension>(this.dimensions, StyleValueType.Float, handle, out dimension);
				value = dimension.value;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0005BC74 File Offset: 0x00059E74
		internal Dimension ReadDimension(StyleValueHandle handle)
		{
			bool flag = handle.valueType == StyleValueType.Float;
			Dimension dimension;
			if (flag)
			{
				float num = this.CheckAccess<float>(this.floats, StyleValueType.Float, handle);
				dimension = new Dimension(num, Dimension.Unit.Unitless);
			}
			else
			{
				dimension = this.CheckAccess<Dimension>(this.dimensions, StyleValueType.Dimension, handle);
			}
			return dimension;
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0005BCBC File Offset: 0x00059EBC
		internal bool TryReadDimension(StyleValueHandle handle, out Dimension value)
		{
			bool flag = this.TryCheckAccess<Dimension>(this.dimensions, StyleValueType.Dimension, handle, out value);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				float num = 0f;
				bool flag3 = this.TryCheckAccess<float>(this.floats, StyleValueType.Float, handle, out num);
				value = new Dimension(num, Dimension.Unit.Unitless);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0005BD0C File Offset: 0x00059F0C
		internal Color ReadColor(StyleValueHandle handle)
		{
			return this.CheckAccess<Color>(this.colors, StyleValueType.Color, handle);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0005BD2C File Offset: 0x00059F2C
		internal bool TryReadColor(StyleValueHandle handle, out Color value)
		{
			return this.TryCheckAccess<Color>(this.colors, StyleValueType.Color, handle, out value);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0005BD50 File Offset: 0x00059F50
		internal string ReadString(StyleValueHandle handle)
		{
			return this.CheckAccess<string>(this.strings, StyleValueType.String, handle);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0005BD74 File Offset: 0x00059F74
		internal bool TryReadString(StyleValueHandle handle, out string value)
		{
			return this.TryCheckAccess<string>(this.strings, StyleValueType.String, handle, out value);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0005BD98 File Offset: 0x00059F98
		internal string ReadEnum(StyleValueHandle handle)
		{
			return this.CheckAccess<string>(this.strings, StyleValueType.Enum, handle);
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0005BDB8 File Offset: 0x00059FB8
		internal bool TryReadEnum(StyleValueHandle handle, out string value)
		{
			return this.TryCheckAccess<string>(this.strings, StyleValueType.Enum, handle, out value);
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0005BDDC File Offset: 0x00059FDC
		internal string ReadVariable(StyleValueHandle handle)
		{
			return this.CheckAccess<string>(this.strings, StyleValueType.Variable, handle);
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0005BDFC File Offset: 0x00059FFC
		internal bool TryReadVariable(StyleValueHandle handle, out string value)
		{
			return this.TryCheckAccess<string>(this.strings, StyleValueType.Variable, handle, out value);
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0005BE20 File Offset: 0x0005A020
		internal string ReadResourcePath(StyleValueHandle handle)
		{
			return this.CheckAccess<string>(this.strings, StyleValueType.ResourcePath, handle);
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0005BE40 File Offset: 0x0005A040
		internal bool TryReadResourcePath(StyleValueHandle handle, out string value)
		{
			return this.TryCheckAccess<string>(this.strings, StyleValueType.ResourcePath, handle, out value);
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0005BE64 File Offset: 0x0005A064
		internal Object ReadAssetReference(StyleValueHandle handle)
		{
			return this.CheckAccess<Object>(this.assets, StyleValueType.AssetReference, handle);
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0005BE84 File Offset: 0x0005A084
		internal string ReadMissingAssetReferenceUrl(StyleValueHandle handle)
		{
			return this.CheckAccess<string>(this.strings, StyleValueType.MissingAssetReference, handle);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0005BEA8 File Offset: 0x0005A0A8
		internal bool TryReadAssetReference(StyleValueHandle handle, out Object value)
		{
			return this.TryCheckAccess<Object>(this.assets, StyleValueType.AssetReference, handle, out value);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0005BECC File Offset: 0x0005A0CC
		internal StyleValueFunction ReadFunction(StyleValueHandle handle)
		{
			return (StyleValueFunction)handle.valueIndex;
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0005BEE4 File Offset: 0x0005A0E4
		internal string ReadFunctionName(StyleValueHandle handle)
		{
			bool flag = handle.valueType != StyleValueType.Function;
			string text;
			if (flag)
			{
				Debug.LogErrorFormat(this, string.Format("Trying to read value of type {0} while reading a value of type {1}", StyleValueType.Function, handle.valueType), Array.Empty<object>());
				text = string.Empty;
			}
			else
			{
				StyleValueFunction valueIndex = (StyleValueFunction)handle.valueIndex;
				text = valueIndex.ToUssString();
			}
			return text;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0005BF48 File Offset: 0x0005A148
		internal ScalableImage ReadScalableImage(StyleValueHandle handle)
		{
			return this.CheckAccess<ScalableImage>(this.scalableImages, StyleValueType.ScalableImage, handle);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0005BF6C File Offset: 0x0005A16C
		private static bool CustomStartsWith(string originalString, string pattern)
		{
			int length = originalString.Length;
			int length2 = pattern.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2 && originalString[num] == pattern[num2])
			{
				num++;
				num2++;
			}
			return (num2 == length2 && length >= length2) || (num == length && length2 >= length);
		}

		// Token: 0x04000A86 RID: 2694
		[SerializeField]
		private bool m_ImportedWithErrors;

		// Token: 0x04000A87 RID: 2695
		[SerializeField]
		private bool m_ImportedWithWarnings;

		// Token: 0x04000A88 RID: 2696
		[SerializeField]
		private StyleRule[] m_Rules;

		// Token: 0x04000A89 RID: 2697
		[SerializeField]
		private StyleComplexSelector[] m_ComplexSelectors;

		// Token: 0x04000A8A RID: 2698
		[SerializeField]
		internal float[] floats;

		// Token: 0x04000A8B RID: 2699
		[SerializeField]
		internal Dimension[] dimensions;

		// Token: 0x04000A8C RID: 2700
		[SerializeField]
		internal Color[] colors;

		// Token: 0x04000A8D RID: 2701
		[SerializeField]
		internal string[] strings;

		// Token: 0x04000A8E RID: 2702
		[SerializeField]
		internal Object[] assets;

		// Token: 0x04000A8F RID: 2703
		[SerializeField]
		internal StyleSheet.ImportStruct[] imports;

		// Token: 0x04000A90 RID: 2704
		[SerializeField]
		private List<StyleSheet> m_FlattenedImportedStyleSheets;

		// Token: 0x04000A91 RID: 2705
		[SerializeField]
		private int m_ContentHash;

		// Token: 0x04000A92 RID: 2706
		[SerializeField]
		internal ScalableImage[] scalableImages;

		// Token: 0x04000A93 RID: 2707
		[NonSerialized]
		internal Dictionary<string, StyleComplexSelector> orderedNameSelectors;

		// Token: 0x04000A94 RID: 2708
		[NonSerialized]
		internal Dictionary<string, StyleComplexSelector> orderedTypeSelectors;

		// Token: 0x04000A95 RID: 2709
		[NonSerialized]
		internal Dictionary<string, StyleComplexSelector> orderedClassSelectors;

		// Token: 0x04000A96 RID: 2710
		[NonSerialized]
		private bool m_IsDefaultStyleSheet;

		// Token: 0x04000A97 RID: 2711
		private static string kCustomPropertyMarker = "--";

		// Token: 0x020002F5 RID: 757
		[Serializable]
		internal struct ImportStruct
		{
			// Token: 0x04000A98 RID: 2712
			public StyleSheet styleSheet;

			// Token: 0x04000A99 RID: 2713
			public string[] mediaQueries;
		}
	}
}

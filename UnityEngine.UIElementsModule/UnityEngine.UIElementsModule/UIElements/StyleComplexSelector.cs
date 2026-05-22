using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x020002EA RID: 746
	[Serializable]
	internal class StyleComplexSelector : ISerializationCallbackReceiver
	{
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0005AE90 File Offset: 0x00059090
		public int specificity
		{
			get
			{
				return this.m_Specificity;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0005AEA8 File Offset: 0x000590A8
		// (set) Token: 0x06001518 RID: 5400 RVA: 0x0005AEB0 File Offset: 0x000590B0
		public StyleRule rule { get; internal set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x0005AEBC File Offset: 0x000590BC
		public bool isSimple
		{
			get
			{
				return this.m_isSimple;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x0005AED4 File Offset: 0x000590D4
		// (set) Token: 0x0600151B RID: 5403 RVA: 0x0005AEEC File Offset: 0x000590EC
		public StyleSelector[] selectors
		{
			get
			{
				return this.m_Selectors;
			}
			internal set
			{
				this.m_Selectors = value;
				this.m_isSimple = this.m_Selectors.Length == 1;
			}
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00002F4A File Offset: 0x0000114A
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0005AF07 File Offset: 0x00059107
		public virtual void OnAfterDeserialize()
		{
			this.m_isSimple = this.m_Selectors.Length == 1;
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0005AF1C File Offset: 0x0005911C
		internal void CachePseudoStateMasks()
		{
			bool flag = StyleComplexSelector.s_PseudoStates == null;
			if (flag)
			{
				StyleComplexSelector.s_PseudoStates = new Dictionary<string, StyleComplexSelector.PseudoStateData>();
				StyleComplexSelector.s_PseudoStates["active"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Active, false);
				StyleComplexSelector.s_PseudoStates["hover"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Hover, false);
				StyleComplexSelector.s_PseudoStates["checked"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Checked, false);
				StyleComplexSelector.s_PseudoStates["selected"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Checked, false);
				StyleComplexSelector.s_PseudoStates["disabled"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Disabled, false);
				StyleComplexSelector.s_PseudoStates["focus"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Focus, false);
				StyleComplexSelector.s_PseudoStates["root"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Root, false);
				StyleComplexSelector.s_PseudoStates["inactive"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Active, true);
				StyleComplexSelector.s_PseudoStates["enabled"] = new StyleComplexSelector.PseudoStateData(PseudoStates.Disabled, true);
			}
			int i = 0;
			int num = this.selectors.Length;
			while (i < num)
			{
				StyleSelector styleSelector = this.selectors[i];
				StyleSelectorPart[] parts = styleSelector.parts;
				PseudoStates pseudoStates = (PseudoStates)0;
				PseudoStates pseudoStates2 = (PseudoStates)0;
				for (int j = 0; j < styleSelector.parts.Length; j++)
				{
					bool flag2 = styleSelector.parts[j].type == StyleSelectorType.PseudoClass;
					if (flag2)
					{
						StyleComplexSelector.PseudoStateData pseudoStateData;
						bool flag3 = StyleComplexSelector.s_PseudoStates.TryGetValue(parts[j].value, out pseudoStateData);
						if (flag3)
						{
							bool flag4 = !pseudoStateData.negate;
							if (flag4)
							{
								pseudoStates |= pseudoStateData.state;
							}
							else
							{
								pseudoStates2 |= pseudoStateData.state;
							}
						}
						else
						{
							Debug.LogWarningFormat("Unknown pseudo class \"{0}\"", new object[] { parts[j].value });
						}
					}
				}
				styleSelector.pseudoStateMask = (int)pseudoStates;
				styleSelector.negatedPseudoStateMask = (int)pseudoStates2;
				i++;
			}
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0005B11C File Offset: 0x0005931C
		public override string ToString()
		{
			return string.Format("[{0}]", string.Join(", ", this.m_Selectors.Select((StyleSelector x) => x.ToString()).ToArray<string>()));
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0005B174 File Offset: 0x00059374
		private static int StyleSelectorPartCompare(StyleSelectorPart x, StyleSelectorPart y)
		{
			bool flag = y.type < x.type;
			int num;
			if (flag)
			{
				num = -1;
			}
			else
			{
				bool flag2 = y.type > x.type;
				if (flag2)
				{
					num = 1;
				}
				else
				{
					num = y.value.CompareTo(x.value);
				}
			}
			return num;
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0005B1CC File Offset: 0x000593CC
		internal unsafe void CalculateHashes()
		{
			bool isSimple = this.isSimple;
			if (!isSimple)
			{
				for (int i = this.selectors.Length - 2; i > -1; i--)
				{
					StyleComplexSelector.m_HashList.AddRange(this.selectors[i].parts);
				}
				StyleComplexSelector.m_HashList.RemoveAll((StyleSelectorPart p) => p.type != StyleSelectorType.Class && p.type != StyleSelectorType.ID && p.type != StyleSelectorType.Type);
				StyleComplexSelector.m_HashList.Sort(new Comparison<StyleSelectorPart>(StyleComplexSelector.StyleSelectorPartCompare));
				bool flag = true;
				StyleSelectorType styleSelectorType = StyleSelectorType.Unknown;
				string text = "";
				int num = 0;
				int num2 = Math.Min(4, StyleComplexSelector.m_HashList.Count);
				for (int j = 0; j < num2; j++)
				{
					bool flag2 = flag;
					if (flag2)
					{
						flag = false;
					}
					else
					{
						while (num < StyleComplexSelector.m_HashList.Count && StyleComplexSelector.m_HashList[num].type == styleSelectorType && StyleComplexSelector.m_HashList[num].value == text)
						{
							num++;
						}
						bool flag3 = num == StyleComplexSelector.m_HashList.Count;
						if (flag3)
						{
							break;
						}
					}
					styleSelectorType = StyleComplexSelector.m_HashList[num].type;
					text = StyleComplexSelector.m_HashList[num].value;
					bool flag4 = styleSelectorType == StyleSelectorType.ID;
					Salt salt;
					if (flag4)
					{
						salt = Salt.IdSalt;
					}
					else
					{
						bool flag5 = styleSelectorType == StyleSelectorType.Class;
						if (flag5)
						{
							salt = Salt.ClassSalt;
						}
						else
						{
							salt = Salt.TagNameSalt;
						}
					}
					*((ref this.ancestorHashes.hashes.FixedElementField) + (IntPtr)j * 4) = text.GetHashCode() * (int)salt;
				}
				StyleComplexSelector.m_HashList.Clear();
			}
		}

		// Token: 0x04000A59 RID: 2649
		[NonSerialized]
		public Hashes ancestorHashes;

		// Token: 0x04000A5A RID: 2650
		[SerializeField]
		private int m_Specificity;

		// Token: 0x04000A5C RID: 2652
		[NonSerialized]
		private bool m_isSimple;

		// Token: 0x04000A5D RID: 2653
		[SerializeField]
		private StyleSelector[] m_Selectors;

		// Token: 0x04000A5E RID: 2654
		[SerializeField]
		internal int ruleIndex;

		// Token: 0x04000A5F RID: 2655
		[NonSerialized]
		internal StyleComplexSelector nextInTable;

		// Token: 0x04000A60 RID: 2656
		[NonSerialized]
		internal int orderInStyleSheet;

		// Token: 0x04000A61 RID: 2657
		private static Dictionary<string, StyleComplexSelector.PseudoStateData> s_PseudoStates;

		// Token: 0x04000A62 RID: 2658
		private static List<StyleSelectorPart> m_HashList = new List<StyleSelectorPart>();

		// Token: 0x020002EB RID: 747
		private struct PseudoStateData
		{
			// Token: 0x06001524 RID: 5412 RVA: 0x0005B3A4 File Offset: 0x000595A4
			public PseudoStateData(PseudoStates state, bool negate)
			{
				this.state = state;
				this.negate = negate;
			}

			// Token: 0x04000A63 RID: 2659
			public readonly PseudoStates state;

			// Token: 0x04000A64 RID: 2660
			public readonly bool negate;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace UnityEngine.UIElements
{
	// Token: 0x02000360 RID: 864
	[HelpURL("UIE-VisualTree-landing")]
	[Serializable]
	public class VisualTreeAsset : ScriptableObject
	{
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0006461C File Offset: 0x0006281C
		// (set) Token: 0x060017BF RID: 6079 RVA: 0x00064634 File Offset: 0x00062834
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

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x00064640 File Offset: 0x00062840
		// (set) Token: 0x060017C1 RID: 6081 RVA: 0x00064658 File Offset: 0x00062858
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

		// Token: 0x060017C2 RID: 6082 RVA: 0x00064664 File Offset: 0x00062864
		internal int GetNextChildSerialNumber()
		{
			List<VisualElementAsset> visualElementAssets = this.m_VisualElementAssets;
			int num = ((visualElementAssets != null) ? visualElementAssets.Count : 0);
			int num2 = num;
			List<TemplateAsset> templateAssets = this.m_TemplateAssets;
			num = num2 + ((templateAssets != null) ? templateAssets.Count : 0);
			int num3 = num;
			List<VisualTreeAsset.UxmlObjectEntry> uxmlObjectEntries = this.m_UxmlObjectEntries;
			return num3 + ((uxmlObjectEntries != null) ? uxmlObjectEntries.Count : 0);
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x000646B4 File Offset: 0x000628B4
		public IEnumerable<VisualTreeAsset> templateDependencies
		{
			get
			{
				bool flag = this.m_Usings == null || this.m_Usings.Count == 0;
				if (flag)
				{
					yield break;
				}
				HashSet<VisualTreeAsset> sent = new HashSet<VisualTreeAsset>();
				foreach (VisualTreeAsset.UsingEntry entry in this.m_Usings)
				{
					bool flag2 = entry.asset != null && !sent.Contains(entry.asset);
					if (flag2)
					{
						sent.Add(entry.asset);
						yield return entry.asset;
					}
					else
					{
						bool flag3 = !string.IsNullOrEmpty(entry.path);
						if (flag3)
						{
							VisualTreeAsset vta = Panel.LoadResource(entry.path, typeof(VisualTreeAsset), GUIUtility.pixelsPerPoint) as VisualTreeAsset;
							bool flag4 = vta != null && !sent.Contains(entry.asset);
							if (flag4)
							{
								sent.Add(entry.asset);
								yield return vta;
							}
							vta = null;
						}
					}
					entry = default(VisualTreeAsset.UsingEntry);
				}
				List<VisualTreeAsset.UsingEntry>.Enumerator enumerator = default(List<VisualTreeAsset.UsingEntry>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x000646D4 File Offset: 0x000628D4
		public IEnumerable<StyleSheet> stylesheets
		{
			get
			{
				HashSet<StyleSheet> sent = new HashSet<StyleSheet>();
				foreach (VisualElementAsset vea in this.m_VisualElementAssets)
				{
					bool hasStylesheets = vea.hasStylesheets;
					if (hasStylesheets)
					{
						foreach (StyleSheet stylesheet in vea.stylesheets)
						{
							bool flag = !sent.Contains(stylesheet);
							if (flag)
							{
								sent.Add(stylesheet);
								yield return stylesheet;
							}
							stylesheet = null;
						}
						List<StyleSheet>.Enumerator enumerator2 = default(List<StyleSheet>.Enumerator);
					}
					bool hasStylesheetPaths = vea.hasStylesheetPaths;
					if (hasStylesheetPaths)
					{
						foreach (string stylesheetPath in vea.stylesheetPaths)
						{
							StyleSheet stylesheet2 = Panel.LoadResource(stylesheetPath, typeof(StyleSheet), GUIUtility.pixelsPerPoint) as StyleSheet;
							bool flag2 = stylesheet2 != null && !sent.Contains(stylesheet2);
							if (flag2)
							{
								sent.Add(stylesheet2);
								yield return stylesheet2;
							}
							stylesheet2 = null;
							stylesheetPath = null;
						}
						List<string>.Enumerator enumerator3 = default(List<string>.Enumerator);
					}
					vea = null;
				}
				List<VisualElementAsset>.Enumerator enumerator = default(List<VisualElementAsset>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x000646F4 File Offset: 0x000628F4
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x0006470C File Offset: 0x0006290C
		internal List<VisualElementAsset> visualElementAssets
		{
			get
			{
				return this.m_VisualElementAssets;
			}
			set
			{
				this.m_VisualElementAssets = value;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x00064718 File Offset: 0x00062918
		// (set) Token: 0x060017C8 RID: 6088 RVA: 0x00064730 File Offset: 0x00062930
		internal List<TemplateAsset> templateAssets
		{
			get
			{
				return this.m_TemplateAssets;
			}
			set
			{
				this.m_TemplateAssets = value;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x0006473A File Offset: 0x0006293A
		internal List<VisualTreeAsset.UxmlObjectEntry> uxmlObjectEntries
		{
			get
			{
				return this.m_UxmlObjectEntries;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x00064742 File Offset: 0x00062942
		internal List<int> uxmlObjectIds
		{
			get
			{
				return this.m_UxmlObjectIds;
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0006474C File Offset: 0x0006294C
		internal void RegisterUxmlObject(UxmlObjectAsset uxmlObjectAsset)
		{
			if (this.m_UxmlObjectEntries == null)
			{
				this.m_UxmlObjectEntries = new List<VisualTreeAsset.UxmlObjectEntry>();
			}
			if (this.m_UxmlObjectIds == null)
			{
				this.m_UxmlObjectIds = new List<int>();
			}
			VisualTreeAsset.UxmlObjectEntry uxmlObjectEntry = this.GetUxmlObjectEntry(uxmlObjectAsset.parentId);
			bool flag = uxmlObjectEntry.uxmlObjectAssets != null;
			if (flag)
			{
				uxmlObjectEntry.uxmlObjectAssets.Add(uxmlObjectAsset);
			}
			else
			{
				this.m_UxmlObjectEntries.Add(new VisualTreeAsset.UxmlObjectEntry(uxmlObjectAsset.parentId, new List<UxmlObjectAsset> { uxmlObjectAsset }));
				this.m_UxmlObjectIds.Add(uxmlObjectAsset.id);
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000647E4 File Offset: 0x000629E4
		internal List<T> GetUxmlObjects<T>(IUxmlAttributes asset, CreationContext cc) where T : new()
		{
			bool flag = this.m_UxmlObjectEntries == null;
			List<T> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				UxmlAsset uxmlAsset = asset as UxmlAsset;
				bool flag2 = uxmlAsset != null;
				if (flag2)
				{
					VisualTreeAsset.UxmlObjectEntry uxmlObjectEntry = this.GetUxmlObjectEntry(uxmlAsset.id);
					bool flag3 = uxmlObjectEntry.uxmlObjectAssets != null;
					if (flag3)
					{
						List<T> list2 = null;
						foreach (UxmlObjectAsset uxmlObjectAsset in uxmlObjectEntry.uxmlObjectAssets)
						{
							IBaseUxmlObjectFactory uxmlObjectFactory = this.GetUxmlObjectFactory(uxmlObjectAsset);
							IUxmlObjectFactory<T> uxmlObjectFactory2 = uxmlObjectFactory as IUxmlObjectFactory<T>;
							bool flag4 = uxmlObjectFactory2 == null;
							if (!flag4)
							{
								T t = uxmlObjectFactory2.CreateObject(uxmlObjectAsset, cc);
								bool flag5 = list2 == null;
								if (flag5)
								{
									list2 = new List<T> { t };
								}
								else
								{
									list2.Add(t);
								}
							}
						}
						return list2;
					}
				}
				list = null;
			}
			return list;
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000648E8 File Offset: 0x00062AE8
		internal bool AssetEntryExists(string path, Type type)
		{
			bool flag = this.m_AssetEntries == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				foreach (VisualTreeAsset.AssetEntry assetEntry in this.m_AssetEntries)
				{
					bool flag3 = assetEntry.path == path && assetEntry.type == type;
					if (flag3)
					{
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x00064978 File Offset: 0x00062B78
		internal void RegisterAssetEntry(string path, Type type, Object asset)
		{
			if (this.m_AssetEntries == null)
			{
				this.m_AssetEntries = new List<VisualTreeAsset.AssetEntry>();
			}
			this.m_AssetEntries.Add(new VisualTreeAsset.AssetEntry(path, type, asset));
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000649A4 File Offset: 0x00062BA4
		internal T GetAsset<T>(string path) where T : Object
		{
			foreach (VisualTreeAsset.AssetEntry assetEntry in this.m_AssetEntries)
			{
				bool flag = assetEntry.path.Equals(path) && assetEntry.type == typeof(T);
				if (flag)
				{
					return assetEntry.asset as T;
				}
			}
			return default(T);
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x00064A44 File Offset: 0x00062C44
		internal VisualTreeAsset.UxmlObjectEntry GetUxmlObjectEntry(int id)
		{
			bool flag = this.m_UxmlObjectEntries != null;
			if (flag)
			{
				foreach (VisualTreeAsset.UxmlObjectEntry uxmlObjectEntry in this.m_UxmlObjectEntries)
				{
					bool flag2 = uxmlObjectEntry.parentId == id;
					if (flag2)
					{
						return uxmlObjectEntry;
					}
				}
			}
			return default(VisualTreeAsset.UxmlObjectEntry);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x00064AC8 File Offset: 0x00062CC8
		private IBaseUxmlObjectFactory GetUxmlObjectFactory(UxmlObjectAsset uxmlObjectAsset)
		{
			List<IBaseUxmlObjectFactory> list;
			bool flag = !UxmlObjectFactoryRegistry.TryGetFactories(uxmlObjectAsset.fullTypeName, out list);
			IBaseUxmlObjectFactory baseUxmlObjectFactory;
			if (flag)
			{
				Debug.LogErrorFormat("Element '{0}' has no registered factory method.", new object[] { uxmlObjectAsset.fullTypeName });
				baseUxmlObjectFactory = null;
			}
			else
			{
				IBaseUxmlObjectFactory baseUxmlObjectFactory2 = null;
				CreationContext creationContext = new CreationContext(null, this, null);
				foreach (IBaseUxmlObjectFactory baseUxmlObjectFactory3 in list)
				{
					bool flag2 = baseUxmlObjectFactory3.AcceptsAttributeBag(uxmlObjectAsset, creationContext);
					if (flag2)
					{
						baseUxmlObjectFactory2 = baseUxmlObjectFactory3;
						break;
					}
				}
				bool flag3 = baseUxmlObjectFactory2 == null;
				if (flag3)
				{
					Debug.LogErrorFormat("Element '{0}' has a no factory that accept the set of XML attributes specified.", new object[] { uxmlObjectAsset.fullTypeName });
					baseUxmlObjectFactory = null;
				}
				else
				{
					baseUxmlObjectFactory = baseUxmlObjectFactory2;
				}
			}
			return baseUxmlObjectFactory;
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x00064BA0 File Offset: 0x00062DA0
		// (set) Token: 0x060017D3 RID: 6099 RVA: 0x00064BB8 File Offset: 0x00062DB8
		internal List<VisualTreeAsset.SlotDefinition> slots
		{
			get
			{
				return this.m_Slots;
			}
			set
			{
				this.m_Slots = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x00064BC4 File Offset: 0x00062DC4
		// (set) Token: 0x060017D5 RID: 6101 RVA: 0x00064BDC File Offset: 0x00062DDC
		internal int contentContainerId
		{
			get
			{
				return this.m_ContentContainerId;
			}
			set
			{
				this.m_ContentContainerId = value;
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x00064BE8 File Offset: 0x00062DE8
		public TemplateContainer Instantiate()
		{
			TemplateContainer templateContainer = new TemplateContainer(base.name);
			try
			{
				this.CloneTree(templateContainer, VisualTreeAsset.s_TemporarySlotInsertionPoints, null);
			}
			finally
			{
				VisualTreeAsset.s_TemporarySlotInsertionPoints.Clear();
			}
			return templateContainer;
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00064C38 File Offset: 0x00062E38
		public TemplateContainer Instantiate(string bindingPath)
		{
			TemplateContainer templateContainer = this.Instantiate();
			templateContainer.bindingPath = bindingPath;
			return templateContainer;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00064C5C File Offset: 0x00062E5C
		public TemplateContainer CloneTree()
		{
			return this.Instantiate();
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00064C74 File Offset: 0x00062E74
		public TemplateContainer CloneTree(string bindingPath)
		{
			return this.Instantiate(bindingPath);
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00064C90 File Offset: 0x00062E90
		public void CloneTree(VisualElement target)
		{
			int num;
			int num2;
			this.CloneTree(target, out num, out num2);
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00064CAC File Offset: 0x00062EAC
		public void CloneTree(VisualElement target, out int firstElementIndex, out int elementAddedCount)
		{
			bool flag = target == null;
			if (flag)
			{
				throw new ArgumentNullException("target");
			}
			firstElementIndex = target.childCount;
			try
			{
				this.CloneTree(target, VisualTreeAsset.s_TemporarySlotInsertionPoints, null);
			}
			finally
			{
				elementAddedCount = target.childCount - firstElementIndex;
				VisualTreeAsset.s_TemporarySlotInsertionPoints.Clear();
			}
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00064D10 File Offset: 0x00062F10
		internal void CloneTree(VisualElement target, Dictionary<string, VisualElement> slotInsertionPoints, List<TemplateAsset.AttributeOverride> attributeOverrides)
		{
			bool flag = target == null;
			if (flag)
			{
				throw new ArgumentNullException("target");
			}
			bool flag2 = (this.visualElementAssets == null || this.visualElementAssets.Count <= 0) && (this.templateAssets == null || this.templateAssets.Count <= 0);
			if (!flag2)
			{
				TemplateContainer templateContainer = target as TemplateContainer;
				bool flag3 = templateContainer != null;
				if (flag3)
				{
					templateContainer.templateSource = this;
				}
				Dictionary<int, List<VisualElementAsset>> dictionary = new Dictionary<int, List<VisualElementAsset>>();
				int num = ((this.visualElementAssets == null) ? 0 : this.visualElementAssets.Count);
				int num2 = ((this.templateAssets == null) ? 0 : this.templateAssets.Count);
				for (int i = 0; i < num + num2; i++)
				{
					VisualElementAsset visualElementAsset = ((i < num) ? this.visualElementAssets[i] : this.templateAssets[i - num]);
					List<VisualElementAsset> list;
					bool flag4 = !dictionary.TryGetValue(visualElementAsset.parentId, out list);
					if (flag4)
					{
						list = new List<VisualElementAsset>();
						dictionary.Add(visualElementAsset.parentId, list);
					}
					list.Add(visualElementAsset);
				}
				List<VisualElementAsset> list2;
				dictionary.TryGetValue(0, out list2);
				bool flag5 = list2 == null || list2.Count == 0;
				if (!flag5)
				{
					Debug.Assert(list2.Count == 1);
					VisualElementAsset visualElementAsset2 = list2[0];
					VisualTreeAsset.AssignClassListFromAssetToElement(visualElementAsset2, target);
					VisualTreeAsset.AssignStyleSheetFromAssetToElement(visualElementAsset2, target);
					list2.Clear();
					dictionary.TryGetValue(visualElementAsset2.id, out list2);
					bool flag6 = list2 == null || list2.Count == 0;
					if (!flag6)
					{
						list2.Sort(new Comparison<VisualElementAsset>(VisualTreeAsset.CompareForOrder));
						foreach (VisualElementAsset visualElementAsset3 in list2)
						{
							Assert.IsNotNull<VisualElementAsset>(visualElementAsset3);
							VisualElement visualElement = this.CloneSetupRecursively(visualElementAsset3, dictionary, new CreationContext(slotInsertionPoints, attributeOverrides, this, target));
							bool flag7 = visualElement == null;
							if (!flag7)
							{
								visualElement.visualTreeAssetSource = this;
								target.hierarchy.Add(visualElement);
							}
						}
					}
				}
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00064F60 File Offset: 0x00063160
		private VisualElement CloneSetupRecursively(VisualElementAsset root, Dictionary<int, List<VisualElementAsset>> idToChildren, CreationContext context)
		{
			bool skipClone = root.skipClone;
			VisualElement visualElement;
			if (skipClone)
			{
				visualElement = null;
			}
			else
			{
				VisualElement visualElement2 = VisualTreeAsset.Create(root, context);
				bool flag = visualElement2 == null;
				if (flag)
				{
					visualElement = null;
				}
				else
				{
					bool flag2 = root.id == context.visualTreeAsset.contentContainerId;
					if (flag2)
					{
						bool flag3 = context.target is TemplateContainer;
						if (flag3)
						{
							((TemplateContainer)context.target).SetContentContainer(visualElement2);
						}
						else
						{
							Debug.LogError("Trying to clone a VisualTreeAsset with a custom content container into a element which is not a template container");
						}
					}
					string text;
					bool flag4 = context.slotInsertionPoints != null && this.TryGetSlotInsertionPoint(root.id, out text);
					if (flag4)
					{
						context.slotInsertionPoints.Add(text, visualElement2);
					}
					bool flag5 = root.ruleIndex != -1;
					if (flag5)
					{
						bool flag6 = this.inlineSheet == null;
						if (flag6)
						{
							Debug.LogWarning("VisualElementAsset has a RuleIndex but no inlineStyleSheet");
						}
						else
						{
							StyleRule styleRule = this.inlineSheet.rules[root.ruleIndex];
							visualElement2.SetInlineRule(this.inlineSheet, styleRule);
						}
					}
					bool flag7 = root.ruleIndex != -1;
					if (flag7)
					{
						bool flag8 = this.inlineSheet == null;
						if (flag8)
						{
							Debug.LogWarning("VisualElementAsset has a RuleIndex but no inlineStyleSheet");
						}
						else
						{
							StyleRule styleRule2 = this.inlineSheet.rules[root.ruleIndex];
							visualElement2.SetInlineRule(this.inlineSheet, styleRule2);
						}
					}
					TemplateAsset templateAsset = root as TemplateAsset;
					List<VisualElementAsset> list;
					bool flag9 = idToChildren.TryGetValue(root.id, out list);
					if (flag9)
					{
						list.Sort(new Comparison<VisualElementAsset>(VisualTreeAsset.CompareForOrder));
						using (List<VisualElementAsset>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								VisualElementAsset childVea = enumerator.Current;
								VisualElement visualElement3 = this.CloneSetupRecursively(childVea, idToChildren, context);
								bool flag10 = visualElement3 == null;
								if (!flag10)
								{
									bool flag11 = templateAsset == null;
									if (flag11)
									{
										visualElement2.Add(visualElement3);
									}
									else
									{
										int num = ((templateAsset.slotUsages == null) ? (-1) : templateAsset.slotUsages.FindIndex((VisualTreeAsset.SlotUsageEntry u) => u.assetId == childVea.id));
										bool flag12 = num != -1;
										if (flag12)
										{
											string slotName = templateAsset.slotUsages[num].slotName;
											Assert.IsFalse(string.IsNullOrEmpty(slotName), "a lost name should not be null or empty, this probably points to an importer or serialization bug");
											VisualElement visualElement4;
											bool flag13 = context.slotInsertionPoints == null || !context.slotInsertionPoints.TryGetValue(slotName, out visualElement4);
											if (flag13)
											{
												Debug.LogErrorFormat("Slot '{0}' was not found. Existing slots: {1}", new object[]
												{
													slotName,
													(context.slotInsertionPoints == null) ? string.Empty : string.Join(", ", context.slotInsertionPoints.Keys.ToArray<string>())
												});
												visualElement2.Add(visualElement3);
											}
											else
											{
												visualElement4.Add(visualElement3);
											}
										}
										else
										{
											visualElement2.Add(visualElement3);
										}
									}
								}
							}
						}
					}
					bool flag14 = templateAsset != null && context.slotInsertionPoints != null;
					if (flag14)
					{
						context.slotInsertionPoints.Clear();
					}
					visualElement = visualElement2;
				}
			}
			return visualElement;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000652B0 File Offset: 0x000634B0
		private static int CompareForOrder(VisualElementAsset a, VisualElementAsset b)
		{
			return a.orderInDocument.CompareTo(b.orderInDocument);
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000652D4 File Offset: 0x000634D4
		internal bool TryGetSlotInsertionPoint(int insertionPointId, out string slotName)
		{
			bool flag = this.m_Slots == null;
			bool flag2;
			if (flag)
			{
				slotName = null;
				flag2 = false;
			}
			else
			{
				for (int i = 0; i < this.m_Slots.Count; i++)
				{
					VisualTreeAsset.SlotDefinition slotDefinition = this.m_Slots[i];
					bool flag3 = slotDefinition.insertionPointId == insertionPointId;
					if (flag3)
					{
						slotName = slotDefinition.name;
						return true;
					}
				}
				slotName = null;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x00065348 File Offset: 0x00063548
		internal VisualTreeAsset ResolveTemplate(string templateName)
		{
			bool flag = this.m_Usings == null || this.m_Usings.Count == 0;
			VisualTreeAsset visualTreeAsset;
			if (flag)
			{
				visualTreeAsset = null;
			}
			else
			{
				int num = this.m_Usings.BinarySearch(new VisualTreeAsset.UsingEntry(templateName, string.Empty), VisualTreeAsset.UsingEntry.comparer);
				bool flag2 = num < 0;
				if (flag2)
				{
					visualTreeAsset = null;
				}
				else
				{
					bool flag3 = this.m_Usings[num].asset;
					if (flag3)
					{
						visualTreeAsset = this.m_Usings[num].asset;
					}
					else
					{
						string path = this.m_Usings[num].path;
						visualTreeAsset = Panel.LoadResource(path, typeof(VisualTreeAsset), GUIUtility.pixelsPerPoint) as VisualTreeAsset;
					}
				}
			}
			return visualTreeAsset;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00065404 File Offset: 0x00063604
		internal static VisualElement Create(VisualElementAsset asset, CreationContext ctx)
		{
			VisualTreeAsset.<>c__DisplayClass65_0 CS$<>8__locals1;
			CS$<>8__locals1.asset = asset;
			List<IUxmlFactory> list;
			bool flag = !VisualElementFactoryRegistry.TryGetValue(CS$<>8__locals1.asset.fullTypeName, out list);
			if (flag)
			{
				bool flag2 = CS$<>8__locals1.asset.fullTypeName.StartsWith("UnityEngine.Experimental.UIElements.") || CS$<>8__locals1.asset.fullTypeName.StartsWith("UnityEditor.Experimental.UIElements.");
				if (flag2)
				{
					string text = CS$<>8__locals1.asset.fullTypeName.Replace(".Experimental.UIElements", ".UIElements");
					bool flag3 = !VisualElementFactoryRegistry.TryGetValue(text, out list);
					if (flag3)
					{
						return VisualTreeAsset.<Create>g__CreateError|65_0(ref CS$<>8__locals1);
					}
				}
				else
				{
					bool flag4 = CS$<>8__locals1.asset.fullTypeName == "UXML";
					if (!flag4)
					{
						return VisualTreeAsset.<Create>g__CreateError|65_0(ref CS$<>8__locals1);
					}
					VisualElementFactoryRegistry.TryGetValue(typeof(UxmlRootElementFactory).Namespace + "." + CS$<>8__locals1.asset.fullTypeName, out list);
				}
			}
			IUxmlFactory uxmlFactory = null;
			foreach (IUxmlFactory uxmlFactory2 in list)
			{
				bool flag5 = uxmlFactory2.AcceptsAttributeBag(CS$<>8__locals1.asset, ctx);
				if (flag5)
				{
					uxmlFactory = uxmlFactory2;
					break;
				}
			}
			bool flag6 = uxmlFactory == null;
			VisualElement visualElement;
			if (flag6)
			{
				Debug.LogErrorFormat("Element '{0}' has a no factory that accept the set of XML attributes specified.", new object[] { CS$<>8__locals1.asset.fullTypeName });
				visualElement = new Label(string.Format("Type with no factory: '{0}'", CS$<>8__locals1.asset.fullTypeName));
			}
			else
			{
				VisualElement visualElement2 = uxmlFactory.Create(CS$<>8__locals1.asset, ctx);
				bool flag7 = visualElement2 != null;
				if (flag7)
				{
					VisualTreeAsset.AssignClassListFromAssetToElement(CS$<>8__locals1.asset, visualElement2);
					VisualTreeAsset.AssignStyleSheetFromAssetToElement(CS$<>8__locals1.asset, visualElement2);
				}
				visualElement = visualElement2;
			}
			return visualElement;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000655EC File Offset: 0x000637EC
		private static void AssignClassListFromAssetToElement(VisualElementAsset asset, VisualElement element)
		{
			bool flag = asset.classes != null;
			if (flag)
			{
				for (int i = 0; i < asset.classes.Length; i++)
				{
					element.AddToClassList(asset.classes[i]);
				}
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x00065634 File Offset: 0x00063834
		private static void AssignStyleSheetFromAssetToElement(VisualElementAsset asset, VisualElement element)
		{
			bool hasStylesheetPaths = asset.hasStylesheetPaths;
			if (hasStylesheetPaths)
			{
				for (int i = 0; i < asset.stylesheetPaths.Count; i++)
				{
					element.AddStyleSheetPath(asset.stylesheetPaths[i]);
				}
			}
			bool hasStylesheets = asset.hasStylesheets;
			if (hasStylesheets)
			{
				for (int j = 0; j < asset.stylesheets.Count; j++)
				{
					bool flag = asset.stylesheets[j] != null;
					if (flag)
					{
						element.styleSheets.Add(asset.stylesheets[j]);
					}
				}
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x000656E4 File Offset: 0x000638E4
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x000656FC File Offset: 0x000638FC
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

		// Token: 0x060017E8 RID: 6120 RVA: 0x0006571C File Offset: 0x0006391C
		[CompilerGenerated]
		internal static VisualElement <Create>g__CreateError|65_0(ref VisualTreeAsset.<>c__DisplayClass65_0 A_0)
		{
			Debug.LogErrorFormat("Element '{0}' has no registered factory method.", new object[] { A_0.asset.fullTypeName });
			return new Label(string.Format("Unknown type: '{0}'", A_0.asset.fullTypeName));
		}

		// Token: 0x04000B9E RID: 2974
		internal static string LinkedVEAInTemplatePropertyName = "--unity-linked-vea-in-template";

		// Token: 0x04000B9F RID: 2975
		[SerializeField]
		private bool m_ImportedWithErrors;

		// Token: 0x04000BA0 RID: 2976
		[SerializeField]
		private bool m_ImportedWithWarnings;

		// Token: 0x04000BA1 RID: 2977
		private static readonly Dictionary<string, VisualElement> s_TemporarySlotInsertionPoints = new Dictionary<string, VisualElement>();

		// Token: 0x04000BA2 RID: 2978
		[SerializeField]
		private List<VisualTreeAsset.UsingEntry> m_Usings;

		// Token: 0x04000BA3 RID: 2979
		[SerializeField]
		internal StyleSheet inlineSheet;

		// Token: 0x04000BA4 RID: 2980
		[SerializeField]
		private List<VisualElementAsset> m_VisualElementAssets;

		// Token: 0x04000BA5 RID: 2981
		[SerializeField]
		private List<TemplateAsset> m_TemplateAssets;

		// Token: 0x04000BA6 RID: 2982
		[SerializeField]
		private List<VisualTreeAsset.UxmlObjectEntry> m_UxmlObjectEntries;

		// Token: 0x04000BA7 RID: 2983
		[SerializeField]
		private List<int> m_UxmlObjectIds;

		// Token: 0x04000BA8 RID: 2984
		[SerializeField]
		private List<VisualTreeAsset.AssetEntry> m_AssetEntries;

		// Token: 0x04000BA9 RID: 2985
		[SerializeField]
		private List<VisualTreeAsset.SlotDefinition> m_Slots;

		// Token: 0x04000BAA RID: 2986
		[SerializeField]
		private int m_ContentContainerId;

		// Token: 0x04000BAB RID: 2987
		[SerializeField]
		private int m_ContentHash;

		// Token: 0x02000361 RID: 865
		[Serializable]
		internal struct UsingEntry
		{
			// Token: 0x060017E9 RID: 6121 RVA: 0x00065767 File Offset: 0x00063967
			public UsingEntry(string alias, string path)
			{
				this.alias = alias;
				this.path = path;
				this.asset = null;
			}

			// Token: 0x04000BAC RID: 2988
			internal static readonly IComparer<VisualTreeAsset.UsingEntry> comparer = new VisualTreeAsset.UsingEntryComparer();

			// Token: 0x04000BAD RID: 2989
			[SerializeField]
			public string alias;

			// Token: 0x04000BAE RID: 2990
			[SerializeField]
			public string path;

			// Token: 0x04000BAF RID: 2991
			[SerializeField]
			public VisualTreeAsset asset;
		}

		// Token: 0x02000362 RID: 866
		private class UsingEntryComparer : IComparer<VisualTreeAsset.UsingEntry>
		{
			// Token: 0x060017EB RID: 6123 RVA: 0x0006578C File Offset: 0x0006398C
			public int Compare(VisualTreeAsset.UsingEntry x, VisualTreeAsset.UsingEntry y)
			{
				return string.CompareOrdinal(x.alias, y.alias);
			}
		}

		// Token: 0x02000363 RID: 867
		[Serializable]
		internal struct SlotDefinition
		{
			// Token: 0x04000BB0 RID: 2992
			[SerializeField]
			public string name;

			// Token: 0x04000BB1 RID: 2993
			[SerializeField]
			public int insertionPointId;
		}

		// Token: 0x02000364 RID: 868
		[Serializable]
		internal struct SlotUsageEntry
		{
			// Token: 0x04000BB2 RID: 2994
			[SerializeField]
			public string slotName;

			// Token: 0x04000BB3 RID: 2995
			[SerializeField]
			public int assetId;
		}

		// Token: 0x02000365 RID: 869
		[Serializable]
		internal struct UxmlObjectEntry
		{
			// Token: 0x060017ED RID: 6125 RVA: 0x000657AF File Offset: 0x000639AF
			public UxmlObjectEntry(int parentId, List<UxmlObjectAsset> uxmlObjectAssets)
			{
				this.parentId = parentId;
				this.uxmlObjectAssets = uxmlObjectAssets;
			}

			// Token: 0x04000BB4 RID: 2996
			[SerializeField]
			public int parentId;

			// Token: 0x04000BB5 RID: 2997
			[SerializeField]
			public List<UxmlObjectAsset> uxmlObjectAssets;
		}

		// Token: 0x02000366 RID: 870
		[Serializable]
		private struct AssetEntry
		{
			// Token: 0x170005AA RID: 1450
			// (get) Token: 0x060017EE RID: 6126 RVA: 0x000657C0 File Offset: 0x000639C0
			public Type type
			{
				get
				{
					Type type;
					if ((type = this.m_CachedType) == null)
					{
						type = (this.m_CachedType = Type.GetType(this.typeFullName));
					}
					return type;
				}
			}

			// Token: 0x060017EF RID: 6127 RVA: 0x000657EB File Offset: 0x000639EB
			public AssetEntry(string path, Type type, Object asset)
			{
				this.path = path;
				this.typeFullName = type.AssemblyQualifiedName;
				this.asset = asset;
				this.m_CachedType = type;
			}

			// Token: 0x04000BB6 RID: 2998
			[SerializeField]
			public string path;

			// Token: 0x04000BB7 RID: 2999
			[SerializeField]
			public string typeFullName;

			// Token: 0x04000BB8 RID: 3000
			[SerializeField]
			public Object asset;

			// Token: 0x04000BB9 RID: 3001
			private Type m_CachedType;
		}
	}
}

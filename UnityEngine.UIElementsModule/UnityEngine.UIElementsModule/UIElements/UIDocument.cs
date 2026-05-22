using System;
using System.Collections.Generic;
using UnityEngine.Assertions;

namespace UnityEngine.UIElements
{
	// Token: 0x02000221 RID: 545
	[HelpURL("UIE-get-started-with-runtime-ui")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[DefaultExecutionOrder(-100)]
	[AddComponentMenu("UI Toolkit/UI Document")]
	public sealed class UIDocument : MonoBehaviour
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00037034 File Offset: 0x00035234
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0003704C File Offset: 0x0003524C
		public PanelSettings panelSettings
		{
			get
			{
				return this.m_PanelSettings;
			}
			set
			{
				bool flag = this.parentUI == null;
				if (flag)
				{
					bool flag2 = this.m_PanelSettings == value;
					if (flag2)
					{
						this.m_PreviousPanelSettings = this.m_PanelSettings;
						return;
					}
					bool flag3 = this.m_PanelSettings != null;
					if (flag3)
					{
						this.m_PanelSettings.DetachUIDocument(this);
					}
					this.m_PanelSettings = value;
					bool flag4 = this.m_PanelSettings != null;
					if (flag4)
					{
						this.m_PanelSettings.AttachAndInsertUIDocumentToVisualTree(this);
					}
				}
				else
				{
					Assert.AreEqual<PanelSettings>(this.parentUI.m_PanelSettings, value);
					this.m_PanelSettings = this.parentUI.m_PanelSettings;
				}
				bool flag5 = this.m_ChildrenContent != null;
				if (flag5)
				{
					foreach (UIDocument uidocument in this.m_ChildrenContent.m_AttachedUIDocuments)
					{
						uidocument.panelSettings = this.m_PanelSettings;
					}
				}
				this.m_PreviousPanelSettings = this.m_PanelSettings;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00037170 File Offset: 0x00035370
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00037178 File Offset: 0x00035378
		public UIDocument parentUI
		{
			get
			{
				return this.m_ParentUI;
			}
			private set
			{
				this.m_ParentUI = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00037184 File Offset: 0x00035384
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0003719C File Offset: 0x0003539C
		public VisualTreeAsset visualTreeAsset
		{
			get
			{
				return this.sourceAsset;
			}
			set
			{
				this.sourceAsset = value;
				this.RecreateUI();
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x000371B0 File Offset: 0x000353B0
		public VisualElement rootVisualElement
		{
			get
			{
				return this.m_RootVisualElement;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x000371C8 File Offset: 0x000353C8
		internal int firstChildInserIndex
		{
			get
			{
				return this.m_FirstChildInsertIndex;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x000371D0 File Offset: 0x000353D0
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x000371D8 File Offset: 0x000353D8
		public float sortingOrder
		{
			get
			{
				return this.m_SortingOrder;
			}
			set
			{
				bool flag = this.m_SortingOrder == value;
				if (!flag)
				{
					this.m_SortingOrder = value;
					this.ApplySortingOrder();
				}
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00037204 File Offset: 0x00035404
		internal void ApplySortingOrder()
		{
			this.AddRootVisualElementToTree();
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0003720E File Offset: 0x0003540E
		private UIDocument()
		{
			this.m_UIDocumentCreationIndex = UIDocument.s_CurrentUIDocumentCounter++;
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0003724B File Offset: 0x0003544B
		private void Awake()
		{
			this.SetupFromHierarchy();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00037258 File Offset: 0x00035458
		private void OnEnable()
		{
			bool flag = this.parentUI != null && this.m_PanelSettings == null;
			if (flag)
			{
				this.m_PanelSettings = this.parentUI.m_PanelSettings;
			}
			bool flag2 = this.m_RootVisualElement == null;
			if (flag2)
			{
				this.RecreateUI();
			}
			else
			{
				this.AddRootVisualElementToTree();
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000372BC File Offset: 0x000354BC
		private void SetupFromHierarchy()
		{
			bool flag = this.parentUI != null;
			if (flag)
			{
				this.parentUI.RemoveChild(this);
			}
			this.parentUI = this.FindUIDocumentParent();
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000372F8 File Offset: 0x000354F8
		private UIDocument FindUIDocumentParent()
		{
			Transform transform = base.transform;
			Transform parent = transform.parent;
			bool flag = parent != null;
			if (flag)
			{
				UIDocument[] componentsInParent = parent.GetComponentsInParent<UIDocument>(true);
				bool flag2 = componentsInParent != null && componentsInParent.Length != 0;
				if (flag2)
				{
					return componentsInParent[0];
				}
			}
			return null;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0003734C File Offset: 0x0003554C
		internal void Reset()
		{
			bool flag = this.parentUI == null;
			if (flag)
			{
				PanelSettings previousPanelSettings = this.m_PreviousPanelSettings;
				if (previousPanelSettings != null)
				{
					previousPanelSettings.DetachUIDocument(this);
				}
				this.panelSettings = null;
			}
			this.SetupFromHierarchy();
			bool flag2 = this.parentUI != null;
			if (flag2)
			{
				this.m_PanelSettings = this.parentUI.m_PanelSettings;
				this.AddRootVisualElementToTree();
			}
			else
			{
				bool flag3 = this.m_PanelSettings != null;
				if (flag3)
				{
					this.AddRootVisualElementToTree();
				}
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000373D4 File Offset: 0x000355D4
		private void AddChildAndInsertContentToVisualTree(UIDocument child)
		{
			bool flag = this.m_ChildrenContent == null;
			if (flag)
			{
				this.m_ChildrenContent = new UIDocumentList();
			}
			else
			{
				this.m_ChildrenContent.RemoveFromListAndFromVisualTree(child);
			}
			this.m_ChildrenContent.AddToListAndToVisualTree(child, this.m_RootVisualElement, this.m_FirstChildInsertIndex);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00037426 File Offset: 0x00035626
		private void RemoveChild(UIDocument child)
		{
			UIDocumentList childrenContent = this.m_ChildrenContent;
			if (childrenContent != null)
			{
				childrenContent.RemoveFromListAndFromVisualTree(child);
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0003743C File Offset: 0x0003563C
		private void RecreateUI()
		{
			bool flag = this.m_RootVisualElement != null;
			if (flag)
			{
				this.RemoveFromHierarchy();
				this.m_RootVisualElement = null;
			}
			bool flag2 = this.sourceAsset != null;
			if (flag2)
			{
				this.m_RootVisualElement = this.sourceAsset.Instantiate();
				bool flag3 = this.m_RootVisualElement == null;
				if (flag3)
				{
					Debug.LogError("The UXML file set for the UIDocument could not be cloned.");
				}
			}
			bool flag4 = this.m_RootVisualElement == null;
			if (flag4)
			{
				this.m_RootVisualElement = new TemplateContainer
				{
					name = base.gameObject.name + "-container"
				};
			}
			else
			{
				this.m_RootVisualElement.name = base.gameObject.name + "-container";
			}
			this.m_RootVisualElement.pickingMode = PickingMode.Ignore;
			bool isActiveAndEnabled = base.isActiveAndEnabled;
			if (isActiveAndEnabled)
			{
				this.AddRootVisualElementToTree();
			}
			this.m_FirstChildInsertIndex = this.m_RootVisualElement.childCount;
			bool flag5 = this.m_ChildrenContent != null;
			if (flag5)
			{
				bool flag6 = this.m_ChildrenContentCopy == null;
				if (flag6)
				{
					this.m_ChildrenContentCopy = new List<UIDocument>(this.m_ChildrenContent.m_AttachedUIDocuments);
				}
				else
				{
					this.m_ChildrenContentCopy.AddRange(this.m_ChildrenContent.m_AttachedUIDocuments);
				}
				foreach (UIDocument uidocument in this.m_ChildrenContentCopy)
				{
					bool isActiveAndEnabled2 = uidocument.isActiveAndEnabled;
					if (isActiveAndEnabled2)
					{
						bool flag7 = uidocument.m_RootVisualElement == null;
						if (flag7)
						{
							uidocument.RecreateUI();
						}
						else
						{
							this.AddChildAndInsertContentToVisualTree(uidocument);
						}
					}
				}
				this.m_ChildrenContentCopy.Clear();
			}
			this.SetupRootClassList();
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00037618 File Offset: 0x00035818
		private void SetupRootClassList()
		{
			VisualElement rootVisualElement = this.m_RootVisualElement;
			if (rootVisualElement != null)
			{
				rootVisualElement.EnableInClassList("unity-ui-document__root", this.parentUI == null);
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00037640 File Offset: 0x00035840
		private void AddRootVisualElementToTree()
		{
			bool flag = !base.enabled;
			if (!flag)
			{
				bool flag2 = this.parentUI != null;
				if (flag2)
				{
					this.parentUI.AddChildAndInsertContentToVisualTree(this);
				}
				else
				{
					bool flag3 = this.m_PanelSettings != null;
					if (flag3)
					{
						this.m_PanelSettings.AttachAndInsertUIDocumentToVisualTree(this);
					}
				}
			}
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000376A0 File Offset: 0x000358A0
		private void RemoveFromHierarchy()
		{
			bool flag = this.parentUI != null;
			if (flag)
			{
				this.parentUI.RemoveChild(this);
			}
			else
			{
				bool flag2 = this.m_PanelSettings != null;
				if (flag2)
				{
					this.m_PanelSettings.DetachUIDocument(this);
				}
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x000376F0 File Offset: 0x000358F0
		private void OnDisable()
		{
			bool flag = this.m_RootVisualElement != null;
			if (flag)
			{
				this.RemoveFromHierarchy();
				this.m_RootVisualElement = null;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0003771C File Offset: 0x0003591C
		private void OnTransformChildrenChanged()
		{
			bool flag = this.m_ChildrenContent != null;
			if (flag)
			{
				bool flag2 = this.m_ChildrenContentCopy == null;
				if (flag2)
				{
					this.m_ChildrenContentCopy = new List<UIDocument>(this.m_ChildrenContent.m_AttachedUIDocuments);
				}
				else
				{
					this.m_ChildrenContentCopy.AddRange(this.m_ChildrenContent.m_AttachedUIDocuments);
				}
				foreach (UIDocument uidocument in this.m_ChildrenContentCopy)
				{
					uidocument.ReactToHierarchyChanged();
				}
				this.m_ChildrenContentCopy.Clear();
			}
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x000377D4 File Offset: 0x000359D4
		private void OnTransformParentChanged()
		{
			this.ReactToHierarchyChanged();
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000377E0 File Offset: 0x000359E0
		internal void ReactToHierarchyChanged()
		{
			this.SetupFromHierarchy();
			bool flag = this.parentUI != null;
			if (flag)
			{
				this.panelSettings = this.parentUI.m_PanelSettings;
			}
			VisualElement rootVisualElement = this.m_RootVisualElement;
			if (rootVisualElement != null)
			{
				rootVisualElement.RemoveFromHierarchy();
			}
			this.AddRootVisualElementToTree();
			this.SetupRootClassList();
		}

		// Token: 0x040006C0 RID: 1728
		internal const string k_RootStyleClassName = "unity-ui-document__root";

		// Token: 0x040006C1 RID: 1729
		internal const string k_VisualElementNameSuffix = "-container";

		// Token: 0x040006C2 RID: 1730
		private const int k_DefaultSortingOrder = 0;

		// Token: 0x040006C3 RID: 1731
		private static int s_CurrentUIDocumentCounter;

		// Token: 0x040006C4 RID: 1732
		internal readonly int m_UIDocumentCreationIndex;

		// Token: 0x040006C5 RID: 1733
		[SerializeField]
		private PanelSettings m_PanelSettings;

		// Token: 0x040006C6 RID: 1734
		private PanelSettings m_PreviousPanelSettings = null;

		// Token: 0x040006C7 RID: 1735
		[SerializeField]
		private UIDocument m_ParentUI;

		// Token: 0x040006C8 RID: 1736
		private UIDocumentList m_ChildrenContent = null;

		// Token: 0x040006C9 RID: 1737
		private List<UIDocument> m_ChildrenContentCopy = null;

		// Token: 0x040006CA RID: 1738
		[SerializeField]
		private VisualTreeAsset sourceAsset;

		// Token: 0x040006CB RID: 1739
		private VisualElement m_RootVisualElement;

		// Token: 0x040006CC RID: 1740
		private int m_FirstChildInsertIndex;

		// Token: 0x040006CD RID: 1741
		[SerializeField]
		private float m_SortingOrder = 0f;
	}
}

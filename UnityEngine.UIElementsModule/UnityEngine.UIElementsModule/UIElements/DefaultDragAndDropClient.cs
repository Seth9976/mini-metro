using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x02000143 RID: 323
	internal class DefaultDragAndDropClient : DragAndDropData, IDragAndDrop
	{
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002967C File Offset: 0x0002787C
		public override object source
		{
			get
			{
				return this.GetGenericData("__unity-drag-and-drop__source-view");
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0002968C File Offset: 0x0002788C
		public override object GetGenericData(string key)
		{
			return this.m_GenericData.ContainsKey(key) ? this.m_GenericData[key] : null;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x000296BC File Offset: 0x000278BC
		public void StartDrag(StartDragArgs args, Vector3 pointerPosition)
		{
			bool flag = args.unityObjectReferences != null;
			if (flag)
			{
				this.m_UnityObjectReferences = args.unityObjectReferences.ToArray<Object>();
			}
			this.m_VisualMode = args.visualMode;
			foreach (object obj in args.genericData)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.m_GenericData[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			bool flag2 = string.IsNullOrWhiteSpace(args.title);
			if (!flag2)
			{
				VisualElement visualElement = this.source as VisualElement;
				VisualElement visualElement2 = ((visualElement != null) ? visualElement.panel.visualTree : null);
				bool flag3 = visualElement2 == null;
				if (!flag3)
				{
					if (this.m_DraggedInfoLabel == null)
					{
						this.m_DraggedInfoLabel = new Label
						{
							pickingMode = PickingMode.Ignore,
							style = 
							{
								position = Position.Absolute
							}
						};
					}
					this.m_DraggedInfoLabel.text = args.title;
					this.m_DraggedInfoLabel.style.top = pointerPosition.y;
					this.m_DraggedInfoLabel.style.left = pointerPosition.x;
					visualElement2.Add(this.m_DraggedInfoLabel);
				}
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00029830 File Offset: 0x00027A30
		public void UpdateDrag(Vector3 pointerPosition)
		{
			bool flag = this.m_DraggedInfoLabel == null;
			if (!flag)
			{
				this.m_DraggedInfoLabel.style.top = pointerPosition.y;
				this.m_DraggedInfoLabel.style.left = pointerPosition.x;
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00002F4A File Offset: 0x0000114A
		public void AcceptDrag()
		{
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00029885 File Offset: 0x00027A85
		public void SetVisualMode(DragVisualMode mode)
		{
			this.m_VisualMode = mode;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0002988F File Offset: 0x00027A8F
		public void DragCleanup()
		{
			this.m_UnityObjectReferences = null;
			Hashtable genericData = this.m_GenericData;
			if (genericData != null)
			{
				genericData.Clear();
			}
			this.SetVisualMode(DragVisualMode.None);
			Label draggedInfoLabel = this.m_DraggedInfoLabel;
			if (draggedInfoLabel != null)
			{
				draggedInfoLabel.RemoveFromHierarchy();
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x000298C5 File Offset: 0x00027AC5
		public DragAndDropData data
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000503 RID: 1283
		private readonly Hashtable m_GenericData = new Hashtable();

		// Token: 0x04000504 RID: 1284
		private Label m_DraggedInfoLabel;

		// Token: 0x04000505 RID: 1285
		private DragVisualMode m_VisualMode;

		// Token: 0x04000506 RID: 1286
		private IEnumerable<Object> m_UnityObjectReferences;
	}
}

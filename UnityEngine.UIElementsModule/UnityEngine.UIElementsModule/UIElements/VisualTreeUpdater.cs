using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200039A RID: 922
	internal sealed class VisualTreeUpdater : IDisposable
	{
		// Token: 0x060018B3 RID: 6323 RVA: 0x00068979 File Offset: 0x00066B79
		public VisualTreeUpdater(BaseVisualElementPanel panel)
		{
			this.m_Panel = panel;
			this.m_UpdaterArray = new VisualTreeUpdater.UpdaterArray();
			this.SetDefaultUpdaters();
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0006899C File Offset: 0x00066B9C
		public void Dispose()
		{
			for (int i = 0; i < 7; i++)
			{
				IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[i];
				visualTreeUpdater.Dispose();
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x000689D0 File Offset: 0x00066BD0
		public void UpdateVisualTreePhase(VisualTreeUpdatePhase phase)
		{
			IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[phase];
			using (visualTreeUpdater.profilerMarker.Auto())
			{
				visualTreeUpdater.Update();
			}
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00068A24 File Offset: 0x00066C24
		public void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			for (int i = 0; i < 7; i++)
			{
				IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[i];
				visualTreeUpdater.OnVersionChanged(ve, versionChangeType);
			}
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00068A5C File Offset: 0x00066C5C
		public void SetUpdater<T>(VisualTreeUpdatePhase phase) where T : IVisualTreeUpdater, new()
		{
			IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[phase];
			if (visualTreeUpdater != null)
			{
				visualTreeUpdater.Dispose();
			}
			T t = new T();
			t.panel = this.m_Panel;
			T t2 = t;
			this.m_UpdaterArray[phase] = t2;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00068AB4 File Offset: 0x00066CB4
		public IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase)
		{
			return this.m_UpdaterArray[phase];
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00068AD2 File Offset: 0x00066CD2
		private void SetDefaultUpdaters()
		{
			this.SetUpdater<VisualTreeViewDataUpdater>(VisualTreeUpdatePhase.ViewData);
			this.SetUpdater<VisualTreeBindingsUpdater>(VisualTreeUpdatePhase.Bindings);
			this.SetUpdater<VisualElementAnimationSystem>(VisualTreeUpdatePhase.Animation);
			this.SetUpdater<VisualTreeStyleUpdater>(VisualTreeUpdatePhase.Styles);
			this.SetUpdater<UIRLayoutUpdater>(VisualTreeUpdatePhase.Layout);
			this.SetUpdater<VisualTreeHierarchyFlagsUpdater>(VisualTreeUpdatePhase.TransformClip);
			this.SetUpdater<UIRRepaintUpdater>(VisualTreeUpdatePhase.Repaint);
		}

		// Token: 0x04000C87 RID: 3207
		private BaseVisualElementPanel m_Panel;

		// Token: 0x04000C88 RID: 3208
		private VisualTreeUpdater.UpdaterArray m_UpdaterArray;

		// Token: 0x0200039B RID: 923
		private class UpdaterArray
		{
			// Token: 0x060018BA RID: 6330 RVA: 0x00068B0D File Offset: 0x00066D0D
			public UpdaterArray()
			{
				this.m_VisualTreeUpdaters = new IVisualTreeUpdater[7];
			}

			// Token: 0x170005C6 RID: 1478
			public IVisualTreeUpdater this[VisualTreeUpdatePhase phase]
			{
				get
				{
					return this.m_VisualTreeUpdaters[(int)phase];
				}
				set
				{
					this.m_VisualTreeUpdaters[(int)phase] = value;
				}
			}

			// Token: 0x170005C7 RID: 1479
			public IVisualTreeUpdater this[int index]
			{
				get
				{
					return this.m_VisualTreeUpdaters[index];
				}
			}

			// Token: 0x04000C89 RID: 3209
			private IVisualTreeUpdater[] m_VisualTreeUpdaters;
		}
	}
}

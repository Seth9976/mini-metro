using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B0 RID: 944
	public class Frame : FContainer
	{
		// Token: 0x060026E3 RID: 9955 RVA: 0x000EE48B File Offset: 0x000EC68B
		public void AddPanel(Panel panel)
		{
			panel.IsLocked = this.isLocked;
			this.panels.Add(panel);
			panel.Build(0.5f, 0.5f);
			this.AddChild(panel);
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000EE4BC File Offset: 0x000EC6BC
		public void AddPanel(Panel panel, Vector2 position)
		{
			this.AddPanel(panel);
			panel.SetPosition(position);
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000EE4CC File Offset: 0x000EC6CC
		public void RemovePanel(Panel panel, bool preservePanel = false)
		{
			this.panels.Remove(panel);
			panel.RemoveFromContainer();
			if (!preservePanel)
			{
				panel.Release();
			}
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000EE4EC File Offset: 0x000EC6EC
		public void Reset(bool tween = false)
		{
			for (int i = 0; i < this.panels.Count; i++)
			{
				this.panels[i].Reset(tween);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x000EE521 File Offset: 0x000EC721
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x000EE52C File Offset: 0x000EC72C
		public bool IsLocked
		{
			get
			{
				return this.isLocked;
			}
			set
			{
				if (this.isLocked == value)
				{
					return;
				}
				this.isLocked = value;
				for (int i = 0; i < this.panels.Count; i++)
				{
					this.panels[i].IsLocked = this.isLocked;
				}
			}
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x000EE578 File Offset: 0x000EC778
		public void HandleThemeChanged(Theme theme)
		{
			for (int i = 0; i < this.panels.Count; i++)
			{
				this.panels[i].HandleThemeChanged(theme);
			}
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x00004B87 File Offset: 0x00002D87
		public void HandleResolutionChanged(int width, int height)
		{
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000EE5B0 File Offset: 0x000EC7B0
		public void CancelButtonTouches()
		{
			for (int i = 0; i < this.panels.Count; i++)
			{
				this.panels[i].CancelButtonTouches();
			}
		}

		// Token: 0x04001A74 RID: 6772
		private List<Panel> panels = new List<Panel>();

		// Token: 0x04001A75 RID: 6773
		private bool isLocked;
	}
}

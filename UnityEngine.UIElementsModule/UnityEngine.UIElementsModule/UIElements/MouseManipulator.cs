using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000239 RID: 569
	public abstract class MouseManipulator : Manipulator
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00039754 File Offset: 0x00037954
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x0003975C File Offset: 0x0003795C
		public List<ManipulatorActivationFilter> activators { get; private set; }

		// Token: 0x06000E27 RID: 3623 RVA: 0x00039765 File Offset: 0x00037965
		protected MouseManipulator()
		{
			this.activators = new List<ManipulatorActivationFilter>();
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0003977C File Offset: 0x0003797C
		protected bool CanStartManipulation(IMouseEvent e)
		{
			foreach (ManipulatorActivationFilter manipulatorActivationFilter in this.activators)
			{
				bool flag = manipulatorActivationFilter.Matches(e);
				if (flag)
				{
					this.m_currentActivator = manipulatorActivationFilter;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000397EC File Offset: 0x000379EC
		protected bool CanStopManipulation(IMouseEvent e)
		{
			bool flag = e == null;
			return !flag && e.button == (int)this.m_currentActivator.button;
		}

		// Token: 0x04000711 RID: 1809
		private ManipulatorActivationFilter m_currentActivator;
	}
}

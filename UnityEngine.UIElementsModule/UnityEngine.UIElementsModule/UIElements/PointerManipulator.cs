using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000256 RID: 598
	public abstract class PointerManipulator : MouseManipulator
	{
		// Token: 0x06000F12 RID: 3858 RVA: 0x0003B4F4 File Offset: 0x000396F4
		protected bool CanStartManipulation(IPointerEvent e)
		{
			foreach (ManipulatorActivationFilter manipulatorActivationFilter in base.activators)
			{
				bool flag = manipulatorActivationFilter.Matches(e);
				if (flag)
				{
					this.m_CurrentPointerId = e.pointerId;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0003B568 File Offset: 0x00039768
		protected bool CanStopManipulation(IPointerEvent e)
		{
			bool flag = e == null;
			return !flag && e.pointerId == this.m_CurrentPointerId;
		}

		// Token: 0x040007B9 RID: 1977
		private int m_CurrentPointerId;
	}
}

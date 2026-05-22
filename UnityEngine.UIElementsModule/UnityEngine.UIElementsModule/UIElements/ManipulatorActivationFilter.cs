using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000234 RID: 564
	public struct ManipulatorActivationFilter : IEquatable<ManipulatorActivationFilter>
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00039382 File Offset: 0x00037582
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0003938A File Offset: 0x0003758A
		public MouseButton button { readonly get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00039393 File Offset: 0x00037593
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0003939B File Offset: 0x0003759B
		public EventModifiers modifiers { readonly get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000393A4 File Offset: 0x000375A4
		public readonly int clickCount { get; }

		// Token: 0x06000E14 RID: 3604 RVA: 0x000393AC File Offset: 0x000375AC
		public override bool Equals(object obj)
		{
			return obj is ManipulatorActivationFilter && this.Equals((ManipulatorActivationFilter)obj);
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x000393D8 File Offset: 0x000375D8
		public bool Equals(ManipulatorActivationFilter other)
		{
			return this.button == other.button && this.modifiers == other.modifiers && this.clickCount == other.clickCount;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0003941C File Offset: 0x0003761C
		public override int GetHashCode()
		{
			int num = 390957112;
			num = num * -1521134295 + this.button.GetHashCode();
			num = num * -1521134295 + this.modifiers.GetHashCode();
			return num * -1521134295 + this.clickCount.GetHashCode();
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00039488 File Offset: 0x00037688
		public bool Matches(IMouseEvent e)
		{
			bool flag = e == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.clickCount == 0 || e.clickCount >= this.clickCount;
				flag2 = this.button == (MouseButton)e.button && this.HasModifiers(e) && flag3;
			}
			return flag2;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x000394E0 File Offset: 0x000376E0
		private bool HasModifiers(IMouseEvent e)
		{
			bool flag = e == null;
			return !flag && this.MatchModifiers(e.altKey, e.ctrlKey, e.shiftKey, e.commandKey);
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003951C File Offset: 0x0003771C
		public bool Matches(IPointerEvent e)
		{
			bool flag = e == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.clickCount == 0 || e.clickCount >= this.clickCount;
				flag2 = this.button == (MouseButton)e.button && this.HasModifiers(e) && flag3;
			}
			return flag2;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00039574 File Offset: 0x00037774
		private bool HasModifiers(IPointerEvent e)
		{
			bool flag = e == null;
			return !flag && this.MatchModifiers(e.altKey, e.ctrlKey, e.shiftKey, e.commandKey);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000395B0 File Offset: 0x000377B0
		private bool MatchModifiers(bool alt, bool ctrl, bool shift, bool command)
		{
			bool flag = ((this.modifiers & EventModifiers.Alt) != EventModifiers.None && !alt) || ((this.modifiers & EventModifiers.Alt) == EventModifiers.None && alt);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = ((this.modifiers & EventModifiers.Control) != EventModifiers.None && !ctrl) || ((this.modifiers & EventModifiers.Control) == EventModifiers.None && ctrl);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = ((this.modifiers & EventModifiers.Shift) != EventModifiers.None && !shift) || ((this.modifiers & EventModifiers.Shift) == EventModifiers.None && shift);
					flag2 = !flag4 && ((this.modifiers & EventModifiers.Command) == EventModifiers.None || command) && ((this.modifiers & EventModifiers.Command) != EventModifiers.None || !command);
				}
			}
			return flag2;
		}
	}
}

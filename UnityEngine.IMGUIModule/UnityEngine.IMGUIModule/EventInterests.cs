using System;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	internal struct EventInterests
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003796 File Offset: 0x00001996
		// (set) Token: 0x06000036 RID: 54 RVA: 0x0000379E File Offset: 0x0000199E
		public bool wantsMouseMove { readonly get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000037A7 File Offset: 0x000019A7
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000037AF File Offset: 0x000019AF
		public bool wantsMouseEnterLeaveWindow { readonly get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000037B8 File Offset: 0x000019B8
		public readonly bool wantsLessLayoutEvents { get; }

		// Token: 0x0600003A RID: 58 RVA: 0x000037C0 File Offset: 0x000019C0
		public bool WantsEvent(EventType type)
		{
			bool flag;
			if (type != EventType.MouseMove)
			{
				flag = type - EventType.MouseEnterWindow > 1 || this.wantsMouseEnterLeaveWindow;
			}
			else
			{
				flag = this.wantsMouseMove;
			}
			return flag;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000037F8 File Offset: 0x000019F8
		public bool WantsLayoutPass(EventType type)
		{
			bool flag = !this.wantsLessLayoutEvents;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				switch (type)
				{
				case EventType.MouseDown:
				case EventType.MouseUp:
					return this.wantsMouseMove;
				case EventType.MouseMove:
				case EventType.MouseDrag:
				case EventType.ScrollWheel:
					goto IL_006C;
				case EventType.KeyDown:
				case EventType.KeyUp:
					return GUIUtility.textFieldInput;
				case EventType.Repaint:
					break;
				default:
					if (type != EventType.ExecuteCommand)
					{
						if (type - EventType.MouseEnterWindow > 1)
						{
							goto IL_006C;
						}
						return this.wantsMouseEnterLeaveWindow;
					}
					break;
				}
				return true;
				IL_006C:
				flag2 = false;
			}
			return flag2;
		}
	}
}

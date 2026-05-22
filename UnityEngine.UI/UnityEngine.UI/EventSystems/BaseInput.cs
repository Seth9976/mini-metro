using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A9 RID: 169
	public class BaseInput : UIBehaviour
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00018AE3 File Offset: 0x00016CE3
		public virtual string compositionString
		{
			get
			{
				return Input.compositionString;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00018AEA File Offset: 0x00016CEA
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x00018AF1 File Offset: 0x00016CF1
		public virtual IMECompositionMode imeCompositionMode
		{
			get
			{
				return Input.imeCompositionMode;
			}
			set
			{
				Input.imeCompositionMode = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00018AF9 File Offset: 0x00016CF9
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00018B00 File Offset: 0x00016D00
		public virtual Vector2 compositionCursorPos
		{
			get
			{
				return Input.compositionCursorPos;
			}
			set
			{
				Input.compositionCursorPos = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00018B08 File Offset: 0x00016D08
		public virtual bool mousePresent
		{
			get
			{
				return Input.mousePresent;
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00018B0F File Offset: 0x00016D0F
		public virtual bool GetMouseButtonDown(int button)
		{
			return Input.GetMouseButtonDown(button);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00018B17 File Offset: 0x00016D17
		public virtual bool GetMouseButtonUp(int button)
		{
			return Input.GetMouseButtonUp(button);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00018B1F File Offset: 0x00016D1F
		public virtual bool GetMouseButton(int button)
		{
			return Input.GetMouseButton(button);
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00018B27 File Offset: 0x00016D27
		public virtual Vector2 mousePosition
		{
			get
			{
				return Input.mousePosition;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00018B33 File Offset: 0x00016D33
		public virtual Vector2 mouseScrollDelta
		{
			get
			{
				return Input.mouseScrollDelta;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00018B3A File Offset: 0x00016D3A
		public virtual bool touchSupported
		{
			get
			{
				return Input.touchSupported;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00018B41 File Offset: 0x00016D41
		public virtual int touchCount
		{
			get
			{
				return Input.touchCount;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00018B48 File Offset: 0x00016D48
		public virtual Touch GetTouch(int index)
		{
			return Input.GetTouch(index);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00018B50 File Offset: 0x00016D50
		public virtual float GetAxisRaw(string axisName)
		{
			return Input.GetAxisRaw(axisName);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00018B58 File Offset: 0x00016D58
		public virtual bool GetButtonDown(string buttonName)
		{
			return Input.GetButtonDown(buttonName);
		}
	}
}

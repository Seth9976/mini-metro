using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000A2 RID: 162
	internal interface IGenericMenu
	{
		// Token: 0x060004C4 RID: 1220
		void AddItem(string itemName, bool isChecked, Action action);

		// Token: 0x060004C5 RID: 1221
		void AddItem(string itemName, bool isChecked, Action<object> action, object data);

		// Token: 0x060004C6 RID: 1222
		void DropDown(Rect position, VisualElement targetElement = null, bool anchored = false);
	}
}

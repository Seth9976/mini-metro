using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000317 RID: 791
	internal interface IUIElementsUtility
	{
		// Token: 0x060016A8 RID: 5800
		bool TakeCapture();

		// Token: 0x060016A9 RID: 5801
		bool ReleaseCapture();

		// Token: 0x060016AA RID: 5802
		bool ProcessEvent(int instanceID, IntPtr nativeEventPtr, ref bool eventHandled);

		// Token: 0x060016AB RID: 5803
		bool CleanupRoots();

		// Token: 0x060016AC RID: 5804
		bool EndContainerGUIFromException(Exception exception);

		// Token: 0x060016AD RID: 5805
		bool MakeCurrentIMGUIContainerDirty();
	}
}

using System;
using UnityEngine;

namespace AntiAddiction.StandAlone
{
	// Token: 0x02000389 RID: 905
	internal class AntiAddictionHandler : AndroidJavaProxy
	{
		// Token: 0x06002527 RID: 9511 RVA: 0x000E45F6 File Offset: 0x000E27F6
		public AntiAddictionHandler(Action<int, string> onAntiAddictionResult)
			: base("com.antiaddiction.sdk.AntiAddictionKit$AntiAddictionCallback")
		{
			this.onAntiAddictionResult = onAntiAddictionResult;
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000E460A File Offset: 0x000E280A
		public override AndroidJavaObject Invoke(string methodName, object[] args)
		{
			if (methodName.Equals("onAntiAddictionResult"))
			{
				this.onAntiAddictionResult((int)args[0], (string)args[1]);
			}
			return null;
		}

		// Token: 0x040018E6 RID: 6374
		private Action<int, string> onAntiAddictionResult;
	}
}

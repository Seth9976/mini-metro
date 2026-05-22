using System;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200007B RID: 123
	internal interface ITweenValue
	{
		// Token: 0x06000510 RID: 1296
		void TweenValue(float floatPercentage);

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000511 RID: 1297
		bool ignoreTimeScale { get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000512 RID: 1298
		float duration { get; }

		// Token: 0x06000513 RID: 1299
		bool ValidTarget();
	}
}

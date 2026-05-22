using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000280 RID: 640
	public interface IPlayableBehaviour
	{
		// Token: 0x06000961 RID: 2401
		[RequiredByNativeCode]
		void OnGraphStart(Playable playable);

		// Token: 0x06000962 RID: 2402
		[RequiredByNativeCode]
		void OnGraphStop(Playable playable);

		// Token: 0x06000963 RID: 2403
		[RequiredByNativeCode]
		void OnPlayableCreate(Playable playable);

		// Token: 0x06000964 RID: 2404
		[RequiredByNativeCode]
		void OnPlayableDestroy(Playable playable);

		// Token: 0x06000965 RID: 2405
		[RequiredByNativeCode]
		void OnBehaviourPlay(Playable playable, FrameData info);

		// Token: 0x06000966 RID: 2406
		[RequiredByNativeCode]
		void OnBehaviourPause(Playable playable, FrameData info);

		// Token: 0x06000967 RID: 2407
		[RequiredByNativeCode]
		void PrepareFrame(Playable playable, FrameData info);

		// Token: 0x06000968 RID: 2408
		[RequiredByNativeCode]
		void ProcessFrame(Playable playable, FrameData info, object playerData);
	}
}

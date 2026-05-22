using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000283 RID: 643
	[RequiredByNativeCode]
	[Serializable]
	public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		public PlayableBehaviour()
		{
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnGraphStart(Playable playable)
		{
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnGraphStop(Playable playable)
		{
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnPlayableCreate(Playable playable)
		{
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnPlayableDestroy(Playable playable)
		{
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void PrepareFrame(Playable playable, FrameData info)
		{
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00015DF4 File Offset: 0x00013FF4
		public virtual object Clone()
		{
			return base.MemberwiseClone();
		}
	}
}

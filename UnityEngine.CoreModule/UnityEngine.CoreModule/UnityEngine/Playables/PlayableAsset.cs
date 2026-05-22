using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000282 RID: 642
	[AssetFileNameExtension("playable", new string[] { })]
	[RequiredByNativeCode]
	[Serializable]
	public abstract class PlayableAsset : ScriptableObject
	{
		// Token: 0x0600096E RID: 2414
		public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00015D64 File Offset: 0x00013F64
		public virtual double duration
		{
			get
			{
				return PlayableBinding.DefaultDuration;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00015D7C File Offset: 0x00013F7C
		public virtual IEnumerable<PlayableBinding> outputs
		{
			get
			{
				return PlayableBinding.None;
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00015D94 File Offset: 0x00013F94
		[RequiredByNativeCode]
		internal unsafe static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr)
		{
			bool flag = asset == null;
			Playable playable;
			if (flag)
			{
				playable = Playable.Null;
			}
			else
			{
				playable = asset.CreatePlayable(graph, go);
			}
			Playable* ptr2 = (Playable*)ptr.ToPointer();
			*ptr2 = playable;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00015DD0 File Offset: 0x00013FD0
		[RequiredByNativeCode]
		internal unsafe static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble)
		{
			double duration = asset.duration;
			double* ptr = (double*)ptrToDouble.ToPointer();
			*ptr = duration;
		}
	}
}

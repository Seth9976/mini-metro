using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200043E RID: 1086
	public class GATAudioBuffer : MonoBehaviour
	{
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x0010466E File Offset: 0x0010286E
		public static IntPtr AudioBufferPointer
		{
			get
			{
				return GATAudioBuffer.__bufferPointer;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x00104675 File Offset: 0x00102875
		// (set) Token: 0x06002BE1 RID: 11233 RVA: 0x0010467C File Offset: 0x0010287C
		public static GATData AudioBuffer { get; protected set; }

		// Token: 0x06002BE2 RID: 11234 RVA: 0x00104684 File Offset: 0x00102884
		private void Awake()
		{
			if (GATAudioBuffer.__wasAdded)
			{
				Debug.LogWarning("GATAudioBuffer needs to be added to one GATPlayer only.");
				global::UnityEngine.Object.Destroy(this);
				return;
			}
			GATAudioBuffer.__wasAdded = true;
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x001046A4 File Offset: 0x001028A4
		private void OnAudioFilterRead(float[] data, int nbOfChannels)
		{
			if (!GATAudioBuffer.__didInitialize)
			{
				GATAudioBuffer.__bufferHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
				GATAudioBuffer.__bufferPointer = GATAudioBuffer.__bufferHandle.AddrOfPinnedObject();
				GATAudioBuffer.AudioBuffer = new GATData(data);
				GATAudioBuffer.__didInitialize = true;
			}
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x001046D9 File Offset: 0x001028D9
		private void Update()
		{
			if (GATAudioBuffer.__didInitialize)
			{
				global::UnityEngine.Object.Destroy(this);
			}
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x001046E8 File Offset: 0x001028E8
		public static void CleanUpStatics()
		{
			if (!GATAudioBuffer.__didInitialize)
			{
				return;
			}
			GATAudioBuffer.__bufferHandle.Free();
			GATAudioBuffer.__bufferPointer = IntPtr.Zero;
			GATAudioBuffer.__didInitialize = false;
			GATAudioBuffer.__wasAdded = false;
			GATAudioBuffer.AudioBuffer = null;
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x00104718 File Offset: 0x00102918
		public static bool ShouldBeAdded
		{
			get
			{
				return !GATAudioBuffer.__wasAdded;
			}
		}

		// Token: 0x04001DA4 RID: 7588
		private static GCHandle __bufferHandle;

		// Token: 0x04001DA5 RID: 7589
		private static IntPtr __bufferPointer;

		// Token: 0x04001DA6 RID: 7590
		private static bool __wasAdded;

		// Token: 0x04001DA7 RID: 7591
		private static bool __didInitialize;
	}
}

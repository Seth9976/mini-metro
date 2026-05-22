using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000488 RID: 1160
	public class GATInfo
	{
		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x0010A9A3 File Offset: 0x00108BA3
		// (set) Token: 0x06002E3F RID: 11839 RVA: 0x0010A9AA File Offset: 0x00108BAA
		public static GATInfo UniqueInstance { get; private set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x0010A9B2 File Offset: 0x00108BB2
		// (set) Token: 0x06002E41 RID: 11841 RVA: 0x0010A9B9 File Offset: 0x00108BB9
		public static int NbOfChannels { get; private set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x0010A9C1 File Offset: 0x00108BC1
		// (set) Token: 0x06002E43 RID: 11843 RVA: 0x0010A9C8 File Offset: 0x00108BC8
		public static int AudioBufferSizePerChannel { get; private set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x0010A9D0 File Offset: 0x00108BD0
		// (set) Token: 0x06002E45 RID: 11845 RVA: 0x0010A9D7 File Offset: 0x00108BD7
		public static double AudioBufferDuration { get; private set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x0010A9DF File Offset: 0x00108BDF
		// (set) Token: 0x06002E47 RID: 11847 RVA: 0x0010A9E6 File Offset: 0x00108BE6
		public static int OutputSampleRate { get; private set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x0010A9EE File Offset: 0x00108BEE
		// (set) Token: 0x06002E49 RID: 11849 RVA: 0x0010A9F5 File Offset: 0x00108BF5
		public static float MaxGainDelta { get; private set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x0010A9FD File Offset: 0x00108BFD
		// (set) Token: 0x06002E4B RID: 11851 RVA: 0x0010AA04 File Offset: 0x00108C04
		public static double SyncDspTime { get; private set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x0010AA0C File Offset: 0x00108C0C
		// (set) Token: 0x06002E4D RID: 11853 RVA: 0x0010AA13 File Offset: 0x00108C13
		public static double PulseLatency { get; private set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x0010AA1B File Offset: 0x00108C1B
		// (set) Token: 0x06002E4F RID: 11855 RVA: 0x0010AA22 File Offset: 0x00108C22
		public static int RequestedSampleRate { get; private set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x0010AA2A File Offset: 0x00108C2A
		// (set) Token: 0x06002E51 RID: 11857 RVA: 0x0010AA31 File Offset: 0x00108C31
		public static int MaxIOChannels { get; private set; }

		// Token: 0x06002E52 RID: 11858 RVA: 0x0010AA39 File Offset: 0x00108C39
		private GATInfo(int inbOfChannels, int iaudioBufferSizePerChannel, double iaudioBufferDuration)
		{
			GATInfo.NbOfChannels = inbOfChannels;
			GATInfo.AudioBufferSizePerChannel = iaudioBufferSizePerChannel;
			GATInfo.AudioBufferDuration = iaudioBufferDuration;
			GATInfo.OutputSampleRate = AudioSettings.outputSampleRate;
			GATInfo.MaxGainDelta = 0.005f;
			GATInfo.UniqueInstance = this;
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x0010AA70 File Offset: 0x00108C70
		public static void Init()
		{
			if (GATInfo.UniqueInstance != null)
			{
				Debug.LogWarning("GATInfo can only be initialized once!");
				return;
			}
			int num;
			switch (AudioSettings.speakerMode)
			{
			case AudioSpeakerMode.Mono:
				num = 1;
				break;
			case AudioSpeakerMode.Stereo:
				num = 2;
				break;
			case AudioSpeakerMode.Quad:
				num = 4;
				break;
			case AudioSpeakerMode.Surround:
				num = 5;
				break;
			case AudioSpeakerMode.Mode5point1:
				num = 6;
				break;
			case AudioSpeakerMode.Mode7point1:
				num = 8;
				break;
			default:
				num = 2;
				break;
			}
			int num2;
			int num3;
			AudioSettings.GetDSPBufferSize(out num2, out num3);
			double num4 = (double)num2 / (double)AudioSettings.outputSampleRate;
			GATInfo.UniqueInstance = new GATInfo(num, num2, num4);
			if (GATInfo.RequestedSampleRate != 0 && GATInfo.OutputSampleRate != GATInfo.RequestedSampleRate)
			{
				Debug.LogWarning("Requested sample rate of " + GATInfo.RequestedSampleRate.ToString() + " is not available on this platform.");
			}
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x0010AB28 File Offset: 0x00108D28
		public void SetSyncDspTime(double dspTime)
		{
			GATInfo.SyncDspTime = dspTime;
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x0010AB30 File Offset: 0x00108D30
		public void SetPulseLatency(double pulseLatency)
		{
			GATInfo.PulseLatency = pulseLatency;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x0010AB38 File Offset: 0x00108D38
		public void SetMaxIOChannels(int maxChannels)
		{
			GATInfo.MaxIOChannels = maxChannels;
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x0010AB40 File Offset: 0x00108D40
		public static void SetRequestedSampleRate(int sampleRate)
		{
			GATInfo.RequestedSampleRate = sampleRate;
		}
	}
}

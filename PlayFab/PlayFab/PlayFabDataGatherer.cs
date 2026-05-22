using System;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlayFab
{
	// Token: 0x0200002A RID: 42
	public class PlayFabDataGatherer
	{
		// Token: 0x06000374 RID: 884 RVA: 0x00012F74 File Offset: 0x00011174
		public PlayFabDataGatherer()
		{
			this.ProductName = Application.productName;
			this.Version = Application.version;
			this.Company = Application.companyName;
			this.Platform = Application.platform;
			this.GraphicsMultiThreaded = SystemInfo.graphicsMultiThreaded;
			this.GraphicsType = SystemInfo.graphicsDeviceType;
			this.DataPath = Application.dataPath;
			this.PersistentDataPath = Application.persistentDataPath;
			this.StreamingAssetsPath = Application.streamingAssetsPath;
			this.TargetFrameRate = Application.targetFrameRate;
			this.UnityVersion = Application.unityVersion;
			this.DeviceModel = SystemInfo.deviceModel;
			this.DeviceType = SystemInfo.deviceType;
			this.DeviceUniqueId = PlayFabSettings.DeviceUniqueIdentifier;
			this.OperatingSystem = SystemInfo.operatingSystem;
			this.GraphicsDeviceId = SystemInfo.graphicsDeviceID;
			this.GraphicsDeviceName = SystemInfo.graphicsDeviceName;
			this.GraphicsMemorySize = SystemInfo.graphicsMemorySize;
			this.GraphicsShaderLevel = SystemInfo.graphicsShaderLevel;
			this.SystemMemorySize = SystemInfo.systemMemorySize;
			this.ProcessorCount = SystemInfo.processorCount;
			this.ProcessorFrequency = SystemInfo.processorFrequency;
			this.ProcessorType = SystemInfo.processorType;
			this.SupportsAccelerometer = SystemInfo.supportsAccelerometer;
			this.SupportsGyroscope = SystemInfo.supportsGyroscope;
			this.SupportsLocationService = SystemInfo.supportsLocationService;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000130A8 File Offset: 0x000112A8
		public string GenerateReport()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Logging System Info: ========================================\n");
			foreach (FieldInfo fieldInfo in base.GetType().GetTypeInfo().GetFields())
			{
				string text = fieldInfo.GetValue(this).ToString();
				stringBuilder.AppendFormat("System Info - {0}: {1}\n", fieldInfo.Name, text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000308 RID: 776
		public string ProductName;

		// Token: 0x04000309 RID: 777
		public string ProductBundle;

		// Token: 0x0400030A RID: 778
		public string Version;

		// Token: 0x0400030B RID: 779
		public string Company;

		// Token: 0x0400030C RID: 780
		public RuntimePlatform Platform;

		// Token: 0x0400030D RID: 781
		public bool GraphicsMultiThreaded;

		// Token: 0x0400030E RID: 782
		public GraphicsDeviceType GraphicsType;

		// Token: 0x0400030F RID: 783
		public string DataPath;

		// Token: 0x04000310 RID: 784
		public string PersistentDataPath;

		// Token: 0x04000311 RID: 785
		public string StreamingAssetsPath;

		// Token: 0x04000312 RID: 786
		public int TargetFrameRate;

		// Token: 0x04000313 RID: 787
		public string UnityVersion;

		// Token: 0x04000314 RID: 788
		public bool RunInBackground;

		// Token: 0x04000315 RID: 789
		public string DeviceModel;

		// Token: 0x04000316 RID: 790
		public DeviceType DeviceType;

		// Token: 0x04000317 RID: 791
		public string DeviceUniqueId;

		// Token: 0x04000318 RID: 792
		public string OperatingSystem;

		// Token: 0x04000319 RID: 793
		public int GraphicsDeviceId;

		// Token: 0x0400031A RID: 794
		public string GraphicsDeviceName;

		// Token: 0x0400031B RID: 795
		public int GraphicsMemorySize;

		// Token: 0x0400031C RID: 796
		public int GraphicsShaderLevel;

		// Token: 0x0400031D RID: 797
		public int SystemMemorySize;

		// Token: 0x0400031E RID: 798
		public int ProcessorCount;

		// Token: 0x0400031F RID: 799
		public int ProcessorFrequency;

		// Token: 0x04000320 RID: 800
		public string ProcessorType;

		// Token: 0x04000321 RID: 801
		public bool SupportsAccelerometer;

		// Token: 0x04000322 RID: 802
		public bool SupportsGyroscope;

		// Token: 0x04000323 RID: 803
		public bool SupportsLocationService;
	}
}

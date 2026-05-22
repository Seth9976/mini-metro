using System;
using System.IO;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200044E RID: 1102
	public static class GATPathsHelper
	{
		// Token: 0x06002C41 RID: 11329 RVA: 0x00105842 File Offset: 0x00103A42
		public static string PathForWavFile(string relativePath, PathRelativeType type, bool createDirectory)
		{
			if (Path.GetExtension(relativePath) != ".wav")
			{
				relativePath = Path.ChangeExtension(relativePath, ".wav");
			}
			return GATPathsHelper.GetAbsolutePath(relativePath, type, createDirectory);
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x0010586C File Offset: 0x00103A6C
		public static string GetAbsolutePath(string relativePath, PathRelativeType type, bool createDirectory)
		{
			switch (type)
			{
			case PathRelativeType.ApplicationDataPath:
				relativePath = Path.Combine(Application.dataPath, relativePath);
				break;
			case PathRelativeType.ApplicationPersistentDataPath:
				relativePath = Path.Combine(Application.persistentDataPath, relativePath);
				break;
			case PathRelativeType.StreamingAssets:
				relativePath = Path.Combine(Application.streamingAssetsPath, relativePath);
				break;
			}
			if (createDirectory)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(relativePath));
			}
			return relativePath;
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x001058C8 File Offset: 0x00103AC8
		public static string URLFromFilePath(string path)
		{
			return "file:///" + path;
		}
	}
}

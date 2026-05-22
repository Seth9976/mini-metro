using System;
using System.IO;

// Token: 0x020002AD RID: 685
public class GameArchiveStorableTypeHandler : IStorableTypeHandler
{
	// Token: 0x06001DD1 RID: 7633 RVA: 0x000C95EA File Offset: 0x000C77EA
	public string GetFilename(string playerId, string deviceId)
	{
		return StorableUtilities.GenerateFilename("gameArchive_", ".dat", playerId, deviceId);
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x000C95FD File Offset: 0x000C77FD
	public bool IsFilenameRecognized(string filename, out string playerId, out string deviceId)
	{
		return StorableUtilities.TryParseFilename(filename, "gameArchive_", ".dat", out playerId, out deviceId);
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x000C9614 File Offset: 0x000C7814
	public IStorable Load(byte[] data)
	{
		IStorable storable;
		using (MemoryStream memoryStream = new MemoryStream(data))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				storable = GameArchive.FromStream(binaryReader);
			}
		}
		return storable;
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000C966C File Offset: 0x000C786C
	public bool ProcessLoadedStorable(IStorable storable, string playerId, string deviceId)
	{
		GameArchive gameArchive = storable as GameArchive;
		if (gameArchive != null)
		{
			Profile.Instance.AddSavedGame(gameArchive);
			return true;
		}
		return false;
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000C9691 File Offset: 0x000C7891
	public void ProcessDeletedStorable(string playerId, string deviceId)
	{
		Profile.Instance.RemoveSavedGame(deviceId);
	}

	// Token: 0x04001482 RID: 5250
	private const string FilenamePrefix = "gameArchive_";

	// Token: 0x04001483 RID: 5251
	private const string FilenameExtension = ".dat";
}

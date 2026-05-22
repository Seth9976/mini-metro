using System;

// Token: 0x020002CF RID: 719
public class ProfileDataStorableTypeHandler : IStorableTypeHandler
{
	// Token: 0x06001E82 RID: 7810 RVA: 0x000CC328 File Offset: 0x000CA528
	public bool IsFilenameRecognized(string filename, out string playerId, out string deviceId)
	{
		deviceId = null;
		return StorableUtilities.TryParseFilename(filename, "profile_", ".json", out playerId);
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x000CC33E File Offset: 0x000CA53E
	public string GetFilename(string playerId, string deviceId)
	{
		return StorableUtilities.GenerateFilename("profile_", ".json", playerId);
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x000CC350 File Offset: 0x000CA550
	public IStorable Load(byte[] data)
	{
		JSON.Dictionary dictionary = StorableUtilities.LoadJson(data);
		if (dictionary == null)
		{
			return null;
		}
		return ProfileData.FromJSON(dictionary);
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x000CC370 File Offset: 0x000CA570
	public bool ProcessLoadedStorable(IStorable storable, string playerId, string deviceId)
	{
		ProfileData profileData = storable as ProfileData;
		return profileData != null && Profile.Instance.MergeCloudProfile(profileData);
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x00004B87 File Offset: 0x00002D87
	public void ProcessDeletedStorable(string playerId, string deviceId)
	{
	}

	// Token: 0x040014DC RID: 5340
	private const string FilenamePrefix = "profile_";

	// Token: 0x040014DD RID: 5341
	private const string FilenameExtension = ".json";
}

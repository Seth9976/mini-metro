using System;

// Token: 0x020002C3 RID: 707
public interface IStorableTypeHandler
{
	// Token: 0x06001E60 RID: 7776
	bool IsFilenameRecognized(string filename, out string playerId, out string deviceId);

	// Token: 0x06001E61 RID: 7777
	string GetFilename(string playerId, string deviceId);

	// Token: 0x06001E62 RID: 7778
	IStorable Load(byte[] data);

	// Token: 0x06001E63 RID: 7779
	bool ProcessLoadedStorable(IStorable storable, string playerId, string deviceId);

	// Token: 0x06001E64 RID: 7780
	void ProcessDeletedStorable(string playerId, string deviceId);
}

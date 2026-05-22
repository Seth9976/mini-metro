using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020002FB RID: 763
public class AaProfileData
{
	// Token: 0x170007EE RID: 2030
	// (get) Token: 0x06002014 RID: 8212 RVA: 0x000D233F File Offset: 0x000D053F
	// (set) Token: 0x06002015 RID: 8213 RVA: 0x000D2347 File Offset: 0x000D0547
	public string Id { get; private set; }

	// Token: 0x170007EF RID: 2031
	// (get) Token: 0x06002016 RID: 8214 RVA: 0x000D2350 File Offset: 0x000D0550
	public Color32 ProfileColor
	{
		get
		{
			return global::UI.Constants.PROFILE_COLORS[this.ProfileColorIndex];
		}
	}

	// Token: 0x170007F0 RID: 2032
	// (get) Token: 0x06002017 RID: 8215 RVA: 0x000D2363 File Offset: 0x000D0563
	// (set) Token: 0x06002018 RID: 8216 RVA: 0x000D236B File Offset: 0x000D056B
	public bool IsSaved { get; set; }

	// Token: 0x170007F1 RID: 2033
	// (get) Token: 0x06002019 RID: 8217 RVA: 0x000D2374 File Offset: 0x000D0574
	// (set) Token: 0x0600201A RID: 8218 RVA: 0x000D237C File Offset: 0x000D057C
	public bool IsEditing { get; set; }

	// Token: 0x0600201B RID: 8219 RVA: 0x000D2385 File Offset: 0x000D0585
	public void UpdateLastPlayedTimestamp()
	{
		this.LastPlayedUtcTimestamp = DateTime.UtcNow;
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x000D2394 File Offset: 0x000D0594
	public AaProfileData(string id)
	{
		this.Id = id.Replace("-", string.Empty);
		this.LastPlayedUtcTimestamp = DateTime.MinValue;
		AssetType[] array = (AssetType[])Enum.GetValues(typeof(AssetType));
		this.ProfileIcon = array[global::UnityEngine.Random.Range(0, array.Length)];
		this.ProfileColorIndex = global::UnityEngine.Random.Range(0, global::UI.Constants.PROFILE_COLORS.Length);
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x000D2404 File Offset: 0x000D0604
	public object ToJSON()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["id"] = this.Id;
		dictionary["realNameId"] = this.RealNameId;
		dictionary["lastPlayed"] = this.LastPlayedUtcTimestamp.ToBinary().ToString();
		dictionary["profileIcon"] = (int)this.ProfileIcon;
		dictionary["profileColorIndex"] = this.ProfileColorIndex;
		return dictionary;
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x000D2484 File Offset: 0x000D0684
	public static AaProfileData FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		AaProfileData aaProfileData = new AaProfileData(jsonDictionary.GetString("id"));
		aaProfileData.RealNameId = (jsonDictionary.ContainsKey("realNameId") ? jsonDictionary.GetString("realNameId") : null);
		aaProfileData.ProfileIcon = (AssetType)(jsonDictionary.ContainsKey("profileIcon") ? jsonDictionary.GetInt("profileIcon", 0) : 0);
		aaProfileData.ProfileColorIndex = (jsonDictionary.ContainsKey("profileColorIndex") ? jsonDictionary.GetInt("profileColorIndex", 0) : 0);
		if (jsonDictionary.ContainsKey("lastPlayed"))
		{
			try
			{
				long num = Convert.ToInt64(jsonDictionary.GetString("lastPlayed"));
				aaProfileData.LastPlayedUtcTimestamp = DateTime.FromBinary(num);
			}
			catch (Exception ex)
			{
				global::Metro.Debug.LogWarning("Could not parse timestamp! {0}", new object[] { ex.ToString() });
			}
		}
		aaProfileData.IsSaved = true;
		return aaProfileData;
	}

	// Token: 0x040015A7 RID: 5543
	public string RealNameId;

	// Token: 0x040015A8 RID: 5544
	public DateTime LastPlayedUtcTimestamp;

	// Token: 0x040015A9 RID: 5545
	public AssetType ProfileIcon;

	// Token: 0x040015AA RID: 5546
	public int ProfileColorIndex;
}

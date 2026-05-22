using System;
using System.Collections.Generic;

// Token: 0x020002FC RID: 764
public class Achievement
{
	// Token: 0x170007F2 RID: 2034
	// (get) Token: 0x0600201F RID: 8223 RVA: 0x000D256C File Offset: 0x000D076C
	// (set) Token: 0x06002020 RID: 8224 RVA: 0x000D2574 File Offset: 0x000D0774
	public string Id { get; private set; }

	// Token: 0x170007F3 RID: 2035
	// (get) Token: 0x06002021 RID: 8225 RVA: 0x000D257D File Offset: 0x000D077D
	// (set) Token: 0x06002022 RID: 8226 RVA: 0x000D2585 File Offset: 0x000D0785
	public bool IsHiddenLocally { get; set; }

	// Token: 0x170007F4 RID: 2036
	// (get) Token: 0x06002023 RID: 8227 RVA: 0x000D258E File Offset: 0x000D078E
	// (set) Token: 0x06002024 RID: 8228 RVA: 0x000D2596 File Offset: 0x000D0796
	public bool IsAwardedOnPlatform { get; set; }

	// Token: 0x06002025 RID: 8229 RVA: 0x000D259F File Offset: 0x000D079F
	public Achievement(string id)
	{
		this.Id = id;
	}

	// Token: 0x170007F5 RID: 2037
	// (get) Token: 0x06002026 RID: 8230 RVA: 0x000D25AE File Offset: 0x000D07AE
	public AchievementDefinition Definition
	{
		get
		{
			return AchievementDatabase.Instance[this.Id];
		}
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x000D25C0 File Offset: 0x000D07C0
	public bool IsComplete(bool ignoreHidden = false)
	{
		bool flag = this.isComplete;
		if (!ignoreHidden)
		{
			flag &= !this.IsHiddenLocally;
		}
		return flag;
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x000D25E4 File Offset: 0x000D07E4
	public void SetComplete(bool isComplete, bool ignoreHidden = false)
	{
		this.isComplete = isComplete;
		if (this.isComplete && !ignoreHidden)
		{
			this.IsHiddenLocally = false;
		}
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x000D25FF File Offset: 0x000D07FF
	public MergeResult Merge(Achievement other)
	{
		if (other.isComplete && !this.isComplete)
		{
			this.isComplete = true;
			return MergeResult.Changes;
		}
		return MergeResult.NoChanges;
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x000D261C File Offset: 0x000D081C
	public object ToJSON()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["id"] = this.Id;
		dictionary["complete"] = this.isComplete;
		dictionary["hidden"] = this.IsHiddenLocally;
		dictionary["platform"] = this.IsAwardedOnPlatform;
		return dictionary;
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x000D2684 File Offset: 0x000D0884
	public static Achievement FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		return new Achievement(jsonDictionary.GetString("id"))
		{
			isComplete = (jsonDictionary.ContainsKey("complete") && jsonDictionary.GetBool("complete")),
			IsHiddenLocally = (jsonDictionary.ContainsKey("hidden") && jsonDictionary.GetBool("hidden")),
			IsAwardedOnPlatform = (jsonDictionary.ContainsKey("platform") && jsonDictionary.GetBool("platform"))
		};
	}

	// Token: 0x040015AE RID: 5550
	private bool isComplete;
}

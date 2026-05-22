using System;
using System.Collections.Generic;
using Metro;

// Token: 0x020000F3 RID: 243
public class ChallengeDatabase
{
	// Token: 0x06000882 RID: 2178 RVA: 0x00033090 File Offset: 0x00031290
	public bool Load()
	{
		foreach (string text in new List<string> { "Challenges/challenges" })
		{
			Debug.Log("ChallengeDatabase: Loading challenges {0}.", new object[] { text });
			JSON.Dictionary dictionary = JSON.Load(text) as JSON.Dictionary;
			if (dictionary == null)
			{
				Debug.LogWarning("ChallengeDatabase: Failed to parse JSON.", Array.Empty<object>());
			}
			else
			{
				JSON.Array array = dictionary.GetArray("challenges");
				if (array != null)
				{
					for (int i = 0; i < array.Count; i++)
					{
						ChallengeDatabase.ChallengeDefinition challengeDefinition = ChallengeDatabase.ChallengeDefinition.FromJSON(array.GetDictionary(i));
						if (challengeDefinition == null)
						{
							Debug.LogWarning("ChallengeDatabase: Failed to load challenge [{0}].", new object[] { i });
						}
						else
						{
							this.challenges.Add(challengeDefinition.Id, challengeDefinition);
						}
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00033188 File Offset: 0x00031388
	public bool TryGetChallenge(string challengeId, out ChallengeDatabase.ChallengeDefinition challengeDefinition)
	{
		return this.challenges.TryGetValue(challengeId, out challengeDefinition);
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000884 RID: 2180 RVA: 0x00033197 File Offset: 0x00031397
	public static ChallengeDatabase Instance
	{
		get
		{
			if (ChallengeDatabase.instance == null)
			{
				ChallengeDatabase.instance = new ChallengeDatabase();
			}
			return ChallengeDatabase.instance;
		}
	}

	// Token: 0x0400050D RID: 1293
	private Dictionary<string, ChallengeDatabase.ChallengeDefinition> challenges = new Dictionary<string, ChallengeDatabase.ChallengeDefinition>();

	// Token: 0x0400050E RID: 1294
	private static ChallengeDatabase instance;

	// Token: 0x020000F4 RID: 244
	public class ChallengeDefinition
	{
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000331C2 File Offset: 0x000313C2
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x000331CA File Offset: 0x000313CA
		public string Id { get; private set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x000331D3 File Offset: 0x000313D3
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x000331DB File Offset: 0x000313DB
		public CityDefinition City { get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x000331E4 File Offset: 0x000313E4
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x000331EC File Offset: 0x000313EC
		public GameMode GameMode { get; private set; }

		// Token: 0x0600088C RID: 2188 RVA: 0x000331F8 File Offset: 0x000313F8
		public static ChallengeDatabase.ChallengeDefinition FromJSON(JSON.Dictionary jsonDictionary)
		{
			if (jsonDictionary == null)
			{
				return null;
			}
			string @string = jsonDictionary.GetString("id");
			if (string.IsNullOrEmpty(@string))
			{
				return null;
			}
			string string2 = jsonDictionary.GetString("city");
			if (string.IsNullOrEmpty(string2))
			{
				return null;
			}
			string string3 = jsonDictionary.GetString("gamemode");
			if (string.IsNullOrEmpty(string3))
			{
				return null;
			}
			GameMode gameMode;
			if (!Enum.TryParse<GameMode>(string3, out gameMode))
			{
				return null;
			}
			CityDefinition cityDefinition = CityDatabase.Instance[string2];
			if (cityDefinition == null)
			{
				Debug.LogWarning("ChallengeDatabase: Failed to find city \"{0}\"", new object[] { string2 });
				return null;
			}
			return new ChallengeDatabase.ChallengeDefinition
			{
				Id = @string,
				City = cityDefinition,
				GameMode = gameMode
			};
		}
	}
}

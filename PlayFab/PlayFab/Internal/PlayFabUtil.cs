using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000297 RID: 663
	public static class PlayFabUtil
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0001880C File Offset: 0x00016A0C
		public static string timeStamp
		{
			get
			{
				return DateTime.Now.ToString(PlayFabUtil._defaultDateTimeFormats[9]);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00018830 File Offset: 0x00016A30
		public static string utcTimeStamp
		{
			get
			{
				return DateTime.UtcNow.ToString(PlayFabUtil._defaultDateTimeFormats[2]);
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00018851 File Offset: 0x00016A51
		public static string Format(string text, params object[] args)
		{
			if (args.Length == 0)
			{
				return text;
			}
			return string.Format(text, args);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00018860 File Offset: 0x00016A60
		public static string ReadAllFileText(string filename)
		{
			if (!File.Exists(filename))
			{
				return string.Empty;
			}
			if (PlayFabUtil._sb == null)
			{
				PlayFabUtil._sb = new StringBuilder();
			}
			PlayFabUtil._sb.Length = 0;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					while (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
					{
						PlayFabUtil._sb.Append(binaryReader.ReadChar());
					}
				}
			}
			return PlayFabUtil._sb.ToString();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00018910 File Offset: 0x00016B10
		public static T TryEnumParse<T>(string value, T defaultValue)
		{
			T t;
			try
			{
				t = (T)((object)Enum.Parse(typeof(T), value));
			}
			catch (InvalidCastException)
			{
				t = defaultValue;
			}
			catch (Exception ex)
			{
				Debug.LogError("Enum cast failed with unknown error: " + ex.Message);
				t = defaultValue;
			}
			return t;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00018974 File Offset: 0x00016B74
		internal static string GetLocalSettingsFileProperty(string propertyKey)
		{
			string text = null;
			string text2 = Path.Combine(Directory.GetCurrentDirectory(), PlayFabUtil._localSettingsFileName);
			if (File.Exists(text2))
			{
				text = PlayFabUtil.ReadAllFileText(text2);
			}
			else
			{
				string text3 = Path.Combine(Path.GetTempPath(), PlayFabUtil._localSettingsFileName);
				if (File.Exists(text3))
				{
					text = PlayFabUtil.ReadAllFileText(text3);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				Dictionary<string, object> dictionary = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "").DeserializeObject<Dictionary<string, object>>(text);
				try
				{
					object obj;
					if (dictionary.TryGetValue(propertyKey, out obj))
					{
						return (obj == null) ? null : obj.ToString();
					}
					return null;
				}
				catch (KeyNotFoundException)
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		// Token: 0x04000DFE RID: 3582
		private static string _localSettingsFileName = "playfab.local.settings.json";

		// Token: 0x04000DFF RID: 3583
		public static readonly string[] _defaultDateTimeFormats = new string[]
		{
			"yyyy-MM-ddTHH:mm:ss.FFFFFFZ", "yyyy-MM-ddTHH:mm:ss.FFFFZ", "yyyy-MM-ddTHH:mm:ss.FFFZ", "yyyy-MM-ddTHH:mm:ss.FFZ", "yyyy-MM-ddTHH:mm:ssZ", "yyyy-MM-dd HH:mm:ssZ", "yyyy-MM-dd HH:mm:ss.FFFFFF", "yyyy-MM-dd HH:mm:ss.FFFF", "yyyy-MM-dd HH:mm:ss.FFF", "yyyy-MM-dd HH:mm:ss.FF",
			"yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm.ss.FFFF", "yyyy-MM-dd HH:mm.ss.FFF", "yyyy-MM-dd HH:mm.ss.FF", "yyyy-MM-dd HH:mm.ss"
		};

		// Token: 0x04000E00 RID: 3584
		public const int DEFAULT_UTC_OUTPUT_INDEX = 2;

		// Token: 0x04000E01 RID: 3585
		public const int DEFAULT_LOCAL_OUTPUT_INDEX = 9;

		// Token: 0x04000E02 RID: 3586
		public static DateTimeStyles DateTimeStyles = DateTimeStyles.RoundtripKind;

		// Token: 0x04000E03 RID: 3587
		[ThreadStatic]
		private static StringBuilder _sb;
	}
}

using System;
using System.Text;

// Token: 0x020002D1 RID: 721
public static class StorableUtilities
{
	// Token: 0x06001E91 RID: 7825 RVA: 0x000CC528 File Offset: 0x000CA728
	public static string GenerateFilename(string prefix, string extension, string playerId)
	{
		return string.Format("{0}{1}{2}", prefix, playerId, extension);
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000CC537 File Offset: 0x000CA737
	public static string GenerateFilename(string prefix, string extension, string playerId, string deviceId)
	{
		return string.Format("{0}{1}_{2}{3}", new object[] { prefix, deviceId, playerId, extension });
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x000CC55C File Offset: 0x000CA75C
	public static bool TryParseFilename(string filename, string prefix, string extension, out string playerId)
	{
		playerId = null;
		if (!filename.StartsWith(prefix))
		{
			return false;
		}
		if (!filename.EndsWith(extension))
		{
			return false;
		}
		int length = prefix.Length;
		int length2 = extension.Length;
		int num = filename.Length - (length + length2);
		if (num < 1)
		{
			return false;
		}
		playerId = filename.Substring(length, num);
		return true;
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x000CC5AC File Offset: 0x000CA7AC
	public static bool TryParseFilename(string filename, string prefix, string extension, out string playerId, out string deviceId)
	{
		playerId = null;
		deviceId = null;
		if (!filename.StartsWith(prefix))
		{
			return false;
		}
		if (!filename.EndsWith(extension))
		{
			return false;
		}
		int length = prefix.Length;
		int length2 = extension.Length;
		int num = filename.Length - (length + length2);
		if (num < 3)
		{
			return false;
		}
		string[] array = filename.Substring(length, num).Split('_', StringSplitOptions.None);
		if (array.Length != 2)
		{
			return false;
		}
		deviceId = array[0];
		playerId = array[1];
		return true;
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000CC61C File Offset: 0x000CA81C
	public static JSON.Dictionary LoadJson(byte[] data)
	{
		if (data == null || data.Length < 2)
		{
			return null;
		}
		bool flag = false;
		bool flag2 = false;
		if (data.Length >= 2)
		{
			bool flag3 = data[0] == 254 && data[1] == byte.MaxValue;
			bool flag4 = data[0] == byte.MaxValue && data[1] == 254;
			flag2 = flag3 || flag4;
			if (data.Length >= 3)
			{
				flag = data[0] == 239 && data[1] == 187 && data[2] == 191;
			}
			int num = 0;
			if (flag2)
			{
				num = 2;
			}
			if (flag)
			{
				num = 3;
			}
			if (num > 0)
			{
				byte[] array = new byte[data.Length - num];
				Buffer.BlockCopy(data, num, array, 0, data.Length - num);
				data = array;
			}
		}
		if (!flag && !flag2 && data.Length >= 2)
		{
			flag2 = data[1] == 0;
		}
		string text;
		if (flag2)
		{
			text = Encoding.Unicode.GetString(data);
		}
		else
		{
			text = Encoding.UTF8.GetString(data);
		}
		JSON.Dictionary dictionary = JSON.LoadFromString(text) as JSON.Dictionary;
		if (dictionary == null)
		{
			return null;
		}
		return dictionary;
	}
}

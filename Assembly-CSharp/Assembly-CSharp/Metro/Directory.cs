using System;
using System.IO;
using UnityEngine;

namespace Metro
{
	// Token: 0x020003F1 RID: 1009
	public static class Directory
	{
		// Token: 0x0600295A RID: 10586 RVA: 0x000FC4C4 File Offset: 0x000FA6C4
		public static string GetSystemPathForResource(string resource)
		{
			return Path.Combine(Directory.ResourceDirectory, resource);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000FC4D4 File Offset: 0x000FA6D4
		public static string GetResourcePath(string path)
		{
			string text = path;
			string resourceDirectory = Directory.ResourceDirectory;
			if (text.Substring(0, resourceDirectory.Length).Equals(resourceDirectory))
			{
				text = text.Substring(resourceDirectory.Length);
				text = text.Trim(new char[]
				{
					Path.DirectorySeparatorChar,
					Path.AltDirectorySeparatorChar
				});
			}
			string extension = Path.GetExtension(text);
			if (extension != null)
			{
				text = text.Substring(0, text.Length - extension.Length);
			}
			if (Path.DirectorySeparatorChar != '/')
			{
				text = text.Replace(Path.DirectorySeparatorChar, '/');
			}
			return text;
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x000FC55F File Offset: 0x000FA75F
		public static string ResourceDirectory
		{
			get
			{
				return Path.Combine(Application.dataPath, "Resources");
			}
		}
	}
}

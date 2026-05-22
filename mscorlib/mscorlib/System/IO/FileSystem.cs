using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.IO
{
	// Token: 0x02000779 RID: 1913
	internal static class FileSystem
	{
		// Token: 0x06003D86 RID: 15750 RVA: 0x000EA77C File Offset: 0x000E897C
		public static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite)
		{
			int num = FileSystem.UnityCopyFile(sourceFullPath, destFullPath, !overwrite);
			if (num != 0)
			{
				string text = destFullPath;
				if (num != 80)
				{
					using (SafeFileHandle safeFileHandle = Interop.Kernel32.CreateFile(sourceFullPath, int.MinValue, FileShare.Read, FileMode.Open, 0))
					{
						if (safeFileHandle.IsInvalid)
						{
							text = sourceFullPath;
						}
					}
					if (num == 5 && FileSystem.DirectoryExists(destFullPath))
					{
						throw new IOException(SR.Format("The target file '{0}' is a directory, not a file.", destFullPath), 5);
					}
				}
				throw Win32Marshal.GetExceptionForWin32Error(num, text);
			}
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x000EA7FC File Offset: 0x000E89FC
		public static void CreateDirectory(string fullPath)
		{
			if (FileSystem.DirectoryExists(fullPath))
			{
				return;
			}
			List<string> list = new List<string>();
			bool flag = false;
			int num = fullPath.Length;
			if (num >= 2 && PathInternal.EndsInDirectorySeparator(fullPath))
			{
				num--;
			}
			int rootLength = PathInternal.GetRootLength(fullPath);
			if (num > rootLength)
			{
				int num2 = num - 1;
				while (num2 >= rootLength && !flag)
				{
					string text = fullPath.Substring(0, num2 + 1);
					if (!FileSystem.DirectoryExists(text))
					{
						list.Add(text);
					}
					else
					{
						flag = true;
					}
					while (num2 > rootLength && !PathInternal.IsDirectorySeparator(fullPath[num2]))
					{
						num2--;
					}
					num2--;
				}
			}
			int count = list.Count;
			bool flag2 = true;
			int num3 = 0;
			string text2 = fullPath;
			while (list.Count > 0)
			{
				string text3 = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
				flag2 = FileSystem.UnityCreateDirectory(text3);
				if (!flag2 && num3 == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 183)
					{
						num3 = lastWin32Error;
					}
					else if (FileSystem.FileExists(text3) || (!FileSystem.DirectoryExists(text3, out lastWin32Error) && lastWin32Error == 5))
					{
						num3 = lastWin32Error;
						text2 = text3;
					}
				}
			}
			if (count == 0 && !flag)
			{
				string text4 = Directory.InternalGetDirectoryRoot(fullPath);
				if (!FileSystem.DirectoryExists(text4))
				{
					throw Win32Marshal.GetExceptionForWin32Error(3, text4);
				}
				return;
			}
			else
			{
				if (!flag2 && num3 != 0)
				{
					throw Win32Marshal.GetExceptionForWin32Error(num3, text2);
				}
				return;
			}
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x000EA950 File Offset: 0x000E8B50
		public static void DeleteFile(string fullPath)
		{
			if (FileSystem.UnityDeleteFile(fullPath))
			{
				return;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error == 2)
			{
				return;
			}
			throw Win32Marshal.GetExceptionForWin32Error(lastWin32Error, fullPath);
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x000EA978 File Offset: 0x000E8B78
		public static bool DirectoryExists(string fullPath)
		{
			int num;
			return FileSystem.DirectoryExists(fullPath, out num);
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x000EA990 File Offset: 0x000E8B90
		private static bool DirectoryExists(string path, out int lastError)
		{
			Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA = default(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA);
			lastError = FileSystem.FillAttributeInfo(path, ref win32_FILE_ATTRIBUTE_DATA, true);
			return lastError == 0 && win32_FILE_ATTRIBUTE_DATA.dwFileAttributes != -1 && (win32_FILE_ATTRIBUTE_DATA.dwFileAttributes & 16) != 0;
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x000EA9CC File Offset: 0x000E8BCC
		internal static int FillAttributeInfo(string path, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA data, bool returnErrorOnNotFound)
		{
			int num = 0;
			path = PathInternal.TrimEndingDirectorySeparator(path);
			using (DisableMediaInsertionPrompt.Create())
			{
				if (!FileSystem.UnityGetFileAttributesEx(path, ref data))
				{
					num = Marshal.GetLastWin32Error();
					if (num != 2 && num != 3 && num != 21 && num != 123 && num != 161 && num != 53 && num != 67 && num != 87 && num != 1231)
					{
						Interop.Kernel32.WIN32_FIND_DATA win32_FIND_DATA = default(Interop.Kernel32.WIN32_FIND_DATA);
						using (SafeFindHandle safeFindHandle = FileSystem.UnityFindFirstFile(path, ref win32_FIND_DATA))
						{
							if (safeFindHandle.IsInvalid)
							{
								num = Marshal.GetLastWin32Error();
							}
							else
							{
								num = 0;
								data.PopulateFrom(ref win32_FIND_DATA);
							}
						}
					}
				}
			}
			if (num != 0 && !returnErrorOnNotFound && (num - 2 <= 1 || num == 21))
			{
				data.dwFileAttributes = -1;
				return 0;
			}
			return num;
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x000EAAA8 File Offset: 0x000E8CA8
		public static bool FileExists(string fullPath)
		{
			Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA = default(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA);
			return FileSystem.FillAttributeInfo(fullPath, ref win32_FILE_ATTRIBUTE_DATA, true) == 0 && win32_FILE_ATTRIBUTE_DATA.dwFileAttributes != -1 && (win32_FILE_ATTRIBUTE_DATA.dwFileAttributes & 16) == 0;
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x000EAAE0 File Offset: 0x000E8CE0
		public static FileAttributes GetAttributes(string fullPath)
		{
			Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA = default(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA);
			int num = FileSystem.FillAttributeInfo(fullPath, ref win32_FILE_ATTRIBUTE_DATA, true);
			if (num != 0)
			{
				throw Win32Marshal.GetExceptionForWin32Error(num, fullPath);
			}
			return (FileAttributes)win32_FILE_ATTRIBUTE_DATA.dwFileAttributes;
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x000EAB10 File Offset: 0x000E8D10
		public static DateTimeOffset GetCreationTime(string fullPath)
		{
			Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA = default(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA);
			int num = FileSystem.FillAttributeInfo(fullPath, ref win32_FILE_ATTRIBUTE_DATA, false);
			if (num != 0)
			{
				throw Win32Marshal.GetExceptionForWin32Error(num, fullPath);
			}
			return win32_FILE_ATTRIBUTE_DATA.ftCreationTime.ToDateTimeOffset();
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x000EAB48 File Offset: 0x000E8D48
		public static DateTimeOffset GetLastWriteTime(string fullPath)
		{
			Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA = default(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA);
			int num = FileSystem.FillAttributeInfo(fullPath, ref win32_FILE_ATTRIBUTE_DATA, false);
			if (num != 0)
			{
				throw Win32Marshal.GetExceptionForWin32Error(num, fullPath);
			}
			return win32_FILE_ATTRIBUTE_DATA.ftLastWriteTime.ToDateTimeOffset();
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x000EAB7E File Offset: 0x000E8D7E
		public static void MoveFile(string sourceFullPath, string destFullPath)
		{
			if (!FileSystem.UnityMoveFile(sourceFullPath, destFullPath))
			{
				throw Win32Marshal.GetExceptionForLastWin32Error("");
			}
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x000EAB94 File Offset: 0x000E8D94
		public static void SetAttributes(string fullPath, FileAttributes attributes)
		{
			if (FileSystem.UnitySetFileAttributes(fullPath, attributes))
			{
				return;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error == 87)
			{
				throw new ArgumentException("Invalid File or Directory attributes value.", "attributes");
			}
			throw Win32Marshal.GetExceptionForWin32Error(lastWin32Error, fullPath);
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x000EABC0 File Offset: 0x000E8DC0
		private static bool UnityCreateDirectory(string name)
		{
			Interop.Kernel32.SECURITY_ATTRIBUTES security_ATTRIBUTES = default(Interop.Kernel32.SECURITY_ATTRIBUTES);
			return Interop.Kernel32.CreateDirectory(name, ref security_ATTRIBUTES);
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x000EABE0 File Offset: 0x000E8DE0
		private static bool UnityGetFileAttributesEx(string path, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA data)
		{
			if ((path.StartsWith("\\?\\") || path.StartsWith("\\\\?\\")) && path.Contains("GLOBALROOT\\Device\\Harddisk") && path.Length - path.IndexOf("Partition") <= 11 && path[path.Length - 1] != '\\')
			{
				path += "\\";
			}
			return Interop.Kernel32.GetFileAttributesEx(path, Interop.Kernel32.GET_FILEEX_INFO_LEVELS.GetFileExInfoStandard, ref data);
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x000EAC51 File Offset: 0x000E8E51
		private static bool UnitySetFileAttributes(string fullPath, FileAttributes attributes)
		{
			return Interop.Kernel32.SetFileAttributes(fullPath, (int)attributes);
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x000EAC5A File Offset: 0x000E8E5A
		private static int UnityCopyFile(string sourceFullPath, string destFullPath, bool failIfExists)
		{
			return Interop.Kernel32.CopyFile(sourceFullPath, destFullPath, failIfExists);
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x000EAC64 File Offset: 0x000E8E64
		private static bool UnityDeleteFile(string path)
		{
			return Interop.Kernel32.DeleteFile(path);
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x000EAC6C File Offset: 0x000E8E6C
		private static bool UnityMoveFile(string sourceFullPath, string destFullPath)
		{
			return Interop.Kernel32.MoveFile(sourceFullPath, destFullPath);
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x000EAC75 File Offset: 0x000E8E75
		private static SafeFindHandle UnityFindFirstFile(string path, ref Interop.Kernel32.WIN32_FIND_DATA findData)
		{
			return Interop.Kernel32.FindFirstFile(path, ref findData);
		}
	}
}

using System;
using System.Collections;
using System.IO;
using System.Text;

namespace System.Resources
{
	// Token: 0x020005D8 RID: 1496
	internal class Win32ResFileReader
	{
		// Token: 0x06002CD3 RID: 11475 RVA: 0x000B07E4 File Offset: 0x000AE9E4
		public Win32ResFileReader(Stream s)
		{
			this.res_file = s;
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000B07F4 File Offset: 0x000AE9F4
		private int read_int16()
		{
			int num = this.res_file.ReadByte();
			if (num == -1)
			{
				return -1;
			}
			int num2 = this.res_file.ReadByte();
			if (num2 == -1)
			{
				return -1;
			}
			return num | (num2 << 8);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000B082C File Offset: 0x000AEA2C
		private int read_int32()
		{
			int num = this.read_int16();
			if (num == -1)
			{
				return -1;
			}
			int num2 = this.read_int16();
			if (num2 == -1)
			{
				return -1;
			}
			return num | (num2 << 16);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000B0859 File Offset: 0x000AEA59
		private bool read_padding()
		{
			while (this.res_file.Position % 4L != 0L)
			{
				if (this.read_int16() == -1)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000B087C File Offset: 0x000AEA7C
		private NameOrId read_ordinal()
		{
			if ((this.read_int16() & 65535) != 0)
			{
				return new NameOrId(this.read_int16());
			}
			byte[] array = new byte[16];
			int num = 0;
			for (;;)
			{
				int num2 = this.read_int16();
				if (num2 == 0)
				{
					break;
				}
				if (num == array.Length)
				{
					byte[] array2 = new byte[array.Length * 2];
					Array.Copy(array, array2, array.Length);
					array = array2;
				}
				array[num] = (byte)(num2 >> 8);
				array[num + 1] = (byte)(num2 & 255);
				num += 2;
			}
			return new NameOrId(new string(Encoding.Unicode.GetChars(array, 0, num)));
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000B0908 File Offset: 0x000AEB08
		public ICollection ReadResources()
		{
			ArrayList arrayList = new ArrayList();
			while (this.read_padding())
			{
				int num = this.read_int32();
				if (num == -1)
				{
					break;
				}
				this.read_int32();
				NameOrId nameOrId = this.read_ordinal();
				NameOrId nameOrId2 = this.read_ordinal();
				if (!this.read_padding())
				{
					break;
				}
				this.read_int32();
				this.read_int16();
				int num2 = this.read_int16();
				this.read_int32();
				this.read_int32();
				if (num != 0)
				{
					byte[] array = new byte[num];
					if (this.res_file.Read(array, 0, num) != num)
					{
						break;
					}
					arrayList.Add(new Win32EncodedResource(nameOrId, nameOrId2, num2, array));
				}
			}
			return arrayList;
		}

		// Token: 0x04001786 RID: 6022
		private Stream res_file;
	}
}

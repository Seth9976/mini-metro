using System;
using System.IO;

namespace System.Resources
{
	// Token: 0x020005D5 RID: 1493
	internal abstract class Win32Resource
	{
		// Token: 0x06002CB8 RID: 11448 RVA: 0x000AFE92 File Offset: 0x000AE092
		internal Win32Resource(NameOrId type, NameOrId name, int language)
		{
			this.type = type;
			this.name = name;
			this.language = language;
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000AFEAF File Offset: 0x000AE0AF
		internal Win32Resource(Win32ResourceType type, int name, int language)
		{
			this.type = new NameOrId((int)type);
			this.name = new NameOrId(name);
			this.language = language;
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000AFED6 File Offset: 0x000AE0D6
		public Win32ResourceType ResourceType
		{
			get
			{
				if (this.type.IsName)
				{
					return (Win32ResourceType)(-1);
				}
				return (Win32ResourceType)this.type.Id;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000AFEF2 File Offset: 0x000AE0F2
		public NameOrId Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x000AFEFA File Offset: 0x000AE0FA
		public NameOrId Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x000AFF02 File Offset: 0x000AE102
		public int Language
		{
			get
			{
				return this.language;
			}
		}

		// Token: 0x06002CBE RID: 11454
		public abstract void WriteTo(Stream s);

		// Token: 0x06002CBF RID: 11455 RVA: 0x000AFF0C File Offset: 0x000AE10C
		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "Win32Resource (Kind=";
			array[1] = this.ResourceType.ToString();
			array[2] = ", Name=";
			int num = 3;
			NameOrId nameOrId = this.name;
			array[num] = ((nameOrId != null) ? nameOrId.ToString() : null);
			array[4] = ")";
			return string.Concat(array);
		}

		// Token: 0x04001774 RID: 6004
		private NameOrId type;

		// Token: 0x04001775 RID: 6005
		private NameOrId name;

		// Token: 0x04001776 RID: 6006
		private int language;
	}
}

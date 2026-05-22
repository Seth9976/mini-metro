using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

namespace System.Resources
{
	// Token: 0x020005D7 RID: 1495
	[DefaultMember("Item")]
	internal class Win32VersionResource : Win32Resource
	{
		// Token: 0x06002CC2 RID: 11458 RVA: 0x000AFF94 File Offset: 0x000AE194
		public Win32VersionResource(int id, int language, bool compilercontext)
			: base(Win32ResourceType.RT_VERSION, id, language)
		{
			this.signature = (long)((ulong)(-17890115));
			this.struct_version = 65536;
			this.file_flags_mask = 63;
			this.file_flags = 0;
			this.file_os = 4;
			this.file_type = 2;
			this.file_subtype = 0;
			this.file_date = 0L;
			this.file_lang = (compilercontext ? 0 : 127);
			this.file_codepage = 1200;
			this.properties = new Hashtable();
			string text = (compilercontext ? string.Empty : " ");
			foreach (string text2 in this.WellKnownProperties)
			{
				this.properties[text2] = text;
			}
			this.LegalCopyright = " ";
			this.FileDescription = " ";
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x000B00AC File Offset: 0x000AE2AC
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x000B0140 File Offset: 0x000AE340
		public string Version
		{
			get
			{
				return string.Concat(new string[]
				{
					(this.file_version >> 48).ToString(),
					".",
					((this.file_version >> 32) & 65535L).ToString(),
					".",
					((this.file_version >> 16) & 65535L).ToString(),
					".",
					(this.file_version & 65535L).ToString()
				});
			}
			set
			{
				long[] array = new long[4];
				if (value != null)
				{
					string[] array2 = value.Split('.', StringSplitOptions.None);
					try
					{
						for (int i = 0; i < array2.Length; i++)
						{
							if (i < array.Length)
							{
								array[i] = (long)int.Parse(array2[i]);
							}
						}
					}
					catch (FormatException)
					{
					}
				}
				this.file_version = (array[0] << 48) | (array[1] << 32) | ((array[2] << 16) + array[3]);
				this.properties["FileVersion"] = this.Version;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (set) Token: 0x06002CC5 RID: 11461 RVA: 0x000B01CC File Offset: 0x000AE3CC
		public virtual string Comments
		{
			set
			{
				this.properties["Comments"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005EE RID: 1518
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x000B01F3 File Offset: 0x000AE3F3
		public virtual string CompanyName
		{
			set
			{
				this.properties["CompanyName"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (set) Token: 0x06002CC7 RID: 11463 RVA: 0x000B021A File Offset: 0x000AE41A
		public virtual string LegalCopyright
		{
			set
			{
				this.properties["LegalCopyright"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x000B0241 File Offset: 0x000AE441
		public virtual string LegalTrademarks
		{
			set
			{
				this.properties["LegalTrademarks"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (set) Token: 0x06002CC9 RID: 11465 RVA: 0x000B0268 File Offset: 0x000AE468
		public virtual string OriginalFilename
		{
			set
			{
				this.properties["OriginalFilename"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (set) Token: 0x06002CCA RID: 11466 RVA: 0x000B028F File Offset: 0x000AE48F
		public virtual string ProductName
		{
			set
			{
				this.properties["ProductName"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (set) Token: 0x06002CCB RID: 11467 RVA: 0x000B02B8 File Offset: 0x000AE4B8
		public virtual string ProductVersion
		{
			set
			{
				if (value == null || value.Length == 0)
				{
					value = " ";
				}
				long[] array = new long[4];
				string[] array2 = value.Split('.', StringSplitOptions.None);
				try
				{
					for (int i = 0; i < array2.Length; i++)
					{
						if (i < array.Length)
						{
							array[i] = (long)int.Parse(array2[i]);
						}
					}
				}
				catch (FormatException)
				{
				}
				this.properties["ProductVersion"] = value;
				this.product_version = (array[0] << 48) | (array[1] << 32) | ((array[2] << 16) + array[3]);
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x000B034C File Offset: 0x000AE54C
		public virtual string InternalName
		{
			set
			{
				this.properties["InternalName"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (set) Token: 0x06002CCD RID: 11469 RVA: 0x000B0373 File Offset: 0x000AE573
		public virtual string FileDescription
		{
			set
			{
				this.properties["FileDescription"] = ((value == string.Empty) ? " " : value);
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (set) Token: 0x06002CCE RID: 11470 RVA: 0x000B039A File Offset: 0x000AE59A
		public virtual int FileLanguage
		{
			set
			{
				this.file_lang = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (set) Token: 0x06002CCF RID: 11471 RVA: 0x000B03A4 File Offset: 0x000AE5A4
		public virtual string FileVersion
		{
			set
			{
				if (value == null || value.Length == 0)
				{
					value = " ";
				}
				long[] array = new long[4];
				string[] array2 = value.Split('.', StringSplitOptions.None);
				try
				{
					for (int i = 0; i < array2.Length; i++)
					{
						if (i < array.Length)
						{
							array[i] = (long)int.Parse(array2[i]);
						}
					}
				}
				catch (FormatException)
				{
				}
				this.properties["FileVersion"] = value;
				this.file_version = (array[0] << 48) | (array[1] << 32) | ((array[2] << 16) + array[3]);
			}
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000B0438 File Offset: 0x000AE638
		private void emit_padding(BinaryWriter w)
		{
			if (w.BaseStream.Position % 4L != 0L)
			{
				w.Write(0);
			}
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000B0454 File Offset: 0x000AE654
		private void patch_length(BinaryWriter w, long len_pos)
		{
			Stream baseStream = w.BaseStream;
			long position = baseStream.Position;
			baseStream.Position = len_pos;
			w.Write((short)(position - len_pos));
			baseStream.Position = position;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000B0488 File Offset: 0x000AE688
		public override void WriteTo(Stream ms)
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(ms, Encoding.Unicode))
			{
				binaryWriter.Write(0);
				binaryWriter.Write(52);
				binaryWriter.Write(0);
				binaryWriter.Write("VS_VERSION_INFO".ToCharArray());
				binaryWriter.Write(0);
				this.emit_padding(binaryWriter);
				binaryWriter.Write((uint)this.signature);
				binaryWriter.Write(this.struct_version);
				binaryWriter.Write((int)(this.file_version >> 32));
				binaryWriter.Write((int)(this.file_version & (long)((ulong)(-1))));
				binaryWriter.Write((int)(this.product_version >> 32));
				binaryWriter.Write((int)(this.product_version & (long)((ulong)(-1))));
				binaryWriter.Write(this.file_flags_mask);
				binaryWriter.Write(this.file_flags);
				binaryWriter.Write(this.file_os);
				binaryWriter.Write(this.file_type);
				binaryWriter.Write(this.file_subtype);
				binaryWriter.Write((int)(this.file_date >> 32));
				binaryWriter.Write((int)(this.file_date & (long)((ulong)(-1))));
				this.emit_padding(binaryWriter);
				long position = ms.Position;
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(1);
				binaryWriter.Write("VarFileInfo".ToCharArray());
				binaryWriter.Write(0);
				if (ms.Position % 4L != 0L)
				{
					binaryWriter.Write(0);
				}
				long position2 = ms.Position;
				binaryWriter.Write(0);
				binaryWriter.Write(4);
				binaryWriter.Write(0);
				binaryWriter.Write("Translation".ToCharArray());
				binaryWriter.Write(0);
				if (ms.Position % 4L != 0L)
				{
					binaryWriter.Write(0);
				}
				binaryWriter.Write((short)this.file_lang);
				binaryWriter.Write((short)this.file_codepage);
				this.patch_length(binaryWriter, position2);
				this.patch_length(binaryWriter, position);
				long position3 = ms.Position;
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(1);
				binaryWriter.Write("StringFileInfo".ToCharArray());
				this.emit_padding(binaryWriter);
				long position4 = ms.Position;
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(1);
				binaryWriter.Write(string.Format("{0:x4}{1:x4}", this.file_lang, this.file_codepage).ToCharArray());
				this.emit_padding(binaryWriter);
				foreach (object obj in this.properties.Keys)
				{
					string text = (string)obj;
					string text2 = (string)this.properties[text];
					long position5 = ms.Position;
					binaryWriter.Write(0);
					binaryWriter.Write((short)(text2.ToCharArray().Length + 1));
					binaryWriter.Write(1);
					binaryWriter.Write(text.ToCharArray());
					binaryWriter.Write(0);
					this.emit_padding(binaryWriter);
					binaryWriter.Write(text2.ToCharArray());
					binaryWriter.Write(0);
					this.emit_padding(binaryWriter);
					this.patch_length(binaryWriter, position5);
				}
				this.patch_length(binaryWriter, position4);
				this.patch_length(binaryWriter, position3);
				this.patch_length(binaryWriter, 0L);
			}
		}

		// Token: 0x04001778 RID: 6008
		public string[] WellKnownProperties = new string[] { "Comments", "CompanyName", "FileVersion", "InternalName", "LegalTrademarks", "OriginalFilename", "ProductName", "ProductVersion" };

		// Token: 0x04001779 RID: 6009
		private long signature;

		// Token: 0x0400177A RID: 6010
		private int struct_version;

		// Token: 0x0400177B RID: 6011
		private long file_version;

		// Token: 0x0400177C RID: 6012
		private long product_version;

		// Token: 0x0400177D RID: 6013
		private int file_flags_mask;

		// Token: 0x0400177E RID: 6014
		private int file_flags;

		// Token: 0x0400177F RID: 6015
		private int file_os;

		// Token: 0x04001780 RID: 6016
		private int file_type;

		// Token: 0x04001781 RID: 6017
		private int file_subtype;

		// Token: 0x04001782 RID: 6018
		private long file_date;

		// Token: 0x04001783 RID: 6019
		private int file_lang;

		// Token: 0x04001784 RID: 6020
		private int file_codepage;

		// Token: 0x04001785 RID: 6021
		private Hashtable properties;
	}
}

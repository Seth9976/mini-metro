using System;
using System.Text;

namespace System.IO
{
	// Token: 0x020007BC RID: 1980
	internal class CStreamWriter : StreamWriter
	{
		// Token: 0x060040AA RID: 16554 RVA: 0x000F587C File Offset: 0x000F3A7C
		public CStreamWriter(Stream stream, Encoding encoding, bool leaveOpen)
			: base(stream, encoding, 1024, leaveOpen)
		{
			this.driver = (TermInfoDriver)ConsoleDriver.driver;
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x000F589C File Offset: 0x000F3A9C
		public override void Write(char[] buffer, int index, int count)
		{
			if (count <= 0)
			{
				return;
			}
			if (!this.driver.Initialized)
			{
				try
				{
					base.Write(buffer, index, count);
				}
				catch (IOException)
				{
				}
				return;
			}
			lock (this)
			{
				int num = index + count;
				int num2 = index;
				int num3 = 0;
				do
				{
					char c = buffer[num2++];
					if (this.driver.IsSpecialKey(c))
					{
						if (num3 > 0)
						{
							try
							{
								base.Write(buffer, index, num3);
							}
							catch (IOException)
							{
							}
							num3 = 0;
						}
						this.driver.WriteSpecialKey(c);
						index = num2;
					}
					else
					{
						num3++;
					}
				}
				while (num2 < num);
				if (num3 > 0)
				{
					try
					{
						base.Write(buffer, index, num3);
					}
					catch (IOException)
					{
					}
				}
			}
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x000F5980 File Offset: 0x000F3B80
		public override void Write(char val)
		{
			lock (this)
			{
				try
				{
					if (this.driver.IsSpecialKey(val))
					{
						this.driver.WriteSpecialKey(val);
					}
					else
					{
						this.InternalWriteChar(val);
					}
				}
				catch (IOException)
				{
				}
			}
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x000F59E8 File Offset: 0x000F3BE8
		public void InternalWriteString(string val)
		{
			try
			{
				base.Write(val);
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x000F5A14 File Offset: 0x000F3C14
		public void InternalWriteChar(char val)
		{
			try
			{
				base.Write(val);
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x000F5A40 File Offset: 0x000F3C40
		public void InternalWriteChars(char[] buffer, int n)
		{
			try
			{
				base.Write(buffer, 0, n);
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x000F5A6C File Offset: 0x000F3C6C
		public override void Write(char[] val)
		{
			this.Write(val, 0, val.Length);
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x000F5A7C File Offset: 0x000F3C7C
		public override void Write(string val)
		{
			if (val == null)
			{
				return;
			}
			if (this.driver.Initialized)
			{
				this.Write(val.ToCharArray());
				return;
			}
			try
			{
				base.Write(val);
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x000F5AC4 File Offset: 0x000F3CC4
		public override void WriteLine(string val)
		{
			this.Write(val);
			this.Write(this.NewLine);
		}

		// Token: 0x040021B9 RID: 8633
		private TermInfoDriver driver;
	}
}

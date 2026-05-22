using System;
using System.Text;

namespace System.IO
{
	// Token: 0x020007BA RID: 1978
	internal class UnexceptionalStreamWriter : StreamWriter
	{
		// Token: 0x0600409E RID: 16542 RVA: 0x000F5630 File Offset: 0x000F3830
		public UnexceptionalStreamWriter(Stream stream, Encoding encoding)
			: base(stream, encoding, 1024, true)
		{
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x000F5640 File Offset: 0x000F3840
		public override void Flush()
		{
			try
			{
				base.Flush();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x000F5668 File Offset: 0x000F3868
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x000F5694 File Offset: 0x000F3894
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x000F56C0 File Offset: 0x000F38C0
		public override void Write(char[] value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x000F56EC File Offset: 0x000F38EC
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}
	}
}

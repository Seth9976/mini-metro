using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050E RID: 1294
	internal sealed class SerStack
	{
		// Token: 0x06002931 RID: 10545 RVA: 0x000A68B2 File Offset: 0x000A4AB2
		internal SerStack(string stackId)
		{
			this.stackId = stackId;
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000A68D4 File Offset: 0x000A4AD4
		internal void Push(object obj)
		{
			if (this.top == this.objects.Length - 1)
			{
				this.IncreaseCapacity();
			}
			object[] array = this.objects;
			int num = this.top + 1;
			this.top = num;
			array[num] = obj;
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000A6914 File Offset: 0x000A4B14
		internal object Pop()
		{
			if (this.top < 0)
			{
				return null;
			}
			object obj = this.objects[this.top];
			object[] array = this.objects;
			int num = this.top;
			this.top = num - 1;
			array[num] = null;
			return obj;
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x000A6954 File Offset: 0x000A4B54
		internal void IncreaseCapacity()
		{
			object[] array = new object[this.objects.Length * 2];
			Array.Copy(this.objects, 0, array, 0, this.objects.Length);
			this.objects = array;
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000A698E File Offset: 0x000A4B8E
		internal object Peek()
		{
			if (this.top < 0)
			{
				return null;
			}
			return this.objects[this.top];
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000A69A8 File Offset: 0x000A4BA8
		internal object PeekPeek()
		{
			if (this.top < 1)
			{
				return null;
			}
			return this.objects[this.top - 1];
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000A69C4 File Offset: 0x000A4BC4
		internal bool IsEmpty()
		{
			return this.top <= 0;
		}

		// Token: 0x0400158F RID: 5519
		internal object[] objects = new object[5];

		// Token: 0x04001590 RID: 5520
		internal string stackId;

		// Token: 0x04001591 RID: 5521
		internal int top = -1;
	}
}

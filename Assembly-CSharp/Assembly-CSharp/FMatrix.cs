using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class FMatrix
{
	// Token: 0x06000095 RID: 149 RVA: 0x00004F30 File Offset: 0x00003130
	public FMatrix Clone()
	{
		return new FMatrix
		{
			a = this.a,
			b = this.b,
			c = this.c,
			d = this.d,
			tx = this.tx,
			ty = this.ty
		};
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00004F8C File Offset: 0x0000318C
	public void CopyValues(FMatrix sourceMatrix)
	{
		this.a = sourceMatrix.a;
		this.b = sourceMatrix.b;
		this.c = sourceMatrix.c;
		this.d = sourceMatrix.d;
		this.tx = sourceMatrix.tx;
		this.ty = sourceMatrix.ty;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00004FE4 File Offset: 0x000031E4
	public void SetRotateThenScale(float x, float y, float scaleX, float scaleY, float rotationInRadians)
	{
		float num = Mathf.Sin(rotationInRadians);
		float num2 = Mathf.Cos(rotationInRadians);
		this.a = scaleX * num2;
		this.c = scaleX * -num;
		this.b = scaleY * num;
		this.d = scaleY * num2;
		this.tx = x;
		this.ty = y;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00005038 File Offset: 0x00003238
	public void SetScaleThenRotate(float x, float y, float scaleX, float scaleY, float rotationInRadians)
	{
		float num = Mathf.Sin(rotationInRadians);
		float num2 = Mathf.Cos(rotationInRadians);
		this.a = scaleX * num2;
		this.b = scaleX * num;
		this.c = scaleY * -num;
		this.d = scaleY * num2;
		this.tx = x;
		this.ty = y;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x0000508A File Offset: 0x0000328A
	public void Translate(float deltaX, float deltaY)
	{
		this.tx += deltaX;
		this.ty += deltaY;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000050A8 File Offset: 0x000032A8
	public void Scale(float scaleX, float scaleY)
	{
		this.a *= scaleX;
		this.c *= scaleX;
		this.tx *= scaleX;
		this.b *= scaleY;
		this.d *= scaleY;
		this.ty *= scaleY;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000510C File Offset: 0x0000330C
	public void Rotate(float rotationInRadians)
	{
		float num = Mathf.Sin(rotationInRadians);
		float num2 = Mathf.Cos(rotationInRadians);
		float num3 = this.a;
		float num4 = this.b;
		float num5 = this.c;
		float num6 = this.d;
		float num7 = this.tx;
		float num8 = this.ty;
		this.a = num3 * num2 - num4 * num;
		this.b = num3 * num + num4 * num2;
		this.c = num5 * num2 - num6 * num;
		this.d = num5 * num + num6 * num2;
		this.tx = num7 * num2 - num8 * num;
		this.ty = num7 * num + num8 * num2;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000051AC File Offset: 0x000033AC
	public void RotateInPlace(float rotationInRadians)
	{
		float num = Mathf.Sin(rotationInRadians);
		float num2 = Mathf.Cos(rotationInRadians);
		float num3 = this.a;
		float num4 = this.b;
		float num5 = this.c;
		float num6 = this.d;
		this.a = num3 * num2 - num4 * num;
		this.b = num3 * num + num4 * num2;
		this.c = num5 * num2 - num6 * num;
		this.d = num5 * num + num6 * num2;
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0000521D File Offset: 0x0000341D
	public float GetScaleX()
	{
		return Mathf.Sqrt(this.a * this.a + this.b * this.b);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x0000523F File Offset: 0x0000343F
	public float GetScaleY()
	{
		return Mathf.Sqrt(this.c * this.c + this.d * this.d);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00005264 File Offset: 0x00003464
	public float GetRotation()
	{
		Vector2 newTransformedVector = this.GetNewTransformedVector(new Vector2(0f, 1f));
		return Mathf.Atan2(newTransformedVector.y - this.ty, newTransformedVector.x - this.tx) - 1.5707964f;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000052AC File Offset: 0x000034AC
	public void Concat(FMatrix other)
	{
		float num = this.a;
		float num2 = this.b;
		float num3 = this.c;
		float num4 = this.d;
		float num5 = this.tx;
		float num6 = this.ty;
		this.a = num * other.a + num2 * other.c;
		this.b = num * other.b + num2 * other.d;
		this.c = num3 * other.a + num4 * other.c;
		this.d = num3 * other.b + num4 * other.d;
		this.tx = num5 * other.a + num6 * other.c + other.tx;
		this.ty = num5 * other.b + num6 * other.d + other.ty;
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00005384 File Offset: 0x00003584
	public void ConcatOther(FMatrix other)
	{
		float num = this.a;
		float num2 = this.b;
		float num3 = this.c;
		float num4 = this.d;
		float num5 = this.tx;
		float num6 = this.ty;
		this.a = other.a * num + other.b * num3;
		this.b = other.a * num2 + other.b * num4;
		this.c = other.c * num + other.d * num3;
		this.d = other.c * num2 + other.d * num4;
		this.tx = other.tx * num + other.ty * num3 + num5;
		this.ty = other.tx * num2 + other.ty * num4 + num6;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00005450 File Offset: 0x00003650
	public void ConcatAndCopyValues(FMatrix first, FMatrix second)
	{
		this.a = first.a * second.a + first.b * second.c;
		this.b = first.a * second.b + first.b * second.d;
		this.c = first.c * second.a + first.d * second.c;
		this.d = first.c * second.b + first.d * second.d;
		this.tx = first.tx * second.a + first.ty * second.c + second.tx;
		this.ty = first.tx * second.b + first.ty * second.d + second.ty;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00005534 File Offset: 0x00003734
	public void Invert()
	{
		float num = this.a;
		float num2 = this.b;
		float num3 = this.c;
		float num4 = this.d;
		float num5 = this.tx;
		float num6 = this.ty;
		float num7 = 1f / (this.a * this.d - this.b * this.c);
		this.a = num4 * num7;
		this.b = -num2 * num7;
		this.c = -num3 * num7;
		this.d = num * num7;
		this.tx = (num3 * num6 - num4 * num5) * num7;
		this.ty = -(num * num6 - num2 * num5) * num7;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000055E0 File Offset: 0x000037E0
	public void InvertAndCopyValues(FMatrix other)
	{
		float num = 1f / (other.a * other.d - other.b * other.c);
		this.a = other.d * num;
		this.b = -other.b * num;
		this.c = -other.c * num;
		this.d = other.a * num;
		this.tx = (other.c * other.ty - other.d * other.tx) * num;
		this.ty = -(other.a * other.ty - other.b * other.tx) * num;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00005690 File Offset: 0x00003890
	public Vector2 GetNewTransformedVector(Vector2 vector)
	{
		return new Vector2(vector.x * this.a + vector.y * this.c + this.tx, vector.x * this.b + vector.y * this.d + this.ty);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000056E6 File Offset: 0x000038E6
	public Vector2 GetTransformedUnitVector()
	{
		return new Vector2(this.a + this.c + this.tx, this.b + this.d + this.ty);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00005718 File Offset: 0x00003918
	public Vector3 GetVector3FromLocalVector2(Vector2 localVector, float z)
	{
		return new Vector3(localVector.x * this.a + localVector.y * this.c + this.tx, localVector.x * this.b + localVector.y * this.d + this.ty, z);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00005770 File Offset: 0x00003970
	public void ApplyVector3FromLocalVector2(ref Vector3 outVector, Vector2 localVector, float z)
	{
		outVector.x = localVector.x * this.a + localVector.y * this.c + this.tx;
		outVector.y = localVector.x * this.b + localVector.y * this.d + this.ty;
		outVector.z = z;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000057D4 File Offset: 0x000039D4
	public void ResetToIdentity()
	{
		this.a = 1f;
		this.b = 0f;
		this.c = 0f;
		this.d = 1f;
		this.tx = 0f;
		this.ty = 0f;
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00005824 File Offset: 0x00003A24
	public override string ToString()
	{
		return string.Format("[[Matrix A:{0} B:{1} C:{2} D:{3} TX:{4} TY:{5} ]]", new object[] { this.a, this.b, this.c, this.d, this.tx, this.ty });
	}

	// Token: 0x04000082 RID: 130
	public static FMatrix tempMatrix = new FMatrix();

	// Token: 0x04000083 RID: 131
	public static FMatrix identity = new FMatrix();

	// Token: 0x04000084 RID: 132
	public float a = 1f;

	// Token: 0x04000085 RID: 133
	public float b;

	// Token: 0x04000086 RID: 134
	public float c;

	// Token: 0x04000087 RID: 135
	public float d = 1f;

	// Token: 0x04000088 RID: 136
	public float tx;

	// Token: 0x04000089 RID: 137
	public float ty;
}

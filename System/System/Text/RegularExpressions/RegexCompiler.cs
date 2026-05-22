using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000186 RID: 390
	internal abstract class RegexCompiler
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x00026446 File Offset: 0x00024646
		private static FieldInfo RegexRunnerField(string fieldname)
		{
			return typeof(RegexRunner).GetField(fieldname, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002645A File Offset: 0x0002465A
		private static MethodInfo RegexRunnerMethod(string methname)
		{
			return typeof(RegexRunner).GetMethod(methname, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0002646E File Offset: 0x0002466E
		internal static RegexRunnerFactory Compile(RegexCode code, RegexOptions options)
		{
			return new RegexLWCGCompiler().FactoryInstanceFromCode(code, options);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0002647C File Offset: 0x0002467C
		private int AddBacktrackNote(int flags, Label l, int codepos)
		{
			if (this._notes == null || this._notecount >= this._notes.Length)
			{
				RegexCompiler.BacktrackNote[] array = new RegexCompiler.BacktrackNote[(this._notes == null) ? 16 : (this._notes.Length * 2)];
				if (this._notes != null)
				{
					Array.Copy(this._notes, 0, array, 0, this._notecount);
				}
				this._notes = array;
			}
			this._notes[this._notecount] = new RegexCompiler.BacktrackNote(flags, l, codepos);
			int notecount = this._notecount;
			this._notecount = notecount + 1;
			return notecount;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00026506 File Offset: 0x00024706
		private int AddTrack()
		{
			return this.AddTrack(128);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00026513 File Offset: 0x00024713
		private int AddTrack(int flags)
		{
			return this.AddBacktrackNote(flags, this.DefineLabel(), this._codepos);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00026528 File Offset: 0x00024728
		private int AddGoto(int destpos)
		{
			if (this._goto[destpos] == -1)
			{
				this._goto[destpos] = this.AddBacktrackNote(0, this._labels[destpos], destpos);
			}
			return this._goto[destpos];
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00026559 File Offset: 0x00024759
		private int AddUniqueTrack(int i)
		{
			return this.AddUniqueTrack(i, 128);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00026567 File Offset: 0x00024767
		private int AddUniqueTrack(int i, int flags)
		{
			if (this._uniquenote[i] == -1)
			{
				this._uniquenote[i] = this.AddTrack(flags);
			}
			return this._uniquenote[i];
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002658B File Offset: 0x0002478B
		private Label DefineLabel()
		{
			return this._ilg.DefineLabel();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00026598 File Offset: 0x00024798
		private void MarkLabel(Label l)
		{
			this._ilg.MarkLabel(l);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x000265A6 File Offset: 0x000247A6
		private int Operand(int i)
		{
			return this._codes[this._codepos + i + 1];
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000265B9 File Offset: 0x000247B9
		private bool IsRtl()
		{
			return (this._regexopcode & 64) != 0;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x000265C7 File Offset: 0x000247C7
		private bool IsCi()
		{
			return (this._regexopcode & 512) != 0;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000265D8 File Offset: 0x000247D8
		private int Code()
		{
			return this._regexopcode & 63;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000265E3 File Offset: 0x000247E3
		private void Ldstr(string str)
		{
			this._ilg.Emit(OpCodes.Ldstr, str);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x000265F6 File Offset: 0x000247F6
		private void Ldc(int i)
		{
			if (i <= 127 && i >= -128)
			{
				this._ilg.Emit(OpCodes.Ldc_I4_S, (byte)i);
				return;
			}
			this._ilg.Emit(OpCodes.Ldc_I4, i);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00026626 File Offset: 0x00024826
		private void Dup()
		{
			this._ilg.Emit(OpCodes.Dup);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00026638 File Offset: 0x00024838
		private void Ret()
		{
			this._ilg.Emit(OpCodes.Ret);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002664A File Offset: 0x0002484A
		private void Pop()
		{
			this._ilg.Emit(OpCodes.Pop);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002665C File Offset: 0x0002485C
		private void Add()
		{
			this._ilg.Emit(OpCodes.Add);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0002666E File Offset: 0x0002486E
		private void Add(bool negate)
		{
			if (negate)
			{
				this._ilg.Emit(OpCodes.Sub);
				return;
			}
			this._ilg.Emit(OpCodes.Add);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00026694 File Offset: 0x00024894
		private void Sub()
		{
			this._ilg.Emit(OpCodes.Sub);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000266A6 File Offset: 0x000248A6
		private void Sub(bool negate)
		{
			if (negate)
			{
				this._ilg.Emit(OpCodes.Add);
				return;
			}
			this._ilg.Emit(OpCodes.Sub);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x000266CC File Offset: 0x000248CC
		private void Ldloc(LocalBuilder lt)
		{
			this._ilg.Emit(OpCodes.Ldloc_S, lt);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x000266DF File Offset: 0x000248DF
		private void Stloc(LocalBuilder lt)
		{
			this._ilg.Emit(OpCodes.Stloc_S, lt);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000266F2 File Offset: 0x000248F2
		private void Ldthis()
		{
			this._ilg.Emit(OpCodes.Ldarg_0);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00026704 File Offset: 0x00024904
		private void Ldthisfld(FieldInfo ft)
		{
			this.Ldthis();
			this._ilg.Emit(OpCodes.Ldfld, ft);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002671D File Offset: 0x0002491D
		private void Mvfldloc(FieldInfo ft, LocalBuilder lt)
		{
			this.Ldthisfld(ft);
			this.Stloc(lt);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0002672D File Offset: 0x0002492D
		private void Mvlocfld(LocalBuilder lt, FieldInfo ft)
		{
			this.Ldthis();
			this.Ldloc(lt);
			this.Stfld(ft);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00026743 File Offset: 0x00024943
		private void Stfld(FieldInfo ft)
		{
			this._ilg.Emit(OpCodes.Stfld, ft);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00026756 File Offset: 0x00024956
		private void Callvirt(MethodInfo mt)
		{
			this._ilg.Emit(OpCodes.Callvirt, mt);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00026769 File Offset: 0x00024969
		private void Call(MethodInfo mt)
		{
			this._ilg.Emit(OpCodes.Call, mt);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002677C File Offset: 0x0002497C
		private void BrfalseFar(Label l)
		{
			this._ilg.Emit(OpCodes.Brfalse, l);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002678F File Offset: 0x0002498F
		private void BrtrueFar(Label l)
		{
			this._ilg.Emit(OpCodes.Brtrue, l);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000267A2 File Offset: 0x000249A2
		private void BrFar(Label l)
		{
			this._ilg.Emit(OpCodes.Br, l);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000267B5 File Offset: 0x000249B5
		private void BleFar(Label l)
		{
			this._ilg.Emit(OpCodes.Ble, l);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000267C8 File Offset: 0x000249C8
		private void BltFar(Label l)
		{
			this._ilg.Emit(OpCodes.Blt, l);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000267DB File Offset: 0x000249DB
		private void BgeFar(Label l)
		{
			this._ilg.Emit(OpCodes.Bge, l);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000267EE File Offset: 0x000249EE
		private void BgtFar(Label l)
		{
			this._ilg.Emit(OpCodes.Bgt, l);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00026801 File Offset: 0x00024A01
		private void BneFar(Label l)
		{
			this._ilg.Emit(OpCodes.Bne_Un, l);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00026814 File Offset: 0x00024A14
		private void BeqFar(Label l)
		{
			this._ilg.Emit(OpCodes.Beq, l);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00026827 File Offset: 0x00024A27
		private void Brfalse(Label l)
		{
			this._ilg.Emit(OpCodes.Brfalse_S, l);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0002683A File Offset: 0x00024A3A
		private void Br(Label l)
		{
			this._ilg.Emit(OpCodes.Br_S, l);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0002684D File Offset: 0x00024A4D
		private void Ble(Label l)
		{
			this._ilg.Emit(OpCodes.Ble_S, l);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00026860 File Offset: 0x00024A60
		private void Blt(Label l)
		{
			this._ilg.Emit(OpCodes.Blt_S, l);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00026873 File Offset: 0x00024A73
		private void Bge(Label l)
		{
			this._ilg.Emit(OpCodes.Bge_S, l);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00026886 File Offset: 0x00024A86
		private void Bgt(Label l)
		{
			this._ilg.Emit(OpCodes.Bgt_S, l);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00026899 File Offset: 0x00024A99
		private void Bgtun(Label l)
		{
			this._ilg.Emit(OpCodes.Bgt_Un_S, l);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000268AC File Offset: 0x00024AAC
		private void Bne(Label l)
		{
			this._ilg.Emit(OpCodes.Bne_Un_S, l);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000268BF File Offset: 0x00024ABF
		private void Beq(Label l)
		{
			this._ilg.Emit(OpCodes.Beq_S, l);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000268D2 File Offset: 0x00024AD2
		private void Ldlen()
		{
			this._ilg.Emit(OpCodes.Ldlen);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000268E4 File Offset: 0x00024AE4
		private void Rightchar()
		{
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Callvirt(RegexCompiler.s_getcharM);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0002690C File Offset: 0x00024B0C
		private void Rightcharnext()
		{
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Dup();
			this.Ldc(1);
			this.Add();
			this.Stloc(this._textposV);
			this.Callvirt(RegexCompiler.s_getcharM);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002695B File Offset: 0x00024B5B
		private void Leftchar()
		{
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Ldc(1);
			this.Sub();
			this.Callvirt(RegexCompiler.s_getcharM);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00026990 File Offset: 0x00024B90
		private void Leftcharnext()
		{
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Ldc(1);
			this.Sub();
			this.Dup();
			this.Stloc(this._textposV);
			this.Callvirt(RegexCompiler.s_getcharM);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000269DF File Offset: 0x00024BDF
		private void Track()
		{
			this.ReadyPushTrack();
			this.Ldc(this.AddTrack());
			this.DoPush();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000269F9 File Offset: 0x00024BF9
		private void Trackagain()
		{
			this.ReadyPushTrack();
			this.Ldc(this._backpos);
			this.DoPush();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00026A13 File Offset: 0x00024C13
		private void PushTrack(LocalBuilder lt)
		{
			this.ReadyPushTrack();
			this.Ldloc(lt);
			this.DoPush();
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00026A28 File Offset: 0x00024C28
		private void TrackUnique(int i)
		{
			this.ReadyPushTrack();
			this.Ldc(this.AddUniqueTrack(i));
			this.DoPush();
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00026A43 File Offset: 0x00024C43
		private void TrackUnique2(int i)
		{
			this.ReadyPushTrack();
			this.Ldc(this.AddUniqueTrack(i, 256));
			this.DoPush();
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00026A64 File Offset: 0x00024C64
		private void ReadyPushTrack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackposV);
			this._ilg.Emit(OpCodes.Ldc_I4_1);
			this._ilg.Emit(OpCodes.Sub);
			this._ilg.Emit(OpCodes.Dup);
			this._ilg.Emit(OpCodes.Stloc_S, this._trackposV);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00026AE4 File Offset: 0x00024CE4
		private void PopTrack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackposV);
			this._ilg.Emit(OpCodes.Dup);
			this._ilg.Emit(OpCodes.Ldc_I4_1);
			this._ilg.Emit(OpCodes.Add);
			this._ilg.Emit(OpCodes.Stloc_S, this._trackposV);
			this._ilg.Emit(OpCodes.Ldelem_I4);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00026B73 File Offset: 0x00024D73
		private void TopTrack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._trackposV);
			this._ilg.Emit(OpCodes.Ldelem_I4);
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00026BB1 File Offset: 0x00024DB1
		private void PushStack(LocalBuilder lt)
		{
			this.ReadyPushStack();
			this._ilg.Emit(OpCodes.Ldloc_S, lt);
			this.DoPush();
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00026BD0 File Offset: 0x00024DD0
		internal void ReadyReplaceStack(int i)
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackposV);
			if (i != 0)
			{
				this.Ldc(i);
				this._ilg.Emit(OpCodes.Add);
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00026C24 File Offset: 0x00024E24
		private void ReadyPushStack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackposV);
			this._ilg.Emit(OpCodes.Ldc_I4_1);
			this._ilg.Emit(OpCodes.Sub);
			this._ilg.Emit(OpCodes.Dup);
			this._ilg.Emit(OpCodes.Stloc_S, this._stackposV);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00026CA3 File Offset: 0x00024EA3
		private void TopStack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackposV);
			this._ilg.Emit(OpCodes.Ldelem_I4);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00026CE4 File Offset: 0x00024EE4
		private void PopStack()
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackV);
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackposV);
			this._ilg.Emit(OpCodes.Dup);
			this._ilg.Emit(OpCodes.Ldc_I4_1);
			this._ilg.Emit(OpCodes.Add);
			this._ilg.Emit(OpCodes.Stloc_S, this._stackposV);
			this._ilg.Emit(OpCodes.Ldelem_I4);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00026D73 File Offset: 0x00024F73
		private void PopDiscardStack()
		{
			this.PopDiscardStack(1);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00026D7C File Offset: 0x00024F7C
		private void PopDiscardStack(int i)
		{
			this._ilg.Emit(OpCodes.Ldloc_S, this._stackposV);
			this.Ldc(i);
			this._ilg.Emit(OpCodes.Add);
			this._ilg.Emit(OpCodes.Stloc_S, this._stackposV);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00026DCC File Offset: 0x00024FCC
		private void DoReplace()
		{
			this._ilg.Emit(OpCodes.Stelem_I4);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00026DCC File Offset: 0x00024FCC
		private void DoPush()
		{
			this._ilg.Emit(OpCodes.Stelem_I4);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00026DDE File Offset: 0x00024FDE
		private void Back()
		{
			this._ilg.Emit(OpCodes.Br, this._backtrack);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00026DF8 File Offset: 0x00024FF8
		private void Goto(int i)
		{
			if (i < this._codepos)
			{
				Label label = this.DefineLabel();
				this.Ldloc(this._trackposV);
				this.Ldc(this._trackcount * 4);
				this.Ble(label);
				this.Ldloc(this._stackposV);
				this.Ldc(this._trackcount * 3);
				this.BgtFar(this._labels[i]);
				this.MarkLabel(label);
				this.ReadyPushTrack();
				this.Ldc(this.AddGoto(i));
				this.DoPush();
				this.BrFar(this._backtrack);
				return;
			}
			this.BrFar(this._labels[i]);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00026EA4 File Offset: 0x000250A4
		private int NextCodepos()
		{
			return this._codepos + RegexCode.OpcodeSize(this._codes[this._codepos]);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00026EBF File Offset: 0x000250BF
		private Label AdvanceLabel()
		{
			return this._labels[this.NextCodepos()];
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00026ED2 File Offset: 0x000250D2
		private void Advance()
		{
			this._ilg.Emit(OpCodes.Br, this.AdvanceLabel());
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00026EEA File Offset: 0x000250EA
		private void CallToLower()
		{
			if ((this._options & RegexOptions.CultureInvariant) != RegexOptions.None)
			{
				this.Call(RegexCompiler.s_getInvariantCulture);
			}
			else
			{
				this.Call(RegexCompiler.s_getCurrentCulture);
			}
			this.Call(RegexCompiler.s_chartolowerM);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00026F20 File Offset: 0x00025120
		private void GenerateForwardSection()
		{
			this._labels = new Label[this._codes.Length];
			this._goto = new int[this._codes.Length];
			for (int i = 0; i < this._codes.Length; i += RegexCode.OpcodeSize(this._codes[i]))
			{
				this._goto[i] = -1;
				this._labels[i] = this._ilg.DefineLabel();
			}
			this._uniquenote = new int[10];
			for (int j = 0; j < 10; j++)
			{
				this._uniquenote[j] = -1;
			}
			this.Mvfldloc(RegexCompiler.s_textF, this._textV);
			this.Mvfldloc(RegexCompiler.s_textstartF, this._textstartV);
			this.Mvfldloc(RegexCompiler.s_textbegF, this._textbegV);
			this.Mvfldloc(RegexCompiler.s_textendF, this._textendV);
			this.Mvfldloc(RegexCompiler.s_textposF, this._textposV);
			this.Mvfldloc(RegexCompiler.s_trackF, this._trackV);
			this.Mvfldloc(RegexCompiler.s_trackposF, this._trackposV);
			this.Mvfldloc(RegexCompiler.s_stackF, this._stackV);
			this.Mvfldloc(RegexCompiler.s_stackposF, this._stackposV);
			this._backpos = -1;
			for (int i = 0; i < this._codes.Length; i += RegexCode.OpcodeSize(this._codes[i]))
			{
				this.MarkLabel(this._labels[i]);
				this._codepos = i;
				this._regexopcode = this._codes[i];
				this.GenerateOneCode();
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000270A4 File Offset: 0x000252A4
		private void GenerateMiddleSection()
		{
			this.DefineLabel();
			this.MarkLabel(this._backtrack);
			this.Mvlocfld(this._trackposV, RegexCompiler.s_trackposF);
			this.Mvlocfld(this._stackposV, RegexCompiler.s_stackposF);
			this.Ldthis();
			this.Callvirt(RegexCompiler.s_ensurestorageM);
			this.Mvfldloc(RegexCompiler.s_trackposF, this._trackposV);
			this.Mvfldloc(RegexCompiler.s_stackposF, this._stackposV);
			this.Mvfldloc(RegexCompiler.s_trackF, this._trackV);
			this.Mvfldloc(RegexCompiler.s_stackF, this._stackV);
			this.PopTrack();
			Label[] array = new Label[this._notecount];
			for (int i = 0; i < this._notecount; i++)
			{
				array[i] = this._notes[i]._label;
			}
			this._ilg.Emit(OpCodes.Switch, array);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00027184 File Offset: 0x00025384
		private void GenerateBacktrackSection()
		{
			for (int i = 0; i < this._notecount; i++)
			{
				RegexCompiler.BacktrackNote backtrackNote = this._notes[i];
				if (backtrackNote._flags != 0)
				{
					this._ilg.MarkLabel(backtrackNote._label);
					this._codepos = backtrackNote._codepos;
					this._backpos = i;
					this._regexopcode = this._codes[backtrackNote._codepos] | backtrackNote._flags;
					this.GenerateOneCode();
				}
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x000271F8 File Offset: 0x000253F8
		protected void GenerateFindFirstChar()
		{
			this._textposV = this.DeclareInt();
			this._textV = this.DeclareString();
			this._tempV = this.DeclareInt();
			this._temp2V = this.DeclareInt();
			if ((this._anchors & 53) != 0)
			{
				if (!this._code.RightToLeft)
				{
					if ((this._anchors & 1) != 0)
					{
						Label label = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Ble(label);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Stfld(RegexCompiler.s_textposF);
						this.Ldc(0);
						this.Ret();
						this.MarkLabel(label);
					}
					if ((this._anchors & 4) != 0)
					{
						Label label2 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textstartF);
						this.Ble(label2);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Stfld(RegexCompiler.s_textposF);
						this.Ldc(0);
						this.Ret();
						this.MarkLabel(label2);
					}
					if ((this._anchors & 16) != 0)
					{
						Label label3 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Ldc(1);
						this.Sub();
						this.Bge(label3);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Ldc(1);
						this.Sub();
						this.Stfld(RegexCompiler.s_textposF);
						this.MarkLabel(label3);
					}
					if ((this._anchors & 32) != 0)
					{
						Label label4 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Bge(label4);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Stfld(RegexCompiler.s_textposF);
						this.MarkLabel(label4);
					}
				}
				else
				{
					if ((this._anchors & 32) != 0)
					{
						Label label5 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Bge(label5);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Stfld(RegexCompiler.s_textposF);
						this.Ldc(0);
						this.Ret();
						this.MarkLabel(label5);
					}
					if ((this._anchors & 16) != 0)
					{
						Label label6 = this.DefineLabel();
						Label label7 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Ldc(1);
						this.Sub();
						this.Blt(label6);
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textendF);
						this.Beq(label7);
						this.Ldthisfld(RegexCompiler.s_textF);
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Callvirt(RegexCompiler.s_getcharM);
						this.Ldc(10);
						this.Beq(label7);
						this.MarkLabel(label6);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Stfld(RegexCompiler.s_textposF);
						this.Ldc(0);
						this.Ret();
						this.MarkLabel(label7);
					}
					if ((this._anchors & 4) != 0)
					{
						Label label8 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textstartF);
						this.Bge(label8);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Stfld(RegexCompiler.s_textposF);
						this.Ldc(0);
						this.Ret();
						this.MarkLabel(label8);
					}
					if ((this._anchors & 1) != 0)
					{
						Label label9 = this.DefineLabel();
						this.Ldthisfld(RegexCompiler.s_textposF);
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Ble(label9);
						this.Ldthis();
						this.Ldthisfld(RegexCompiler.s_textbegF);
						this.Stfld(RegexCompiler.s_textposF);
						this.MarkLabel(label9);
					}
				}
				this.Ldc(1);
				this.Ret();
				return;
			}
			if (this._bmPrefix != null && this._bmPrefix.NegativeUnicode == null)
			{
				LocalBuilder tempV = this._tempV;
				LocalBuilder tempV2 = this._tempV;
				LocalBuilder temp2V = this._temp2V;
				Label label10 = this.DefineLabel();
				Label label11 = this.DefineLabel();
				Label label12 = this.DefineLabel();
				Label label13 = this.DefineLabel();
				this.DefineLabel();
				Label label14 = this.DefineLabel();
				int num;
				int num2;
				if (!this._code.RightToLeft)
				{
					num = -1;
					num2 = this._bmPrefix.Pattern.Length - 1;
				}
				else
				{
					num = this._bmPrefix.Pattern.Length;
					num2 = 0;
				}
				int num3 = (int)this._bmPrefix.Pattern[num2];
				this.Mvfldloc(RegexCompiler.s_textF, this._textV);
				if (!this._code.RightToLeft)
				{
					this.Ldthisfld(RegexCompiler.s_textendF);
				}
				else
				{
					this.Ldthisfld(RegexCompiler.s_textbegF);
				}
				this.Stloc(temp2V);
				this.Ldthisfld(RegexCompiler.s_textposF);
				if (!this._code.RightToLeft)
				{
					this.Ldc(this._bmPrefix.Pattern.Length - 1);
					this.Add();
				}
				else
				{
					this.Ldc(this._bmPrefix.Pattern.Length);
					this.Sub();
				}
				this.Stloc(this._textposV);
				this.Br(label13);
				this.MarkLabel(label10);
				if (!this._code.RightToLeft)
				{
					this.Ldc(this._bmPrefix.Pattern.Length);
				}
				else
				{
					this.Ldc(-this._bmPrefix.Pattern.Length);
				}
				this.MarkLabel(label11);
				this.Ldloc(this._textposV);
				this.Add();
				this.Stloc(this._textposV);
				this.MarkLabel(label13);
				this.Ldloc(this._textposV);
				this.Ldloc(temp2V);
				if (!this._code.RightToLeft)
				{
					this.BgeFar(label12);
				}
				else
				{
					this.BltFar(label12);
				}
				this.Rightchar();
				if (this._bmPrefix.CaseInsensitive)
				{
					this.CallToLower();
				}
				this.Dup();
				this.Stloc(tempV);
				this.Ldc(num3);
				this.BeqFar(label14);
				this.Ldloc(tempV);
				this.Ldc(this._bmPrefix.LowASCII);
				this.Sub();
				this.Dup();
				this.Stloc(tempV);
				this.Ldc(this._bmPrefix.HighASCII - this._bmPrefix.LowASCII);
				this.Bgtun(label10);
				Label[] array = new Label[this._bmPrefix.HighASCII - this._bmPrefix.LowASCII + 1];
				for (int i = this._bmPrefix.LowASCII; i <= this._bmPrefix.HighASCII; i++)
				{
					if (this._bmPrefix.NegativeASCII[i] == num)
					{
						array[i - this._bmPrefix.LowASCII] = label10;
					}
					else
					{
						array[i - this._bmPrefix.LowASCII] = this.DefineLabel();
					}
				}
				this.Ldloc(tempV);
				this._ilg.Emit(OpCodes.Switch, array);
				for (int i = this._bmPrefix.LowASCII; i <= this._bmPrefix.HighASCII; i++)
				{
					if (this._bmPrefix.NegativeASCII[i] != num)
					{
						this.MarkLabel(array[i - this._bmPrefix.LowASCII]);
						this.Ldc(this._bmPrefix.NegativeASCII[i]);
						this.BrFar(label11);
					}
				}
				this.MarkLabel(label14);
				this.Ldloc(this._textposV);
				this.Stloc(tempV2);
				for (int i = this._bmPrefix.Pattern.Length - 2; i >= 0; i--)
				{
					Label label15 = this.DefineLabel();
					int num4;
					if (!this._code.RightToLeft)
					{
						num4 = i;
					}
					else
					{
						num4 = this._bmPrefix.Pattern.Length - 1 - i;
					}
					this.Ldloc(this._textV);
					this.Ldloc(tempV2);
					this.Ldc(1);
					this.Sub(this._code.RightToLeft);
					this.Dup();
					this.Stloc(tempV2);
					this.Callvirt(RegexCompiler.s_getcharM);
					if (this._bmPrefix.CaseInsensitive)
					{
						this.CallToLower();
					}
					this.Ldc((int)this._bmPrefix.Pattern[num4]);
					this.Beq(label15);
					this.Ldc(this._bmPrefix.Positive[num4]);
					this.BrFar(label11);
					this.MarkLabel(label15);
				}
				this.Ldthis();
				this.Ldloc(tempV2);
				if (this._code.RightToLeft)
				{
					this.Ldc(1);
					this.Add();
				}
				this.Stfld(RegexCompiler.s_textposF);
				this.Ldc(1);
				this.Ret();
				this.MarkLabel(label12);
				this.Ldthis();
				if (!this._code.RightToLeft)
				{
					this.Ldthisfld(RegexCompiler.s_textendF);
				}
				else
				{
					this.Ldthisfld(RegexCompiler.s_textbegF);
				}
				this.Stfld(RegexCompiler.s_textposF);
				this.Ldc(0);
				this.Ret();
				return;
			}
			if (this._fcPrefix == null)
			{
				this.Ldc(1);
				this.Ret();
				return;
			}
			LocalBuilder temp2V2 = this._temp2V;
			LocalBuilder tempV3 = this._tempV;
			Label label16 = this.DefineLabel();
			Label label17 = this.DefineLabel();
			Label label18 = this.DefineLabel();
			Label label19 = this.DefineLabel();
			Label label20 = this.DefineLabel();
			this.Mvfldloc(RegexCompiler.s_textposF, this._textposV);
			this.Mvfldloc(RegexCompiler.s_textF, this._textV);
			if (!this._code.RightToLeft)
			{
				this.Ldthisfld(RegexCompiler.s_textendF);
				this.Ldloc(this._textposV);
			}
			else
			{
				this.Ldloc(this._textposV);
				this.Ldthisfld(RegexCompiler.s_textbegF);
			}
			this.Sub();
			this.Stloc(temp2V2);
			this.Ldloc(temp2V2);
			this.Ldc(0);
			this.BleFar(label19);
			this.MarkLabel(label16);
			this.Ldloc(temp2V2);
			this.Ldc(1);
			this.Sub();
			this.Stloc(temp2V2);
			if (this._code.RightToLeft)
			{
				this.Leftcharnext();
			}
			else
			{
				this.Rightcharnext();
			}
			if (this._fcPrefix.GetValueOrDefault().CaseInsensitive)
			{
				this.CallToLower();
			}
			if (!RegexCharClass.IsSingleton(this._fcPrefix.GetValueOrDefault().Prefix))
			{
				this.Ldstr(this._fcPrefix.GetValueOrDefault().Prefix);
				this.Call(RegexCompiler.s_charInSetM);
				this.BrtrueFar(label17);
			}
			else
			{
				this.Ldc((int)RegexCharClass.SingletonChar(this._fcPrefix.GetValueOrDefault().Prefix));
				this.Beq(label17);
			}
			this.MarkLabel(label20);
			this.Ldloc(temp2V2);
			this.Ldc(0);
			if (!RegexCharClass.IsSingleton(this._fcPrefix.GetValueOrDefault().Prefix))
			{
				this.BgtFar(label16);
			}
			else
			{
				this.Bgt(label16);
			}
			this.Ldc(0);
			this.BrFar(label18);
			this.MarkLabel(label17);
			this.Ldloc(this._textposV);
			this.Ldc(1);
			this.Sub(this._code.RightToLeft);
			this.Stloc(this._textposV);
			this.Ldc(1);
			this.MarkLabel(label18);
			this.Mvlocfld(this._textposV, RegexCompiler.s_textposF);
			this.Ret();
			this.MarkLabel(label19);
			this.Ldc(0);
			this.Ret();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00027D67 File Offset: 0x00025F67
		protected void GenerateInitTrackCount()
		{
			this.Ldthis();
			this.Ldc(this._trackcount);
			this.Stfld(RegexCompiler.s_trackcountF);
			this.Ret();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00027D8C File Offset: 0x00025F8C
		private LocalBuilder DeclareInt()
		{
			return this._ilg.DeclareLocal(typeof(int));
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00027DA3 File Offset: 0x00025FA3
		private LocalBuilder DeclareIntArray()
		{
			return this._ilg.DeclareLocal(typeof(int[]));
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00027DBA File Offset: 0x00025FBA
		private LocalBuilder DeclareString()
		{
			return this._ilg.DeclareLocal(typeof(string));
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00027DD4 File Offset: 0x00025FD4
		protected void GenerateGo()
		{
			this._textposV = this.DeclareInt();
			this._textV = this.DeclareString();
			this._trackposV = this.DeclareInt();
			this._trackV = this.DeclareIntArray();
			this._stackposV = this.DeclareInt();
			this._stackV = this.DeclareIntArray();
			this._tempV = this.DeclareInt();
			this._temp2V = this.DeclareInt();
			this._temp3V = this.DeclareInt();
			this._textbegV = this.DeclareInt();
			this._textendV = this.DeclareInt();
			this._textstartV = this.DeclareInt();
			this._labels = null;
			this._notes = null;
			this._notecount = 0;
			this._backtrack = this.DefineLabel();
			this.GenerateForwardSection();
			this.GenerateMiddleSection();
			this.GenerateBacktrackSection();
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00027EA4 File Offset: 0x000260A4
		private void GenerateOneCode()
		{
			this.Ldthis();
			this.Callvirt(RegexCompiler.s_checkTimeoutM);
			int regexopcode = this._regexopcode;
			if (regexopcode <= 285)
			{
				if (regexopcode <= 164)
				{
					switch (regexopcode)
					{
					case 0:
					case 1:
					case 2:
					case 64:
					case 65:
					case 66:
						goto IL_1438;
					case 3:
					case 4:
					case 5:
					case 67:
					case 68:
					case 69:
						goto IL_1604;
					case 6:
					case 7:
					case 8:
					case 70:
					case 71:
					case 72:
						goto IL_18EF;
					case 9:
					case 10:
					case 11:
					case 73:
					case 74:
					case 75:
						break;
					case 12:
						goto IL_1024;
					case 13:
					case 77:
						goto IL_11F6;
					case 14:
					{
						Label label = this._labels[this.NextCodepos()];
						this.Ldloc(this._textposV);
						this.Ldloc(this._textbegV);
						this.Ble(label);
						this.Leftchar();
						this.Ldc(10);
						this.BneFar(this._backtrack);
						return;
					}
					case 15:
					{
						Label label2 = this._labels[this.NextCodepos()];
						this.Ldloc(this._textposV);
						this.Ldloc(this._textendV);
						this.Bge(label2);
						this.Rightchar();
						this.Ldc(10);
						this.BneFar(this._backtrack);
						return;
					}
					case 16:
					case 17:
						this.Ldthis();
						this.Ldloc(this._textposV);
						this.Ldloc(this._textbegV);
						this.Ldloc(this._textendV);
						this.Callvirt(RegexCompiler.s_isboundaryM);
						if (this.Code() == 16)
						{
							this.BrfalseFar(this._backtrack);
							return;
						}
						this.BrtrueFar(this._backtrack);
						return;
					case 18:
						this.Ldloc(this._textposV);
						this.Ldloc(this._textbegV);
						this.BgtFar(this._backtrack);
						return;
					case 19:
						this.Ldloc(this._textposV);
						this.Ldthisfld(RegexCompiler.s_textstartF);
						this.BneFar(this._backtrack);
						return;
					case 20:
						this.Ldloc(this._textposV);
						this.Ldloc(this._textendV);
						this.Ldc(1);
						this.Sub();
						this.BltFar(this._backtrack);
						this.Ldloc(this._textposV);
						this.Ldloc(this._textendV);
						this.Bge(this._labels[this.NextCodepos()]);
						this.Rightchar();
						this.Ldc(10);
						this.BneFar(this._backtrack);
						return;
					case 21:
						this.Ldloc(this._textposV);
						this.Ldloc(this._textendV);
						this.BltFar(this._backtrack);
						return;
					case 22:
						this.Back();
						return;
					case 23:
						this.PushTrack(this._textposV);
						this.Track();
						return;
					case 24:
					{
						LocalBuilder tempV = this._tempV;
						Label label3 = this.DefineLabel();
						this.PopStack();
						this.Dup();
						this.Stloc(tempV);
						this.PushTrack(tempV);
						this.Ldloc(this._textposV);
						this.Beq(label3);
						this.PushTrack(this._textposV);
						this.PushStack(this._textposV);
						this.Track();
						this.Goto(this.Operand(0));
						this.MarkLabel(label3);
						this.TrackUnique2(5);
						return;
					}
					case 25:
					{
						LocalBuilder tempV2 = this._tempV;
						Label label4 = this.DefineLabel();
						Label label5 = this.DefineLabel();
						Label label6 = this.DefineLabel();
						this.PopStack();
						this.Dup();
						this.Stloc(tempV2);
						this.Ldloc(tempV2);
						this.Ldc(-1);
						this.Beq(label5);
						this.PushTrack(tempV2);
						this.Br(label6);
						this.MarkLabel(label5);
						this.PushTrack(this._textposV);
						this.MarkLabel(label6);
						this.Ldloc(this._textposV);
						this.Beq(label4);
						this.PushTrack(this._textposV);
						this.Track();
						this.Br(this.AdvanceLabel());
						this.MarkLabel(label4);
						this.ReadyPushStack();
						this.Ldloc(tempV2);
						this.DoPush();
						this.TrackUnique2(6);
						return;
					}
					case 26:
						this.ReadyPushStack();
						this.Ldc(-1);
						this.DoPush();
						this.ReadyPushStack();
						this.Ldc(this.Operand(0));
						this.DoPush();
						this.TrackUnique(1);
						return;
					case 27:
						this.PushStack(this._textposV);
						this.ReadyPushStack();
						this.Ldc(this.Operand(0));
						this.DoPush();
						this.TrackUnique(1);
						return;
					case 28:
					{
						LocalBuilder tempV3 = this._tempV;
						LocalBuilder temp2V = this._temp2V;
						Label label7 = this.DefineLabel();
						Label label8 = this.DefineLabel();
						this.PopStack();
						this.Stloc(tempV3);
						this.PopStack();
						this.Dup();
						this.Stloc(temp2V);
						this.PushTrack(temp2V);
						this.Ldloc(this._textposV);
						this.Bne(label7);
						this.Ldloc(tempV3);
						this.Ldc(0);
						this.Bge(label8);
						this.MarkLabel(label7);
						this.Ldloc(tempV3);
						this.Ldc(this.Operand(1));
						this.Bge(label8);
						this.PushStack(this._textposV);
						this.ReadyPushStack();
						this.Ldloc(tempV3);
						this.Ldc(1);
						this.Add();
						this.DoPush();
						this.Track();
						this.Goto(this.Operand(0));
						this.MarkLabel(label8);
						this.PushTrack(tempV3);
						this.TrackUnique2(7);
						return;
					}
					case 29:
					{
						LocalBuilder tempV4 = this._tempV;
						LocalBuilder temp2V2 = this._temp2V;
						Label label9 = this.DefineLabel();
						this.DefineLabel();
						Label[] labels = this._labels;
						this.NextCodepos();
						this.PopStack();
						this.Stloc(tempV4);
						this.PopStack();
						this.Stloc(temp2V2);
						this.Ldloc(tempV4);
						this.Ldc(0);
						this.Bge(label9);
						this.PushTrack(temp2V2);
						this.PushStack(this._textposV);
						this.ReadyPushStack();
						this.Ldloc(tempV4);
						this.Ldc(1);
						this.Add();
						this.DoPush();
						this.TrackUnique2(8);
						this.Goto(this.Operand(0));
						this.MarkLabel(label9);
						this.PushTrack(temp2V2);
						this.PushTrack(tempV4);
						this.PushTrack(this._textposV);
						this.Track();
						return;
					}
					case 30:
						this.ReadyPushStack();
						this.Ldc(-1);
						this.DoPush();
						this.TrackUnique(0);
						return;
					case 31:
						this.PushStack(this._textposV);
						this.TrackUnique(0);
						return;
					case 32:
						if (this.Operand(1) != -1)
						{
							this.Ldthis();
							this.Ldc(this.Operand(1));
							this.Callvirt(RegexCompiler.s_ismatchedM);
							this.BrfalseFar(this._backtrack);
						}
						this.PopStack();
						this.Stloc(this._tempV);
						if (this.Operand(1) != -1)
						{
							this.Ldthis();
							this.Ldc(this.Operand(0));
							this.Ldc(this.Operand(1));
							this.Ldloc(this._tempV);
							this.Ldloc(this._textposV);
							this.Callvirt(RegexCompiler.s_transferM);
						}
						else
						{
							this.Ldthis();
							this.Ldc(this.Operand(0));
							this.Ldloc(this._tempV);
							this.Ldloc(this._textposV);
							this.Callvirt(RegexCompiler.s_captureM);
						}
						this.PushTrack(this._tempV);
						if (this.Operand(0) != -1 && this.Operand(1) != -1)
						{
							this.TrackUnique(4);
							return;
						}
						this.TrackUnique(3);
						return;
					case 33:
						this.ReadyPushTrack();
						this.PopStack();
						this.Dup();
						this.Stloc(this._textposV);
						this.DoPush();
						this.Track();
						return;
					case 34:
						this.ReadyPushStack();
						this.Ldthisfld(RegexCompiler.s_trackF);
						this.Ldlen();
						this.Ldloc(this._trackposV);
						this.Sub();
						this.DoPush();
						this.ReadyPushStack();
						this.Ldthis();
						this.Callvirt(RegexCompiler.s_crawlposM);
						this.DoPush();
						this.TrackUnique(1);
						return;
					case 35:
					{
						Label label10 = this.DefineLabel();
						Label label11 = this.DefineLabel();
						this.PopStack();
						this.Ldthisfld(RegexCompiler.s_trackF);
						this.Ldlen();
						this.PopStack();
						this.Sub();
						this.Stloc(this._trackposV);
						this.Dup();
						this.Ldthis();
						this.Callvirt(RegexCompiler.s_crawlposM);
						this.Beq(label11);
						this.MarkLabel(label10);
						this.Ldthis();
						this.Callvirt(RegexCompiler.s_uncaptureM);
						this.Dup();
						this.Ldthis();
						this.Callvirt(RegexCompiler.s_crawlposM);
						this.Bne(label10);
						this.MarkLabel(label11);
						this.Pop();
						this.Back();
						return;
					}
					case 36:
						this.PopStack();
						this.Stloc(this._tempV);
						this.Ldthisfld(RegexCompiler.s_trackF);
						this.Ldlen();
						this.PopStack();
						this.Sub();
						this.Stloc(this._trackposV);
						this.PushTrack(this._tempV);
						this.TrackUnique(9);
						return;
					case 37:
						this.Ldthis();
						this.Ldc(this.Operand(0));
						this.Callvirt(RegexCompiler.s_ismatchedM);
						this.BrfalseFar(this._backtrack);
						return;
					case 38:
						this.Goto(this.Operand(0));
						return;
					case 39:
					case 43:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
						goto IL_1AE4;
					case 40:
						this.Mvlocfld(this._textposV, RegexCompiler.s_textposF);
						this.Ret();
						return;
					case 41:
					case 42:
						this.Ldthis();
						this.Ldloc(this._textposV);
						this.Ldloc(this._textbegV);
						this.Ldloc(this._textendV);
						this.Callvirt(RegexCompiler.s_isECMABoundaryM);
						if (this.Code() == 41)
						{
							this.BrfalseFar(this._backtrack);
							return;
						}
						this.BrtrueFar(this._backtrack);
						return;
					case 76:
						goto IL_110B;
					default:
						switch (regexopcode)
						{
						case 131:
						case 132:
						case 133:
							goto IL_184F;
						case 134:
						case 135:
						case 136:
							goto IL_19D9;
						case 137:
						case 138:
						case 139:
						case 140:
						case 141:
						case 142:
						case 143:
						case 144:
						case 145:
						case 146:
						case 147:
						case 148:
						case 149:
						case 150:
						case 163:
							goto IL_1AE4;
						case 151:
							this.PopTrack();
							this.Stloc(this._textposV);
							this.Goto(this.Operand(0));
							return;
						case 152:
							this.PopTrack();
							this.Stloc(this._textposV);
							this.PopStack();
							this.Pop();
							this.TrackUnique2(5);
							this.Advance();
							return;
						case 153:
							this.PopTrack();
							this.Stloc(this._textposV);
							this.PushStack(this._textposV);
							this.TrackUnique2(6);
							this.Goto(this.Operand(0));
							return;
						case 154:
						case 155:
							this.PopDiscardStack(2);
							this.Back();
							return;
						case 156:
						{
							LocalBuilder tempV5 = this._tempV;
							Label label12 = this.DefineLabel();
							this.PopStack();
							this.Ldc(1);
							this.Sub();
							this.Dup();
							this.Stloc(tempV5);
							this.Ldc(0);
							this.Blt(label12);
							this.PopStack();
							this.Stloc(this._textposV);
							this.PushTrack(tempV5);
							this.TrackUnique2(7);
							this.Advance();
							this.MarkLabel(label12);
							this.ReadyReplaceStack(0);
							this.PopTrack();
							this.DoReplace();
							this.PushStack(tempV5);
							this.Back();
							return;
						}
						case 157:
						{
							Label label13 = this.DefineLabel();
							LocalBuilder tempV6 = this._tempV;
							this.PopTrack();
							this.Stloc(this._textposV);
							this.PopTrack();
							this.Dup();
							this.Stloc(tempV6);
							this.Ldc(this.Operand(1));
							this.Bge(label13);
							this.Ldloc(this._textposV);
							this.TopTrack();
							this.Beq(label13);
							this.PushStack(this._textposV);
							this.ReadyPushStack();
							this.Ldloc(tempV6);
							this.Ldc(1);
							this.Add();
							this.DoPush();
							this.TrackUnique2(8);
							this.Goto(this.Operand(0));
							this.MarkLabel(label13);
							this.ReadyPushStack();
							this.PopTrack();
							this.DoPush();
							this.PushStack(tempV6);
							this.Back();
							return;
						}
						case 158:
						case 159:
							this.PopDiscardStack();
							this.Back();
							return;
						case 160:
							this.ReadyPushStack();
							this.PopTrack();
							this.DoPush();
							this.Ldthis();
							this.Callvirt(RegexCompiler.s_uncaptureM);
							if (this.Operand(0) != -1 && this.Operand(1) != -1)
							{
								this.Ldthis();
								this.Callvirt(RegexCompiler.s_uncaptureM);
							}
							this.Back();
							return;
						case 161:
							this.ReadyPushStack();
							this.PopTrack();
							this.DoPush();
							this.Back();
							return;
						case 162:
							this.PopDiscardStack(2);
							this.Back();
							return;
						case 164:
						{
							Label label14 = this.DefineLabel();
							Label label15 = this.DefineLabel();
							this.PopTrack();
							this.Dup();
							this.Ldthis();
							this.Callvirt(RegexCompiler.s_crawlposM);
							this.Beq(label15);
							this.MarkLabel(label14);
							this.Ldthis();
							this.Callvirt(RegexCompiler.s_uncaptureM);
							this.Dup();
							this.Ldthis();
							this.Callvirt(RegexCompiler.s_crawlposM);
							this.Bne(label14);
							this.MarkLabel(label15);
							this.Pop();
							this.Back();
							return;
						}
						default:
							goto IL_1AE4;
						}
						break;
					}
				}
				else
				{
					if (regexopcode - 195 <= 2)
					{
						goto IL_184F;
					}
					if (regexopcode - 198 <= 2)
					{
						goto IL_19D9;
					}
					switch (regexopcode)
					{
					case 280:
						this.ReadyPushStack();
						this.PopTrack();
						this.DoPush();
						this.Back();
						return;
					case 281:
						this.ReadyReplaceStack(0);
						this.PopTrack();
						this.DoReplace();
						this.Back();
						return;
					case 282:
					case 283:
						goto IL_1AE4;
					case 284:
						this.PopTrack();
						this.Stloc(this._tempV);
						this.ReadyPushStack();
						this.PopTrack();
						this.DoPush();
						this.PushStack(this._tempV);
						this.Back();
						return;
					case 285:
						this.ReadyReplaceStack(1);
						this.PopTrack();
						this.DoReplace();
						this.ReadyReplaceStack(0);
						this.TopStack();
						this.Ldc(1);
						this.Sub();
						this.DoReplace();
						this.Back();
						return;
					default:
						goto IL_1AE4;
					}
				}
			}
			else if (regexopcode <= 645)
			{
				switch (regexopcode)
				{
				case 512:
				case 513:
				case 514:
					goto IL_1438;
				case 515:
				case 516:
				case 517:
					goto IL_1604;
				case 518:
				case 519:
				case 520:
					goto IL_18EF;
				case 521:
				case 522:
				case 523:
					break;
				case 524:
					goto IL_1024;
				case 525:
					goto IL_11F6;
				default:
					switch (regexopcode)
					{
					case 576:
					case 577:
					case 578:
						goto IL_1438;
					case 579:
					case 580:
					case 581:
						goto IL_1604;
					case 582:
					case 583:
					case 584:
						goto IL_18EF;
					case 585:
					case 586:
					case 587:
						break;
					case 588:
						goto IL_110B;
					case 589:
						goto IL_11F6;
					default:
						if (regexopcode - 643 > 2)
						{
							goto IL_1AE4;
						}
						goto IL_184F;
					}
					break;
				}
			}
			else
			{
				if (regexopcode - 646 <= 2)
				{
					goto IL_19D9;
				}
				if (regexopcode - 707 <= 2)
				{
					goto IL_184F;
				}
				if (regexopcode - 710 > 2)
				{
					goto IL_1AE4;
				}
				goto IL_19D9;
			}
			this.Ldloc(this._textposV);
			if (!this.IsRtl())
			{
				this.Ldloc(this._textendV);
				this.BgeFar(this._backtrack);
				this.Rightcharnext();
			}
			else
			{
				this.Ldloc(this._textbegV);
				this.BleFar(this._backtrack);
				this.Leftcharnext();
			}
			if (this.IsCi())
			{
				this.CallToLower();
			}
			if (this.Code() == 11)
			{
				this.Ldstr(this._strings[this.Operand(0)]);
				this.Call(RegexCompiler.s_charInSetM);
				this.BrfalseFar(this._backtrack);
				return;
			}
			this.Ldc(this.Operand(0));
			if (this.Code() == 9)
			{
				this.BneFar(this._backtrack);
				return;
			}
			this.BeqFar(this._backtrack);
			return;
			IL_1024:
			string text = this._strings[this.Operand(0)];
			this.Ldc(text.Length);
			this.Ldloc(this._textendV);
			this.Ldloc(this._textposV);
			this.Sub();
			this.BgtFar(this._backtrack);
			for (int i = 0; i < text.Length; i++)
			{
				this.Ldloc(this._textV);
				this.Ldloc(this._textposV);
				if (i != 0)
				{
					this.Ldc(i);
					this.Add();
				}
				this.Callvirt(RegexCompiler.s_getcharM);
				if (this.IsCi())
				{
					this.CallToLower();
				}
				this.Ldc((int)text[i]);
				this.BneFar(this._backtrack);
			}
			this.Ldloc(this._textposV);
			this.Ldc(text.Length);
			this.Add();
			this.Stloc(this._textposV);
			return;
			IL_110B:
			string text2 = this._strings[this.Operand(0)];
			this.Ldc(text2.Length);
			this.Ldloc(this._textposV);
			this.Ldloc(this._textbegV);
			this.Sub();
			this.BgtFar(this._backtrack);
			int j = text2.Length;
			while (j > 0)
			{
				j--;
				this.Ldloc(this._textV);
				this.Ldloc(this._textposV);
				this.Ldc(text2.Length - j);
				this.Sub();
				this.Callvirt(RegexCompiler.s_getcharM);
				if (this.IsCi())
				{
					this.CallToLower();
				}
				this.Ldc((int)text2[j]);
				this.BneFar(this._backtrack);
			}
			this.Ldloc(this._textposV);
			this.Ldc(text2.Length);
			this.Sub();
			this.Stloc(this._textposV);
			return;
			IL_11F6:
			LocalBuilder tempV7 = this._tempV;
			LocalBuilder temp2V3 = this._temp2V;
			Label label16 = this.DefineLabel();
			this.Ldthis();
			this.Ldc(this.Operand(0));
			this.Callvirt(RegexCompiler.s_ismatchedM);
			if ((this._options & RegexOptions.ECMAScript) != RegexOptions.None)
			{
				this.Brfalse(this.AdvanceLabel());
			}
			else
			{
				this.BrfalseFar(this._backtrack);
			}
			this.Ldthis();
			this.Ldc(this.Operand(0));
			this.Callvirt(RegexCompiler.s_matchlengthM);
			this.Dup();
			this.Stloc(tempV7);
			if (!this.IsRtl())
			{
				this.Ldloc(this._textendV);
				this.Ldloc(this._textposV);
			}
			else
			{
				this.Ldloc(this._textposV);
				this.Ldloc(this._textbegV);
			}
			this.Sub();
			this.BgtFar(this._backtrack);
			this.Ldthis();
			this.Ldc(this.Operand(0));
			this.Callvirt(RegexCompiler.s_matchindexM);
			if (!this.IsRtl())
			{
				this.Ldloc(tempV7);
				this.Add(this.IsRtl());
			}
			this.Stloc(temp2V3);
			this.Ldloc(this._textposV);
			this.Ldloc(tempV7);
			this.Add(this.IsRtl());
			this.Stloc(this._textposV);
			this.MarkLabel(label16);
			this.Ldloc(tempV7);
			this.Ldc(0);
			this.Ble(this.AdvanceLabel());
			this.Ldloc(this._textV);
			this.Ldloc(temp2V3);
			this.Ldloc(tempV7);
			if (this.IsRtl())
			{
				this.Ldc(1);
				this.Sub();
				this.Dup();
				this.Stloc(tempV7);
			}
			this.Sub(this.IsRtl());
			this.Callvirt(RegexCompiler.s_getcharM);
			if (this.IsCi())
			{
				this.CallToLower();
			}
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Ldloc(tempV7);
			if (!this.IsRtl())
			{
				this.Dup();
				this.Ldc(1);
				this.Sub();
				this.Stloc(tempV7);
			}
			this.Sub(this.IsRtl());
			this.Callvirt(RegexCompiler.s_getcharM);
			if (this.IsCi())
			{
				this.CallToLower();
			}
			this.Beq(label16);
			this.Back();
			return;
			IL_1438:
			LocalBuilder tempV8 = this._tempV;
			Label label17 = this.DefineLabel();
			int num = this.Operand(1);
			if (num == 0)
			{
				return;
			}
			this.Ldc(num);
			if (!this.IsRtl())
			{
				this.Ldloc(this._textendV);
				this.Ldloc(this._textposV);
			}
			else
			{
				this.Ldloc(this._textposV);
				this.Ldloc(this._textbegV);
			}
			this.Sub();
			this.BgtFar(this._backtrack);
			this.Ldloc(this._textposV);
			this.Ldc(num);
			this.Add(this.IsRtl());
			this.Stloc(this._textposV);
			this.Ldc(num);
			this.Stloc(tempV8);
			this.MarkLabel(label17);
			this.Ldloc(this._textV);
			this.Ldloc(this._textposV);
			this.Ldloc(tempV8);
			if (this.IsRtl())
			{
				this.Ldc(1);
				this.Sub();
				this.Dup();
				this.Stloc(tempV8);
				this.Add();
			}
			else
			{
				this.Dup();
				this.Ldc(1);
				this.Sub();
				this.Stloc(tempV8);
				this.Sub();
			}
			this.Callvirt(RegexCompiler.s_getcharM);
			if (this.IsCi())
			{
				this.CallToLower();
			}
			if (this.Code() == 2)
			{
				this.Ldstr(this._strings[this.Operand(0)]);
				this.Call(RegexCompiler.s_charInSetM);
				this.BrfalseFar(this._backtrack);
			}
			else
			{
				this.Ldc(this.Operand(0));
				if (this.Code() == 0)
				{
					this.BneFar(this._backtrack);
				}
				else
				{
					this.BeqFar(this._backtrack);
				}
			}
			this.Ldloc(tempV8);
			this.Ldc(0);
			if (this.Code() == 2)
			{
				this.BgtFar(label17);
				return;
			}
			this.Bgt(label17);
			return;
			IL_1604:
			LocalBuilder tempV9 = this._tempV;
			LocalBuilder temp2V4 = this._temp2V;
			Label label18 = this.DefineLabel();
			Label label19 = this.DefineLabel();
			int num2 = this.Operand(1);
			if (num2 != 0)
			{
				if (!this.IsRtl())
				{
					this.Ldloc(this._textendV);
					this.Ldloc(this._textposV);
				}
				else
				{
					this.Ldloc(this._textposV);
					this.Ldloc(this._textbegV);
				}
				this.Sub();
				if (num2 != 2147483647)
				{
					Label label20 = this.DefineLabel();
					this.Dup();
					this.Ldc(num2);
					this.Blt(label20);
					this.Pop();
					this.Ldc(num2);
					this.MarkLabel(label20);
				}
				this.Dup();
				this.Stloc(temp2V4);
				this.Ldc(1);
				this.Add();
				this.Stloc(tempV9);
				this.MarkLabel(label18);
				this.Ldloc(tempV9);
				this.Ldc(1);
				this.Sub();
				this.Dup();
				this.Stloc(tempV9);
				this.Ldc(0);
				if (this.Code() == 5)
				{
					this.BleFar(label19);
				}
				else
				{
					this.Ble(label19);
				}
				if (this.IsRtl())
				{
					this.Leftcharnext();
				}
				else
				{
					this.Rightcharnext();
				}
				if (this.IsCi())
				{
					this.CallToLower();
				}
				if (this.Code() == 5)
				{
					this.Ldstr(this._strings[this.Operand(0)]);
					this.Call(RegexCompiler.s_charInSetM);
					this.BrtrueFar(label18);
				}
				else
				{
					this.Ldc(this.Operand(0));
					if (this.Code() == 3)
					{
						this.Beq(label18);
					}
					else
					{
						this.Bne(label18);
					}
				}
				this.Ldloc(this._textposV);
				this.Ldc(1);
				this.Sub(this.IsRtl());
				this.Stloc(this._textposV);
				this.MarkLabel(label19);
				this.Ldloc(temp2V4);
				this.Ldloc(tempV9);
				this.Ble(this.AdvanceLabel());
				this.ReadyPushTrack();
				this.Ldloc(temp2V4);
				this.Ldloc(tempV9);
				this.Sub();
				this.Ldc(1);
				this.Sub();
				this.DoPush();
				this.ReadyPushTrack();
				this.Ldloc(this._textposV);
				this.Ldc(1);
				this.Sub(this.IsRtl());
				this.DoPush();
				this.Track();
				return;
			}
			return;
			IL_184F:
			this.PopTrack();
			this.Stloc(this._textposV);
			this.PopTrack();
			this.Stloc(this._tempV);
			this.Ldloc(this._tempV);
			this.Ldc(0);
			this.BleFar(this.AdvanceLabel());
			this.ReadyPushTrack();
			this.Ldloc(this._tempV);
			this.Ldc(1);
			this.Sub();
			this.DoPush();
			this.ReadyPushTrack();
			this.Ldloc(this._textposV);
			this.Ldc(1);
			this.Sub(this.IsRtl());
			this.DoPush();
			this.Trackagain();
			this.Advance();
			return;
			IL_18EF:
			LocalBuilder tempV10 = this._tempV;
			int num3 = this.Operand(1);
			if (num3 != 0)
			{
				if (!this.IsRtl())
				{
					this.Ldloc(this._textendV);
					this.Ldloc(this._textposV);
				}
				else
				{
					this.Ldloc(this._textposV);
					this.Ldloc(this._textbegV);
				}
				this.Sub();
				if (num3 != 2147483647)
				{
					Label label21 = this.DefineLabel();
					this.Dup();
					this.Ldc(num3);
					this.Blt(label21);
					this.Pop();
					this.Ldc(num3);
					this.MarkLabel(label21);
				}
				this.Dup();
				this.Stloc(tempV10);
				this.Ldc(0);
				this.Ble(this.AdvanceLabel());
				this.ReadyPushTrack();
				this.Ldloc(tempV10);
				this.Ldc(1);
				this.Sub();
				this.DoPush();
				this.PushTrack(this._textposV);
				this.Track();
				return;
			}
			return;
			IL_19D9:
			this.PopTrack();
			this.Stloc(this._textposV);
			this.PopTrack();
			this.Stloc(this._temp2V);
			if (!this.IsRtl())
			{
				this.Rightcharnext();
			}
			else
			{
				this.Leftcharnext();
			}
			if (this.IsCi())
			{
				this.CallToLower();
			}
			if (this.Code() == 8)
			{
				this.Ldstr(this._strings[this.Operand(0)]);
				this.Call(RegexCompiler.s_charInSetM);
				this.BrfalseFar(this._backtrack);
			}
			else
			{
				this.Ldc(this.Operand(0));
				if (this.Code() == 6)
				{
					this.BneFar(this._backtrack);
				}
				else
				{
					this.BeqFar(this._backtrack);
				}
			}
			this.Ldloc(this._temp2V);
			this.Ldc(0);
			this.BleFar(this.AdvanceLabel());
			this.ReadyPushTrack();
			this.Ldloc(this._temp2V);
			this.Ldc(1);
			this.Sub();
			this.DoPush();
			this.PushTrack(this._textposV);
			this.Trackagain();
			this.Advance();
			return;
			IL_1AE4:
			throw new NotImplementedException("Unimplemented state.");
		}

		// Token: 0x0400067E RID: 1662
		private static FieldInfo s_textbegF = RegexCompiler.RegexRunnerField("runtextbeg");

		// Token: 0x0400067F RID: 1663
		private static FieldInfo s_textendF = RegexCompiler.RegexRunnerField("runtextend");

		// Token: 0x04000680 RID: 1664
		private static FieldInfo s_textstartF = RegexCompiler.RegexRunnerField("runtextstart");

		// Token: 0x04000681 RID: 1665
		private static FieldInfo s_textposF = RegexCompiler.RegexRunnerField("runtextpos");

		// Token: 0x04000682 RID: 1666
		private static FieldInfo s_textF = RegexCompiler.RegexRunnerField("runtext");

		// Token: 0x04000683 RID: 1667
		private static FieldInfo s_trackposF = RegexCompiler.RegexRunnerField("runtrackpos");

		// Token: 0x04000684 RID: 1668
		private static FieldInfo s_trackF = RegexCompiler.RegexRunnerField("runtrack");

		// Token: 0x04000685 RID: 1669
		private static FieldInfo s_stackposF = RegexCompiler.RegexRunnerField("runstackpos");

		// Token: 0x04000686 RID: 1670
		private static FieldInfo s_stackF = RegexCompiler.RegexRunnerField("runstack");

		// Token: 0x04000687 RID: 1671
		private static FieldInfo s_trackcountF = RegexCompiler.RegexRunnerField("runtrackcount");

		// Token: 0x04000688 RID: 1672
		private static MethodInfo s_ensurestorageM = RegexCompiler.RegexRunnerMethod("EnsureStorage");

		// Token: 0x04000689 RID: 1673
		private static MethodInfo s_captureM = RegexCompiler.RegexRunnerMethod("Capture");

		// Token: 0x0400068A RID: 1674
		private static MethodInfo s_transferM = RegexCompiler.RegexRunnerMethod("TransferCapture");

		// Token: 0x0400068B RID: 1675
		private static MethodInfo s_uncaptureM = RegexCompiler.RegexRunnerMethod("Uncapture");

		// Token: 0x0400068C RID: 1676
		private static MethodInfo s_ismatchedM = RegexCompiler.RegexRunnerMethod("IsMatched");

		// Token: 0x0400068D RID: 1677
		private static MethodInfo s_matchlengthM = RegexCompiler.RegexRunnerMethod("MatchLength");

		// Token: 0x0400068E RID: 1678
		private static MethodInfo s_matchindexM = RegexCompiler.RegexRunnerMethod("MatchIndex");

		// Token: 0x0400068F RID: 1679
		private static MethodInfo s_isboundaryM = RegexCompiler.RegexRunnerMethod("IsBoundary");

		// Token: 0x04000690 RID: 1680
		private static MethodInfo s_isECMABoundaryM = RegexCompiler.RegexRunnerMethod("IsECMABoundary");

		// Token: 0x04000691 RID: 1681
		private static MethodInfo s_chartolowerM = typeof(char).GetMethod("ToLower", new Type[]
		{
			typeof(char),
			typeof(CultureInfo)
		});

		// Token: 0x04000692 RID: 1682
		private static MethodInfo s_getcharM = typeof(string).GetMethod("get_Chars", new Type[] { typeof(int) });

		// Token: 0x04000693 RID: 1683
		private static MethodInfo s_crawlposM = RegexCompiler.RegexRunnerMethod("Crawlpos");

		// Token: 0x04000694 RID: 1684
		private static MethodInfo s_charInSetM = RegexCompiler.RegexRunnerMethod("CharInClass");

		// Token: 0x04000695 RID: 1685
		private static MethodInfo s_getCurrentCulture = typeof(CultureInfo).GetMethod("get_CurrentCulture");

		// Token: 0x04000696 RID: 1686
		private static MethodInfo s_getInvariantCulture = typeof(CultureInfo).GetMethod("get_InvariantCulture");

		// Token: 0x04000697 RID: 1687
		private static MethodInfo s_checkTimeoutM = RegexCompiler.RegexRunnerMethod("CheckTimeout");

		// Token: 0x04000698 RID: 1688
		protected ILGenerator _ilg;

		// Token: 0x04000699 RID: 1689
		private LocalBuilder _textstartV;

		// Token: 0x0400069A RID: 1690
		private LocalBuilder _textbegV;

		// Token: 0x0400069B RID: 1691
		private LocalBuilder _textendV;

		// Token: 0x0400069C RID: 1692
		private LocalBuilder _textposV;

		// Token: 0x0400069D RID: 1693
		private LocalBuilder _textV;

		// Token: 0x0400069E RID: 1694
		private LocalBuilder _trackposV;

		// Token: 0x0400069F RID: 1695
		private LocalBuilder _trackV;

		// Token: 0x040006A0 RID: 1696
		private LocalBuilder _stackposV;

		// Token: 0x040006A1 RID: 1697
		private LocalBuilder _stackV;

		// Token: 0x040006A2 RID: 1698
		private LocalBuilder _tempV;

		// Token: 0x040006A3 RID: 1699
		private LocalBuilder _temp2V;

		// Token: 0x040006A4 RID: 1700
		private LocalBuilder _temp3V;

		// Token: 0x040006A5 RID: 1701
		protected RegexCode _code;

		// Token: 0x040006A6 RID: 1702
		protected int[] _codes;

		// Token: 0x040006A7 RID: 1703
		protected string[] _strings;

		// Token: 0x040006A8 RID: 1704
		protected RegexPrefix? _fcPrefix;

		// Token: 0x040006A9 RID: 1705
		protected RegexBoyerMoore _bmPrefix;

		// Token: 0x040006AA RID: 1706
		protected int _anchors;

		// Token: 0x040006AB RID: 1707
		private Label[] _labels;

		// Token: 0x040006AC RID: 1708
		private RegexCompiler.BacktrackNote[] _notes;

		// Token: 0x040006AD RID: 1709
		private int _notecount;

		// Token: 0x040006AE RID: 1710
		protected int _trackcount;

		// Token: 0x040006AF RID: 1711
		private Label _backtrack;

		// Token: 0x040006B0 RID: 1712
		private int _regexopcode;

		// Token: 0x040006B1 RID: 1713
		private int _codepos;

		// Token: 0x040006B2 RID: 1714
		private int _backpos;

		// Token: 0x040006B3 RID: 1715
		protected RegexOptions _options;

		// Token: 0x040006B4 RID: 1716
		private int[] _uniquenote;

		// Token: 0x040006B5 RID: 1717
		private int[] _goto;

		// Token: 0x02000187 RID: 391
		private sealed class BacktrackNote
		{
			// Token: 0x060008B4 RID: 2228 RVA: 0x000299A0 File Offset: 0x00027BA0
			public BacktrackNote(int flags, Label label, int codepos)
			{
				this._codepos = codepos;
				this._flags = flags;
				this._label = label;
			}

			// Token: 0x040006B6 RID: 1718
			internal int _codepos;

			// Token: 0x040006B7 RID: 1719
			internal int _flags;

			// Token: 0x040006B8 RID: 1720
			internal Label _label;
		}
	}
}

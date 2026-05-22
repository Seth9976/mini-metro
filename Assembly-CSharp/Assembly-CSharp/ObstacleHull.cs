using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000132 RID: 306
public class ObstacleHull
{
	// Token: 0x06000CF7 RID: 3319 RVA: 0x0004C96C File Offset: 0x0004AB6C
	public bool IsPointInObstacle(Vector2 point)
	{
		return this.node != null && this.node.IsPointInObstacle(point);
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x0004C984 File Offset: 0x0004AB84
	public bool DoesCross(LinkFootprint linkFootprint)
	{
		if (this.lines == null)
		{
			return false;
		}
		for (int i = 0; i < linkFootprint.LineCount; i++)
		{
			this.ResetLinesChecked();
			LineSegment line = linkFootprint.GetLine(i);
			if (this.node.DoesCross(line, this))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x0004C9CC File Offset: 0x0004ABCC
	public bool GetFirstCrossing(LineSegment line, out float position)
	{
		if (this.lines == null)
		{
			position = -1f;
			return false;
		}
		this.ResetLinesChecked();
		float firstCrossing = this.node.GetFirstCrossing(line, false, this);
		if (firstCrossing != -1f)
		{
			position = firstCrossing;
			return true;
		}
		position = -1f;
		return false;
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x0004CA14 File Offset: 0x0004AC14
	public bool GetFirstCrossing(LinkFootprint linkFootprint, bool reverse, out Vector2 position)
	{
		if (this.lines == null)
		{
			position = Vector2.zero;
			return false;
		}
		for (int i = 0; i < linkFootprint.LineCount; i++)
		{
			this.ResetLinesChecked();
			int num = ((!reverse) ? i : (linkFootprint.LineCount - 1 - i));
			LineSegment line = linkFootprint.GetLine(num);
			float firstCrossing = this.node.GetFirstCrossing(line, reverse, this);
			if (firstCrossing != -1f)
			{
				position = line.GetPosition(firstCrossing * line.Length);
				return true;
			}
		}
		position = Vector2.zero;
		return false;
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0004CAA4 File Offset: 0x0004ACA4
	public List<TrackPosition> GetCrossings(Track firstTrack, Track lastTrack)
	{
		if (firstTrack == null)
		{
			return null;
		}
		if (lastTrack == null)
		{
			return null;
		}
		if (this.lines == null)
		{
			return null;
		}
		List<TrackPosition> list = null;
		for (Track track = firstTrack; track != null; track = track.NextTrack)
		{
			this.ResetLinesChecked();
			List<float> crossings = this.node.GetCrossings(track.Line, this);
			if (crossings != null)
			{
				if (list == null)
				{
					list = new List<TrackPosition>();
				}
				for (int i = 0; i < crossings.Count; i++)
				{
					TrackPosition position = track.GetPosition(crossings[i] * track.Length);
					list.Add(position);
				}
			}
			if (track == lastTrack)
			{
				break;
			}
		}
		if (firstTrack.Start != null && firstTrack.Start.Station != null && firstTrack.Start.Station.IsInsideObstacle && ((firstTrack.Link != null && firstTrack.Link.Line.City.Definition.RequireTunnelsInsideObstacles) || lastTrack.End == null || lastTrack.End.Station == null || !lastTrack.End.Station.IsInsideObstacle))
		{
			if (list == null && firstTrack.Link != null && firstTrack.Link.Line.City.Definition.RequireTunnelsInsideObstacles)
			{
				list = new List<TrackPosition>();
			}
			if (list != null)
			{
				TrackPosition position2 = firstTrack.GetPosition(Mathf.Min(20f, firstTrack.Length / 3f));
				list.Insert(0, position2);
			}
		}
		if (lastTrack.End != null && lastTrack.End.Station != null && lastTrack.End.Station.IsInsideObstacle && ((lastTrack.Link != null && lastTrack.Link.Line.City.Definition.RequireTunnelsInsideObstacles) || firstTrack.Start == null || firstTrack.Start.Station == null || !firstTrack.Start.Station.IsInsideObstacle))
		{
			if (list == null && lastTrack.Link != null && lastTrack.Link.Line.City.Definition.RequireTunnelsInsideObstacles)
			{
				list = new List<TrackPosition>();
			}
			if (list != null)
			{
				TrackPosition position3 = lastTrack.GetPosition(Mathf.Max(lastTrack.Length - 20f, 2f * lastTrack.Length / 3f));
				list.Add(position3);
			}
		}
		return list;
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x0004CCE0 File Offset: 0x0004AEE0
	public bool DoesLineIntersect(LineSegment line, int hullLineIndex)
	{
		if (this.linesChecked == null)
		{
			return false;
		}
		if (this.linesChecked[hullLineIndex])
		{
			return false;
		}
		this.linesChecked[hullLineIndex] = true;
		Vector2 vector;
		return Geometry.TryLineSegmentIntersection(line, this.lines[hullLineIndex], out vector, false);
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x0004CD24 File Offset: 0x0004AF24
	public float GetLineIntersection(LineSegment line, int hullLineIndex)
	{
		if (this.linesChecked == null)
		{
			return -1f;
		}
		if (this.linesChecked[hullLineIndex])
		{
			return -1f;
		}
		this.linesChecked[hullLineIndex] = true;
		Vector2 vector;
		if (Geometry.TryLineSegmentIntersection(line, this.lines[hullLineIndex], out vector, false))
		{
			return line.GetParametricCoordinate(vector);
		}
		return -1f;
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0004CD80 File Offset: 0x0004AF80
	private void ResetLinesChecked()
	{
		if (this.linesChecked == null)
		{
			return;
		}
		for (int i = 0; i < this.linesChecked.Length; i++)
		{
			this.linesChecked[i] = false;
		}
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0004CDB4 File Offset: 0x0004AFB4
	public static ObstacleHull FromStream(BinaryReader reader)
	{
		ObstacleHull obstacleHull = new ObstacleHull();
		int num = reader.ReadInt32();
		if (num == 0)
		{
			return obstacleHull;
		}
		obstacleHull.lines = new LineSegment[num];
		obstacleHull.linesChecked = new bool[num];
		for (int i = 0; i < num; i++)
		{
			float num2 = reader.ReadSingle();
			float num3 = reader.ReadSingle();
			float num4 = reader.ReadSingle();
			float num5 = reader.ReadSingle();
			obstacleHull.lines[i] = new LineSegment(new Vector2(num2, num3), new Vector2(num4, num5));
		}
		obstacleHull.node = ObstacleHullNode.FromStream(reader);
		return obstacleHull;
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0004CE48 File Offset: 0x0004B048
	private static List<LineSegment> GetClockwiseSegments(JSON.Array array, bool returnCounterClockwise = false)
	{
		if (array == null)
		{
			return null;
		}
		float num = 0f;
		List<LineSegment> list = new List<LineSegment>();
		List<LineSegment> list2 = new List<LineSegment>();
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			JSON.Array array3 = array.GetArray((i + 1) % array.Count);
			if (array2 == null || array3 == null || array2.Count < 2 || array3.Count < 2)
			{
				global::Metro.Debug.Log("ObstacleHull.FromUGC: Obstacle path contains an invalid point array. Each entry in a \"points\" array must be an array with two floats, corresponding to the x and y coordinates.");
				return null;
			}
			if (!Mathf.Approximately(array2.GetFloat(0), array3.GetFloat(0)) || !Mathf.Approximately(array2.GetFloat(1), array3.GetFloat(1)))
			{
				num += (array3.GetFloat(0) - array2.GetFloat(0)) * (array3.GetFloat(1) + array2.GetFloat(1));
				Vector2 vector = new Vector2(array2.GetFloat(0), array2.GetFloat(1));
				Vector2 vector2 = new Vector2(array3.GetFloat(0), array3.GetFloat(1));
				LineSegment lineSegment = new LineSegment(vector, vector2);
				LineSegment lineSegment2 = new LineSegment(vector2, vector);
				list.Add(lineSegment);
				list2.Insert(0, lineSegment2);
			}
		}
		if (num != 0f && list.Count > 250)
		{
			global::Metro.Debug.Log("ObstacleHull.FromUGC: You're trying to load a gameplay obstacle with over 250 points.Obstacles with many points can cause significant slowdown when loading.Where possible, try and remove points, and use the \"cornerRadius\" option in the city's theme to create round corners.");
		}
		if ((num > 0f && !returnCounterClockwise) || (num < 0f && returnCounterClockwise))
		{
			return list;
		}
		if ((num < 0f && !returnCounterClockwise) || (num > 0f && returnCounterClockwise))
		{
			return list2;
		}
		return null;
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
	public static ObstacleHull FromUGC(JSON.Array jsonArray)
	{
		ObstacleHull obstacleHull = new ObstacleHull();
		List<LineSegment> list = new List<LineSegment>();
		List<Vector2> list2 = new List<Vector2>();
		new List<ObstacleHullNode>();
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		bool flag = true;
		for (int i = 0; i < jsonArray.Count; i++)
		{
			JSON.Dictionary dictionary = jsonArray.GetDictionary(i);
			if (!dictionary.GetBool("inverted") && !dictionary.GetBool("decoration"))
			{
				List<LineSegment> clockwiseSegments = ObstacleHull.GetClockwiseSegments(dictionary.GetArray("points"), false);
				if (clockwiseSegments == null)
				{
					global::Metro.Debug.Log("ObstacleHull.FromUGC: Failed to instantiate obstacle {0}.", new object[] { i });
				}
				else if (clockwiseSegments.Count < 3)
				{
					global::Metro.Debug.Log("ObstacleHull.FromUGC: Failed to instantiate obstacle {0}, fewer than three points.", new object[] { i });
				}
				else
				{
					List<List<LineSegment>> list3 = new List<List<LineSegment>>();
					for (int j = i + 1; j < jsonArray.Count; j++)
					{
						JSON.Dictionary dictionary2 = jsonArray.GetDictionary(j);
						if (dictionary2.GetBool("inverted") && !dictionary2.GetBool("decoration") && ((flag && !dictionary2.ContainsKey("parent")) || dictionary2.GetInt("parent", -1) == i))
						{
							List<LineSegment> clockwiseSegments2 = ObstacleHull.GetClockwiseSegments(dictionary2.GetArray("points"), true);
							if (clockwiseSegments2 != null)
							{
								list3.Add(clockwiseSegments2);
							}
							else
							{
								global::Metro.Debug.Log("ObstacleHull.FromUGC: Failed to instantiate obstacle {0} as island.", new object[] { j });
							}
						}
					}
					List<LineSegment> list4 = new List<LineSegment>();
					for (int k = 0; k < clockwiseSegments.Count; k++)
					{
						list4.Add(clockwiseSegments[k]);
					}
					for (int l = 0; l < list3.Count; l++)
					{
						for (int m = 0; m < list3[l].Count; m++)
						{
							list4.Add(list3[l][m]);
						}
					}
					list.AddRange(list4);
					bool flag2 = true;
					while (list3.Count > 0 && flag2)
					{
						flag2 = false;
						for (int n = list3.Count - 1; n >= 0; n--)
						{
							List<LineSegment> list5 = list3[n];
							for (int num5 = 0; num5 < list5.Count; num5++)
							{
								bool flag3 = false;
								for (int num6 = 0; num6 < clockwiseSegments.Count; num6++)
								{
									bool flag4 = true;
									LineSegment lineSegment = new LineSegment(list5[num5].Start, clockwiseSegments[num6].Start);
									for (int num7 = 1; num7 < clockwiseSegments.Count - 1; num7++)
									{
										LineSegment lineSegment2 = clockwiseSegments[(num6 + num7) % clockwiseSegments.Count];
										Vector2 vector = default(Vector2);
										if (Geometry.TryLineSegmentIntersection(lineSegment, lineSegment2, out vector, false))
										{
											flag4 = false;
											break;
										}
									}
									if (flag4)
									{
										for (int num8 = 1; num8 < list5.Count - 1; num8++)
										{
											LineSegment lineSegment3 = list5[(num5 + num8) % list5.Count];
											Vector2 vector2 = default(Vector2);
											if (Geometry.TryLineSegmentIntersection(lineSegment, lineSegment3, out vector2, false))
											{
												flag4 = false;
												break;
											}
										}
									}
									if (flag4)
									{
										for (int num9 = 1; num9 < list3.Count; num9++)
										{
											for (int num10 = 0; num10 < list3[(n + num9) % list3.Count].Count; num10++)
											{
												LineSegment lineSegment4 = list3[(n + num9) % list3.Count][num10];
												Vector2 vector3 = default(Vector2);
												if (Geometry.TryLineSegmentIntersection(lineSegment, lineSegment4, out vector3, false))
												{
													flag4 = false;
													break;
												}
											}
										}
									}
									if (flag4)
									{
										clockwiseSegments.Insert(num6, new LineSegment(clockwiseSegments[num6].Start, list5[num5].Start));
										for (int num11 = 0; num11 < list5.Count; num11++)
										{
											clockwiseSegments.Insert(num6 + 1 + num11, list5[(num5 + num11) % list5.Count]);
										}
										clockwiseSegments.Insert(num6 + 1 + list5.Count, new LineSegment(list5[num5].Start, clockwiseSegments[num6].Start));
										flag3 = true;
										break;
									}
								}
								if (flag3)
								{
									list3.RemoveAt(n);
									flag2 = true;
									break;
								}
							}
						}
					}
					if (list3.Count > 0)
					{
						global::UnityEngine.Debug.Log("ObstacleHull.FromUGC: Failed to merge all islands");
					}
					List<Vector2> list6 = new List<Vector2>();
					bool flag5 = true;
					while (clockwiseSegments.Count > 3 && flag5)
					{
						flag5 = false;
						for (int num12 = 0; num12 < clockwiseSegments.Count; num12++)
						{
							Vector2 vector4 = new Vector2(clockwiseSegments[num12].End.x - clockwiseSegments[num12].Start.x, clockwiseSegments[num12].End.y - clockwiseSegments[num12].Start.y);
							Vector2 vector5 = new Vector2(clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].End.x - clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].Start.x, clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].End.y - clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].Start.y);
							float num13 = Vector2.SignedAngle(vector4, vector5);
							LineSegment lineSegment5 = new LineSegment(clockwiseSegments[num12].Start, clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].End);
							bool flag6 = true;
							for (int num14 = 2; num14 < clockwiseSegments.Count - 1; num14++)
							{
								LineSegment lineSegment6 = clockwiseSegments[(num12 + num14) % clockwiseSegments.Count];
								Vector2 vector6 = default(Vector2);
								if (Geometry.TryLineSegmentIntersection(lineSegment5, lineSegment6, out vector6, false) && (!Mathf.Approximately(vector6.x, lineSegment5.Start.x) || !Mathf.Approximately(vector6.y, lineSegment5.Start.y)) && (!Mathf.Approximately(vector6.x, lineSegment5.End.x) || !Mathf.Approximately(vector6.y, lineSegment5.End.y)))
								{
									flag6 = false;
									break;
								}
							}
							if (num13 < 0f && flag6)
							{
								list6.Add(clockwiseSegments[num12].Start);
								list6.Add(clockwiseSegments[num12].End);
								list6.Add(clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].End);
								clockwiseSegments.Insert(num12, new LineSegment(clockwiseSegments[num12].Start, clockwiseSegments[(num12 + 1) % clockwiseSegments.Count].End));
								clockwiseSegments.RemoveAt((num12 + 1) % clockwiseSegments.Count);
								clockwiseSegments.RemoveAt((num12 + 1) % clockwiseSegments.Count);
								flag5 = true;
								break;
							}
						}
					}
					if (clockwiseSegments.Count > 3)
					{
						global::UnityEngine.Debug.Log("ObstacleHull.FromUGC: Failed to clip all ears.");
					}
					if (clockwiseSegments.Count < 3)
					{
						global::UnityEngine.Debug.Log("ObstacleHull.FromUGC: Tried to triangulate a hull with less than three points.");
					}
					else
					{
						list6.Add(clockwiseSegments[0].Start);
						list6.Add(clockwiseSegments[1].Start);
						list6.Add(clockwiseSegments[2].Start);
						for (int num15 = 0; num15 < list6.Count; num15++)
						{
							if (list6[num15].x < num)
							{
								num = list6[num15].x;
							}
							else if (list6[num15].x > num2)
							{
								num2 = list6[num15].x;
							}
							if (list6[num15].y < num3)
							{
								num3 = list6[num15].y;
							}
							else if (list6[num15].y > num4)
							{
								num4 = list6[num15].y;
							}
						}
						list2.AddRange(list6);
						flag = false;
					}
				}
			}
		}
		ObstacleHullNode obstacleHullNode = new ObstacleHullNode(new Rect(num, num3, num2 - num, num4 - num3));
		obstacleHullNode.Balance(list2, list.ToArray());
		obstacleHull.lines = list.ToArray();
		obstacleHull.linesChecked = new bool[list.Count];
		obstacleHull.node = obstacleHullNode;
		return obstacleHull;
	}

	// Token: 0x040006DC RID: 1756
	private LineSegment[] lines;

	// Token: 0x040006DD RID: 1757
	private bool[] linesChecked;

	// Token: 0x040006DE RID: 1758
	private ObstacleHullNode node;
}

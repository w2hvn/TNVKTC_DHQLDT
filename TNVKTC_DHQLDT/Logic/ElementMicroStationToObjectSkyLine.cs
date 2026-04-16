using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using Bentley.Interop.MicroStationDGN;
using CoordinateTransform;
using ElementBusiness;
using GifImage;
using NumberBusiness;
using Objects;
using StaticObjects;
using TerraExplorerX;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000008 RID: 8
	internal class ElementMicroStationToObjectSkyLine
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00016B1C File Offset: 0x00014D1C
		public ElementMicroStationToObjectSkyLine()
		{
			this.ArrDiemChuanMicro = null;
			this.ArrDiemChuanSkyLine = null;
			this.ArrLechToaDo = null;
			this.ArrPhienHieu = null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00016B90 File Offset: 0x00014D90
		private string GeometryPolygon(Point3d[] points, Color LineColor, Color FillColor, string FillImage, string Nhom, string ElementName)
		{
			string empty = string.Empty;
			string result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				double[] array = new double[points.Length * 3];
				int num = 0;
				for (int i = 0; i < points.Length; i++)
				{
					array[num] = points[i].X;
					num++;
					array[num] = points[i].Y;
					num++;
					array[num] = points[i].Z;
					num++;
				}
				ILinearRing exteriorRing = sgworld.Creator.GeometryCreator.CreateLinearRingGeometry(array);
				IGeometry pIGeometry = sgworld.Creator.GeometryCreator.CreatePolygonGeometry(exteriorRing, null);
				ITerrainPolygon65 terrainPolygon = sgworld.Creator.CreatePolygon(pIGeometry, LineColor.ToArgb(), FillColor.ToArgb(), AltitudeTypeCode.ATC_ON_TERRAIN, Nhom, ElementName);
				if (FillImage != null && FillImage.Trim() != "")
				{
					terrainPolygon.LineStyle.Color.SetAlpha(0.0);
					terrainPolygon.FillStyle.Texture.FileName = FillImage;
					terrainPolygon.FillStyle.Texture.RotateAngle = 180.0;
					terrainPolygon.FillStyle.Texture.ScaleX = 1.0;
					terrainPolygon.FillStyle.Texture.ScaleY = 1.0;
					terrainPolygon.Position.AltitudeType = AltitudeTypeCode.ATC_ON_TERRAIN;
				}
				result = terrainPolygon.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00016D60 File Offset: 0x00014F60
		private string GeometryPolygon_DiemChuan(Point3d[] points, Color LineColor, Color FillColor, string FillImage, string Nhom, string ElementName, string ElementInfo)
		{
			string empty = string.Empty;
			string result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				double[] array = new double[points.Length * 3];
				int num = 0;
				for (int i = 0; i < points.Length; i++)
				{
					array[num] = points[i].X;
					num++;
					array[num] = points[i].Y;
					num++;
					array[num] = points[i].Z;
					num++;
				}
				ILinearRing exteriorRing = sgworld.Creator.GeometryCreator.CreateLinearRingGeometry(array);
				IGeometry pIGeometry = sgworld.Creator.GeometryCreator.CreatePolygonGeometry(exteriorRing, null);
				ITerrainPolygon65 terrainPolygon = sgworld.Creator.CreatePolygon(pIGeometry, LineColor.ToArgb(), FillColor.ToArgb(), AltitudeTypeCode.ATC_ON_TERRAIN, Nhom, ElementName);
				if (FillImage != null && FillImage.Trim() != "")
				{
					terrainPolygon.LineStyle.Color.SetAlpha(0.0);
					terrainPolygon.FillStyle.Texture.FileName = FillImage;
					terrainPolygon.FillStyle.Texture.RotateAngle = 180.0;
					terrainPolygon.FillStyle.Texture.ScaleX = 1.0;
					terrainPolygon.FillStyle.Texture.ScaleY = 1.0;
					terrainPolygon.Position.AltitudeType = AltitudeTypeCode.ATC_ON_TERRAIN;
				}
				terrainPolygon.set_ClientData("DiemChuan", ElementInfo);
				result = terrainPolygon.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00008BE4 File Offset: 0x00006DE4
		private bool KiemTraNhom(string TenNhom, ref string IdNhom)
		{
			bool result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				char[] separator = new char[]
				{
					'\\'
				};
				string[] array = TenNhom.Split(separator);
				string nextItem = sgworld.ProjectTree.GetNextItem(string.Empty, ItemCode.ROOT);
				IdNhom = "";
				sgworld.ProjectTree.SelectItem(nextItem, 0, 0);
				string text = sgworld.ProjectTree.FindItem(TenNhom);
				string text2 = "";
				for (int i = 0; i < array.Length; i++)
				{
					if (i == 0)
					{
						text2 = array[i];
					}
					else
					{
						text2 = text2 + "\\" + array[i];
					}
					text = sgworld.ProjectTree.FindItem(text2);
					if (text == null || text.Trim() == "" || text.Trim() == "0")
					{
						return false;
					}
					IdNhom = text;
				}
				if (text == null || text.Trim() == "" || text.Trim() == "0")
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00016F40 File Offset: 0x00015140
		private int XacDinhDichTa(Element elem)
		{
			int result;
			try
			{
				result = 3;
			}
			catch
			{
				result = 3;
			}
			return result;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00016F6C File Offset: 0x0001516C
		private int XacDinhDiemCao_ChuThich(Element elem)
		{
			int result;
			try
			{
				CheckData checkData = new CheckData();
				if (elem.Type == MsdElementType.Text)
				{
					if (checkData.CheckNumberDouble(elem.AsTextElement().Text))
					{
						result = 1;
					}
					else
					{
						result = 2;
					}
				}
				else
				{
					result = 3;
				}
			}
			catch
			{
				result = 3;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00016FD4 File Offset: 0x000151D4
		private string XacDinhNhom(Element elem)
		{
			string result;
			try
			{
				string text = "Khac";
				CheckData checkData = new CheckData();
				if (elem.Type == MsdElementType.Text)
				{
					if (checkData.CheckNumberDouble(elem.AsTextElement().Text))
					{
						result = "DiemCao";
					}
					else
					{
						result = "DiaDanh_ChuThich";
					}
				}
				else
				{
					result = text;
				}
			}
			catch
			{
				result = "Khac";
			}
			return result;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00017050 File Offset: 0x00015250
		private string LayTenDoiTuong(Element elem)
		{
			string result;
			try
			{
				string text = "";
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00017088 File Offset: 0x00015288
		private string LayTenDoiTuong(string cellname)
		{
			string result;
			try
			{
				result = this.LayTenCell(cellname);
			}
			catch
			{
				result = "Khong co ten";
			}
			return result;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000170C0 File Offset: 0x000152C0
		private bool TaoNhom(string TenNhom, string ThuocNhom, ref string IdNhom)
		{
			bool result;
			try
			{
				string text = "";
				string text2 = "";
				SGWorld65 sgworld = new SGWorld65Class();
				char[] separator = new char[]
				{
					'\\'
				};
				string[] array = TenNhom.Split(separator);
				string text3 = "";
				string text4 = "";
				bool flag = true;
				for (int i = 0; i < array.Length; i++)
				{
					if (i == 0)
					{
						text3 = array[0];
					}
					else
					{
						text3 = text3 + "\\" + array[i];
					}
					if (!flag)
					{
						text2 = sgworld.ProjectTree.CreateGroup(array[i], text4);
						text4 = text2;
					}
					else if (text3.Trim() != "" && !this.KiemTraNhom(text3, ref text))
					{
						flag = false;
						if (text4 == "" && text != "")
						{
							text4 = text;
						}
						text2 = sgworld.ProjectTree.CreateGroup(array[i], text4);
						text4 = text2;
					}
					else
					{
						text2 = IdNhom;
						text4 = text2;
					}
				}
				IdNhom = text2;
				if (text2 == null || text2.Trim() == "" || text2.Trim() == "0")
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00017254 File Offset: 0x00015454
		private void SelectObjectInArea(SGWorld65 sgworld, ref ArrayList Objs, string parent, string nodeid)
		{
			try
			{
				string nextItem = sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.NEXT);
				if (nextItem != null && nextItem != "")
				{
					try
					{
						ITerraExplorerObject65 @object = sgworld.Creator.GetObject(nextItem);
						if (@object != null)
						{
							Objs.Add(@object);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.SelectObjectInArea(sgworld, ref Objs, parent, nextItem);
				}
				string nextItem2 = sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.CHILD);
				if (nextItem2 != null && nextItem2 != "")
				{
					try
					{
						ITerraExplorerObject65 @object = sgworld.Creator.GetObject(nextItem2);
						if (@object != null)
						{
							Objs.Add(@object);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.SelectObjectInArea(sgworld, ref Objs, nodeid, nextItem2);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00017358 File Offset: 0x00015558
		private void LayDoiTuongLaDiemChuan(SGWorld65 sgworld, ref ArrayList Objs, string parent, string nodeid, ref ArrayList ElemMicro)
		{
			try
			{
				string nextItem = sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.NEXT);
				if (nextItem != null && nextItem != "")
				{
					try
					{
						ITerraExplorerObject65 @object = sgworld.Creator.GetObject(nextItem);
						if (@object != null)
						{
							if (@object.get_ClientData("DiemChuan").Trim() != "")
							{
								ElementMicro elementMicro = new ElementMicro();
								elementMicro.XMLToObject(@object.get_ClientData("DiemChuan"));
								Objs.Add(@object);
								ElemMicro.Add(elementMicro);
							}
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.LayDoiTuongLaDiemChuan(sgworld, ref Objs, parent, nextItem, ref ElemMicro);
				}
				string nextItem2 = sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.CHILD);
				if (nextItem2 != null && nextItem2 != "")
				{
					try
					{
						ITerraExplorerObject65 @object = sgworld.Creator.GetObject(nextItem2);
						if (@object != null && @object.get_ClientData("DiemChuan").Trim() != "")
						{
							ElementMicro elementMicro = new ElementMicro();
							elementMicro.XMLToObject(@object.get_ClientData("DiemChuan"));
							Objs.Add(@object);
							ElemMicro.Add(elementMicro);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.LayDoiTuongLaDiemChuan(sgworld, ref Objs, nodeid, nextItem2, ref ElemMicro);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00017520 File Offset: 0x00015720
		private bool ScanTree()
		{
			bool result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				this.ArrDiemChuanSkyLine = new ArrayList();
				this.ArrDiemChuanMicro = new ArrayList();
				this.LayDoiTuongLaDiemChuan(sgworld, ref arrayList, "", "", ref this.ArrDiemChuanMicro);
				if (arrayList == null || arrayList.Count <= 0)
				{
					MessageBox.Show("Chưa có đối tượng điểm chuẩn", "thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					result = false;
				}
				else
				{
					for (int i = 0; i < arrayList.Count; i++)
					{
						ITerraExplorerObject65 terraExplorerObject = arrayList[i] as ITerraExplorerObject65;
						if (terraExplorerObject != null)
						{
							ITerrainPolygon65 terrainPolygon = terraExplorerObject as ITerrainPolygon65;
							IPolygon polygon = terrainPolygon.Geometry as IPolygon;
							foreach (object obj in polygon.Rings)
							{
								ILinearRing linearRing = (ILinearRing)obj;
								ArrayList arrayList3 = new ArrayList();
								foreach (object obj2 in linearRing.Points)
								{
									IPoint point = (IPoint)obj2;
									arrayList3.Add(new Point3d
									{
										X = point.X,
										Y = point.Y,
										Z = point.Z
									});
								}
								BoundObject boundObject = new BoundObject();
								if (this.ArrDiemChuanSkyLine == null)
								{
									this.ArrDiemChuanSkyLine = new ArrayList();
								}
								this.ArrDiemChuanSkyLine.Add(new ObjectSkyLine(sgworld.ProjectTree.GetItemName(terraExplorerObject.ID), boundObject.BoundObjectFromArrayPoint(arrayList3)));
							}
						}
					}
					if (this.ArrDiemChuanMicro == null || this.ArrDiemChuanSkyLine == null || this.ArrDiemChuanSkyLine.Count != this.ArrDiemChuanMicro.Count)
					{
						MessageBox.Show("Điểm chuẩn giữa hai hệ quy chiếu không trung khớp, hãy xem lại", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						result = false;
					}
					else
					{
						this.ArrLechToaDo = new ArrayList();
						double num2;
						double num = num2 = 0.0;
						for (int i = 0; i < this.ArrDiemChuanMicro.Count; i++)
						{
							for (int j = 0; j < this.ArrDiemChuanSkyLine.Count; j++)
							{
								if (((ElementMicro)this.ArrDiemChuanMicro[i]).Id.ToString() == ((ObjectSkyLine)this.ArrDiemChuanSkyLine[j]).Name.Trim())
								{
									double centerX = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.GetCenterX();
									double centerY = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.GetCenterY();
									double centerX2 = ((ObjectSkyLine)this.ArrDiemChuanSkyLine[j]).bound.GetCenterX();
									double centerY2 = ((ObjectSkyLine)this.ArrDiemChuanSkyLine[j]).bound.GetCenterY();
									this.ArrLechToaDo.Add(new LechToaDo(((ElementMicro)this.ArrDiemChuanMicro[i]).Id, ((ElementMicro)this.ArrDiemChuanMicro[i]).boundelement, centerX - centerX2, centerY - centerY2));
									num2 += centerX - centerX2;
									num += centerY - centerY2;
									break;
								}
							}
						}
						num2 /= (double)this.ArrDiemChuanMicro.Count;
						num /= (double)this.ArrDiemChuanMicro.Count;
						if (this.ArrLechToaDo == null || this.ArrLechToaDo.Count != this.ArrDiemChuanMicro.Count)
						{
							MessageBox.Show("Không tính được độ lệch của các điểm chuẩn, hãy xem lại", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							result = false;
						}
						else
						{
							ArrayList arrayList4 = new ArrayList();
							for (int i = 0; i < this.ArrLechToaDo.Count; i++)
							{
								((LechToaDo)this.ArrLechToaDo[i]).CenterX = ((LechToaDo)this.ArrLechToaDo[i]).bound.GetCenterX();
								((LechToaDo)this.ArrLechToaDo[i]).CenterY = ((LechToaDo)this.ArrLechToaDo[i]).bound.GetCenterY();
							}
							for (int i = 0; i < this.ArrLechToaDo.Count; i++)
							{
								for (int j = i; j < this.ArrLechToaDo.Count; j++)
								{
									if (((LechToaDo)this.ArrLechToaDo[i]).CenterX > ((LechToaDo)this.ArrLechToaDo[j]).CenterX)
									{
										double centerX3 = ((LechToaDo)this.ArrLechToaDo[i]).CenterX;
										double deltax = ((LechToaDo)this.ArrLechToaDo[i]).deltax;
										((LechToaDo)this.ArrLechToaDo[i]).CenterX = ((LechToaDo)this.ArrLechToaDo[j]).CenterX;
										((LechToaDo)this.ArrLechToaDo[i]).deltax = ((LechToaDo)this.ArrLechToaDo[j]).deltax;
										((LechToaDo)this.ArrLechToaDo[j]).CenterX = centerX3;
										((LechToaDo)this.ArrLechToaDo[j]).deltax = deltax;
									}
								}
							}
							for (int i = 0; i < this.ArrLechToaDo.Count; i++)
							{
								for (int j = i; j < this.ArrLechToaDo.Count; j++)
								{
									if (((LechToaDo)this.ArrLechToaDo[i]).CenterY < ((LechToaDo)this.ArrLechToaDo[j]).CenterY)
									{
										double centerY3 = ((LechToaDo)this.ArrLechToaDo[i]).CenterY;
										double deltay = ((LechToaDo)this.ArrLechToaDo[i]).deltay;
										((LechToaDo)this.ArrLechToaDo[i]).CenterY = ((LechToaDo)this.ArrLechToaDo[j]).CenterY;
										((LechToaDo)this.ArrLechToaDo[i]).deltay = ((LechToaDo)this.ArrLechToaDo[j]).deltay;
										((LechToaDo)this.ArrLechToaDo[j]).CenterY = centerY3;
										((LechToaDo)this.ArrLechToaDo[j]).deltay = deltay;
									}
								}
							}
							SaveFileDialog saveFileDialog = new SaveFileDialog();
							saveFileDialog.ShowDialog();
							if (saveFileDialog.FileName == null || saveFileDialog.FileName.Trim() == "")
							{
								MessageBox.Show("Chưa chọn file để lưu, hãy xem lại", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								result = false;
							}
							else
							{
								StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
								string text = "<LechToaDo>";
								text = text + "<KinhTuyenTruc>" + this.kinhtuyen.ToString() + "</KinhTuyenTruc>";
								text = text + "<Zone>" + this.zone.ToString() + "</Zone>";
								text = text + "<TrungBinhLechX>" + num2.ToString() + "</TrungBinhLechX>";
								text = text + "<TrungBinhLechY>" + num.ToString() + "</TrungBinhLechY>";
								for (int i = 0; i < this.ArrLechToaDo.Count; i++)
								{
									text += "<DiemLech>";
									text = string.Concat(new object[]
									{
										text,
										"<DiemTrungTamX>",
										((LechToaDo)this.ArrLechToaDo[i]).CenterX,
										"</DiemTrungTamX>"
									});
									text = string.Concat(new object[]
									{
										text,
										"<DiemTrungTamY>",
										((LechToaDo)this.ArrLechToaDo[i]).CenterY,
										"</DiemTrungTamY>"
									});
									text = string.Concat(new object[]
									{
										text,
										"<DoLechX>",
										((LechToaDo)this.ArrLechToaDo[i]).deltax,
										"</DoLechX>"
									});
									text = string.Concat(new object[]
									{
										text,
										"<DoLechY>",
										((LechToaDo)this.ArrLechToaDo[i]).deltay,
										"</DoLechY>"
									});
									text += "</DiemLech>";
								}
								text += "</LechToaDo>";
								streamWriter.Write(text);
								streamWriter.Close();
								streamWriter.Dispose();
								result = true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Unexpected error: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00017F60 File Offset: 0x00016160
		private string BuildTreeRecursive(string current, int indent, ref ArrayList IdObj, ref ArrayList NameObj)
		{
			SGWorld65 sgworld = new SGWorld65Class();
			string str = new string('-', indent * 3);
			string text = string.Empty;
			while (!string.IsNullOrEmpty(current))
			{
				string itemName = sgworld.ProjectTree.GetItemName(current);
				IdObj.Add(current);
				NameObj.Add(itemName);
				text = text + str + itemName + Environment.NewLine;
				if (sgworld.ProjectTree.IsGroup(current))
				{
					string nextItem = sgworld.ProjectTree.GetNextItem(current, ItemCode.CHILD);
					text += this.BuildTreeRecursive(nextItem, indent + 1, ref IdObj, ref NameObj);
				}
				current = sgworld.ProjectTree.GetNextItem(current, ItemCode.NEXT);
			}
			return text;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0001801C File Offset: 0x0001621C
		public void QuetDiemChuan()
		{
			try
			{
				ArrayList arrayList = new ArrayList();
				FrmKinhTuyenTruc frmKinhTuyenTruc = new FrmKinhTuyenTruc();
				frmKinhTuyenTruc.ShowDialog();
				if (frmKinhTuyenTruc.isCancel)
				{
					MessageBox.Show("Không quét được các điểm chuẩn", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					this.kinhtuyen = frmKinhTuyenTruc.kinhtuyentruc;
					this.zone = frmKinhTuyenTruc.Zone;
					ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
					ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					int num = 1;
					ElementEnumerator elementEnumerator2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					while (elementEnumerator2.MoveNext())
					{
						Color color = default(Color);
						if (elementEnumerator2.Current.Type == MsdElementType.Arc || elementEnumerator2.Current.Type == MsdElementType.BsplineBoundary || elementEnumerator2.Current.Type == MsdElementType.BsplineCurve || elementEnumerator2.Current.Type == MsdElementType.BsplineSurface || elementEnumerator2.Current.Type == MsdElementType.CellHeader || elementEnumerator2.Current.Type == MsdElementType.ComplexShape || elementEnumerator2.Current.Type == MsdElementType.ComplexString || elementEnumerator2.Current.Type == MsdElementType.Cone || elementEnumerator2.Current.Type == MsdElementType.Conic || elementEnumerator2.Current.Type == MsdElementType.Curve || elementEnumerator2.Current.Type == MsdElementType.Ellipse || elementEnumerator2.Current.Type == MsdElementType.GroupData || elementEnumerator2.Current.Type == MsdElementType.Line || elementEnumerator2.Current.Type == MsdElementType.LineString || elementEnumerator2.Current.Type == MsdElementType.MultiLine || elementEnumerator2.Current.Type == MsdElementType.PointString || elementEnumerator2.Current.Type == MsdElementType.Shape || elementEnumerator2.Current.Type == MsdElementType.SharedCell || elementEnumerator2.Current.Type == MsdElementType.Surface || elementEnumerator2.Current.Type == MsdElementType.Table || elementEnumerator2.Current.Type == MsdElementType.Text || elementEnumerator2.Current.Type == MsdElementType.TextNode)
						{
							this.LayMauDoiTuong(elementEnumerator2.Current, ref color);
							if (color.ToArgb() != 0)
							{
								arrayList.Add(new IdAndColorElement(elementEnumerator2.Current.ID, color));
							}
							num++;
						}
					}
					FrmWait frmWait = new FrmWait();
					frmWait.Text = "Xin hãy đợi, chương trình đang chuyển đổi dữ liệu....";
					frmWait.Init(num);
					frmWait.Show();
					num = 1;
					DateTime now = DateTime.Now;
					this.ArrDiemChuanMicro = new ArrayList();
					while (elementEnumerator.MoveNext())
					{
						if (elementEnumerator.Current.IsCellElement() && elementEnumerator.Current.AsCellElement().Name == "DiemChuan")
						{
							BoundObject boundObject = new BoundObject();
							BoundEllement boundEllement = new BoundEllement();
							boundObject = boundEllement.GetBoundElement(elementEnumerator.Current);
							if (boundObject != null)
							{
								CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
								Point3d[] array = new Point3d[4];
								array[0].X = boundObject.Left;
								array[0].Y = boundObject.Top;
								array[0].Z = 0.0;
								array[1].X = boundObject.Right;
								array[1].Y = boundObject.Top;
								array[1].Z = 0.0;
								array[2].X = boundObject.Right;
								array[2].Y = boundObject.Buttom;
								array[2].Z = 0.0;
								array[3].X = boundObject.Left;
								array[3].Y = boundObject.Buttom;
								array[3].Z = 0.0;
								Point3d[] array2 = new Point3d[4];
								coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, frmKinhTuyenTruc.kinhtuyentruc, frmKinhTuyenTruc.Zone);
								BoundObject boundobject = new BoundObject(array2[0].X, array2[0].Y, array2[2].X, array2[2].Y);
								if (this.ArrDiemChuanMicro == null)
								{
									this.ArrDiemChuanMicro = new ArrayList();
								}
								ElementToImage elementToImage = new ElementToImage();
								Color color2 = default(Color);
								if (elementToImage.ExportElementToImage(elementEnumerator.Current, "c:\\Temp\\", elementEnumerator.Current.ID.ToString()))
								{
									this.ArrDiemChuanMicro.Add(new ElementMicro(elementEnumerator.Current.ID, boundObject, boundobject));
								}
							}
						}
						frmWait.SetValue(num);
						num++;
					}
					if (this.ArrDiemChuanMicro != null && this.ArrDiemChuanMicro.Count > 0)
					{
						for (int i = 0; i < this.ArrDiemChuanMicro.Count; i++)
						{
							Point3d[] array = new Point3d[4];
							array[0].X = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Left;
							array[0].Y = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Top;
							array[0].Z = 0.0;
							array[1].X = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Right;
							array[1].Y = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Top;
							array[1].Z = 0.0;
							array[2].X = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Right;
							array[2].Y = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Buttom;
							array[2].Z = 0.0;
							array[3].X = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Left;
							array[3].Y = ((ElementMicro)this.ArrDiemChuanMicro[i]).boundobject.Buttom;
							array[3].Z = 0.0;
							string nhom = "";
							if (!this.KiemTraNhom("DiemChuan", ref nhom))
							{
								this.TaoNhom("DiemChuan", "", ref nhom);
							}
							this.GeometryPolygon_DiemChuan(array, Color.FromArgb(255, 255, 255), Color.FromArgb(0, 0, 0), "c:\\Temp\\" + ((ElementMicro)this.ArrDiemChuanMicro[i]).Id.ToString() + ".png", nhom, ((ElementMicro)this.ArrDiemChuanMicro[i]).Id.ToString(), ((ElementMicro)this.ArrDiemChuanMicro[i]).ExportToXLM());
						}
					}
					frmWait.ExitProg();
					MessageBox.Show("Đã chuyển đổi xong các điểm chuẩn");
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00018830 File Offset: 0x00016A30
		public void MoFileDoLech(ToolStripMenuItem mnu_QuetDiemChuan, ToolStripMenuItem mnu_TinhDoLech)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Title = "Mở file xác định độ lệch của bản đồ";
				openFileDialog.Filter = "Zone file  (*.zone)|*.zone|All files (*.*)|*.*";
				openFileDialog.ShowDialog();
				if (openFileDialog.FileName != null && !(openFileDialog.FileName.Trim() == ""))
				{
					FileStream fileStream = File.OpenRead(openFileDialog.FileName);
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(fileStream);
					XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
					ArrayList arrayList = new ArrayList();
					foreach (object obj in childNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						string name = xmlNode.Name;
						if (name != null)
						{
							if (!(name == "KinhTuyenTruc"))
							{
								if (!(name == "Zone"))
								{
									if (!(name == "TrungBinhLechX"))
									{
										if (!(name == "TrungBinhLechY"))
										{
											if (name == "DiemLech")
											{
												arrayList.Add(xmlNode.InnerXml.Replace("\r\n", ""));
											}
										}
										else
										{
											this.LechTrungBinhY = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
										}
									}
									else
									{
										this.LechTrungBinhX = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
									}
								}
								else
								{
									this.zone = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
								}
							}
							else
							{
								this.kinhtuyen = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
							}
						}
					}
					fileStream.Close();
					if (arrayList != null && arrayList.Count > 0)
					{
						this.ArrLechToaDo = new ArrayList();
						for (int i = 0; i < arrayList.Count; i++)
						{
							XmlDocument xmlDocument2 = new XmlDocument();
							xmlDocument2.LoadXml("<MangDoLech>" + arrayList[i].ToString() + "</MangDoLech>");
							XmlNodeList childNodes2 = xmlDocument2.DocumentElement.ChildNodes;
							double deltay;
							double deltax;
							double centerx;
							double centery = centerx = (deltax = (deltay = 0.0));
							foreach (object obj2 in childNodes2)
							{
								XmlNode xmlNode2 = (XmlNode)obj2;
								string name = xmlNode2.Name;
								if (name != null)
								{
									if (!(name == "DiemTrungTamX"))
									{
										if (!(name == "DiemTrungTamY"))
										{
											if (!(name == "DoLechX"))
											{
												if (name == "DoLechY")
												{
													deltay = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
												}
											}
											else
											{
												deltax = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
											}
										}
										else
										{
											centery = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
										}
									}
									else
									{
										centerx = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
									}
								}
							}
							this.ArrLechToaDo.Add(new LechToaDo(centerx, centery, deltax, deltay));
						}
						if (this.ArrLechToaDo != null && this.ArrLechToaDo.Count > 0 && this.kinhtuyen > 0.0 && this.zone > 0)
						{
							mnu_QuetDiemChuan.Enabled = false;
							mnu_TinhDoLech.Enabled = false;
						}
						else
						{
							MessageBox.Show("Đây không phải là file chứa thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
			}
			catch
			{
				MessageBox.Show("Đây không phải là file chứa thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00018CC0 File Offset: 0x00016EC0
		public void MoFileDoLech(string filename)
		{
			try
			{
				FileStream fileStream = File.OpenRead(filename);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileStream);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string name = xmlNode.Name;
					if (name != null)
					{
						if (!(name == "KinhTuyenTruc"))
						{
							if (!(name == "Zone"))
							{
								if (!(name == "TrungBinhLechX"))
								{
									if (!(name == "TrungBinhLechY"))
									{
										if (name == "DiemLech")
										{
											arrayList.Add(xmlNode.InnerXml.Replace("\r\n", ""));
										}
									}
									else
									{
										this.LechTrungBinhY = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
									}
								}
								else
								{
									this.LechTrungBinhX = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
								}
							}
							else
							{
								this.zone = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
							}
						}
						else
						{
							this.kinhtuyen = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						}
					}
				}
				fileStream.Close();
				if (arrayList != null && arrayList.Count > 0)
				{
					this.ArrLechToaDo = new ArrayList();
					for (int i = 0; i < arrayList.Count; i++)
					{
						XmlDocument xmlDocument2 = new XmlDocument();
						xmlDocument2.LoadXml("<MangDoLech>" + arrayList[i].ToString() + "</MangDoLech>");
						XmlNodeList childNodes2 = xmlDocument2.DocumentElement.ChildNodes;
						double deltay;
						double deltax;
						double centerx;
						double centery = centerx = (deltax = (deltay = 0.0));
						foreach (object obj2 in childNodes2)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							string name = xmlNode2.Name;
							if (name != null)
							{
								if (!(name == "DiemTrungTamX"))
								{
									if (!(name == "DiemTrungTamY"))
									{
										if (!(name == "DoLechX"))
										{
											if (name == "DoLechY")
											{
												deltay = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
											}
										}
										else
										{
											deltax = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
										}
									}
									else
									{
										centery = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
									}
								}
								else
								{
									centerx = ConvertNumber.ConvertToDouble(xmlNode2.InnerText.Replace("\r\n", ""));
								}
							}
						}
						this.ArrLechToaDo.Add(new LechToaDo(centerx, centery, deltax, deltay));
					}
					if (this.ArrLechToaDo == null || this.ArrLechToaDo.Count <= 0 || this.kinhtuyen <= 0.0 || this.zone <= 0)
					{
						MessageBox.Show("Đây không phải là file chứa thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch
			{
				MessageBox.Show("Đây không phải là file chứa thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000190E0 File Offset: 0x000172E0
		private bool LayDoiTuongDemMau(Element DoiTuongChinh, BoundObject bound, Point3d Origin, string CellName, ref Color color, ref ArrayList IdDoiTuongDemMau)
		{
			bool result;
			try
			{
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				elementScanCriteria.ExcludeAllTypes();
				elementScanCriteria.ExcludeAllTypes();
				elementScanCriteria.IncludeType(MsdElementType.CellHeader);
				Range3d range3d = default(Range3d);
				range3d.Low.X = bound.Left - 10.0;
				range3d.Low.Y = bound.Buttom - 10.0;
				range3d.High.X = bound.Right + 10.0;
				range3d.High.Y = bound.Top + 10.0;
				elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
				if (elementEnumerator == null)
				{
					result = false;
				}
				else
				{
					bool flag = false;
					BoundEllement boundEllement = new BoundEllement();
					IdDoiTuongDemMau = new ArrayList();
					Color color2 = Color.FromArgb(0, 0, 0, 0);
					this.LayMauDoiTuong(DoiTuongChinh, ref color2);
					while (elementEnumerator.MoveNext())
					{
						Element elem = elementEnumerator.Current;
						BoundObject boundElement = boundEllement.GetBoundElement(elem);
						Color color3 = Color.FromArgb(0, 0, 0, 0);
						this.LayMauDoiTuong(elementEnumerator.Current, ref color3);
						if (DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(bound, boundElement, 50.0))
						{
							color = color3;
							flag = true;
							IdDoiTuongDemMau.Add(elementEnumerator.Current.ID);
						}
					}
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000192BC File Offset: 0x000174BC
		private bool LayMauDoiTuong(Element elem, ref Color Mau)
		{
			bool result;
			try
			{
				try
				{
					string text = "c:\\Temp\\Color_" + DateTime.Now.Ticks.ToString() + ".EMF";
					if (!Directory.Exists("c:\\Temp\\"))
					{
						Directory.CreateDirectory("c:\\Temp\\");
					}
					elem.DrawToFile(text, 10, 10, false);
					Image image = Image.FromFile(text);
					Bitmap bitmap = new Bitmap(image);
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < bitmap.Width; i++)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							Color pixel = bitmap.GetPixel(i, j);
							if (pixel.ToArgb() != 0 && pixel.ToArgb() != Color.FromArgb(255, 255, 255).ToArgb())
							{
								bool flag = false;
								for (int k = 0; k < arrayList.Count; k++)
								{
									if (pixel.ToArgb() == ((Color)arrayList[k]).ToArgb())
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									arrayList.Add(pixel);
								}
							}
						}
					}
					image.Dispose();
					bitmap.Dispose();
					File.Delete(text);
					if (arrayList != null && arrayList.Count > 0)
					{
						Mau = (Color)arrayList[0];
						return true;
					}
					return false;
				}
				catch
				{
					int color = elem.Color;
					ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
					int colorAtIndex = colorTable.GetColorAtIndex(color);
					byte[] bytes = BitConverter.GetBytes(colorAtIndex);
					if (!BitConverter.IsLittleEndian)
					{
						Array.Reverse(bytes);
					}
					byte red = bytes[0];
					byte green = bytes[1];
					byte blue = bytes[2];
					Mau = Color.FromArgb((int)red, (int)green, (int)blue);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007668 File Offset: 0x00005868
		private bool LayMauDoiTuong(ArrayList elements, long IdElem, ref Color Mau)
		{
			bool result;
			try
			{
				if (elements == null || IdElem < 0L || elements.Count <= 0)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < elements.Count; i++)
					{
						if (IdElem == ((IdAndColorElement)elements[i]).Id)
						{
							Mau = ((IdAndColorElement)elements[i]).color;
							return true;
						}
					}
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0001951C File Offset: 0x0001771C
		private bool LayMauDoiTuong(Element elem, ref ArrayList Mau)
		{
			bool result;
			try
			{
				Mau = new ArrayList();
				try
				{
					string text = "c:\\Temp\\Color_" + DateTime.Now.Ticks.ToString() + ".EMF";
					if (!Directory.Exists("c:\\Temp\\"))
					{
						Directory.CreateDirectory("c:\\Temp\\");
					}
					elem.DrawToFile(text, 10, 10, false);
					Image image = Image.FromFile(text);
					Bitmap bitmap = new Bitmap(image);
					for (int i = 0; i < bitmap.Width; i++)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							Color pixel = bitmap.GetPixel(i, j);
							if (pixel.ToArgb() != 0 && pixel.ToArgb() != Color.FromArgb(255, 255, 255).ToArgb())
							{
								bool flag = false;
								for (int k = 0; k < Mau.Count; k++)
								{
									if (pixel.ToArgb() == ((Color)Mau[k]).ToArgb())
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									Mau.Add(pixel);
								}
							}
						}
					}
					image.Dispose();
					bitmap.Dispose();
					File.Delete(text);
					return true;
				}
				catch
				{
					int color = elem.Color;
					ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
					int colorAtIndex = colorTable.GetColorAtIndex(color);
					byte[] bytes = BitConverter.GetBytes(colorAtIndex);
					if (!BitConverter.IsLittleEndian)
					{
						Array.Reverse(bytes);
					}
					byte red = bytes[0];
					byte green = bytes[1];
					byte blue = bytes[2];
					Mau = new ArrayList();
					Mau.Add(Color.FromArgb((int)red, (int)green, (int)blue));
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0001975C File Offset: 0x0001795C
		private bool LayMauChinh(Element elem, ref Color mauchinh)
		{
			bool result;
			try
			{
				result = this.LayMauDoiTuong(elem, ref mauchinh);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00019790 File Offset: 0x00017990
		private bool LayPhienHieuDonVi(BoundObject bound, ref string PhienHieu, ref long IdPhienHieu)
		{
			bool result;
			try
			{
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				elementScanCriteria.ExcludeAllTypes();
				elementScanCriteria.IncludeType(MsdElementType.Text);
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
				if (elementEnumerator == null)
				{
					result = false;
				}
				else
				{
					bool flag = false;
					while (elementEnumerator.MoveNext())
					{
						if (elementEnumerator.Current.IsTextElement())
						{
							BoundObject boundObject = new BoundObject();
							BoundEllement boundEllement = new BoundEllement();
							boundObject = boundEllement.GetBoundElement(elementEnumerator.Current);
							if (boundObject.Left >= bound.Left && boundObject.Left <= bound.Right && boundObject.Right >= bound.Left && boundObject.Right <= bound.Right && boundObject.Top <= bound.Top && boundObject.Top >= bound.Buttom && boundObject.Buttom <= bound.Top && boundObject.Buttom >= bound.Buttom && elementEnumerator.Current.AsTextElement().Text.Length <= 3)
							{
								PhienHieu = elementEnumerator.Current.AsTextElement().Text;
								this.ArrPhienHieu.Add(elementEnumerator.Current.ID);
								IdPhienHieu = elementEnumerator.Current.ID;
								flag = true;
								break;
							}
						}
					}
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000118F8 File Offset: 0x0000FAF8
		private bool LayPhienHieuDonVi(Element elem, ref string PhienHieu, ref long IdPhienHieu)
		{
			bool result;
			try
			{
				BoundObject boundObject = new BoundObject();
				BoundEllement boundEllement = new BoundEllement();
				boundObject = boundEllement.GetBoundElement(elem);
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				CheckData checkData = new CheckData();
				Range3d range3d = default(Range3d);
				range3d.Low.X = boundObject.Left;
				range3d.Low.Y = boundObject.Buttom;
				range3d.High.X = boundObject.Right;
				range3d.High.Y = boundObject.Top;
				elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
				if (elementEnumerator == null)
				{
					result = false;
				}
				else
				{
					bool flag = false;
					while (elementEnumerator.MoveNext())
					{
						if (elementEnumerator.Current.IsTextElement())
						{
							if (checkData.CheckNumber(elementEnumerator.Current.AsTextElement().Text) || elementEnumerator.Current.AsTextElement().Text.Length <= 3)
							{
								PhienHieu = elementEnumerator.Current.AsTextElement().Text;
								IdPhienHieu = elementEnumerator.Current.ID;
								flag = true;
								break;
							}
						}
					}
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00019924 File Offset: 0x00017B24
		private string CreateObjectSkyLine(Element ee, BoundObject bound, string ThuMucChuaFileAnh, int DemMau, ref string IdSkyLine, ref ArrayList IdDemMau)
		{
			string result;
			try
			{
				string text = "";
				try
				{
					if (ee.IsCellElement() && (ee.AsCellElement().Name.Contains("_b") || ee.AsCellElement().Name.Contains("_B")))
					{
						return "";
					}
				}
				catch (Exception ex) { Console.WriteLine(ex.Message); }
				if (ee.Type != MsdElementType.RasterFrame)
				{
					try
					{
						if (ee.LineStyle != null && ee.LineStyle.Name.Trim() == "HangRaoDayThepGaiBungNhung")
						{
							ee.LineWeight = 15;
							ee.Redraw(MsdDrawingMode.Normal);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
					Point3d[] array = new Point3d[4];
					array[0].X = bound.Left;
					array[0].Y = bound.Top;
					array[0].Z = 0.0;
					array[1].X = bound.Right;
					array[1].Y = bound.Top;
					array[1].Z = 0.0;
					array[2].X = bound.Right;
					array[2].Y = bound.Buttom;
					array[2].Z = 0.0;
					array[3].X = bound.Left;
					array[3].Y = bound.Buttom;
					array[3].Z = 0.0;
					Point3d[] array2 = new Point3d[4];
					coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, this.kinhtuyen, this.zone);
					BoundObject boundObject = new BoundObject(array2[0].X, array2[0].Y, array2[2].X, array2[2].Y);
					ElementToImage elementToImage = new ElementToImage();
					Color color = default(Color);
					string str = "\\";
					long id = ee.ID;
					string text2 = ThuMucChuaFileAnh + str + id.ToString() + ".png";
					text2 = text2.Replace("\\\\", "\\");
					CellElement cellElement = null;
					ArrayList arrayList = this.LayDoiTuongDemMau(ee);
					if (DemMau >= 1 && arrayList != null && arrayList.Count > 0)
					{
						IdDemMau = new ArrayList();
						BoundObject boundObject2 = bound;
						Element[] array3 = new Element[arrayList.Count + 1];
						for (int i = 0; i < arrayList.Count; i++)
						{
							IdDemMau.Add(((Element)arrayList[i]).ID);
							BoundObject boundObject3 = new BoundObject();
							BoundEllement boundEllement = new BoundEllement();
							boundObject3 = boundEllement.GetBoundElement((Element)arrayList[i]);
							boundObject2 = new BoundObject(boundObject2.GetCenter().X, boundObject2.GetCenter().Y, boundObject3.GetCenter().X, boundObject3.GetCenter().Y);
							Element[] array4 = array3;
							int num = i;
							ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							id = ((Element)arrayList[i]).ID;
							array4[num] = activeModelReference.GetElementByID(ref id);
						}
						Point3d center = boundObject2.GetCenter();
						Element[] array5 = array3;
						int count = arrayList.Count;
						ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						id = ee.ID;
						array5[count] = activeModelReference2.GetElementByID(ref id);
						cellElement =  StaticObjects.DefineObject.MicroApp.CreateCellElement1("", ref array3, ref center, true);
					}
					if (cellElement != null)
					{
						ElementToImage elementToImage2 = elementToImage;
						Element ee2 = cellElement;
						id = ee.ID;
						if (elementToImage2.ExportElementToImage(ee2, ThuMucChuaFileAnh, id.ToString()))
						{
							for (int j = 0; j < array2.Length; j++)
							{
								Point3d[] array6 = array2;
								int num2 = j;
								array6[num2].X = array6[num2].X - this.LechTrungBinhX;
								Point3d[] array7 = array2;
								int num3 = j;
								array7[num3].Y = array7[num3].Y - this.LechTrungBinhY;
							}
							string tenNhom = this.LayNhomDoiTuong(ee);
							string text3 = this.LayTenDoiTuong(ee);
							string text4 = "";
							if (!this.KiemTraNhom(tenNhom, ref text4))
							{
								this.TaoNhom(tenNhom, "", ref text4);
							}
							Point3d[] points = array2;
							Color lineColor = Color.FromArgb(255, 255, 255);
							Color fillColor = Color.FromArgb(0, 0, 0);
							string fillImage = text2;
							string nhom = text4;
							id = ee.ID;
							text = this.GeometryPolygon(points, lineColor, fillColor, fillImage, nhom, id.ToString());
							IdSkyLine = text;
						}
					}
					else
					{
						ElementToImage elementToImage3 = elementToImage;
						id = ee.ID;
						if (elementToImage3.ExportElementToImage(ee, ThuMucChuaFileAnh, id.ToString()))
						{
							for (int j = 0; j < array2.Length; j++)
							{
								Point3d[] array8 = array2;
								int num4 = j;
								array8[num4].X = array8[num4].X - this.LechTrungBinhX;
								Point3d[] array9 = array2;
								int num5 = j;
								array9[num5].Y = array9[num5].Y - this.LechTrungBinhY;
							}
							string tenNhom = this.LayNhomDoiTuong(ee);
							string text3 = this.LayTenDoiTuong(ee);
							string text4 = "";
							if (!this.KiemTraNhom(tenNhom, ref text4))
							{
								this.TaoNhom(tenNhom, "", ref text4);
							}
							Point3d[] points2 = array2;
							Color lineColor2 = Color.FromArgb(255, 255, 255);
							Color fillColor2 = Color.FromArgb(0, 0, 0);
							string fillImage2 = text2;
							string nhom2 = text4;
							id = ee.ID;
							text = this.GeometryPolygon(points2, lineColor2, fillColor2, fillImage2, nhom2, id.ToString());
							IdSkyLine = text;
						}
					}
				}
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00019F3C File Offset: 0x0001813C
		private bool TaoSCH_MotCell(Element elem, BoundObject bound, ref string IdSkyLine, ref ArrayList IdDemMau, ref long IdPhienHieu)
		{
			bool result;
			try
			{
				string elementName = this.LayTenCell(elem);
				if (!elem.AsCellElement().Name.Contains("_b") && !elem.AsCellElement().Name.Contains("_B"))
				{
					Color mauDemMoi = default(Color);
					Color mauchinh = default(Color);
					if (this.LayDoiTuongDemMau(elem, bound, elem.AsCellElement().Origin, elem.AsCellElement().Name, ref mauDemMoi, ref IdDemMau))
					{
						string tenNhom = this.LayNhomDoiTuong(elem);
						Point3d position = this.GetPosition(bound, elem.AsCellElement().Origin);
						string phienhieu = "";
						this.LayPhienHieuDonVi(bound, ref phienhieu, ref IdPhienHieu);
						this.LayMauChinh(elem, ref mauchinh);
						string nhom = "";
						if (!this.KiemTraNhom(tenNhom, ref nhom))
						{
							this.TaoNhom(tenNhom, "", ref nhom);
						}
						IdSkyLine = this.CreateLabel(position, elem.AsCellElement().Origin, elem.ID, bound, elem.AsCellElement().Name, phienhieu,  StaticObjects.DefineObject.DirectoryInstall, mauchinh, mauDemMoi, nhom, elementName);
					}
					else
					{
						IdPhienHieu = 0L;
						IdDemMau = null;
						string tenNhom = this.LayNhomDoiTuong(elem);
						IdSkyLine = this.CreateObjectSkyLine(elem, bound, this.ThuMucChuaFileAnh, 0, ref IdSkyLine, ref IdDemMau);
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0001A0BC File Offset: 0x000182BC
		private bool TaoSCH_NhieuCell(Element elem, BoundObject bound, Color MauChinh, Color MauDem, string PhienHieu, string CellName, ref string IdSkyLine)
		{
			bool result;
			try
			{
				if (this.ThuMucChuaFileAnh.Trim() == "")
				{
					this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\SkyLineIcon\\";
					this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
				}
				if (!Directory.Exists(this.ThuMucChuaFileAnh))
				{
					Directory.CreateDirectory(this.ThuMucChuaFileAnh);
				}
				string nhom = this.LayNhomDoiTuong(MauChinh, MauDem);
				string text = this.LayTenCell(elem);
				if (PhienHieu != null && PhienHieu.Trim() != "")
				{
					text = text + "(" + PhienHieu + ")";
				}
				if (!elem.IsCellElement())
				{
					result = false;
				}
				else
				{
					Point3d position = this.GetPosition(bound, elem.AsCellElement().Origin);
					IdSkyLine = this.CreateLabel(position, elem.AsCellElement().Origin, elem.ID, bound, CellName, PhienHieu,  StaticObjects.DefineObject.DirectoryInstall, MauChinh, MauDem, nhom, text);
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0001A200 File Offset: 0x00018400
		private string LayTenCell(Element elem, ref string ThuocNhom)
		{
			string result;
			try
			{
				string text = "";
				result = text;
			}
			catch
			{
				result = "Nhom cac doi tuong";
			}
			return result;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0001A238 File Offset: 0x00018438
		private string LayTenCell(Element elem)
		{
			string result;
			try
			{
				result = "";
			}
			catch
			{
				result = "Nhom cac doi tuong";
			}
			return result;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0001A274 File Offset: 0x00018474
		private string LayTenCell(string CellName)
		{
			string result;
			try
			{
				string text = "";
				result = text;
			}
			catch
			{
				result = "Nhom cac doi tuong";
			}
			return result;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0001A2AC File Offset: 0x000184AC
		private bool KiemTraCell3D(Element elem, ref bool MotCell, ref Color MauChinh, ref Color MauDem, ref string PhienHieu, ref string CellName)
		{
			bool result;
			try
			{
				if (!elem.IsCellElement())
				{
					result = false;
				}
				else if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(elem.AsCellElement().Name))
				{
					MauDem = default(Color);
					MotCell = true;
					PhienHieu = "";
					result = true;
				}
				else
				{
					ElementEnumerator subElements = elem.AsCellElement().GetSubElements();
					int num = 0;
					while (subElements.MoveNext())
					{
						num++;
					}
					if (num > 3)
					{
						MauDem = default(Color);
						MotCell = false;
						PhienHieu = "";
						result = false;
					}
					else
					{
						ElementEnumerator subElements2 = elem.AsCellElement().GetSubElements();
						bool flag2;
						bool flag = flag2 = false;
						MauChinh = default(Color);
						MauDem = default(Color);
						MotCell = false;
						PhienHieu = "";
						CellName = "";
						while (subElements2.MoveNext())
						{
							Element element = subElements2.Current;
							MsdElementType type = element.Type;
							if (type != MsdElementType.CellHeader)
							{
								if (type == MsdElementType.Text)
								{
									PhienHieu = subElements2.Current.AsTextElement().Text;
								}
							}
							else if (subElements2.Current.AsCellElement().Name.Contains("_c") || subElements2.Current.AsCellElement().Name.Contains("_C"))
							{
								if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(subElements2.Current.AsCellElement().Name))
								{
									flag2 = true;
									this.LayMauDoiTuong(subElements2.Current, ref MauChinh);
									CellName = subElements2.Current.AsCellElement().Name;
								}
							}
							else if (subElements2.Current.AsCellElement().Name.Contains("_b") || subElements2.Current.AsCellElement().Name.Contains("_B"))
							{
								if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(subElements2.Current.AsCellElement().Name))
								{
									flag = true;
									MauDem = default(Color);
									this.LayMauDoiTuong(subElements2.Current, ref MauDem);
								}
							}
						}
						if (flag2 && flag)
						{
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0001A530 File Offset: 0x00018730
		private ArrayList GetColorIndex(Color color, int _tolerance)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList result;
			try
			{
				int num = Math.Max((int)color.R - _tolerance, 0);
				int num2 = Math.Min((int)color.R + _tolerance, 255);
				int num3 = Math.Max((int)color.G - _tolerance, 0);
				int num4 = Math.Min((int)color.G + _tolerance, 255);
				int num5 = Math.Max((int)color.B - _tolerance, 0);
				int num6 = Math.Min((int)color.B + _tolerance, 255);
				ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
				for (int i = 0; i < 255; i++)
				{
					int colorAtIndex = colorTable.GetColorAtIndex(i);
					byte[] bytes = BitConverter.GetBytes(colorAtIndex);
					if (!BitConverter.IsLittleEndian)
					{
						Array.Reverse(bytes);
					}
					byte b = bytes[0];
					byte b2 = bytes[1];
					byte b3 = bytes[2];
					if ((int)b >= num && (int)b <= num2 && (int)b2 >= num3 && (int)b2 <= num4 && (int)b3 >= num5 && (int)b3 <= num6)
					{
						arrayList.Add(i);
					}
				}
				result = arrayList;
			}
			catch
			{
				result = arrayList;
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0001A68C File Offset: 0x0001888C
		private string LayNhomDoiTuong(Element masterelem, Element slaverelement)
		{
			string result;
			try
			{
				CheckData checkData = new CheckData();
				if (masterelem.Type == MsdElementType.Text || masterelem.Type == MsdElementType.TextNode)
				{
					try
					{
						string text;
						if (checkData.CheckNumberDouble(masterelem.AsTextElement().Text))
						{
							text = "Diem cao";
						}
						else
						{
							text = "Dia danh - Chu thich";
						}
						return text;
					}
					catch
					{
						return "Dia danh - Chu thich";
					}
				}
				if (masterelem == null)
				{
					result = "Khac";
				}
				else
				{
					ElementToImage elementToImage = new ElementToImage();
					ArrayList arrayList = new ArrayList();
					this.LayMauDoiTuong(masterelem, ref arrayList);
					ArrayList arrayList2 = new ArrayList();
					this.LayMauDoiTuong(slaverelement, ref arrayList2);
					if (arrayList.Count > 1 || arrayList2.Count > 1)
					{
						result = "Khac";
					}
					else if (arrayList == null || arrayList.Count <= 0)
					{
						result = "";
					}
					else
					{
						string text;
						if (((Color)arrayList[0]).R <= 50 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B <= 50)
						{
							text = "Ta";
						}
						else if (((Color)arrayList[0]).R >= 200 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B <= 50)
						{
							text = "Ta";
						}
						else if (((Color)arrayList[0]).R <= 50 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B >= 200)
						{
							text = "Dich";
						}
						else
						{
							text = "Khac";
						}
						text = text + "\\" + masterelem.Type.ToString();
						result = text;
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0001A92C File Offset: 0x00018B2C
		private string LayNhomDoiTuong(Element masterelem)
		{
			string result;
			try
			{
				CheckData checkData = new CheckData();
				if (masterelem.Type == MsdElementType.Text || masterelem.Type == MsdElementType.TextNode)
				{
					try
					{
						string text;
						if (checkData.CheckNumberDouble(masterelem.AsTextElement().Text))
						{
							text = "Diem cao";
						}
						else
						{
							text = "Dia danh - Chu thich";
						}
						return text;
					}
					catch
					{
						return "Dia danh - Chu thich";
					}
				}
				if (masterelem == null)
				{
					result = "Khac";
				}
				else
				{
					ElementToImage elementToImage = new ElementToImage();
					ArrayList arrayList = new ArrayList();
					this.LayMauDoiTuong(masterelem, ref arrayList);
					if (arrayList.Count > 1)
					{
						result = "Khac";
					}
					else if (arrayList == null || arrayList.Count <= 0)
					{
						result = "";
					}
					else
					{
						string text;
						if (((Color)arrayList[0]).R <= 50 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B <= 50)
						{
							text = "Ta";
						}
						else if (((Color)arrayList[0]).R >= 200 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B <= 50)
						{
							text = "Ta";
						}
						else if (((Color)arrayList[0]).R <= 50 && ((Color)arrayList[0]).G <= 50 && ((Color)arrayList[0]).B >= 200)
						{
							text = "Dich";
						}
						else
						{
							text = "Khac";
						}
						text = text + "\\" + masterelem.Type.ToString();
						result = text;
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0001ABAC File Offset: 0x00018DAC
		private bool DaiMauDichTa(Element elem)
		{
			bool result;
			try
			{
				Color color = Color.FromArgb(0, 0, 0, 0);
				this.LayMauDoiTuong(elem, ref color);
				if (color.R >= 200 && color.G <= 50 && color.B <= 50)
				{
					result = true;
				}
				else if (color.R <= 50 && color.G <= 50 && color.B >= 200)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00010EC0 File Offset: 0x0000F0C0
		private bool LaMauDichTa(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R >= 200 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					result = true;
				}
				else if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B >= 200)
				{
					result = true;
				}
				else if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00010F7C File Offset: 0x0000F17C
		private bool LaMauTa(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					result = true;
				}
				else if (mastercolor.R >= 200 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00011008 File Offset: 0x0000F208
		private bool LaMauDich(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B >= 200)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0001AC50 File Offset: 0x00018E50
		private string LayNhomDoiTuong(Color mastercolor, Color slavercolor)
		{
			string result;
			try
			{
				ElementToImage elementToImage = new ElementToImage();
				string text;
				if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					text = "Ta";
				}
				else if (mastercolor.R >= 200 && mastercolor.G <= 50 && mastercolor.B <= 50)
				{
					text = "Ta";
				}
				else if (mastercolor.R <= 50 && mastercolor.G <= 50 && mastercolor.B >= 200)
				{
					text = "Dich";
				}
				else
				{
					text = "Khac";
				}
				text += "\\CellHeader";
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0001AD3C File Offset: 0x00018F3C
		private bool QuetDoiTuongDich(FrmWait dlgwait)
		{
			bool result;
			try
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = 0;
				ArrayList colorIndex = this.GetColorIndex(Color.FromArgb(0, 0, 255), 20);
				ElementToImage elementToImage = new ElementToImage();
				if (this.ThuMucChuaFileAnh.Trim() == "")
				{
					this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\SkyLineIcon\\";
					this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
				}
				if (!Directory.Exists(this.ThuMucChuaFileAnh))
				{
					Directory.CreateDirectory(this.ThuMucChuaFileAnh);
				}
				if (colorIndex != null && colorIndex.Count > 0)
				{
					for (int i = 0; i < colorIndex.Count; i++)
					{
						ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
						elementScanCriteria.IncludeColor(Convert.ToInt32(colorIndex[i]));
						ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
						while (elementEnumerator.MoveNext())
						{
							num++;
							dlgwait.SetValue(num);
							BoundObject boundObject = new BoundObject();
							BoundEllement boundEllement = new BoundEllement();
							boundObject = boundEllement.GetBoundElement(elementEnumerator.Current);
							if (boundObject != null)
							{
								bool flag = false;
								for (int j = arrayList.Count - 1; j >= 0; j--)
								{
									if (elementEnumerator.Current.ID == Convert.ToInt64(arrayList[j]))
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									bool flag2 = false;
									string phienHieu = "";
									string cellName = "";
									Color mauChinh = default(Color);
									Color mauDem = default(Color);
									if (elementEnumerator.Current.IsCellElement() && this.KiemTraCell3D(elementEnumerator.Current, ref flag2, ref mauChinh, ref mauDem, ref phienHieu, ref cellName))
									{
										if (flag2)
										{
											string text = "";
											ArrayList arrayList3 = new ArrayList();
											long num2 = 0L;
											if (this.TaoSCH_MotCell(elementEnumerator.Current, boundObject, ref text, ref arrayList3, ref num2))
											{
												if (text != null && text.Trim() != "")
												{
													if (arrayList3 != null && arrayList3.Count > 0)
													{
														arrayList.Add(elementEnumerator.Current.ID);
														for (int k = 0; k < arrayList3.Count; k++)
														{
															arrayList.Add(arrayList3[k]);
														}
														if (num2 != 0L)
														{
															arrayList.Add(num2);
														}
														DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
														doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
														for (int k = 0; k < arrayList3.Count; k++)
														{
															doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(arrayList3[k]);
														}
														if (num2 != 0L)
														{
															doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
														}
													}
													else
													{
														arrayList.Add(elementEnumerator.Current.ID);
														if (num2 != 0L)
														{
															arrayList.Add(num2);
														}
														DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
														doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
														if (num2 != 0L)
														{
															doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
														}
													}
												}
											}
										}
										else
										{
											string text = "";
											long num2 = 0L;
											if (this.TaoSCH_NhieuCell(elementEnumerator.Current, boundObject, mauChinh, mauDem, phienHieu, cellName, ref text))
											{
												if (text != null && text.Trim() != "")
												{
													arrayList.Add(elementEnumerator.Current.ID);
													if (num2 != 0L)
													{
														arrayList.Add(num2);
													}
													DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
													if (num2 != 0L)
													{
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
													}
												}
											}
										}
									}
									else
									{
										string text = "";
										ArrayList arrayList3 = new ArrayList();
										this.CreateObjectSkyLine(elementEnumerator.Current, boundObject, this.ThuMucChuaFileAnh, 1, ref text, ref arrayList3);
										if (text != null && text.Trim() != "")
										{
											if (arrayList3 != null && arrayList3.Count > 0)
											{
												arrayList.Add(elementEnumerator.Current.ID);
												for (int k = 0; k < arrayList3.Count; k++)
												{
													arrayList.Add(arrayList3[k]);
												}
												DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
												for (int k = 0; k < arrayList3.Count; k++)
												{
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(Convert.ToInt64(arrayList3[k]));
												}
											}
											else
											{
												arrayList.Add(elementEnumerator.Current.ID);
												DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
											}
										}
									}
								}
							}
						}
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0001B414 File Offset: 0x00019614
		private bool QuetToanBoDoiTuong(FrmWait dlgwait)
		{
			bool result;
			try
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = 0;
				ArrayList colorIndex = this.GetColorIndex(Color.FromArgb(0, 0, 255), 20);
				ElementToImage elementToImage = new ElementToImage();
				if (this.ThuMucChuaFileAnh.Trim() == "")
				{
					this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\SkyLineIcon\\";
					this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
				}
				if (!Directory.Exists(this.ThuMucChuaFileAnh))
				{
					Directory.CreateDirectory(this.ThuMucChuaFileAnh);
				}
				if (colorIndex != null && colorIndex.Count > 0)
				{
					ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					while (elementEnumerator.MoveNext())
					{
						num++;
						dlgwait.SetValue(num);
						BoundObject boundObject = new BoundObject();
						BoundEllement boundEllement = new BoundEllement();
						boundObject = boundEllement.GetBoundElement(elementEnumerator.Current);
						if (boundObject != null)
						{
							bool flag = false;
							for (int i = arrayList.Count - 1; i >= 0; i--)
							{
								if (elementEnumerator.Current.ID == Convert.ToInt64(arrayList[i]))
								{
									arrayList.RemoveAt(i);
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								bool flag2 = false;
								string phienHieu = "";
								string cellName = "";
								Color mauChinh = default(Color);
								Color mauDem = default(Color);
								if (elementEnumerator.Current.IsCellElement() && this.KiemTraCell3D(elementEnumerator.Current, ref flag2, ref mauChinh, ref mauDem, ref phienHieu, ref cellName))
								{
									if (flag2)
									{
										string text = "";
										ArrayList arrayList3 = new ArrayList();
										long num2 = 0L;
										if (this.TaoSCH_MotCell(elementEnumerator.Current, boundObject, ref text, ref arrayList3, ref num2))
										{
											if (text != null && text.Trim() != "")
											{
												if (arrayList3 != null && arrayList3.Count > 0)
												{
													for (int j = 0; j < arrayList3.Count; j++)
													{
														arrayList.Add(arrayList3[j]);
													}
													if (num2 != 0L)
													{
														arrayList.Add(num2);
													}
													DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
													for (int j = 0; j < arrayList3.Count; j++)
													{
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(arrayList3[j]);
													}
													if (num2 != 0L)
													{
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
													}
												}
												else
												{
													if (num2 != 0L)
													{
														arrayList.Add(num2);
													}
													DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
													if (num2 != 0L)
													{
														doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
													}
												}
											}
										}
									}
									else
									{
										string text = "";
										long num2 = 0L;
										if (this.TaoSCH_NhieuCell(elementEnumerator.Current, boundObject, mauChinh, mauDem, phienHieu, cellName, ref text))
										{
											if (text != null && text.Trim() != "")
											{
												if (num2 != 0L)
												{
													arrayList.Add(num2);
												}
												DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
												if (num2 != 0L)
												{
													doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(num2);
												}
											}
										}
									}
								}
								else
								{
									string text = "";
									ArrayList arrayList3 = new ArrayList();
									this.CreateObjectSkyLine(elementEnumerator.Current, boundObject, this.ThuMucChuaFileAnh, 1, ref text, ref arrayList3);
									if (text != null && text.Trim() != "")
									{
										if (arrayList3 != null && arrayList3.Count > 0)
										{
											for (int j = 0; j < arrayList3.Count; j++)
											{
												arrayList.Add(arrayList3[j]);
											}
											DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
											doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
											doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
											doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
											for (int j = 0; j < arrayList3.Count; j++)
											{
												doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(Convert.ToInt64(arrayList3[j]));
											}
										}
										else
										{
											DoiTuongSkyLineGanVoiDoiTuongMicro doiTuongSkyLineGanVoiDoiTuongMicro = new DoiTuongSkyLineGanVoiDoiTuongMicro();
											doiTuongSkyLineGanVoiDoiTuongMicro.IdSkyLine = text;
											doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation = new ArrayList();
											doiTuongSkyLineGanVoiDoiTuongMicro.IdMicroStation.Add(elementEnumerator.Current.ID);
										}
									}
								}
							}
						}
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006740 File Offset: 0x00004940
		private bool LaDoiTuong3D(Element elem)
		{
			bool result;
			try
			{
				if (elem.Type == MsdElementType.CellHeader)
				{
					if (elem.AsCellElement().Name != "")
					{
						if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(elem.AsCellElement().Name))
						{
							result = true;
						}
						else
						{
							result = false;
						}
					}
					else
					{
						ElementEnumerator subElements = elem.AsCellElement().GetSubElements();
						int num = 0;
						while (subElements.MoveNext())
						{
							num++;
						}
						if (num > 3)
						{
							result = false;
						}
						else
						{
							ElementEnumerator subElements2 = elem.AsCellElement().GetSubElements();
							bool flag2;
							bool flag = flag2 = false;
							while (subElements2.MoveNext())
							{
								Element element = subElements2.Current;
								MsdElementType type = element.Type;
								if (type != MsdElementType.CellHeader)
								{
									if (type != MsdElementType.Text)
									{
									}
								}
								else if (subElements2.Current.AsCellElement().Name.Contains("_c") || subElements2.Current.AsCellElement().Name.Contains("_C"))
								{
									if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(subElements2.Current.AsCellElement().Name))
									{
										flag2 = true;
									}
								}
								else if (subElements2.Current.AsCellElement().Name.Contains("_b") || subElements2.Current.AsCellElement().Name.Contains("_B"))
								{
									if ( StaticObjects.DefineObject.cBangLenh.LaCell3D(subElements2.Current.AsCellElement().Name))
									{
										flag = true;
									}
								}
							}
							if (flag2 && flag)
							{
								result = true;
							}
							else
							{
								result = false;
							}
						}
					}
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0001BA3C File Offset: 0x00019C3C
		private bool LayThongTinTrongDoiTuong3D(Element elem, ref string TenCell, ref string PhienHieu, ref Color MauDem)
		{
			bool result;
			try
			{
				if (elem.Type == MsdElementType.CellHeader)
				{
					ElementEnumerator subElements = elem.AsCellElement().GetSubElements();
					int num = 0;
					while (subElements.MoveNext())
					{
						num++;
					}
					if (num > 3)
					{
						result = false;
					}
					else
					{
						ElementEnumerator subElements2 = elem.AsCellElement().GetSubElements();
						while (subElements2.MoveNext())
						{
							Element element = subElements2.Current;
							MsdElementType type = element.Type;
							if (type != MsdElementType.CellHeader)
							{
								if (type == MsdElementType.Text)
								{
									PhienHieu = subElements2.Current.AsTextElement().Text;
								}
							}
							else if (subElements2.Current.AsCellElement().Name.Contains("_c") || subElements2.Current.AsCellElement().Name.Contains("_c"))
							{
								TenCell = subElements2.Current.AsCellElement().Name;
							}
							else if (subElements2.Current.AsCellElement().Name.Contains("_b") || subElements2.Current.AsCellElement().Name.Contains("_B"))
							{
								this.LayMauDoiTuong(subElements2.Current, ref MauDem);
							}
						}
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00007EB0 File Offset: 0x000060B0
		public BoundObject LayVungBaoCuaNhieuDoiTuong(BoundObject boundmaster, ArrayList slaverelem)
		{
			BoundObject result;
			try
			{
				if (slaverelem == null || slaverelem.Count <= 0)
				{
					result = boundmaster;
				}
				else
				{
					double num = boundmaster.Left;
					double num2 = boundmaster.Top;
					double num3 = boundmaster.Right;
					double num4 = boundmaster.Buttom;
					BoundEllement boundEllement = new BoundEllement();
					for (int i = 0; i < slaverelem.Count; i++)
					{
						BoundObject boundElement = boundEllement.GetBoundElement((Element)slaverelem[i]);
						num = ((boundElement.Left < num) ? boundElement.Left : num);
						num2 = ((boundElement.Top > num2) ? boundElement.Top : num2);
						num3 = ((boundElement.Right > num3) ? boundElement.Right : num3);
						num4 = ((boundElement.Buttom < num4) ? boundElement.Buttom : num4);
					}
					result = new BoundObject(num, num2, num3, num4);
				}
			}
			catch
			{
				result = boundmaster;
			}
			return result;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0001BBCC File Offset: 0x00019DCC
		public BoundObject ChuyenVungBaoCuaMicroSangSky(BoundObject boundelem)
		{
			BoundObject result;
			try
			{
				CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
				Point3d[] array = new Point3d[4];
				array[0].X = boundelem.Left;
				array[0].Y = boundelem.Top;
				array[0].Z = 0.0;
				array[1].X = boundelem.Right;
				array[1].Y = boundelem.Top;
				array[1].Z = 0.0;
				array[2].X = boundelem.Right;
				array[2].Y = boundelem.Buttom;
				array[2].Z = 0.0;
				array[3].X = boundelem.Left;
				array[3].Y = boundelem.Buttom;
				array[3].Z = 0.0;
				Point3d[] array2 = new Point3d[4];
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, this.kinhtuyen, this.zone);
				result = new BoundObject(array2[0].X - this.LechTrungBinhX, array2[0].Y - this.LechTrungBinhY, array2[2].X - this.LechTrungBinhX, array2[2].Y - this.LechTrungBinhY);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001BD64 File Offset: 0x00019F64
		private int LayPhanLoaiDoiTuong(Element elem, Color color)
		{
			int result;
			try
			{
				CheckData checkData = new CheckData();
				if (elem.Type == MsdElementType.TextNode || elem.Type == MsdElementType.Text)
				{
					try
					{
						if (checkData.CheckNumberDouble(elem.AsTextElement().Text))
						{
							return 1;
						}
						return 2;
					}
					catch
					{
						return 2;
					}
				}
				if (this.LaMauDich(color))
				{
					result = 3;
				}
				else if (this.LaMauTa(color))
				{
					result = 4;
				}
				else
				{
					result = 5;
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0001BE10 File Offset: 0x0001A010
		private bool ChuyenToanBoDoiTuong(FrmWait dlgwait, ArrayList _allelement)
		{
			bool result;
			try
			{
				if (_allelement != null && _allelement.Count > 0)
				{
					dlgwait.Text = "(Bước 2/3) Xin hãy đợi, chương trình đang chuyển các đối tượng từ MicroStation sang dạng ảnh";
					dlgwait.Init(_allelement.Count);
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < _allelement.Count; i++)
					{
						arrayList.Add(_allelement[i]);
					}
					ElementToImage elementToImage = new ElementToImage();
					BoundEllement boundEllement = new BoundEllement();
					ArrayList arrayList2 = new ArrayList();
					if (this.ThuMucChuaFileAnh.Trim() == "")
					{
						this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\SkyLineIcon\\";
						this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
					}
					int num = arrayList.Count - 1;
					int num2 = 0;
					int num3 = 0;
					IL_B1F:
					while (arrayList.Count > 0)
					{
						int num4 = 0;
						num = arrayList.Count - 1;
						while (arrayList.Count > 0)
						{
							if (num >= arrayList.Count)
							{
								num = arrayList.Count - 1;
							}
							if (num < 0)
							{
								IL_B01:
								if (num2 == arrayList.Count)
								{
									goto IL_B27;
								}
								num2 = arrayList.Count;
								goto IL_B1F;
							}
							else
							{
								ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
								long num5 = ((IdAndColorElement)arrayList[num]).Id;
								Element elementByID = activeModelReference.GetElementByID(ref num5);
								if (this.LaMauDichTa(((IdAndColorElement)arrayList[num]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
								{
									BoundObject boundObject = new BoundObject();
									boundObject = boundEllement.GetBoundElement(elementByID);
									if (this.LaDoiTuong3D(elementByID))
									{
										if (elementByID.AsCellElement().Name != "")
										{
											string phienHieuDonVi = "";
											long num6 = 0L;
											this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num6);
											ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID);
											if (arrayList3 != null && arrayList3.Count > 0)
											{
												Color maudem = default(Color);
												this.LayMauDoiTuong(arrayList, ((Element)arrayList3[0]).ID, ref maudem);
												if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[num]).color, maudem))
												{
													InfomationObject3D infomationObject3D = new InfomationObject3D();
													infomationObject3D.boundelement = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
													infomationObject3D.boundobject = this.ChuyenVungBaoCuaMicroSangSky(infomationObject3D.boundelement);
													InfomationObject3D infomationObject3D2 = infomationObject3D;
													string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
													string str = "\\";
													num5 = elementByID.ID;
													infomationObject3D2.FileImage = thuMucChuaFileAnh + str + num5.ToString() + ".gif";
													infomationObject3D.FileImage = infomationObject3D.FileImage.Replace("\\\\", "\\");
													infomationObject3D.IdMasterElement = elementByID.ID;
													infomationObject3D.Object3D = true;
													infomationObject3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
													infomationObject3D.Origin = elementByID.AsCellElement().Origin;
													infomationObject3D.PhienHieuDonVi = phienHieuDonVi;
													infomationObject3D.ElementType = elementByID.Type.ToString();
													arrayList.RemoveAt(num);
													infomationObject3D.IdSlaverElement = new ArrayList();
													for (int j = 0; j < arrayList3.Count; j++)
													{
														infomationObject3D.IdSlaverElement.Add(((Element)arrayList3[j]).ID);
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													if (num6 != 0L)
													{
														infomationObject3D.IdSlaverElement.Add(num6);
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (num6 == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													arrayList2.Add(infomationObject3D);
												}
												else
												{
													num--;
												}
											}
											else
											{
												if (num6 != 0L)
												{
													if (arrayList3 != null)
													{
														ArrayList arrayList4 = arrayList3;
														ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num5 = num6;
														arrayList4.Add(activeModelReference2.GetElementByID(ref num5));
													}
													else
													{
														arrayList3 = new ArrayList();
														ArrayList arrayList5 = arrayList3;
														ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num5 = num6;
														arrayList5.Add(activeModelReference3.GetElementByID(ref num5));
													}
												}
												Point3d origin = default(Point3d);
												if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref origin))
												{
													InfomationObject3D infomationObject3D = new InfomationObject3D();
													infomationObject3D.boundelement = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
													infomationObject3D.boundobject = this.ChuyenVungBaoCuaMicroSangSky(infomationObject3D.boundelement);
													InfomationObject3D infomationObject3D3 = infomationObject3D;
													string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
													string str2 = "\\";
													num5 = elementByID.ID;
													infomationObject3D3.FileImage = thuMucChuaFileAnh2 + str2 + num5.ToString() + ".png";
													infomationObject3D.FileImage = infomationObject3D.FileImage.Replace("\\\\", "\\");
													infomationObject3D.IdMasterElement = elementByID.ID;
													infomationObject3D.Origin = origin;
													infomationObject3D.IdSlaverElement = new ArrayList();
													infomationObject3D.PhienHieuDonVi = phienHieuDonVi;
													infomationObject3D.Object3D = false;
													infomationObject3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
													infomationObject3D.ElementType = elementByID.Type.ToString();
													arrayList.RemoveAt(num);
													for (int j = 0; j < arrayList3.Count; j++)
													{
														infomationObject3D.IdSlaverElement.Add(((Element)arrayList3[j]).ID);
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													arrayList2.Add(infomationObject3D);
												}
												else
												{
													num--;
												}
											}
										}
										else
										{
											Point3d position = this.GetPosition(boundObject, elementByID.AsCellElement().Origin);
											string phienHieuDonVi2 = "";
											Color maudem2 = default(Color);
											string cellname = "";
											this.LayThongTinTrongDoiTuong3D(elementByID, ref cellname, ref phienHieuDonVi2, ref maudem2);
											if (this.ChuyenThanhDoiTuong3D(elementByID, cellname, ((IdAndColorElement)arrayList[num]).color, maudem2))
											{
												InfomationObject3D infomationObject3D = new InfomationObject3D();
												infomationObject3D.boundelement = boundObject;
												infomationObject3D.boundobject = this.ChuyenVungBaoCuaMicroSangSky(infomationObject3D.boundelement);
												InfomationObject3D infomationObject3D4 = infomationObject3D;
												string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
												string str3 = "\\";
												num5 = elementByID.ID;
												infomationObject3D4.FileImage = thuMucChuaFileAnh3 + str3 + num5.ToString() + ".gif";
												infomationObject3D.FileImage = infomationObject3D.FileImage.Replace("\\\\", "\\");
												infomationObject3D.IdMasterElement = elementByID.ID;
												infomationObject3D.Object3D = true;
												infomationObject3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
												infomationObject3D.Origin = elementByID.AsCellElement().Origin;
												infomationObject3D.IdSlaverElement = new ArrayList();
												infomationObject3D.PhienHieuDonVi = phienHieuDonVi2;
												arrayList2.Add(infomationObject3D);
												infomationObject3D.ElementType = elementByID.Type.ToString();
												arrayList.RemoveAt(num);
											}
											else
											{
												num--;
											}
										}
									}
									else
									{
										string phienHieuDonVi = "";
										long num6 = 0L;
										ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID);
										if (num6 != 0L)
										{
											if (arrayList3 != null)
											{
												ArrayList arrayList6 = arrayList3;
												ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num5 = num6;
												arrayList6.Add(activeModelReference4.GetElementByID(ref num5));
											}
											else
											{
												arrayList3 = new ArrayList();
												ArrayList arrayList7 = arrayList3;
												ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num5 = num6;
												arrayList7.Add(activeModelReference5.GetElementByID(ref num5));
											}
										}
										Point3d origin = default(Point3d);
										if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref origin))
										{
											InfomationObject3D infomationObject3D = new InfomationObject3D();
											infomationObject3D.boundelement = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
											infomationObject3D.boundobject = this.ChuyenVungBaoCuaMicroSangSky(infomationObject3D.boundelement);
											InfomationObject3D infomationObject3D5 = infomationObject3D;
											string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
											string str4 = "\\";
											num5 = elementByID.ID;
											infomationObject3D5.FileImage = thuMucChuaFileAnh4 + str4 + num5.ToString() + ".png";
											infomationObject3D.FileImage = infomationObject3D.FileImage.Replace("\\\\", "\\");
											infomationObject3D.IdMasterElement = elementByID.ID;
											infomationObject3D.Origin = origin;
											infomationObject3D.IdSlaverElement = new ArrayList();
											infomationObject3D.PhienHieuDonVi = phienHieuDonVi;
											infomationObject3D.Object3D = false;
											infomationObject3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
											infomationObject3D.ElementType = elementByID.Type.ToString();
											arrayList.RemoveAt(num);
											for (int j = 0; j < arrayList3.Count; j++)
											{
												infomationObject3D.IdSlaverElement.Add(((Element)arrayList3[j]).ID);
												for (int k = arrayList.Count - 1; k >= 0; k--)
												{
													if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
													{
														arrayList.RemoveAt(k);
														break;
													}
												}
											}
											arrayList2.Add(infomationObject3D);
										}
										else
										{
											num--;
										}
									}
									num3++;
									if (num3 > _allelement.Count)
									{
										num3 = _allelement.Count;
									}
									dlgwait.SetValue(num3);
								}
								else
								{
									num4++;
									num--;
								}
							}
						}
						
						IL_B27:
						num = 0;
						while (arrayList.Count > 0)
						{
							ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num5 = ((IdAndColorElement)arrayList[num]).Id;
							Element elementByID = activeModelReference6.GetElementByID(ref num5);
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							string phienHieuDonVi = "";
							long num6 = 0L;
							ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID);
							Point3d origin = default(Point3d);
							if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref origin))
							{
								InfomationObject3D infomationObject3D = new InfomationObject3D();
								infomationObject3D.boundelement = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
								infomationObject3D.boundobject = this.ChuyenVungBaoCuaMicroSangSky(infomationObject3D.boundelement);
								InfomationObject3D infomationObject3D6 = infomationObject3D;
								string thuMucChuaFileAnh5 = this.ThuMucChuaFileAnh;
								string str5 = "\\";
								num5 = elementByID.ID;
								infomationObject3D6.FileImage = thuMucChuaFileAnh5 + str5 + num5.ToString() + ".png";
								infomationObject3D.FileImage = infomationObject3D.FileImage.Replace("\\\\", "\\");
								infomationObject3D.IdMasterElement = elementByID.ID;
								infomationObject3D.Origin = origin;
								infomationObject3D.IdSlaverElement = new ArrayList();
								infomationObject3D.PhienHieuDonVi = phienHieuDonVi;
								infomationObject3D.Object3D = false;
								infomationObject3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
								infomationObject3D.ElementType = elementByID.Type.ToString();
								arrayList.RemoveAt(num);
								for (int j = 0; j < arrayList3.Count; j++)
								{
									infomationObject3D.IdSlaverElement.Add(((Element)arrayList3[j]).ID);
									for (int k = 0; k < arrayList.Count; k++)
									{
										if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
										{
											arrayList.RemoveAt(k);
											break;
										}
									}
								}
								arrayList2.Add(infomationObject3D);
							}
							else
							{
								arrayList.RemoveAt(num);
							}
							num3++;
							if (num3 > _allelement.Count)
							{
								num3 = _allelement.Count;
							}
							dlgwait.SetValue(num3);
						}
						arrayList2.Sort(new SortInfomationObject3D());
						this.ShowObject(arrayList2, dlgwait);
						return true;
					}
					
				}
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0001CBF4 File Offset: 0x0001ADF4
		private void ShowObject(ArrayList allobject, FrmWait dlgwait)
		{
			try
			{
				if (allobject != null && allobject.Count > 0)
				{
					dlgwait.Text = "(Bước 3/3) Xin hãy đợi, chương trình đang hiển thị các đối tượng lên địa hình 3D";
					dlgwait.Init(allobject.Count);
					for (int i = 0; i < allobject.Count; i++)
					{
						if (((InfomationObject3D)allobject[i]).Object3D)
						{
							string text = this.CreateObject3D(((InfomationObject3D)allobject[i]).FileImage, ((InfomationObject3D)allobject[i]).Sort, ((InfomationObject3D)allobject[i]).Origin, ((InfomationObject3D)allobject[i]).IdMasterElement, ((InfomationObject3D)allobject[i]).boundelement, ((InfomationObject3D)allobject[i]).boundobject, ((InfomationObject3D)allobject[i]).PhienHieuDonVi);
							if (text != null && text.Trim() != "")
							{
								((InfomationObject3D)allobject[i]).IdObject = text;
							}
						}
						else
						{
							string text = this.CreateObject2D(((InfomationObject3D)allobject[i]).IdMasterElement, ((InfomationObject3D)allobject[i]).ElementType, ((InfomationObject3D)allobject[i]).Sort, ((InfomationObject3D)allobject[i]).boundobject, ((InfomationObject3D)allobject[i]).FileImage);
							if (text != null && text.Trim() != "")
							{
								((InfomationObject3D)allobject[i]).IdObject = text;
							}
						}
						dlgwait.SetValue(i);
					}
				}
			}
			catch
			{
				MessageBox.Show("Error");
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0001CDEC File Offset: 0x0001AFEC
		public void ChuyenDoi(IWin32Window handle)
		{
			try
			{
				int num = 1;
				ArrayList arrayList = new ArrayList();
				this.ArrPhienHieu = new ArrayList();
				if (this.ArrLechToaDo != null && this.ArrLechToaDo.Count > 0 && this.kinhtuyen > 0.0 && this.zone > 0)
				{
					ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					while (elementEnumerator.MoveNext())
					{
						num++;
					}
					FrmWait frmWait = new FrmWait();
					frmWait.Text = "(Bước 1/3) Xin hãy đợi, chương trình đang kiểm tra các đối tượng";
					frmWait.Init(num);
					frmWait.Show(handle);
					num = 1;
					DateTime now = DateTime.Now;
					ArrayList arrayList2 = new ArrayList();
					ArrayList arrayList3 = new ArrayList();
					ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
					ElementEnumerator elementEnumerator2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					ElementEnumerator elementEnumerator3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
					while (elementEnumerator3.MoveNext())
					{
						Color color = default(Color);
						if (elementEnumerator3.Current.Type == MsdElementType.Arc || elementEnumerator3.Current.Type == MsdElementType.BsplineBoundary || elementEnumerator3.Current.Type == MsdElementType.BsplineCurve || elementEnumerator3.Current.Type == MsdElementType.BsplineSurface || elementEnumerator3.Current.Type == MsdElementType.CellHeader || elementEnumerator3.Current.Type == MsdElementType.ComplexShape || elementEnumerator3.Current.Type == MsdElementType.ComplexString || elementEnumerator3.Current.Type == MsdElementType.Cone || elementEnumerator3.Current.Type == MsdElementType.Conic || elementEnumerator3.Current.Type == MsdElementType.Curve || elementEnumerator3.Current.Type == MsdElementType.Ellipse || elementEnumerator3.Current.Type == MsdElementType.GroupData || elementEnumerator3.Current.Type == MsdElementType.Line || elementEnumerator3.Current.Type == MsdElementType.LineString || elementEnumerator3.Current.Type == MsdElementType.MultiLine || elementEnumerator3.Current.Type == MsdElementType.PointString || elementEnumerator3.Current.Type == MsdElementType.Shape || elementEnumerator3.Current.Type == MsdElementType.SharedCell || elementEnumerator3.Current.Type == MsdElementType.Surface || elementEnumerator3.Current.Type == MsdElementType.Text || elementEnumerator3.Current.Type == MsdElementType.TextNode)
						{
							this.LayMauDoiTuong(elementEnumerator3.Current, ref color);
							if (color.ToArgb() != 0)
							{
								arrayList.Add(new IdAndColorElement(elementEnumerator3.Current.ID, color));
							}
							else
							{
								try
								{
									int color2 = elementEnumerator3.Current.Color;
									ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
									int colorAtIndex = colorTable.GetColorAtIndex(color2);
									byte[] bytes = BitConverter.GetBytes(colorAtIndex);
									if (!BitConverter.IsLittleEndian)
									{
										Array.Reverse(bytes);
									}
									byte red = bytes[0];
									byte green = bytes[1];
									byte blue = bytes[2];
									Color color3 = Color.FromArgb((int)red, (int)green, (int)blue);
									arrayList.Add(new IdAndColorElement(elementEnumerator3.Current.ID, color));
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
							}
							num++;
							frmWait.SetValue(num);
						}
					}
					this.ChuyenToanBoDoiTuong(frmWait, arrayList);
					SGWorld65 sgworld = new SGWorld65Class();
					string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" +  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name + ".fly";
					text = text.Replace("\\\\", "\\");
					if (!File.Exists(text))
					{
						sgworld.Command.Execute(1004, 0);
					}
					else
					{
						sgworld.Project.Save();
					}
					frmWait.ExitProg();
					DateTime now2 = DateTime.Now;
					MessageBox.Show("Đã chuyển đổi xong các đối tượng từ MicroStation sang SkyLine, thời gian chuyển là: " + (now2 - now).ToString());
				}
				else
				{
					MessageBox.Show("Chưa có thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0001D268 File Offset: 0x0001B468
		private Point3d GetPosition(BoundObject bound, Point3d Origin)
		{
			Point3d result;
			try
			{
				Point3d center = bound.GetCenter();
				CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
				Point3d[] array = new Point3d[1];
				string pivotAlignment = this.GetPivotAlignment(bound, Origin);
				string text = pivotAlignment;
				if (text != null)
				{
					if (!(text == "Center, Center"))
					{
						if (!(text == "Bottom, Center"))
						{
							if (!(text == "Bottom, Left"))
							{
								if (text == "Bottom, Right")
								{
									array[0].X = bound.Right;
									array[0].Y = bound.Buttom;
									array[0].Z = 0.0;
								}
							}
							else
							{
								array[0].X = bound.Left;
								array[0].Y = Origin.Y;
								array[0].Z = 0.0;
							}
						}
						else
						{
							array[0].X = center.X;
							array[0].Y = bound.Buttom;
							array[0].Z = 0.0;
						}
					}
					else
					{
						array[0].X = center.X;
						array[0].Y = center.Y;
						array[0].Z = 0.0;
					}
				}
				Point3d[] array2 = new Point3d[1];
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, this.kinhtuyen, this.zone);
				Point3d[] array3 = array2;
				int num = 0;
				array3[num].X = array3[num].X - this.LechTrungBinhX;
				Point3d[] array4 = array2;
				int num2 = 0;
				array4[num2].Y = array4[num2].Y - this.LechTrungBinhY;
				result = array2[0];
			}
			catch
			{
				result = default(Point3d);
			}
			return result;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000065A4 File Offset: 0x000047A4
		private string GetPivotAlignment(BoundObject bound, Point3d Origin)
		{
			string result;
			try
			{
				double num = Math.Abs(bound.Right - bound.Left) / 3.0;
				double num2 = Math.Abs(bound.Top - bound.Buttom) / 3.0;
				string text = "Bottom, Center";
				if (Origin.X >= bound.Left && Origin.X <= bound.Left + num)
				{
					text = "Bottom, Left";
				}
				else if (Origin.X >= bound.Left + num && Origin.X <= bound.Left + 2.0 * num)
				{
					if (Origin.Y <= Math.Abs(bound.Top - (num2 + num2 / 3.0)) && Origin.Y >= Math.Abs(bound.Top - 2.0 * (num2 + num2 / 3.0)))
					{
						text = "Center, Center";
					}
					else
					{
						text = "Bottom, Center";
					}
				}
				else if (Origin.X >= bound.Left + 2.0 * num && Origin.X <= bound.Left + 3.0 * num)
				{
					text = "Bottom, Right";
				}
				result = text;
			}
			catch
			{
				result = "Bottom, Center";
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0001D468 File Offset: 0x0001B668
		private bool ChuyenThanhDoiTuong3D(Element elem, string cellname, Color mauchinh, Color maudem)
		{
			bool result;
			try
			{
				CellToGif cellToGif = new CellToGif();
				cellToGif.DirInst =  StaticObjects.DefineObject.DirectoryInstall;
				if (this.LaMauDich(mauchinh))
				{
					if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Blue, Color.Blue, Color.FromArgb(0, 255, 255), maudem, this.ThuMucChuaFileAnh))
					{
						return true;
					}
				}
				else if (this.LaMauTa(mauchinh))
				{
					if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, Color.Red, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh))
					{
						return true;
					}
				}
				else if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, mauchinh, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh))
				{
					return true;
				}
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0001D580 File Offset: 0x0001B780
		private bool ChuyenDoiTuongThanhAnh(Element masterelement, ArrayList slaverelement, ref Point3d Origin)
		{
			bool result;
			try
			{
				BoundEllement boundEllement = new BoundEllement();
				ElementToImage elementToImage = new ElementToImage();
				BoundObject boundElement = boundEllement.GetBoundElement(masterelement);
				BoundObject boundObject = boundElement;
				Origin = boundElement.GetCenter();
				Element element = null;
				if (slaverelement != null && slaverelement.Count > 0)
				{
					Element[] array = new Element[slaverelement.Count + 1];
					long id;
					for (int i = 0; i < slaverelement.Count; i++)
					{
						ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						id = ((Element)slaverelement[i]).ID;
						Element elementByID = activeModelReference.GetElementByID(ref id);
						BoundObject boundElement2 = boundEllement.GetBoundElement(elementByID);
						boundObject = new BoundObject(boundObject.GetCenter().X, boundObject.GetCenter().Y, boundElement2.GetCenter().X, boundElement2.GetCenter().Y);
						array[i] = elementByID;
					}
					Element[] array2 = array;
					int count = slaverelement.Count;
					ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
					id = masterelement.ID;
					array2[count] = activeModelReference2.GetElementByID(ref id);
					Origin = boundObject.GetCenter();
					element =  StaticObjects.DefineObject.MicroApp.CreateCellElement1("", ref array, ref Origin, true);
				}
				if (element != null)
				{
					ElementToImage elementToImage2 = elementToImage;
					Element ee = element;
					string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
					long id = masterelement.ID;
					if (elementToImage2.ExportElementToImage(ee, thuMucChuaFileAnh, id.ToString()))
					{
						return true;
					}
				}
				else
				{
					ElementToImage elementToImage3 = elementToImage;
					string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
					long id = masterelement.ID;
					if (elementToImage3.ExportElementToImage(masterelement, thuMucChuaFileAnh2, id.ToString()))
					{
						return true;
					}
				}
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0001D744 File Offset: 0x0001B944
		private string CreateLabel(Point3d Origin, Point3d OriginCell, long ElementId, BoundObject bound, string cellname, string phienhieu, string DirInst, Color mauchinh, Color MauDemMoi, string Nhom, string ElementName)
		{
			string result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				double x = Origin.X;
				double y = Origin.Y;
				double altitude = 0.0;
				AltitudeTypeCode altitudeType = AltitudeTypeCode.ATC_TERRAIN_RELATIVE;
				double yaw = 0.0;
				double pitch = 0.0;
				double roll = 0.0;
				double distance = 500.0;
				string pivotAlignment = this.GetPivotAlignment(bound, OriginCell);
				string text = pivotAlignment;
				if (text != null)
				{
					if (text == "Center, Center")
					{
						altitude = Math.Abs(bound.Top - bound.GetCenter().Y);
					}
				}
				IPosition65 position = sgworld.Creator.CreatePosition(x, y, altitude, altitudeType, yaw, pitch, roll, distance);
				SGLabelStyle ls = SGLabelStyle.LS_DEFAULT;
				ILabelStyle65 labelStyle = sgworld.Creator.CreateLabelStyle(ls);
				double alpha = 0.0;
				IColor65 backgroundColor = labelStyle.BackgroundColor;
				backgroundColor.SetAlpha(alpha);
				labelStyle.BackgroundColor = backgroundColor;
				labelStyle.FontName = "Arial";
				labelStyle.Italic = false;
				labelStyle.Scale = 1.3;
				labelStyle.FontSize = 45;
				labelStyle.LockMode = LabelLockMode.LM_DECAL;
				labelStyle.MultilineJustification = "Center";
				labelStyle.TextAlignment = "Center";
				labelStyle.MinViewingHeight = 0.0;
				labelStyle.PivotAlignment = this.GetPivotAlignment(bound, OriginCell);
				labelStyle.ShowTextBehavior = ShowTextOptions.SHOW_TEXT_ALWAYS;
				labelStyle.TextOnImage = true;
				IColor65 textColor = labelStyle.TextColor;
				if (mauchinh == Color.FromArgb(0, 0, 255))
				{
					textColor.FromRGBColor(255U);
					labelStyle.TextColor = textColor;
				}
				else
				{
					IColor65 textColor2 = labelStyle.TextColor;
					textColor2.FromRGBColor(0U);
					labelStyle.TextColor = textColor2;
				}
				string text2 = phienhieu;
				if (mauchinh == Color.FromArgb(0, 0, 255))
				{
					if (cellname.ToUpper().Contains("D_D_"))
					{
						text2 += "      ";
					}
				}
				else if ((cellname.Contains("d_") || cellname.Contains("_D")) && !cellname.ToUpper().Contains("_D_"))
				{
					text2 = "      " + text2;
				}
				string text3 = ElementId.ToString();
				if (ElementName != null && ElementName.Trim() != "")
				{
					text3 = text3 + "(" + ElementName;
				}
				if (phienhieu != null && phienhieu.Trim() != "")
				{
					text3 = text3 + phienhieu + ")";
				}
				else
				{
					text3 += ")";
				}
				ITerrainLabel65 terrainLabel = sgworld.Creator.CreateTextLabel(position, text2, labelStyle, Nhom, text3);
				CellToGif cellToGif = new CellToGif();
				cellToGif.DirInst = DirInst;
				if (mauchinh == Color.FromArgb(0, 0, 255))
				{
					if (cellToGif.ConvertCellToGif(cellname, ElementId, Color.Blue, Color.Blue, Color.FromArgb(0, 255, 255), MauDemMoi, this.ThuMucChuaFileAnh))
					{
						string text4 = this.ThuMucChuaFileAnh + "\\" + ElementId.ToString() + ".gif";
						text4 = text4.Replace("\\\\", "\\");
						terrainLabel.ImageFileName = text4;
					}
				}
				else if (mauchinh == Color.FromArgb(255, 0, 0))
				{
					if (cellToGif.ConvertCellToGif(cellname, ElementId, Color.Red, Color.Red, Color.FromArgb(255, 180, 0), MauDemMoi, this.ThuMucChuaFileAnh))
					{
						string text4 = this.ThuMucChuaFileAnh + "\\" + ElementId.ToString() + ".gif";
						text4 = text4.Replace("\\\\", "\\");
						terrainLabel.ImageFileName = text4;
					}
				}
				else if (cellToGif.ConvertCellToGif(cellname, ElementId, Color.Red, mauchinh, Color.FromArgb(255, 180, 0), MauDemMoi, this.ThuMucChuaFileAnh))
				{
					string text4 = this.ThuMucChuaFileAnh + "\\" + ElementId.ToString() + ".gif";
					text4 = text4.Replace("\\\\", "\\");
					terrainLabel.ImageFileName = text4;
				}
				IBBox3D65 bbox = terrainLabel.Terrain.BBox;
				terrainLabel.Style.Scale = terrainLabel.Style.Scale * bound.GetWidht() / bbox.MinX;
				terrainLabel.Terrain.DrawOrder = 0.0;
				result = terrainLabel.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0001DC68 File Offset: 0x0001BE68
		private string CreateObject2D(long ElementId, string ElementType, int DichTa, BoundObject boundobject, string fileimage)
		{
			string result;
			try
			{
				CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
				Point3d[] array = new Point3d[4];
				array[0].X = boundobject.Left;
				array[0].Y = boundobject.Top;
				array[0].Z = 0.0;
				array[1].X = boundobject.Right;
				array[1].Y = boundobject.Top;
				array[1].Z = 0.0;
				array[2].X = boundobject.Right;
				array[2].Y = boundobject.Buttom;
				array[2].Z = 0.0;
				array[3].X = boundobject.Left;
				array[3].Y = boundobject.Buttom;
				array[3].Z = 0.0;
				string tenNhom = "";
				string elementName = ElementId.ToString();
				switch (DichTa)
				{
				case 1:
					tenNhom = "Điểm cao";
					break;
				case 2:
					tenNhom = "Ghi chú - Chú thích";
					break;
				case 3:
					tenNhom = "Địch\\" + ElementType;
					break;
				case 4:
					tenNhom = "Ta\\" + ElementType;
					break;
				case 5:
					tenNhom = "Các đối tượng khác\\" + ElementType;
					break;
				}
				string nhom = "";
				if (!this.KiemTraNhom(tenNhom, ref nhom))
				{
					this.TaoNhom(tenNhom, "", ref nhom);
				}
				string text = this.GeometryPolygon(array, Color.FromArgb(255, 255, 255), Color.FromArgb(0, 0, 0), fileimage, nhom, elementName);
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0001DE60 File Offset: 0x0001C060
		private string CreateObject3D(string fileimage, int DichTa, Point3d Origin, long ElementId, BoundObject boundelement, BoundObject boundobject, string phienhieu)
		{
			string result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				Point3d position = this.GetPosition(boundelement, Origin);
				double x = position.X;
				double y = position.Y;
				double altitude = position.Z;
				AltitudeTypeCode altitudeType = AltitudeTypeCode.ATC_TERRAIN_RELATIVE;
				double yaw = 0.0;
				double pitch = 0.0;
				double roll = 0.0;
				double distance = 500.0;
				string pivotAlignment = this.GetPivotAlignment(boundelement, Origin);
				string text = pivotAlignment;
				if (text != null)
				{
					if (text == "Center, Center")
					{
						altitude = Math.Abs(boundelement.Top - boundelement.GetCenter().Y);
					}
				}
				IPosition65 position2 = sgworld.Creator.CreatePosition(x, y, altitude, altitudeType, yaw, pitch, roll, distance);
				SGLabelStyle ls = SGLabelStyle.LS_DEFAULT;
				ILabelStyle65 labelStyle = sgworld.Creator.CreateLabelStyle(ls);
				double alpha = 0.0;
				IColor65 backgroundColor = labelStyle.BackgroundColor;
				backgroundColor.SetAlpha(alpha);
				labelStyle.BackgroundColor = backgroundColor;
				labelStyle.FontName = "Arial";
				labelStyle.Italic = false;
				labelStyle.Scale = 1.3;
				labelStyle.FontSize = 45;
				labelStyle.LockMode = LabelLockMode.LM_DECAL;
				labelStyle.MultilineJustification = "Center";
				labelStyle.TextAlignment = "Center";
				labelStyle.MinViewingHeight = 0.0;
				labelStyle.PivotAlignment = pivotAlignment;
				labelStyle.ShowTextBehavior = ShowTextOptions.SHOW_TEXT_ALWAYS;
				labelStyle.TextOnImage = true;
				IColor65 textColor = labelStyle.TextColor;
				if (DichTa == 3)
				{
					textColor.FromRGBColor(255U);
					labelStyle.TextColor = textColor;
				}
				else if (DichTa == 4)
				{
					IColor65 textColor2 = labelStyle.TextColor;
					textColor2.FromRGBColor(0U);
					labelStyle.TextColor = textColor2;
				}
				string description = ElementId.ToString();
				string tenNhom;
				if (DichTa == 3)
				{
					tenNhom = "Địch\\SCH";
				}
				else if (DichTa == 4)
				{
					tenNhom = "Ta\\SCH";
				}
				else
				{
					tenNhom = "Khác\\SCH";
				}
				string groupID = "";
				if (!this.KiemTraNhom(tenNhom, ref groupID))
				{
					this.TaoNhom(tenNhom, "", ref groupID);
				}
				ITerrainLabel65 terrainLabel = sgworld.Creator.CreateTextLabel(position2, phienhieu, labelStyle, groupID, description);
				terrainLabel.ImageFileName = fileimage;
				IBBox3D65 bbox = terrainLabel.Terrain.BBox;
				terrainLabel.Style.Scale = terrainLabel.Style.Scale * boundelement.GetWidht() / bbox.MinX;
				terrainLabel.Terrain.DrawOrder = 0.0;
				result = terrainLabel.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0001E140 File Offset: 0x0001C340
		public void TinhDoLechVaLuuFile()
		{
			try
			{
				this.ScanTree();
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0001E170 File Offset: 0x0001C370
		public ArrayList LayDoiTuongDemMau(Element DoiTuongChinh)
		{
			ArrayList result;
			try
			{
				if (DoiTuongChinh.IsTextElement() || DoiTuongChinh.IsTextNodeElement())
				{
					result = new ArrayList();
				}
				else
				{
					ArrayList arrayList = new ArrayList();
					ElementToImage elementToImage = new ElementToImage();
					ArrayList arrayList2 = new ArrayList();
					this.LayMauDoiTuong(DoiTuongChinh, ref arrayList2);
					if (arrayList2.Count <= 0)
					{
						result = new ArrayList();
					}
					else
					{
						Color color = (Color)arrayList2[0];
						BoundObject boundObject = new BoundObject();
						BoundEllement boundEllement = new BoundEllement();
						boundObject = boundEllement.GetBoundElement(DoiTuongChinh);
						Color color2 = (Color)arrayList2[0];
						this.LayMauDoiTuong(DoiTuongChinh, ref color2);
						if (DoiTuongChinh.Type == MsdElementType.CellHeader)
						{
							if (DoiTuongChinh.AsCellElement().Name != "")
							{
								string text = DoiTuongChinh.AsCellElement().Name.Trim();
								ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
								elementScanCriteria.ExcludeAllTypes();
								elementScanCriteria.IncludeType(MsdElementType.CellHeader);
								Range3d range3d = default(Range3d);
								range3d.Low.X = boundObject.Left - 10.0;
								range3d.Low.Y = boundObject.Buttom - 10.0;
								range3d.High.X = boundObject.Right + 10.0;
								range3d.High.Y = boundObject.Top + 10.0;
								elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
								ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
								if (elementEnumerator == null)
								{
									return new ArrayList();
								}
								Point3d origin = DoiTuongChinh.AsCellElement().Origin;
								while (elementEnumerator.MoveNext())
								{
									Element elem = elementEnumerator.Current;
									BoundObject boundElement = boundEllement.GetBoundElement(elem);
									Color color3 = Color.FromArgb(0, 0, 0, 0);
									this.LayMauDoiTuong(elementEnumerator.Current, ref color3);
									if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement, 50.0))
									{
										arrayList.Add(elementEnumerator.Current);
									}
								}
							}
							else
							{
								ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
								elementScanCriteria.ExcludeAllTypes();
								elementScanCriteria.IncludeType(MsdElementType.CellHeader);
								Range3d range3d = default(Range3d);
								range3d.Low.X = boundObject.Left - 10.0;
								range3d.Low.Y = boundObject.Buttom - 10.0;
								range3d.High.X = boundObject.Right + 10.0;
								range3d.High.Y = boundObject.Top + 10.0;
								elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
								ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
								if (elementEnumerator == null)
								{
									return new ArrayList();
								}
								Point3d origin = DoiTuongChinh.AsCellElement().Origin;
								while (elementEnumerator.MoveNext())
								{
									Element elem2 = elementEnumerator.Current;
									BoundObject boundElement = boundEllement.GetBoundElement(elem2);
									Color color3 = Color.FromArgb(0, 0, 0, 0);
									this.LayMauDoiTuong(elementEnumerator.Current, ref color3);
									if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement, 50.0))
									{
										arrayList.Add(elementEnumerator.Current);
									}
								}
							}
						}
						else
						{
							ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
							elementScanCriteria.ExcludeAllTypes();
							elementScanCriteria.IncludeType(DoiTuongChinh.Type);
							Range3d range3d = default(Range3d);
							range3d.Low.X = boundObject.Left - 10.0;
							range3d.Low.Y = boundObject.Buttom - 10.0;
							range3d.High.X = boundObject.Right + 10.0;
							range3d.High.Y = boundObject.Top + 10.0;
							elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
							ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
							if (elementEnumerator == null)
							{
								return new ArrayList();
							}
							while (elementEnumerator.MoveNext())
							{
								Element elem3 = elementEnumerator.Current;
								BoundObject boundElement = boundEllement.GetBoundElement(elem3);
								Color color3 = Color.FromArgb(0, 0, 0, 0);
								this.LayMauDoiTuong(elementEnumerator.Current, ref color3);
								if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement, 50.0))
								{
									arrayList.Add(elementEnumerator.Current);
								}
							}
						}
						result = arrayList;
					}
				}
			}
			catch
			{
				result = new ArrayList();
			}
			return result;
		}

		// Token: 0x04000064 RID: 100
		private const int KhoangCachTam = 50;

		// Token: 0x04000065 RID: 101
		public double kinhtuyen = -1.0;

		// Token: 0x04000066 RID: 102
		public int zone = -1;

		// Token: 0x04000067 RID: 103
		public double LechTrungBinhX = -1.0;

		// Token: 0x04000068 RID: 104
		public double LechTrungBinhY = -1.0;

		// Token: 0x04000069 RID: 105
		private ArrayList ArrDiemChuanMicro;

		// Token: 0x0400006A RID: 106
		private ArrayList ArrDiemChuanSkyLine;

		// Token: 0x0400006B RID: 107
		private ArrayList ArrLechToaDo;

		// Token: 0x0400006C RID: 108
		private ArrayList ArrPhienHieu;

		// Token: 0x0400006D RID: 109
		public string ThuMucChuaFileAnh = "";
	}
}

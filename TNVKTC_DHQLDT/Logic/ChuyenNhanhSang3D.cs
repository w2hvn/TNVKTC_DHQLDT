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
	// Token: 0x02000003 RID: 3
	public class ChuyenNhanhSang3D
	{
		// Token: 0x0600000B RID: 11 RVA: 0x0000345C File Offset: 0x0000165C
		public bool ChuyenNhanh(bool select)
		{
			bool result;
			try
			{
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				if (this.ThuMucChuaFileAnh == null || this.ThuMucChuaFileAnh.Trim() == "")
				{
					this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text + "\\SkyLineIcon\\";
					this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
				}
				ArrayList allColorAndIdElement = this.GetAllColorAndIdElement( StaticObjects.DefineObject.MicroApp, select);
				if (allColorAndIdElement == null || allColorAndIdElement.Count <= 0)
				{
					result = false;
				}
				else
				{
					string number4;
					string number3;
					string number2;
					string number = number2 = (number3 = (number4 = ""));
					if (! StaticObjects.DefineObject.cVungTacNgiep.LayKhuVucTacNghiep(ref number2, ref number3, ref number, ref number4))
					{
						MessageBox.Show("Chưa xác định được khu vực tác nghiệp, hãy cài đặt khu vực tác nghiệp", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						result = false;
					}
					else
					{
						BoundObject bound = new BoundObject(ConvertNumber.ConvertToDouble(number2), ConvertNumber.ConvertToDouble(number3), ConvertNumber.ConvertToDouble(number), ConvertNumber.ConvertToDouble(number4));
						this.Object3ds = this.ElementsToInfo3D(allColorAndIdElement, bound, 2000.0);
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000362C File Offset: 0x0000182C
		public ArrayList GetAllColorAndIdElement(Bentley.Interop.MicroStationDGN.Application MicroApp, bool selectelement)
		{
			FrmWait frmWait = new FrmWait();
			ArrayList result;
			try
			{
				frmWait.Text = "Xin hãy đợi, chương trình đang lấy thông tin về màu sắc của đối tượng";
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
				int num = 1;
				while (elementEnumerator.MoveNext())
				{
					num++;
				}
				frmWait.Init(num);
				if (this.showdialogwait)
				{
					frmWait.Show( StaticObjects.DefineObject.handleWait);
				}
				ArrayList arrayList = new ArrayList();
				ElementEnumerator elementEnumerator2 = null;
				if (!selectelement)
				{
					elementEnumerator2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
				}
				else
				{
					elementEnumerator2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
				}
				int num2 = 0;
				while (elementEnumerator2.MoveNext())
				{
					Color color = default(Color);
					if (elementEnumerator2.Current.Type == MsdElementType.Arc || elementEnumerator2.Current.Type == MsdElementType.BsplineBoundary || elementEnumerator2.Current.Type == MsdElementType.BsplineCurve || elementEnumerator2.Current.Type == MsdElementType.BsplineSurface || elementEnumerator2.Current.Type == MsdElementType.CellHeader || elementEnumerator2.Current.Type == MsdElementType.ComplexShape || elementEnumerator2.Current.Type == MsdElementType.ComplexString || elementEnumerator2.Current.Type == MsdElementType.Cone || elementEnumerator2.Current.Type == MsdElementType.Conic || elementEnumerator2.Current.Type == MsdElementType.Curve || elementEnumerator2.Current.Type == MsdElementType.Ellipse || elementEnumerator2.Current.Type == MsdElementType.Line || elementEnumerator2.Current.Type == MsdElementType.LineString || elementEnumerator2.Current.Type == MsdElementType.MultiLine || elementEnumerator2.Current.Type == MsdElementType.PointString || elementEnumerator2.Current.Type == MsdElementType.Shape || elementEnumerator2.Current.Type == MsdElementType.SharedCell || elementEnumerator2.Current.Type == MsdElementType.Surface || elementEnumerator2.Current.Type == MsdElementType.Text || elementEnumerator2.Current.Type == MsdElementType.TextNode)
					{
						this.LayMauDoiTuong(elementEnumerator2.Current, ref color);
						if (color.ToArgb() != 0)
						{
							arrayList.Add(new IdAndColorElement(elementEnumerator2.Current.ID, color));
						}
						else
						{
							try
							{
								int color2 = elementEnumerator2.Current.Color;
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
								arrayList.Add(new IdAndColorElement(elementEnumerator2.Current.ID, color));
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
						}
					}
					num2++;
					frmWait.SetValue(num2);
				}
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = arrayList;
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000039A8 File Offset: 0x00001BA8
		public ArrayList GetAllColorAndIdElement(Bentley.Interop.MicroStationDGN.Application MicroApp, ArrayList IdElems)
		{
			FrmWait frmWait = new FrmWait();
			ArrayList result;
			try
			{
				frmWait.Text = "Xin hãy đợi, chương trình đang lấy thông tin về màu sắc của đối tượng";
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
				frmWait.Init(IdElems.Count);
				if (this.showdialogwait)
				{
					frmWait.Show( StaticObjects.DefineObject.handleWait);
				}
				ArrayList arrayList = new ArrayList();
				int num = 0;
				for (int i = 0; i < IdElems.Count; i++)
				{
					Color color = default(Color);
					ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
					long num2 = Convert.ToInt64(IdElems[i]);
					Element elementByID = activeModelReference.GetElementByID(ref num2);
					if (elementByID != null)
					{
						this.LayMauDoiTuong(elementByID, ref color);
						if (color.ToArgb() != 0)
						{
							arrayList.Add(new IdAndColorElement(elementByID.ID, color));
						}
						else
						{
							try
							{
								int color2 = elementByID.Color;
								if (color2 > 256)
								{
									arrayList.Add(new IdAndColorElement(elementByID.ID, color));
								}
								else
								{
									string text = elementByID.Color.ToString();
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
									arrayList.Add(new IdAndColorElement(elementByID.ID, color));
								}
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
						}
					}
					num++;
					frmWait.SetValue(num);
				}
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = arrayList;
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003BD8 File Offset: 0x00001DD8
		public ArrayList ElementsToInfo3D(ArrayList elems, BoundObject bound, double delta)
		{
			FrmWait frmWait = new FrmWait();
			frmWait.Text = "Xin hãy đợi, chương trình đang chuyển từ MicroStation sang 3D";
			frmWait.Init(elems.Count + 1);
			if (this.showdialogwait)
			{
				frmWait.Show( StaticObjects.DefineObject.handleWait);
			}
			int num = 0;
			ArrayList result;
			try
			{
				if (elems == null || elems.Count <= 0)
				{
					result = null;
				}
				else
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < elems.Count; i++)
					{
						arrayList.Add(elems[i]);
					}
					ElementToImage elementToImage = new ElementToImage();
					BoundEllement boundEllement = new BoundEllement();
					ArrayList arrayList2 = new ArrayList();
					string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
					char[] separator = new char[]
					{
						'.'
					};
					string[] array = text.Split(separator);
					if (array.Length >= 2)
					{
						text = "";
						for (int i = 0; i < array.Length - 1; i++)
						{
							if (text == "")
							{
								text = array[i];
							}
							else
							{
								text = text + "." + array[i];
							}
						}
					}
					if (this.ThuMucChuaFileAnh.Trim() == "")
					{
						this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text + "\\SkyLineIcon\\";
						this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
					}
					if (!Directory.Exists(this.ThuMucChuaFileAnh))
					{
						Directory.CreateDirectory(this.ThuMucChuaFileAnh);
					}
					for (int i = 0; i < arrayList.Count; i++)
					{
						ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[i]).Id;
						Element elementByID = activeModelReference.GetElementByID(ref num2);
						if (this.LaMauDichTa(((IdAndColorElement)arrayList[i]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
						{
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							if (this.LaDoiTuong3D(elementByID))
							{
								if (elementByID.AsCellElement().Name != "")
								{
									string phienHieuDonVi = "";
									long num3 = 0L;
									this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num3);
									ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
									if (arrayList3 != null && arrayList3.Count > 0)
									{
										Color maudem = default(Color);
										this.LayMauDoiTuong(arrayList, ((Element)arrayList3[0]).ID, ref maudem);
										if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[i]).color, maudem, 12))
										{
											num++;
											frmWait.SetValue(num);
											MasterElement3D masterElement3D = new MasterElement3D();
											masterElement3D.Bound = boundObject;
											masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
											MasterElement3D masterElement3D2 = masterElement3D;
											string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
											string str = "\\";
											num2 = elementByID.ID;
											masterElement3D2.FileImage = thuMucChuaFileAnh + str + num2.ToString() + ".gif";
											masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
											masterElement3D.Id = elementByID.ID;
											masterElement3D.Object3D = 1;
											masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[i]).color);
											masterElement3D.Origin = elementByID.AsCellElement().Origin;
											masterElement3D.PhienHieuDonVi = phienHieuDonVi;
											masterElement3D.ElementType = elementByID.Type.ToString();
											masterElement3D.Color = elementByID.Color;
											masterElement3D.CellName = elementByID.AsCellElement().Name;
											masterElement3D.SlaverColor = maudem.ToArgb();
											try
											{
												masterElement3D.LineWeight = (double)elementByID.LineWeight;
												masterElement3D.LineStyle = elementByID.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											masterElement3D.SlaverElement = new ArrayList();
											for (int j = 0; j < arrayList3.Count; j++)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num2 = ((Element)arrayList3[j]).ID;
												Element elementByID2 = activeModelReference2.GetElementByID(ref num2);
												slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
												slaverElement3D.Color = elementByID2.Color;
												slaverElement3D.Id = elementByID2.ID;
												try
												{
													slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
													slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
												}
												catch (Exception ex) { Console.WriteLine(ex.Message); }
												masterElement3D.SlaverElement.Add(slaverElement3D);
												num++;
												frmWait.SetValue(num);
											}
											if (num3 != 0L)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num2 = num3;
												Element elementByID2 = activeModelReference3.GetElementByID(ref num2);
												slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
												slaverElement3D.Color = elementByID2.Color;
												slaverElement3D.Id = elementByID2.ID;
												try
												{
													slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
													slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
												}
												catch (Exception ex) { Console.WriteLine(ex.Message); }
												masterElement3D.SlaverElement.Add(slaverElement3D);
											}
											arrayList2.Add(masterElement3D);
										}
									}
								}
								else
								{
									Point3d position = this.GetPosition(boundObject, elementByID.AsCellElement().Origin);
									string text2 = "";
									long num4 = 0L;
									Color maudem2 = default(Color);
									string text3 = "";
									this.LayThongTinTrongDoiTuong3D(elementByID, ref text3, ref num4, ref text2, ref maudem2);
									if (text2 == "" || num4 == 0L)
									{
										this.LayPhienHieuDonVi(elementByID, ref text2, ref num4);
									}
									if (this.ChuyenThanhDoiTuong3D(elementByID, text3, ((IdAndColorElement)arrayList[i]).color, maudem2, 12))
									{
										num++;
										frmWait.SetValue(num);
										MasterElement3D masterElement3D = new MasterElement3D();
										masterElement3D.Bound = boundObject;
										masterElement3D.BoundAllElems = boundObject;
										MasterElement3D masterElement3D3 = masterElement3D;
										string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
										string str2 = "\\";
										num2 = elementByID.ID;
										masterElement3D3.FileImage = thuMucChuaFileAnh2 + str2 + num2.ToString() + ".gif";
										masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
										masterElement3D.Id = elementByID.ID;
										masterElement3D.Object3D = 1;
										masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[i]).color);
										masterElement3D.Origin = elementByID.AsCellElement().Origin;
										masterElement3D.PhienHieuDonVi = text2;
										masterElement3D.ElementType = elementByID.Type.ToString();
										masterElement3D.Color = elementByID.Color;
										masterElement3D.CellName = text3;
										masterElement3D.SlaverColor = maudem2.ToArgb();
										try
										{
											masterElement3D.LineWeight = (double)elementByID.LineWeight;
											masterElement3D.LineStyle = elementByID.LineStyle.Name;
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
										if (num4 != 0L)
										{
											SlaverElement3D slaverElement3D = new SlaverElement3D();
											ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
											num2 = num4;
											Element elementByID2 = activeModelReference4.GetElementByID(ref num2);
											slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
											slaverElement3D.Color = elementByID2.Color;
											slaverElement3D.Id = elementByID2.ID;
											try
											{
												slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
												slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											masterElement3D.SlaverElement.Add(slaverElement3D);
										}
										arrayList2.Add(masterElement3D);
									}
								}
							}
						}
					}
					for (int i = 0; i < arrayList2.Count; i++)
					{
						for (int k = 0; k < arrayList.Count; k++)
						{
							if (((MasterElement3D)arrayList2[i]).Id == ((IdAndColorElement)arrayList[k]).Id)
							{
								arrayList.RemoveAt(k);
								break;
							}
						}
						for (int l = 0; l < ((MasterElement3D)arrayList2[i]).SlaverElement.Count; l++)
						{
							for (int k = 0; k < arrayList.Count; k++)
							{
								if (((SlaverElement3D)((MasterElement3D)arrayList2[i]).SlaverElement[l]).Id == ((IdAndColorElement)arrayList[k]).Id)
								{
									arrayList.RemoveAt(k);
									break;
								}
							}
						}
					}
					for (int m = 0; m < arrayList.Count; m++)
					{
						ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[m]).Id;
						Element elementByID = activeModelReference5.GetElementByID(ref num2);
						BoundObject boundObject = new BoundObject();
						boundObject = boundEllement.GetBoundElement(elementByID);
						if (this.LaMauDichTa(((IdAndColorElement)arrayList[m]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
						{
							ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
							if (arrayList3 != null && arrayList3.Count > 0)
							{
								Point3d point3d = default(Point3d);
								if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ((IdAndColorElement)arrayList[m]).color, ref point3d))
								{
									num++;
									frmWait.SetValue(num);
									MasterElement3D masterElement3D = new MasterElement3D();
									masterElement3D.Bound = boundObject;
									masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
									MasterElement3D masterElement3D4 = masterElement3D;
									string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
									string str3 = "\\";
									num2 = elementByID.ID;
									masterElement3D4.FileImage = thuMucChuaFileAnh3 + str3 + num2.ToString() + ".png";
									masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
									masterElement3D.Id = elementByID.ID;
									masterElement3D.Object3D = 0;
									masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[m]).color);
									masterElement3D.Origin = default(Point3d);
									masterElement3D.PhienHieuDonVi = "";
									masterElement3D.ElementType = elementByID.Type.ToString();
									masterElement3D.Color = elementByID.Color;
									try
									{
										masterElement3D.LineWeight = (double)elementByID.LineWeight;
										masterElement3D.LineStyle = elementByID.LineStyle.Name;
									}
									catch (Exception ex) { Console.WriteLine(ex.Message); }
									arrayList.RemoveAt(m);
									masterElement3D.SlaverElement = new ArrayList();
									for (int j = 0; j < arrayList3.Count; j++)
									{
										num++;
										frmWait.SetValue(num);
										SlaverElement3D slaverElement3D = new SlaverElement3D();
										ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
										num2 = ((Element)arrayList3[j]).ID;
										Element elementByID2 = activeModelReference6.GetElementByID(ref num2);
										slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
										slaverElement3D.Color = elementByID2.Color;
										slaverElement3D.Id = elementByID2.ID;
										try
										{
											slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
											slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
										masterElement3D.SlaverElement.Add(slaverElement3D);
										for (int n = 0; n < arrayList.Count; n++)
										{
											if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[n]).Id)
											{
												arrayList.RemoveAt(n);
												if (n <= m)
												{
													m--;
												}
												if (m < 0)
												{
													m = 0;
												}
												break;
											}
										}
									}
									arrayList2.Add(masterElement3D);
								}
								else
								{
									m++;
								}
							}
							else
							{
								m++;
							}
						}
					}
					for (int i = 0; i < arrayList.Count; i++)
					{
						ModelReference activeModelReference7 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[i]).Id;
						Element elementByID3 = activeModelReference7.GetElementByID(ref num2);
						if (this.ChuyenDoiTuongThanhAnh(elementByID3.ID, elementByID3, ((IdAndColorElement)arrayList[i]).color))
						{
							num++;
							frmWait.SetValue(num);
							MasterElement3D masterElement3D = new MasterElement3D();
							masterElement3D.Bound = boundEllement.GetBoundElement(elementByID3);
							masterElement3D.BoundAllElems = boundEllement.GetBoundElement(elementByID3);
							MasterElement3D masterElement3D5 = masterElement3D;
							string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
							string str4 = "\\";
							num2 = elementByID3.ID;
							masterElement3D5.FileImage = thuMucChuaFileAnh4 + str4 + num2.ToString() + ".png";
							masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
							masterElement3D.Id = elementByID3.ID;
							masterElement3D.Object3D = 0;
							masterElement3D.Sort = 5;
							masterElement3D.Origin = default(Point3d);
							masterElement3D.PhienHieuDonVi = "";
							masterElement3D.ElementType = elementByID3.Type.ToString();
							masterElement3D.Color = elementByID3.Color;
							try
							{
								masterElement3D.LineWeight = (double)elementByID3.LineWeight;
								masterElement3D.LineStyle = elementByID3.LineStyle.Name;
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							masterElement3D.SlaverElement = new ArrayList();
							arrayList2.Add(masterElement3D);
						}
					}
					arrayList2.Sort(new SortMasterElement3D());
					if (this.showdialogwait)
					{
						frmWait.ExitProg();
					}
					result = arrayList2;
				}
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00004BC0 File Offset: 0x00002DC0
		public ArrayList ElementsToInfo3D(ArrayList elems, ref ArrayList InfoAllEleme)
		{
			FrmWait frmWait = new FrmWait();
			frmWait.Text = "Xin hãy đợi, chương trình đang chuyển từ MicroStation sang 3D";
			frmWait.Init(elems.Count + 1);
			if (this.showdialogwait)
			{
				frmWait.Show( StaticObjects.DefineObject.handleWait);
			}
			int num = 0;
			ArrayList result;
			try
			{
				if (elems == null || elems.Count <= 0)
				{
					result = null;
				}
				else
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < elems.Count; i++)
					{
						arrayList.Add(elems[i]);
					}
					ElementToImage elementToImage = new ElementToImage();
					BoundEllement boundEllement = new BoundEllement();
					string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
					char[] separator = new char[]
					{
						'.'
					};
					string[] array = text.Split(separator);
					if (array.Length >= 2)
					{
						text = "";
						for (int i = 0; i < array.Length - 1; i++)
						{
							if (text == "")
							{
								text = array[i];
							}
							else
							{
								text = text + "." + array[i];
							}
						}
					}
					if (this.ThuMucChuaFileAnh.Trim() == "")
					{
						this.ThuMucChuaFileAnh =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text + "\\SkyLineIcon\\";
						this.ThuMucChuaFileAnh = this.ThuMucChuaFileAnh.Replace("\\\\", "\\");
					}
					if (!Directory.Exists(this.ThuMucChuaFileAnh))
					{
						Directory.CreateDirectory(this.ThuMucChuaFileAnh);
					}
					for (int i = 0; i < arrayList.Count; i++)
					{
						ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[i]).Id;
						Element elementByID = activeModelReference.GetElementByID(ref num2);
						if (this.LaMauDichTa(((IdAndColorElement)arrayList[i]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
						{
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							if (this.LaDoiTuong3D(elementByID))
							{
								if (elementByID.AsCellElement().Name != "")
								{
									string phienHieuDonVi = "";
									long num3 = 0L;
									this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num3);
									ArrayList arrayList2 = this.LayDoiTuongDemMau(elementByID, InfoAllEleme);
									if (arrayList2 != null && arrayList2.Count > 0)
									{
										Color maudem = default(Color);
										this.LayMauDoiTuong(arrayList, ((Element)arrayList2[0]).ID, ref maudem);
										if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[i]).color, maudem, 12))
										{
											num++;
											frmWait.SetValue(num);
											MasterElement3D masterElement3D = new MasterElement3D();
											masterElement3D.Bound = boundObject;
											masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
											MasterElement3D masterElement3D2 = masterElement3D;
											string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
											string str = "\\";
											num2 = elementByID.ID;
											masterElement3D2.FileImage = thuMucChuaFileAnh + str + num2.ToString() + ".gif";
											masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
											masterElement3D.Id = elementByID.ID;
											masterElement3D.Object3D = 1;
											masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[i]).color);
											masterElement3D.Origin = elementByID.AsCellElement().Origin;
											masterElement3D.PhienHieuDonVi = phienHieuDonVi;
											masterElement3D.ElementType = elementByID.Type.ToString();
											masterElement3D.Color = elementByID.Color;
											masterElement3D.CellName = elementByID.AsCellElement().Name;
											masterElement3D.SlaverColor = maudem.ToArgb();
											try
											{
												masterElement3D.LineWeight = (double)elementByID.LineWeight;
												masterElement3D.LineStyle = elementByID.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											masterElement3D.SlaverElement = new ArrayList();
											for (int j = 0; j < arrayList2.Count; j++)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num2 = ((Element)arrayList2[j]).ID;
												Element elementByID2 = activeModelReference2.GetElementByID(ref num2);
												slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
												slaverElement3D.Color = elementByID2.Color;
												slaverElement3D.Id = elementByID2.ID;
												try
												{
													slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
													slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
												}
												catch (Exception ex) { Console.WriteLine(ex.Message); }
												masterElement3D.SlaverElement.Add(slaverElement3D);
												num++;
												frmWait.SetValue(num);
											}
											if (num3 != 0L)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num2 = num3;
												Element elementByID2 = activeModelReference3.GetElementByID(ref num2);
												slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
												slaverElement3D.Color = elementByID2.Color;
												slaverElement3D.Id = elementByID2.ID;
												try
												{
													slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
													slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
												}
												catch (Exception ex) { Console.WriteLine(ex.Message); }
												masterElement3D.SlaverElement.Add(slaverElement3D);
											}
											InfoAllEleme.Add(masterElement3D);
										}
									}
								}
								else
								{
									Point3d position = this.GetPosition(boundObject, elementByID.AsCellElement().Origin);
									string phienHieuDonVi2 = "";
									long num4 = 0L;
									Color maudem2 = default(Color);
									string text2 = "";
									this.LayThongTinTrongDoiTuong3D(elementByID, ref text2, ref num4, ref phienHieuDonVi2, ref maudem2);
									if (this.ChuyenThanhDoiTuong3D(elementByID, text2, ((IdAndColorElement)arrayList[i]).color, maudem2, 12))
									{
										num++;
										frmWait.SetValue(num);
										MasterElement3D masterElement3D = new MasterElement3D();
										masterElement3D.Bound = boundObject;
										masterElement3D.BoundAllElems = boundObject;
										MasterElement3D masterElement3D3 = masterElement3D;
										string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
										string str2 = "\\";
										num2 = elementByID.ID;
										masterElement3D3.FileImage = thuMucChuaFileAnh2 + str2 + num2.ToString() + ".gif";
										masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
										masterElement3D.Id = elementByID.ID;
										masterElement3D.Object3D = 1;
										masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[i]).color);
										masterElement3D.Origin = elementByID.AsCellElement().Origin;
										masterElement3D.PhienHieuDonVi = phienHieuDonVi2;
										masterElement3D.ElementType = elementByID.Type.ToString();
										masterElement3D.Color = elementByID.Color;
										masterElement3D.CellName = text2;
										masterElement3D.SlaverColor = maudem2.ToArgb();
										try
										{
											masterElement3D.LineWeight = (double)elementByID.LineWeight;
											masterElement3D.LineStyle = elementByID.LineStyle.Name;
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
										if (num4 != 0L)
										{
											SlaverElement3D slaverElement3D = new SlaverElement3D();
											ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
											num2 = num4;
											Element elementByID2 = activeModelReference4.GetElementByID(ref num2);
											slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
											slaverElement3D.Color = elementByID2.Color;
											slaverElement3D.Id = elementByID2.ID;
											try
											{
												slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
												slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											masterElement3D.SlaverElement.Add(slaverElement3D);
										}
										InfoAllEleme.Add(masterElement3D);
									}
								}
							}
						}
					}
					for (int i = 0; i < InfoAllEleme.Count; i++)
					{
						for (int k = 0; k < arrayList.Count; k++)
						{
							if (((MasterElement3D)InfoAllEleme[i]).Id == ((IdAndColorElement)arrayList[k]).Id)
							{
								arrayList.RemoveAt(k);
								break;
							}
						}
						for (int l = 0; l < ((MasterElement3D)InfoAllEleme[i]).SlaverElement.Count; l++)
						{
							for (int k = 0; k < arrayList.Count; k++)
							{
								if (((SlaverElement3D)((MasterElement3D)InfoAllEleme[i]).SlaverElement[l]).Id == ((IdAndColorElement)arrayList[k]).Id)
								{
									arrayList.RemoveAt(k);
									break;
								}
							}
						}
					}
					for (int m = 0; m < arrayList.Count; m++)
					{
						ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[m]).Id;
						Element elementByID = activeModelReference5.GetElementByID(ref num2);
						BoundObject boundObject = new BoundObject();
						boundObject = boundEllement.GetBoundElement(elementByID);
						if (this.LaMauDichTa(((IdAndColorElement)arrayList[m]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
						{
							ArrayList arrayList2 = this.LayDoiTuongDemMau(elementByID, InfoAllEleme);
							if (arrayList2 != null && arrayList2.Count > 0)
							{
								Point3d point3d = default(Point3d);
								if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList2, ((IdAndColorElement)arrayList[m]).color, ref point3d))
								{
									num++;
									frmWait.SetValue(num);
									MasterElement3D masterElement3D = new MasterElement3D();
									masterElement3D.Bound = boundObject;
									masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
									MasterElement3D masterElement3D4 = masterElement3D;
									string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
									string str3 = "\\";
									num2 = elementByID.ID;
									masterElement3D4.FileImage = thuMucChuaFileAnh3 + str3 + num2.ToString() + ".png";
									masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
									masterElement3D.Id = elementByID.ID;
									masterElement3D.Object3D = 0;
									masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[m]).color);
									masterElement3D.Origin = default(Point3d);
									masterElement3D.PhienHieuDonVi = "";
									masterElement3D.ElementType = elementByID.Type.ToString();
									masterElement3D.Color = elementByID.Color;
									try
									{
										masterElement3D.LineWeight = (double)elementByID.LineWeight;
										masterElement3D.LineStyle = elementByID.LineStyle.Name;
									}
									catch (Exception ex) { Console.WriteLine(ex.Message); }
									arrayList.RemoveAt(m);
									masterElement3D.SlaverElement = new ArrayList();
									for (int j = 0; j < arrayList2.Count; j++)
									{
										num++;
										frmWait.SetValue(num);
										SlaverElement3D slaverElement3D = new SlaverElement3D();
										ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
										num2 = ((Element)arrayList2[j]).ID;
										Element elementByID2 = activeModelReference6.GetElementByID(ref num2);
										slaverElement3D.Bound = boundEllement.GetBoundElement(elementByID2);
										slaverElement3D.Color = elementByID2.Color;
										slaverElement3D.Id = elementByID2.ID;
										try
										{
											slaverElement3D.LineWeight = (double)elementByID2.LineWeight;
											slaverElement3D.LineStyle = elementByID2.LineStyle.Name;
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
										masterElement3D.SlaverElement.Add(slaverElement3D);
										for (int n = 0; n < arrayList.Count; n++)
										{
											if (((Element)arrayList2[j]).ID == ((IdAndColorElement)arrayList[n]).Id)
											{
												arrayList.RemoveAt(n);
												if (n <= m)
												{
													m--;
												}
												if (m < 0)
												{
													m = 0;
												}
												break;
											}
										}
									}
									InfoAllEleme.Add(masterElement3D);
								}
								else
								{
									m++;
								}
							}
							else
							{
								m++;
							}
						}
					}
					for (int i = 0; i < arrayList.Count; i++)
					{
						ModelReference activeModelReference7 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long num2 = ((IdAndColorElement)arrayList[i]).Id;
						Element elementByID3 = activeModelReference7.GetElementByID(ref num2);
						if (this.ChuyenDoiTuongThanhAnh(elementByID3.ID, elementByID3, ((IdAndColorElement)arrayList[i]).color))
						{
							num++;
							frmWait.SetValue(num);
							MasterElement3D masterElement3D = new MasterElement3D();
							masterElement3D.Bound = boundEllement.GetBoundElement(elementByID3);
							masterElement3D.BoundAllElems = boundEllement.GetBoundElement(elementByID3);
							MasterElement3D masterElement3D5 = masterElement3D;
							string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
							string str4 = "\\";
							num2 = elementByID3.ID;
							masterElement3D5.FileImage = thuMucChuaFileAnh4 + str4 + num2.ToString() + ".png";
							masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
							masterElement3D.Id = elementByID3.ID;
							masterElement3D.Object3D = 0;
							masterElement3D.Sort = 5;
							masterElement3D.Origin = default(Point3d);
							masterElement3D.PhienHieuDonVi = "";
							masterElement3D.ElementType = elementByID3.Type.ToString();
							masterElement3D.Color = elementByID3.Color;
							try
							{
								masterElement3D.LineWeight = (double)elementByID3.LineWeight;
								masterElement3D.LineStyle = elementByID3.LineStyle.Name;
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							masterElement3D.SlaverElement = new ArrayList();
							InfoAllEleme.Add(masterElement3D);
						}
					}
					InfoAllEleme.Sort(new SortMasterElement3D());
					if (this.showdialogwait)
					{
						frmWait.ExitProg();
					}
					result = InfoAllEleme;
				}
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00005B70 File Offset: 0x00003D70
		private bool ChuyenDoiTuongThanhAnh(Element masterelement, ArrayList slaverelement, Color color, ref Point3d Origin)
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
					if (elementToImage2.ExportElementToImage(ee, color, thuMucChuaFileAnh, id.ToString()))
					{
						return true;
					}
				}
				else
				{
					ElementToImage elementToImage3 = elementToImage;
					string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
					long id = masterelement.ID;
					if (elementToImage3.ExportElementToImage(masterelement, color, thuMucChuaFileAnh2, id.ToString()))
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

		// Token: 0x06000011 RID: 17 RVA: 0x00005D38 File Offset: 0x00003F38
		private bool ChuyenDoiTuongThanhAnh(long Id, Element masterelement, Color color)
		{
			bool result;
			try
			{
				ElementToImage elementToImage = new ElementToImage();
				result = elementToImage.ExportElementToImage(masterelement, color, this.ThuMucChuaFileAnh, Id.ToString());
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00005D80 File Offset: 0x00003F80
		private bool ChuyenThanhDoiTuong3D(Element elem, string cellname, Color mauchinh, Color maudem, int soframe)
		{
			bool result;
			try
			{
				CellToGif cellToGif = new CellToGif();
				cellToGif.DirInst =  StaticObjects.DefineObject.DirectoryInstall;
				if (this.LaMauDich(mauchinh))
				{
					if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Blue, Color.Blue, Color.FromArgb(0, 255, 255), maudem, this.ThuMucChuaFileAnh, soframe))
					{
						return true;
					}
				}
				else if (this.LaMauTa(mauchinh))
				{
					if (this.LaMauDen(mauchinh))
					{
						if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, Color.Black, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh, soframe))
						{
							return true;
						}
					}
					else if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, Color.Red, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh, soframe))
					{
						return true;
					}
				}
				else if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, mauchinh, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh, soframe))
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

		// Token: 0x06000013 RID: 19 RVA: 0x00005EFC File Offset: 0x000040FC
		public Element ElementFromRect(BoundObject bound, ArrayList DoiTuongDaChuyen, ref ArrayList arrelems, ref BoundObject thucbao, ref Point3d Origin)
		{
			Element result;
			try
			{
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				Range3d range3d = default(Range3d);
				range3d.Low.X = bound.Left;
				range3d.Low.Y = bound.Buttom;
				range3d.High.X = bound.Right;
				range3d.High.Y = bound.Top;
				elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
				if (elementEnumerator == null)
				{
					result = null;
				}
				else
				{
					arrelems = new ArrayList();
					while (elementEnumerator.MoveNext())
					{
						if (elementEnumerator.Current.Type == MsdElementType.Arc || elementEnumerator.Current.Type == MsdElementType.BsplineBoundary || elementEnumerator.Current.Type == MsdElementType.BsplineCurve || elementEnumerator.Current.Type == MsdElementType.BsplineSurface || elementEnumerator.Current.Type == MsdElementType.CellHeader || elementEnumerator.Current.Type == MsdElementType.ComplexShape || elementEnumerator.Current.Type == MsdElementType.ComplexString || elementEnumerator.Current.Type == MsdElementType.Cone || elementEnumerator.Current.Type == MsdElementType.Conic || elementEnumerator.Current.Type == MsdElementType.Curve || elementEnumerator.Current.Type == MsdElementType.Ellipse || elementEnumerator.Current.Type == MsdElementType.Line || elementEnumerator.Current.Type == MsdElementType.LineString || elementEnumerator.Current.Type == MsdElementType.MultiLine || elementEnumerator.Current.Type == MsdElementType.PointString || elementEnumerator.Current.Type == MsdElementType.Shape || elementEnumerator.Current.Type == MsdElementType.SharedCell || elementEnumerator.Current.Type == MsdElementType.Surface || elementEnumerator.Current.Type == MsdElementType.Text || elementEnumerator.Current.Type == MsdElementType.TextNode)
						{
							bool flag = false;
							for (int i = 0; i < DoiTuongDaChuyen.Count; i++)
							{
								if (((MasterElement3D)DoiTuongDaChuyen[i]).Id == elementEnumerator.Current.ID)
								{
									flag = true;
									break;
								}
								for (int j = 0; j < ((MasterElement3D)DoiTuongDaChuyen[i]).SlaverElement.Count; j++)
								{
									if (((SlaverElement3D)((MasterElement3D)DoiTuongDaChuyen[i]).SlaverElement[j]).Id == elementEnumerator.Current.ID)
									{
										flag = true;
										break;
									}
								}
								if (flag)
								{
									break;
								}
							}
							if (!flag)
							{
								arrelems.Add(elementEnumerator.Current.ID);
							}
						}
					}
					if (arrelems.Count <= 0)
					{
						result = null;
					}
					else
					{
						Element[] array = new Element[arrelems.Count];
						double num4;
						double num3;
						double num2;
						double num = num2 = (num3 = (num4 = 0.0));
						BoundEllement boundEllement = new BoundEllement();
						for (int i = 0; i < arrelems.Count; i++)
						{
							ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num5 = (long)arrelems[i];
							Element elementByID = activeModelReference.GetElementByID(ref num5);
							BoundObject boundElement = boundEllement.GetBoundElement(elementByID);
							if (i == 0)
							{
								num2 = boundElement.Left;
								num = boundElement.Right;
								num3 = boundElement.Top;
								num4 = boundElement.Buttom;
							}
							else
							{
								num2 = ((boundElement.Left < num2) ? boundElement.Left : num2);
								num = ((boundElement.Right > num) ? boundElement.Right : num);
								num3 = ((boundElement.Top > num3) ? boundElement.Top : num3);
								num4 = ((boundElement.Buttom < num4) ? boundElement.Buttom : num4);
							}
							Element[] array2 = array;
							int num6 = i;
							ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							num5 = (long)arrelems[i];
							array2[num6] = activeModelReference2.GetElementByID(ref num5);
						}
						thucbao = new BoundObject(num2, num3, num, num4);
						Origin = thucbao.GetCenter();
						Element element =  StaticObjects.DefineObject.MicroApp.CreateCellElement1("", ref array, ref Origin, false);
						result = element;
					}
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000063A8 File Offset: 0x000045A8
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
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone);
				Point3d[] array3 = array2;
				int num = 0;
				array3[num].X = array3[num].X -  StaticObjects.DefineObject.TrungBinhLechX;
				Point3d[] array4 = array2;
				int num2 = 0;
				array4[num2].Y = array4[num2].Y -  StaticObjects.DefineObject.TrungBinhLechY;
				result = array2[0];
			}
			catch
			{
				result = default(Point3d);
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000065A4 File Offset: 0x000047A4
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

		// Token: 0x06000016 RID: 22 RVA: 0x00006740 File Offset: 0x00004940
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

		// Token: 0x06000017 RID: 23 RVA: 0x0000695C File Offset: 0x00004B5C
		private bool LaMauDichTa(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R >= 200 && mastercolor.G <= 80 && mastercolor.B <= 80)
				{
					result = true;
				}
				else if (mastercolor.R <= 80 && mastercolor.G <= 80 && mastercolor.B >= 200)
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

		// Token: 0x06000018 RID: 24 RVA: 0x00006A18 File Offset: 0x00004C18
		private bool LaMauTa(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R >= 200 && mastercolor.G <= 80 && mastercolor.B <= 80)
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

		// Token: 0x06000019 RID: 25 RVA: 0x00006A74 File Offset: 0x00004C74
		private bool LaMauDich(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R <= 80 && mastercolor.G <= 80 && mastercolor.B >= 200)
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

		// Token: 0x0600001A RID: 26 RVA: 0x00006AD0 File Offset: 0x00004CD0
		private bool LaMauBinhChung(Color mastercolor)
		{
			bool result;
			try
			{
				if (mastercolor.R <= 80 && mastercolor.G <= 80 && mastercolor.B <= 80)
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

		// Token: 0x0600001B RID: 27 RVA: 0x00006B2C File Offset: 0x00004D2C
		private bool LaMauDen(Color color)
		{
			bool result;
			try
			{
				if (color.R <= 40 && color.G <= 40 && color.B <= 40)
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
				result = true;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00006B84 File Offset: 0x00004D84
		private bool DaiMauDichTa(Element elem)
		{
			bool result;
			try
			{
				Color color = Color.FromArgb(0, 0, 0, 0);
				this.LayMauDoiTuong(elem, ref color);
				if (color.R >= 200 && color.G <= 80 && color.B <= 80)
				{
					result = true;
				}
				else if (color.R <= 80 && color.G <= 80 && color.B >= 200)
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

		// Token: 0x0600001D RID: 29 RVA: 0x00006C28 File Offset: 0x00004E28
		private bool KiemTraTrungDiem(Element DoiTuongChinh, Element DoiTuongDem)
		{
			bool result;
			try
			{
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00006C54 File Offset: 0x00004E54
		public bool KiemTraDoiTuongDaChuyen(long Id, ArrayList CacDoiTuongDaChuyen)
		{
			bool result;
			try
			{
				if (CacDoiTuongDaChuyen == null || CacDoiTuongDaChuyen.Count <= 0)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < CacDoiTuongDaChuyen.Count; i++)
					{
						if (Id == ((MasterElement3D)CacDoiTuongDaChuyen[i]).Id)
						{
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

		// Token: 0x0600001F RID: 31 RVA: 0x00006CD0 File Offset: 0x00004ED0
		public ArrayList LayDoiTuongDemMau(Element DoiTuongChinh, ArrayList CacDoiTuongDaChuyen)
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
					Color color = default(Color);
					this.LayMauDoiTuong(DoiTuongChinh, ref color);
					BoundObject boundObject = new BoundObject();
					BoundEllement boundEllement = new BoundEllement();
					boundObject = boundEllement.GetBoundElement(DoiTuongChinh);
					Color color2 = color;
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
								if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement))
								{
									if (!this.KiemTraDoiTuongDaChuyen(elementEnumerator.Current.ID, CacDoiTuongDaChuyen))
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
								if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement))
								{
									if (!this.KiemTraDoiTuongDaChuyen(elementEnumerator.Current.ID, CacDoiTuongDaChuyen))
									{
										arrayList.Add(elementEnumerator.Current);
									}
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
							if (DoiTuongChinh.Type == elementEnumerator.Current.Type && DoiTuongChinh.ID != elementEnumerator.Current.ID && color2.ToArgb() != color3.ToArgb() && !this.DaiMauDichTa(elementEnumerator.Current) && boundEllement.KiemTraVungBaoHaiDoiTuong(boundObject, boundElement))
							{
								if (!this.KiemTraDoiTuongDaChuyen(elementEnumerator.Current.ID, CacDoiTuongDaChuyen))
								{
									arrayList.Add(elementEnumerator.Current);
								}
							}
						}
					}
					result = arrayList;
				}
			}
			catch
			{
				result = new ArrayList();
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000072A0 File Offset: 0x000054A0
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
					Color color = default(Color);
					this.LayMauDoiTuong(DoiTuongChinh, ref color);
					BoundObject boundObject = new BoundObject();
					BoundEllement boundEllement = new BoundEllement();
					boundObject = boundEllement.GetBoundElement(DoiTuongChinh);
					Color color2 = color;
					this.LayMauDoiTuong(DoiTuongChinh, ref color2);
					ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
					Range3d range3d = default(Range3d);
					range3d.Low.X = boundObject.Left;
					range3d.Low.Y = boundObject.Buttom;
					range3d.High.X = boundObject.Right;
					range3d.High.Y = boundObject.Top;
					elementScanCriteria.IncludeOnlyWithinRange(ref range3d);
					ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(elementScanCriteria);
					if (elementEnumerator == null)
					{
						result = new ArrayList();
					}
					else
					{
						while (elementEnumerator.MoveNext())
						{
							Element elem = elementEnumerator.Current;
							BoundObject boundElement = boundEllement.GetBoundElement(elem);
							if (DoiTuongChinh.ID != elementEnumerator.Current.ID && boundEllement.KiemTraDoiTuongNamTrongVungBao(boundObject, boundElement))
							{
								arrayList.Add(elementEnumerator.Current);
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

		// Token: 0x06000021 RID: 33 RVA: 0x00007430 File Offset: 0x00005630
		private bool LayMauDoiTuong(Element elem, ref Color Mau)
		{
			bool result;
			try
			{
				if (elem.Type == MsdElementType.CellHeader)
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
					if (this.LaMauDich(Mau))
					{
						return true;
					}
					if (this.LaMauTa(Mau))
					{
						return true;
					}
					ElementEnumerator subElements = elem.AsCellElement().GetSubElements();
					ArrayList arrayList = new ArrayList();
					while (subElements.MoveNext())
					{
						Element element = subElements.Current;
						arrayList.Add(element.Color);
						int color2 = subElements.Current.Color;
						ColorTable colorTable2 =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
						int colorAtIndex2 = colorTable2.GetColorAtIndex(color2);
						byte[] bytes2 = BitConverter.GetBytes(colorAtIndex2);
						if (!BitConverter.IsLittleEndian)
						{
							Array.Reverse(bytes2);
						}
						byte red2 = bytes2[0];
						byte green2 = bytes2[1];
						byte blue2 = bytes2[2];
						Mau = Color.FromArgb((int)red2, (int)green2, (int)blue2);
						if (this.LaMauDich(Mau))
						{
							return true;
						}
						if (this.LaMauTa(Mau))
						{
							return true;
						}
					}
				}
				else
				{
					int color2 = elem.Color;
					ColorTable colorTable2 =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
					int colorAtIndex2 = colorTable2.GetColorAtIndex(color2);
					byte[] bytes2 = BitConverter.GetBytes(colorAtIndex2);
					if (!BitConverter.IsLittleEndian)
					{
						Array.Reverse(bytes2);
					}
					byte red2 = bytes2[0];
					byte green2 = bytes2[1];
					byte blue2 = bytes2[2];
					Mau = Color.FromArgb((int)red2, (int)green2, (int)blue2);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00007668 File Offset: 0x00005868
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

		// Token: 0x06000023 RID: 35 RVA: 0x00007700 File Offset: 0x00005900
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
							if (elementEnumerator.Current.AsTextElement().Text.Length <= 2)
							{
								if (checkData.CheckNumber(elementEnumerator.Current.AsTextElement().Text) || elementEnumerator.Current.AsTextElement().Text.Length <= 2)
								{
									PhienHieu = elementEnumerator.Current.AsTextElement().Text;
									IdPhienHieu = elementEnumerator.Current.ID;
									flag = true;
									break;
								}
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

		// Token: 0x06000024 RID: 36 RVA: 0x00007894 File Offset: 0x00005A94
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

		// Token: 0x06000025 RID: 37 RVA: 0x00007940 File Offset: 0x00005B40
		private bool LayThongTinTrongDoiTuong3D(Element elem, ref string TenCell, ref long IdPhienHieu, ref string PhienHieu, ref Color MauDem)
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
						IdPhienHieu = 0L;
						while (subElements2.MoveNext())
						{
							Element element = subElements2.Current;
							MsdElementType type = element.Type;
							if (type != MsdElementType.CellHeader)
							{
								if (type == MsdElementType.Text)
								{
									PhienHieu = subElements2.Current.AsTextElement().Text;
									IdPhienHieu = subElements2.Current.ID;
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
						if (IdPhienHieu == 0L && num <= 2)
						{
							ArrayList arrayList = this.LayDoiTuongDemMau(elem);
							if (arrayList != null && arrayList.Count > 0)
							{
								for (int i = 0; i < arrayList.Count; i++)
								{
									if (((Element)arrayList[i]).Type == MsdElementType.Text && ((Element)arrayList[i]).AsTextElement().Text.Length <= 2)
									{
										IdPhienHieu = ((Element)arrayList[i]).ID;
										PhienHieu = ((Element)arrayList[i]).AsTextElement().Text;
										return true;
									}
								}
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

		// Token: 0x06000026 RID: 38 RVA: 0x00007BB4 File Offset: 0x00005DB4
		public bool ReadInfo(string filename, ref ArrayList arrinfo)
		{
			FrmWait frmWait = new FrmWait();
			bool result;
			try
			{
				FileStream fileStream = File.OpenRead(filename);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileStream);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				ArrayList arrayList = new ArrayList();
				arrinfo = new ArrayList();
				frmWait.Text = "Xin hãy đợi, chương trình đang đọc dữ liệu trừ file";
				if (this.showdialogwait)
				{
					frmWait.Show( StaticObjects.DefineObject.handleWait);
				}
				frmWait.Init(childNodes.Count + 1);
				int num = 0;
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.Name.Trim() == "InfomationObject3D")
					{
						MasterElement3D masterElement3D = new MasterElement3D();
						masterElement3D.XMLToObject(xmlNode.InnerXml.Replace("\r\n", ""));
						arrinfo.Add(masterElement3D);
						num++;
						frmWait.SetValue(num);
					}
				}
				fileStream.Close();
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = true;
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00007D50 File Offset: 0x00005F50
		public bool WriteInfo(string filename, ArrayList arrinfo)
		{
			FrmWait frmWait = new FrmWait();
			frmWait.Text = "Xin hãy đợi, chương trình đang lưu file thông tin của các đối tượng 3D";
			frmWait.Init(arrinfo.Count + 1);
			if (this.showdialogwait)
			{
				frmWait.Show( StaticObjects.DefineObject.handleWait);
			}
			bool result;
			try
			{
				try
				{
					if (File.Exists(filename))
					{
						File.Delete(filename);
					}
				}
				catch (Exception ex) { Console.WriteLine(ex.Message); }
				using (XmlWriter xmlWriter = XmlWriter.Create(filename))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("InfomationObject3Ds");
					int num = 0;
					for (int i = 0; i < arrinfo.Count; i++)
					{
						xmlWriter.WriteStartElement("InfomationObject3D");
						xmlWriter.WriteRaw(((MasterElement3D)arrinfo[i]).ExportToXML());
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
					num++;
					frmWait.SetValue(num);
				}
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = true;
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00007EB0 File Offset: 0x000060B0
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

		// Token: 0x06000029 RID: 41 RVA: 0x00007FB8 File Offset: 0x000061B8
		public void ShowObjectSlyLine(bool CreateNew)
		{
			try
			{
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".3D"
				});
				text2 = text2.Replace("\\\\", "\\");
				if (this.Object3ds != null && this.Object3ds.Count > 0)
				{
					if (CreateNew)
					{
						this.DeleteAllNode();
					}
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < this.Object3ds.Count; i++)
					{
						MasterElement3D masterElement3D = new MasterElement3D();
						masterElement3D = (this.Object3ds[i] as MasterElement3D);
						InfomationObject3DSkyLine infomationObject3DSkyLine = new InfomationObject3DSkyLine();
						infomationObject3DSkyLine.ChuyenTuMasterElementSangSkyLine(masterElement3D,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone,  StaticObjects.DefineObject.TrungBinhLechX,  StaticObjects.DefineObject.TrungBinhLechY);
						if (masterElement3D.Object3D == 1 || masterElement3D.Object3D == 2)
						{
							string text3 = this.CreateObject3D(infomationObject3DSkyLine.FileImage, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.Origin, infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.boundelement, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.PhienHieuDonVi, masterElement3D);
							if (text3 != null && text3.Trim() != "")
							{
								infomationObject3DSkyLine.IdObject = text3;
							}
						}
						else if (masterElement3D.Object3D == 0)
						{
							string text3 = this.CreateObject2D(infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.ElementType, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.FileImage, masterElement3D);
							if (text3 != null && text3.Trim() != "")
							{
								infomationObject3DSkyLine.IdObject = text3;
							}
						}
						else
						{
							string text3 = this.CreateObject3D(infomationObject3DSkyLine.FileImage, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.Origin, infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.boundelement, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.PhienHieuDonVi, masterElement3D);
							if (text3 != null && text3.Trim() != "")
							{
								infomationObject3DSkyLine.IdObject = text3;
							}
						}
						arrayList.Add(infomationObject3DSkyLine);
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000082E8 File Offset: 0x000064E8
		private bool DeleteAllNode()
		{
			bool result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
				for (;;)
				{
					string nextItem = sgworld.ProjectTree.GetNextItem(string.Empty, ItemCode.ROOT);
					if (nextItem == null || nextItem.Trim() == "")
					{
						break;
					}
					sgworld.ProjectTree.DeleteItem(nextItem);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00008364 File Offset: 0x00006564
		private string CreateObject2D(long ElementId, string ElementType, int DichTa, BoundObject boundobject, string fileimage, MasterElement3D ObjectInfo)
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
				string text = this.GeometryPolygon(ElementId, array, Color.FromArgb(255, 255, 255), Color.FromArgb(0, 0, 0), fileimage, nhom, elementName, ObjectInfo);
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00008560 File Offset: 0x00006760
		private string CreateObject3D(string fileimage, int DichTa, Point3d Origin, long ElementId, BoundObject boundelement, BoundObject boundobject, string phienhieu, MasterElement3D ObjectInfo)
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
				else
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
				terrainLabel.set_ClientData("IdElement", ElementId.ToString());
				terrainLabel.set_ClientData("ObjectInfo", ObjectInfo.ExportToXML());
				result = terrainLabel.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00008884 File Offset: 0x00006A84
		public string CreateObject3D_TaoHieuUng(IPosition65 cPos)
		{
			string result;
			try
			{
				SGWorld65 sgworld = new SGWorld65Class();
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
				labelStyle.PivotAlignment = "Center, Center";
				labelStyle.ShowTextBehavior = ShowTextOptions.SHOW_TEXT_ALWAYS;
				labelStyle.TextOnImage = true;
				IColor65 textColor = labelStyle.TextColor;
				string tenNhom = "Các đối tượng khác\\Rotation";
				string groupID = "";
				if (!this.KiemTraNhom(tenNhom, ref groupID))
				{
					this.TaoNhom(tenNhom, "", ref groupID);
				}
				ITerrainLabel65 terrainLabel = sgworld.Creator.CreateTextLabel(cPos, "     ", labelStyle, groupID, "");
				terrainLabel.Terrain.DrawOrder = 0.0;
				result = terrainLabel.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000089EC File Offset: 0x00006BEC
		private string GeometryPolygon(long idElem, Point3d[] points, Color LineColor, Color FillColor, string FillImage, string Nhom, string ElementName, MasterElement3D ObjectInfo)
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
				terrainPolygon.set_ClientData("IdElement", idElem.ToString());
				terrainPolygon.set_ClientData("ObjectInfo", ObjectInfo.ExportToXML());
				result = terrainPolygon.ID;
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00008BE4 File Offset: 0x00006DE4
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

		// Token: 0x06000030 RID: 48 RVA: 0x00008D48 File Offset: 0x00006F48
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

		// Token: 0x06000031 RID: 49 RVA: 0x00008EDC File Offset: 0x000070DC
		public bool CapNhat()
		{
			bool result;
			try
			{
				ArrayList arrayList = new ArrayList();
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".3D"
				});
				text2 = text2.Replace("\\\\", "\\");
				if (!this.ReadInfo(text2, ref this.Object3ds))
				{
					result = false;
				}
				else if (this.Object3ds == null || this.Object3ds.Count <= 0)
				{
					result = false;
				}
				else
				{
					this.GetElementsUpdate(ref this.Object3ds, ref arrayList);
					if (arrayList != null && arrayList.Count > 0)
					{
						this.ElementsToInfo3D(arrayList, ref this.Object3ds);
						this.WriteInfo(text2, this.Object3ds);
					}
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00009090 File Offset: 0x00007290
		public bool CapNhat_CacDoiTuongDaChon()
		{
			bool result;
			try
			{
				ArrayList allColorAndIdElement = this.GetAllColorAndIdElement( StaticObjects.DefineObject.MicroApp, true);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".3D"
				});
				text2 = text2.Replace("\\\\", "\\");
				if (!this.ReadInfo(text2, ref this.Object3ds))
				{
					result = false;
				}
				else
				{
					if (this.Object3ds == null)
					{
						this.Object3ds = new ArrayList();
					}
					if (allColorAndIdElement != null && allColorAndIdElement.Count > 0)
					{
						this.ElementsToInfo3D(allColorAndIdElement, ref this.Object3ds);
						this.WriteInfo(text2, this.Object3ds);
					}
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00009234 File Offset: 0x00007434
		public bool CapNhat_CacDoiTuongDaChon(ArrayList IdElems)
		{
			bool result;
			try
			{
				ArrayList allColorAndIdElement = this.GetAllColorAndIdElement( StaticObjects.DefineObject.MicroApp, IdElems);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".3D"
				});
				text2 = text2.Replace("\\\\", "\\");
				this.Object3ds = new ArrayList();
				if (allColorAndIdElement != null && allColorAndIdElement.Count > 0)
				{
					this.ElementsToInfo3D(allColorAndIdElement, ref this.Object3ds);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000939C File Offset: 0x0000759C
		public bool GetElementsUpdate(ref ArrayList elems, ref ArrayList elemsupdate)
		{
			FrmWait frmWait = new FrmWait();
			bool result;
			try
			{
				frmWait.Text = "Xin hãy đợi, chương trình đang kiểm tra các đối tượng";
				elems.Sort(new SortMasterElement3D());
				elemsupdate = new ArrayList();
				ArrayList arrayList = new ArrayList();
				ElementEnumerator elementEnumerator =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.Scan(null);
				while (elementEnumerator.MoveNext())
				{
					if (elementEnumerator.Current.Type == MsdElementType.Arc || elementEnumerator.Current.Type == MsdElementType.BsplineBoundary || elementEnumerator.Current.Type == MsdElementType.BsplineCurve || elementEnumerator.Current.Type == MsdElementType.BsplineSurface || elementEnumerator.Current.Type == MsdElementType.CellHeader || elementEnumerator.Current.Type == MsdElementType.ComplexShape || elementEnumerator.Current.Type == MsdElementType.ComplexString || elementEnumerator.Current.Type == MsdElementType.Cone || elementEnumerator.Current.Type == MsdElementType.Conic || elementEnumerator.Current.Type == MsdElementType.Curve || elementEnumerator.Current.Type == MsdElementType.Ellipse || elementEnumerator.Current.Type == MsdElementType.Line || elementEnumerator.Current.Type == MsdElementType.LineString || elementEnumerator.Current.Type == MsdElementType.MultiLine || elementEnumerator.Current.Type == MsdElementType.PointString || elementEnumerator.Current.Type == MsdElementType.Shape || elementEnumerator.Current.Type == MsdElementType.SharedCell || elementEnumerator.Current.Type == MsdElementType.Surface || elementEnumerator.Current.Type == MsdElementType.Text || elementEnumerator.Current.Type == MsdElementType.TextNode)
					{
						arrayList.Add(elementEnumerator.Current.ID);
					}
				}
				frmWait.Init(arrayList.Count + arrayList.Count + elems.Count + 1);
				int value = arrayList.Count + arrayList.Count + elems.Count + 1;
				int num = 0;
				if (this.showdialogwait)
				{
					frmWait.Show( StaticObjects.DefineObject.handleWait);
				}
				arrayList.Sort();
				for (int i = elems.Count - 1; i >= 0; i--)
				{
					bool flag = false;
					int num2 = 0;
					ArrayList arrayList2 = new ArrayList();
					for (int j = 0; j < arrayList.Count; j++)
					{
						if (((MasterElement3D)elems[i]).Id == (long)arrayList[j])
						{
							flag = true;
							arrayList2.Add(arrayList[j]);
							arrayList.RemoveAt(j);
							j--;
						}
						for (int k = 0; k < ((MasterElement3D)elems[i]).SlaverElement.Count; k++)
						{
							if (((SlaverElement3D)((MasterElement3D)elems[i]).SlaverElement[k]).Id == (long)arrayList[j])
							{
								num2++;
								arrayList2.Add(arrayList[j]);
								arrayList.RemoveAt(j);
								j--;
								break;
							}
						}
						if (flag && num2 == ((MasterElement3D)elems[i]).SlaverElement.Count)
						{
							break;
						}
					}
					if (!flag || num2 != ((MasterElement3D)elems[i]).SlaverElement.Count)
					{
						elems.RemoveAt(i);
						for (int k = 0; k < arrayList2.Count; k++)
						{
							Color color = default(Color);
							ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num3 = (long)arrayList2[k];
							this.LayMauDoiTuong(activeModelReference.GetElementByID(ref num3), ref color);
							if (color.ToArgb() != 0)
							{
								elemsupdate.Add(new IdAndColorElement((long)arrayList2[k], color));
							}
							else
							{
								try
								{
									ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
									num3 = (long)arrayList2[k];
									int color2 = activeModelReference2.GetElementByID(ref num3).Color;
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
									elemsupdate.Add(new IdAndColorElement((long)arrayList2[k], color));
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
							}
						}
					}
					num++;
					frmWait.SetValue(num);
				}
				for (int i = 0; i < arrayList.Count; i++)
				{
					Color color = default(Color);
					ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
					long num3 = (long)arrayList[i];
					this.LayMauDoiTuong(activeModelReference3.GetElementByID(ref num3), ref color);
					if (color.ToArgb() != 0)
					{
						elemsupdate.Add(new IdAndColorElement((long)arrayList[i], color));
					}
					else
					{
						try
						{
							ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							num3 = (long)arrayList[i];
							int color2 = activeModelReference4.GetElementByID(ref num3).Color;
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
							elemsupdate.Add(new IdAndColorElement((long)arrayList[i], color));
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
					}
					num++;
					frmWait.SetValue(num);
				}
				for (int i = elems.Count - 1; i >= 0; i--)
				{
					ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
					long num3 = ((MasterElement3D)elems[i]).Id;
					Element elementByID = activeModelReference5.GetElementByID(ref num3);
					if (!this.KiemTraHaiDoiTuong(elementByID, elems[i], true))
					{
						Color color = default(Color);
						this.LayMauDoiTuong(elementByID, ref color);
						if (color.ToArgb() != 0)
						{
							elemsupdate.Add(new IdAndColorElement(elementByID.ID, color));
						}
						else
						{
							try
							{
								int color2 = elementByID.Color;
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
								elemsupdate.Add(new IdAndColorElement(elementByID.ID, color));
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
						}
						for (int j = 0; j < ((MasterElement3D)elems[i]).SlaverElement.Count; j++)
						{
							ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							num3 = ((SlaverElement3D)((MasterElement3D)elems[i]).SlaverElement[j]).Id;
							Element elementByID2 = activeModelReference6.GetElementByID(ref num3);
							this.LayMauDoiTuong(elementByID, ref color);
							if (color.ToArgb() != 0)
							{
								elemsupdate.Add(new IdAndColorElement(elementByID2.ID, color));
							}
							else
							{
								try
								{
									int color2 = elementByID2.Color;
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
									elemsupdate.Add(new IdAndColorElement(elementByID2.ID, color));
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
							}
						}
						elems.RemoveAt(i);
					}
					else
					{
						bool flag2 = false;
						for (int j = 0; j < ((MasterElement3D)elems[i]).SlaverElement.Count; j++)
						{
							ModelReference activeModelReference7 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							num3 = ((SlaverElement3D)((MasterElement3D)elems[i]).SlaverElement[j]).Id;
							Element elementByID2 = activeModelReference7.GetElementByID(ref num3);
							if (!this.KiemTraHaiDoiTuong(elementByID2, ((MasterElement3D)elems[i]).SlaverElement[j], false))
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							Color color = default(Color);
							this.LayMauDoiTuong(elementByID, ref color);
							if (color.ToArgb() != 0)
							{
								elemsupdate.Add(new IdAndColorElement(elementByID.ID, color));
							}
							else
							{
								try
								{
									int color2 = elementByID.Color;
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
									elemsupdate.Add(new IdAndColorElement(elementByID.ID, color));
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
							}
							for (int j = 0; j < ((MasterElement3D)elems[i]).SlaverElement.Count; j++)
							{
								ModelReference activeModelReference8 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
								num3 = ((SlaverElement3D)((MasterElement3D)elems[i]).SlaverElement[j]).Id;
								Element elementByID2 = activeModelReference8.GetElementByID(ref num3);
								this.LayMauDoiTuong(elementByID, ref color);
								if (color.ToArgb() != 0)
								{
									elemsupdate.Add(new IdAndColorElement(elementByID2.ID, color));
								}
								else
								{
									try
									{
										int color2 = elementByID2.Color;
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
										elemsupdate.Add(new IdAndColorElement(elementByID2.ID, color));
									}
									catch (Exception ex) { Console.WriteLine(ex.Message); }
								}
							}
							elems.RemoveAt(i);
							break;
						}
					}
					num++;
					frmWait.SetValue(num);
				}
				frmWait.SetValue(value);
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = true;
			}
			catch
			{
				if (this.showdialogwait)
				{
					frmWait.ExitProg();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00009FE8 File Offset: 0x000081E8
		public bool KiemTraHaiDoiTuong(Element _elem1, object _elem2, bool doituongchinh)
		{
			bool result;
			try
			{
				if (doituongchinh)
				{
					MasterElement3D masterElement3D = _elem2 as MasterElement3D;
					BoundEllement boundEllement = new BoundEllement();
					BoundObject boundElement = boundEllement.GetBoundElement(_elem1);
					if (Math.Abs(boundElement.Buttom - masterElement3D.Bound.Buttom) > 1.0 || Math.Abs(boundElement.Left - masterElement3D.Bound.Left) > 1.0 || Math.Abs(boundElement.Right - masterElement3D.Bound.Right) > 1.0 || Math.Abs(boundElement.Top - masterElement3D.Bound.Top) > 1.0)
					{
						result = false;
					}
					else if (masterElement3D.LineWeight != (double)_elem1.LineWeight && masterElement3D.LineWeight < 0.0 && _elem1.LineWeight != 0)
					{
						result = false;
					}
					else if (masterElement3D.Color != _elem1.Color)
					{
						result = false;
					}
					else
					{
						try
						{
							if (masterElement3D.LineStyle != _elem1.LineStyle.Name && masterElement3D.LineStyle == "" && _elem1.LineStyle.Name != "ByLevel")
							{
								return false;
							}
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
						result = true;
					}
				}
				else
				{
					SlaverElement3D slaverElement3D = _elem2 as SlaverElement3D;
					BoundEllement boundEllement = new BoundEllement();
					BoundObject boundElement = boundEllement.GetBoundElement(_elem1);
					if (Math.Abs(boundElement.Buttom - slaverElement3D.Bound.Buttom) > 1.0 || Math.Abs(boundElement.Left - slaverElement3D.Bound.Left) > 1.0 || Math.Abs(boundElement.Right - slaverElement3D.Bound.Right) > 1.0 || Math.Abs(boundElement.Top - slaverElement3D.Bound.Top) > 1.0)
					{
						result = false;
					}
					else if (slaverElement3D.LineWeight != (double)_elem1.LineWeight && slaverElement3D.LineWeight < 0.0 && _elem1.LineWeight != 0)
					{
						result = false;
					}
					else if (slaverElement3D.Color != _elem1.Color)
					{
						result = false;
					}
					else
					{
						try
						{
							if (slaverElement3D.LineStyle != _elem1.LineStyle.Name && slaverElement3D.LineStyle == "" && _elem1.LineStyle.Name != "ByLevel")
							{
								return false;
							}
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400000A RID: 10
		public string ThuMucChuaFileAnh = "";

		// Token: 0x0400000B RID: 11
		public ArrayList Object3ds = new ArrayList();

		// Token: 0x0400000C RID: 12
		public bool showdialogwait = false;

		// Token: 0x0400000D RID: 13
		public bool IsUpdate = false;
	}
}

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
	// Token: 0x02000004 RID: 4
	public class ConvertElementTo3DObject
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00009FE8 File Offset: 0x000081E8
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

		// Token: 0x06000038 RID: 56 RVA: 0x0000A35C File Offset: 0x0000855C
		private bool UpdateElement3D(MasterElement3D oldelem, ref MasterElement3D newelem)
		{
			bool result;
			try
			{
				newelem = new MasterElement3D();
				if (oldelem.Object3D == 1)
				{
					Element element = null;
					ArrayList arrayList = new ArrayList();
					try
					{
						ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
						long id = oldelem.Id;
						element = activeModelReference.GetElementByID(ref id);
						for (int i = 0; i < oldelem.SlaverElement.Count; i++)
						{
							ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							id = ((SlaverElement3D)oldelem.SlaverElement[i]).Id;
							Element elementByID = activeModelReference2.GetElementByID(ref id);
							arrayList.Add(elementByID);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					if (element != null)
					{
						if (oldelem.SlaverElement.Count != arrayList.Count)
						{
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

		// Token: 0x06000039 RID: 57 RVA: 0x0000A464 File Offset: 0x00008664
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

		// Token: 0x0600003A RID: 58 RVA: 0x0000B0B0 File Offset: 0x000092B0
		public bool UpdateElements3D()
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

		// Token: 0x0600003B RID: 59 RVA: 0x0000B264 File Offset: 0x00009464
		public void UpdateElements3D_AutoUpdate1()
		{
			try
			{
				this.IsUpdate = true;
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
				string empty = string.Empty;
				string empty2 = string.Empty;
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".fly"
				});
				text2 = text2.Replace("\\\\", "\\");
				string text3 =  StaticObjects.DefineObject.DirectoryInstall + "\\tempfly.fly";
				text3 = text3.Replace("\\\\", "\\");
				if (!Directory.Exists( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text))
				{
					Directory.CreateDirectory( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text);
				}
				if (!File.Exists(text2))
				{
					File.Copy(text3, text2, true);
				}
				ElementMicroStationToObjectSkyLine elementMicroStationToObjectSkyLine = new ElementMicroStationToObjectSkyLine();
				string text4 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".Zone"
				});
				text4 = text4.Replace("\\\\", "\\");
				string text5 =  StaticObjects.DefineObject.DirectoryInstall + "\\LechToaDo.Zone";
				text5 = text5.Replace("\\\\", "\\");
				if (!File.Exists(text4))
				{
					File.Copy(text5, text4, true);
				}
				elementMicroStationToObjectSkyLine.MoFileDoLech(text4);
				 StaticObjects.DefineObject.Zone = elementMicroStationToObjectSkyLine.zone;
				 StaticObjects.DefineObject.KinhTuyenTruc = elementMicroStationToObjectSkyLine.kinhtuyen;
				 StaticObjects.DefineObject.TrungBinhLechX = elementMicroStationToObjectSkyLine.LechTrungBinhX;
				 StaticObjects.DefineObject.TrungBinhLechY = elementMicroStationToObjectSkyLine.LechTrungBinhY;
				if (!this.UpdateElements3D())
				{
					this.ElementsToInfo3D();
				}
				this.IsUpdate = false;
			}
			catch
			{
				this.IsUpdate = false;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000B524 File Offset: 0x00009724
		public void UpdateElements3D_AutoUpdate()
		{
			try
			{
				this.IsUpdate = true;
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
					".Zone"
				});
				text2 = text2.Replace("\\\\", "\\");
				string text3 =  StaticObjects.DefineObject.DirectoryInstall + "\\LechToaDo.Zone";
				text3 = text3.Replace("\\\\", "\\");
				if (!File.Exists(text2))
				{
					File.Copy(text3, text2, true);
				}
				ElementMicroStationToObjectSkyLine elementMicroStationToObjectSkyLine = new ElementMicroStationToObjectSkyLine();
				elementMicroStationToObjectSkyLine.MoFileDoLech(text2);
				 StaticObjects.DefineObject.Zone = elementMicroStationToObjectSkyLine.zone;
				 StaticObjects.DefineObject.KinhTuyenTruc = elementMicroStationToObjectSkyLine.kinhtuyen;
				 StaticObjects.DefineObject.TrungBinhLechX = elementMicroStationToObjectSkyLine.LechTrungBinhX;
				 StaticObjects.DefineObject.TrungBinhLechY = elementMicroStationToObjectSkyLine.LechTrungBinhY;
				string text4 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".3D"
				});
				text4 = text4.Replace("\\\\", "\\");
				if (!this.ReadInfo(text4, ref this.Object3ds))
				{
					this.ElementsToInfo3D();
				}
				else if (this.Object3ds == null || this.Object3ds.Count <= 0)
				{
					this.ElementsToInfo3D();
				}
				else
				{
					this.GetElementsUpdate(ref this.Object3ds, ref arrayList);
					if (arrayList != null && arrayList.Count > 0)
					{
						this.ElementsToInfo3D(arrayList, ref this.Object3ds);
						this.WriteInfo(text4, this.Object3ds);
					}
				}
				this.IsUpdate = false;
			}
			catch
			{
				this.IsUpdate = false;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000B7DC File Offset: 0x000099DC
		public bool AllElementToImage()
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
				if (File.Exists(text2))
				{
					ArrayList arrayList = new ArrayList();
					if (!this.ReadInfo(text2, ref arrayList))
					{
						return false;
					}
					if (arrayList == null || arrayList.Count <= 0)
					{
						return false;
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

		// Token: 0x0600003E RID: 62 RVA: 0x0000B94C File Offset: 0x00009B4C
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

		// Token: 0x0600003F RID: 63 RVA: 0x0000BB10 File Offset: 0x00009D10
		private bool ChuyenDoiTuongThanhAnh(long Id, Element masterelement)
		{
			bool result;
			try
			{
				ElementToImage elementToImage = new ElementToImage();
				result = elementToImage.ExportElementToImage(masterelement, this.ThuMucChuaFileAnh, Id.ToString());
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000BB54 File Offset: 0x00009D54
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
					if (this.LaMauDen(mauchinh))
					{
						if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, Color.Black, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh))
						{
							return true;
						}
					}
					else if (cellToGif.ConvertCellToGif(cellname, elem.ID, Color.Red, Color.Red, Color.FromArgb(255, 180, 0), maudem, this.ThuMucChuaFileAnh))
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

		// Token: 0x06000041 RID: 65 RVA: 0x0000BCC8 File Offset: 0x00009EC8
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

		// Token: 0x06000042 RID: 66 RVA: 0x0000BE44 File Offset: 0x0000A044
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
					if (arrayList != null && arrayList.Count == 1)
					{
						Mau = (Color)arrayList[0];
						return true;
					}
					if (arrayList == null || arrayList.Count <= 1)
					{
						return false;
					}
					int r = (int)((Color)arrayList[0]).R;
					int g = (int)((Color)arrayList[0]).G;
					int b = (int)((Color)arrayList[0]).B;
					Mau = Color.FromArgb(r / arrayList.Count, g / arrayList.Count, b / arrayList.Count);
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

		// Token: 0x06000043 RID: 67 RVA: 0x00007668 File Offset: 0x00005868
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

		// Token: 0x06000044 RID: 68 RVA: 0x0000C134 File Offset: 0x0000A334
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

		// Token: 0x06000045 RID: 69 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		public ArrayList GetAllColorAndIdElement(Bentley.Interop.MicroStationDGN.Application MicroApp)
		{
			FrmWait frmWait = new FrmWait();
			ArrayList result;
			try
			{
				frmWait.Text = "Xin hãy đợi, chương trình đang lấy thông tin về màu sắc của đối tượng";
				ElementEnumerator elementEnumerator = MicroApp.ActiveModelReference.Scan(null);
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
				ElementEnumerator selectedElements = MicroApp.ActiveModelReference.GetSelectedElements();
				int num2 = 0;
				while (selectedElements.MoveNext())
				{
					Color color = default(Color);
					if (selectedElements.Current.Type == MsdElementType.Arc || selectedElements.Current.Type == MsdElementType.BsplineBoundary || selectedElements.Current.Type == MsdElementType.BsplineCurve || selectedElements.Current.Type == MsdElementType.BsplineSurface || selectedElements.Current.Type == MsdElementType.CellHeader || selectedElements.Current.Type == MsdElementType.ComplexShape || selectedElements.Current.Type == MsdElementType.ComplexString || selectedElements.Current.Type == MsdElementType.Cone || selectedElements.Current.Type == MsdElementType.Conic || selectedElements.Current.Type == MsdElementType.Curve || selectedElements.Current.Type == MsdElementType.Ellipse || selectedElements.Current.Type == MsdElementType.Line || selectedElements.Current.Type == MsdElementType.LineString || selectedElements.Current.Type == MsdElementType.MultiLine || selectedElements.Current.Type == MsdElementType.PointString || selectedElements.Current.Type == MsdElementType.Shape || selectedElements.Current.Type == MsdElementType.SharedCell || selectedElements.Current.Type == MsdElementType.Surface || selectedElements.Current.Type == MsdElementType.Text || selectedElements.Current.Type == MsdElementType.TextNode)
					{
						this.LayMauDoiTuong(selectedElements.Current, ref color);
						if (color.ToArgb() != 0)
						{
							arrayList.Add(new IdAndColorElement(selectedElements.Current.ID, color));
						}
						else
						{
							try
							{
								int color2 = selectedElements.Current.Color;
								ColorTable colorTable = MicroApp.ActiveDesignFile.ExtractColorTable();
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
								arrayList.Add(new IdAndColorElement(selectedElements.Current.ID, color));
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

		// Token: 0x06000046 RID: 70 RVA: 0x0000C52C File Offset: 0x0000A72C
		public bool ChuyenNhanh()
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
				ArrayList allColorAndIdElement = this.GetAllColorAndIdElement( StaticObjects.DefineObject.MicroApp);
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
						this.Object3ds.Sort(new SortMasterElement3D());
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
						this.WriteInfo(text2, this.Object3ds);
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

		// Token: 0x06000047 RID: 71 RVA: 0x0000C788 File Offset: 0x0000A988
		public bool ElementsToInfo3D()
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
				ArrayList allColorAndIdElement = this.GetAllColorAndIdElement( StaticObjects.DefineObject.MicroApp);
				if (allColorAndIdElement == null || allColorAndIdElement.Count <= 0)
				{
					result = false;
				}
				else
				{
					this.Object3ds = this.ElementsToInfo3D(allColorAndIdElement);
					this.Object3ds.Sort(new SortMasterElement3D());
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
					this.WriteInfo(text2, this.Object3ds);
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000C970 File Offset: 0x0000AB70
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
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone);
				result = new BoundObject(array2[0].X -  StaticObjects.DefineObject.TrungBinhLechX, array2[0].Y -  StaticObjects.DefineObject.TrungBinhLechY, array2[2].X -  StaticObjects.DefineObject.TrungBinhLechX, array2[2].Y -  StaticObjects.DefineObject.TrungBinhLechY);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000CB00 File Offset: 0x0000AD00
		public void ShowObjectSlyLine(ArrayList allobject)
		{
			try
			{
				if (allobject != null && allobject.Count > 0)
				{
					this.DeleteAllNode();
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < allobject.Count; i++)
					{
						MasterElement3D masterElement3D = new MasterElement3D();
						masterElement3D = (allobject[i] as MasterElement3D);
						InfomationObject3DSkyLine infomationObject3DSkyLine = new InfomationObject3DSkyLine();
						infomationObject3DSkyLine.ChuyenTuMasterElementSangSkyLine(masterElement3D,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone,  StaticObjects.DefineObject.TrungBinhLechX,  StaticObjects.DefineObject.TrungBinhLechY);
						if (masterElement3D.Object3D == 1 || masterElement3D.Object3D == 2)
						{
							string text = this.CreateObject3D(infomationObject3DSkyLine.FileImage, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.Origin, infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.boundelement, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.PhienHieuDonVi, masterElement3D);
							if (text != null && text.Trim() != "")
							{
								infomationObject3DSkyLine.IdObject = text;
							}
						}
						else
						{
							string text = this.CreateObject2D(infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.ElementType, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.FileImage, masterElement3D);
							if (text != null && text.Trim() != "")
							{
								infomationObject3DSkyLine.IdObject = text;
							}
						}
						arrayList.Add(infomationObject3DSkyLine);
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000CC90 File Offset: 0x0000AE90
		public void ShowObjectSlyLine()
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
					this.DeleteAllNode();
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

		// Token: 0x0600004B RID: 75 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public ArrayList ElementsToInfo3D(ArrayList elems)
		{
			FrmWait frmWait = new FrmWait();
			frmWait.Text = "Xin hãy đợi, chương trình đang chuyển từ MicroStation sang 3D";
			frmWait.Init(elems.Count + 1);
			if (this.showdialogwait)
			{
				frmWait.Show( StaticObjects.DefineObject.handleWait);
			}
			ArrayList result;
			try
			{
				if (elems != null && elems.Count > 0)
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
					int num = arrayList.Count - 1;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					IL_EF4:
					while (arrayList.Count > 0)
					{
						num2 = 0;
						num = arrayList.Count - 1;
						while (arrayList.Count > 0)
						{
							if (num >= arrayList.Count)
							{
								num = arrayList.Count - 1;
							}
							if (num < 0)
							{
								IL_ED6:
								if (num3 == arrayList.Count)
								{
									goto IL_EFC;
								}
								num3 = arrayList.Count;
								goto IL_EF4;
							}
							else
							{
								ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
								long num6 = ((IdAndColorElement)arrayList[num]).Id;
								Element elementByID = activeModelReference.GetElementByID(ref num6);
								if (this.LaMauDichTa(((IdAndColorElement)arrayList[num]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
								{
									BoundObject boundObject = new BoundObject();
									boundObject = boundEllement.GetBoundElement(elementByID);
									if (this.LaDoiTuong3D(elementByID))
									{
										if (elementByID.AsCellElement().Name != "")
										{
											string phienHieuDonVi = "";
											long num7 = 0L;
											this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num7);
											ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
											if (arrayList3 != null && arrayList3.Count > 0)
											{
												Color maudem = default(Color);
												this.LayMauDoiTuong(arrayList, ((Element)arrayList3[0]).ID, ref maudem);
												if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[num]).color, maudem))
												{
													num5++;
													frmWait.SetValue(num5);
													MasterElement3D masterElement3D = new MasterElement3D();
													masterElement3D.Bound = boundObject;
													masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
													MasterElement3D masterElement3D2 = masterElement3D;
													string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
													string str = "\\";
													num6 = elementByID.ID;
													masterElement3D2.FileImage = thuMucChuaFileAnh + str + num6.ToString() + ".gif";
													masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
													masterElement3D.Id = elementByID.ID;
													masterElement3D.Object3D = 1;
													masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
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
													arrayList.RemoveAt(num);
													masterElement3D.SlaverElement = new ArrayList();
													for (int j = 0; j < arrayList3.Count; j++)
													{
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = ((Element)arrayList3[j]).ID;
														Element elementByID2 = activeModelReference2.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													if (num7 != 0L)
													{
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														Element elementByID2 = activeModelReference3.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (num7 == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													arrayList2.Add(masterElement3D);
												}
												else
												{
													num--;
												}
											}
											else
											{
												if (num7 != 0L)
												{
													if (arrayList3 != null)
													{
														ArrayList arrayList4 = arrayList3;
														ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														arrayList4.Add(activeModelReference4.GetElementByID(ref num6));
													}
													else
													{
														arrayList3 = new ArrayList();
														ArrayList arrayList5 = arrayList3;
														ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														arrayList5.Add(activeModelReference5.GetElementByID(ref num6));
													}
												}
												Point3d point3d = default(Point3d);
												if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref point3d))
												{
													num5++;
													frmWait.SetValue(num5);
													MasterElement3D masterElement3D = new MasterElement3D();
													masterElement3D.Bound = boundObject;
													masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
													MasterElement3D masterElement3D3 = masterElement3D;
													string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
													string str2 = "\\";
													num6 = elementByID.ID;
													masterElement3D3.FileImage = thuMucChuaFileAnh2 + str2 + num6.ToString() + ".png";
													masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
													masterElement3D.Id = elementByID.ID;
													masterElement3D.Object3D = 1;
													masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
													masterElement3D.Origin = default(Point3d);
													masterElement3D.PhienHieuDonVi = phienHieuDonVi;
													masterElement3D.ElementType = elementByID.Type.ToString();
													masterElement3D.Color = elementByID.Color;
													try
													{
														masterElement3D.LineWeight = (double)elementByID.LineWeight;
														masterElement3D.LineStyle = elementByID.LineStyle.Name;
													}
													catch (Exception ex) { Console.WriteLine(ex.Message); }
													arrayList.RemoveAt(num);
													masterElement3D.SlaverElement = new ArrayList();
													for (int j = 0; j < arrayList3.Count; j++)
													{
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = ((Element)arrayList3[j]).ID;
														Element elementByID2 = activeModelReference6.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													arrayList2.Add(masterElement3D);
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
											string text2 = "";
											Color maudem2 = default(Color);
											string text3 = "";
											this.LayThongTinTrongDoiTuong3D(elementByID, ref text3, ref text2, ref maudem2);
											if (this.ChuyenThanhDoiTuong3D(elementByID, text3, ((IdAndColorElement)arrayList[num]).color, maudem2))
											{
												num5++;
												frmWait.SetValue(num5);
												MasterElement3D masterElement3D = new MasterElement3D();
												masterElement3D.Bound = boundObject;
												masterElement3D.BoundAllElems = boundObject;
												MasterElement3D masterElement3D4 = masterElement3D;
												string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
												string str3 = "\\";
												num6 = elementByID.ID;
												masterElement3D4.FileImage = thuMucChuaFileAnh3 + str3 + num6.ToString() + ".gif";
												masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
												masterElement3D.Id = elementByID.ID;
												masterElement3D.Object3D = 1;
												masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
												masterElement3D.Origin = elementByID.AsCellElement().Origin;
												masterElement3D.PhienHieuDonVi = "";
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
												arrayList2.Add(masterElement3D);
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
										long num7 = 0L;
										ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
										if (num7 != 0L)
										{
											if (arrayList3 != null)
											{
												ArrayList arrayList6 = arrayList3;
												ModelReference activeModelReference7 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = num7;
												arrayList6.Add(activeModelReference7.GetElementByID(ref num6));
											}
											else
											{
												arrayList3 = new ArrayList();
												ArrayList arrayList7 = arrayList3;
												ModelReference activeModelReference8 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = num7;
												arrayList7.Add(activeModelReference8.GetElementByID(ref num6));
											}
										}
										Point3d point3d = default(Point3d);
										if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref point3d))
										{
											num5++;
											frmWait.SetValue(num5);
											MasterElement3D masterElement3D = new MasterElement3D();
											masterElement3D.Bound = boundObject;
											masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
											MasterElement3D masterElement3D5 = masterElement3D;
											string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
											string str4 = "\\";
											num6 = elementByID.ID;
											masterElement3D5.FileImage = thuMucChuaFileAnh4 + str4 + num6.ToString() + ".png";
											masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
											masterElement3D.Id = elementByID.ID;
											masterElement3D.Object3D = 0;
											masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
											masterElement3D.Origin = default(Point3d);
											masterElement3D.PhienHieuDonVi = phienHieuDonVi;
											masterElement3D.ElementType = elementByID.Type.ToString();
											masterElement3D.Color = elementByID.Color;
											try
											{
												masterElement3D.LineWeight = (double)elementByID.LineWeight;
												masterElement3D.LineStyle = elementByID.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											arrayList.RemoveAt(num);
											masterElement3D.SlaverElement = new ArrayList();
											for (int j = 0; j < arrayList3.Count; j++)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference9 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = ((Element)arrayList3[j]).ID;
												Element elementByID2 = activeModelReference9.GetElementByID(ref num6);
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
												for (int k = arrayList.Count - 1; k >= 0; k--)
												{
													if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
													{
														arrayList.RemoveAt(k);
														break;
													}
												}
											}
											arrayList2.Add(masterElement3D);
										}
										else
										{
											num--;
										}
									}
									num4++;
									if (num4 > elems.Count)
									{
										num4 = elems.Count;
									}
								}
								else
								{
									num2++;
									num--;
								}
							}
						}
						
						IL_EFC:
						num = 0;
						while (arrayList.Count > 0)
						{
							ModelReference activeModelReference10 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num6 = ((IdAndColorElement)arrayList[num]).Id;
							Element elementByID = activeModelReference10.GetElementByID(ref num6);
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							string phienHieuDonVi = "";
							long num7 = 0L;
							ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
							Point3d point3d = default(Point3d);
							if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList3, ref point3d))
							{
								num5++;
								frmWait.SetValue(num5);
								MasterElement3D masterElement3D = new MasterElement3D();
								masterElement3D.Bound = boundObject;
								masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
								MasterElement3D masterElement3D6 = masterElement3D;
								string thuMucChuaFileAnh5 = this.ThuMucChuaFileAnh;
								string str5 = "\\";
								num6 = elementByID.ID;
								masterElement3D6.FileImage = thuMucChuaFileAnh5 + str5 + num6.ToString() + ".png";
								masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
								masterElement3D.Id = elementByID.ID;
								masterElement3D.Object3D = 0;
								masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num]).color);
								masterElement3D.Origin = default(Point3d);
								masterElement3D.PhienHieuDonVi = phienHieuDonVi;
								masterElement3D.ElementType = elementByID.Type.ToString();
								masterElement3D.Color = elementByID.Color;
								try
								{
									masterElement3D.LineWeight = (double)elementByID.LineWeight;
									masterElement3D.LineStyle = elementByID.LineStyle.Name;
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
								arrayList.RemoveAt(num);
								masterElement3D.SlaverElement = new ArrayList();
								for (int j = 0; j < arrayList3.Count; j++)
								{
									SlaverElement3D slaverElement3D = new SlaverElement3D();
									ModelReference activeModelReference11 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
									num6 = ((Element)arrayList3[j]).ID;
									Element elementByID2 = activeModelReference11.GetElementByID(ref num6);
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
									for (int k = 0; k < arrayList.Count; k++)
									{
										if (((Element)arrayList3[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
										{
											arrayList.RemoveAt(k);
											break;
										}
									}
								}
								arrayList2.Add(masterElement3D);
							}
							else
							{
								arrayList.RemoveAt(num);
							}
							num4++;
							if (num4 > elems.Count)
							{
								num4 = elems.Count;
							}
						}
						arrayList2.Sort(new SortMasterElement3D());
						if (this.showdialogwait)
						{
							frmWait.ExitProg();
						}
						return arrayList2;
					}
					
				}
				result = null;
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

		// Token: 0x0600004C RID: 76 RVA: 0x0000E33C File Offset: 0x0000C53C
		public Element ElementFromRect(BoundObject bound, ArrayList DoiTuongDaChuyen, ref ArrayList arrelems, ref BoundObject thucbao, ref Point3d Origin)
		{
			Element result;
			try
			{
				ElementScanCriteria elementScanCriteria = new ElementScanCriteriaClass();
				elementScanCriteria.ExcludeAllTypes();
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
								arrelems.Add(elementEnumerator.Current);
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
							BoundObject boundElement = boundEllement.GetBoundElement((Element)arrelems[i]);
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
							array[i] = (Element)arrelems[i];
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

		// Token: 0x0600004D RID: 77 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		public ArrayList ElementsToInfo3D(ArrayList elems, BoundObject bound, double delta)
		{
			FrmWait frmWait = new FrmWait();
			frmWait.Text = "Xin hãy đợi, chương trình đang chuyển từ MicroStation sang 3D";
			frmWait.Init(elems.Count + 1);
			if (this.showdialogwait)
			{
				frmWait.Show( StaticObjects.DefineObject.handleWait);
			}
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
						long num = ((IdAndColorElement)arrayList[i]).Id;
						Element elementByID = activeModelReference.GetElementByID(ref num);
						if (this.LaMauDichTa(((IdAndColorElement)arrayList[i]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
						{
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							if (this.LaDoiTuong3D(elementByID))
							{
								if (elementByID.AsCellElement().Name != "")
								{
									string phienHieuDonVi = "";
									long num2 = 0L;
									this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num2);
									ArrayList arrayList3 = this.LayDoiTuongDemMau(elementByID, arrayList2);
									if (arrayList3 != null && arrayList3.Count > 0)
									{
										Color maudem = default(Color);
										this.LayMauDoiTuong(arrayList, ((Element)arrayList3[0]).ID, ref maudem);
										if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[i]).color, maudem, 12))
										{
											MasterElement3D masterElement3D = new MasterElement3D();
											masterElement3D.Bound = boundObject;
											masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList3);
											MasterElement3D masterElement3D2 = masterElement3D;
											string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
											string str = "\\";
											num = elementByID.ID;
											masterElement3D2.FileImage = thuMucChuaFileAnh + str + num.ToString() + ".gif";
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
												num = ((Element)arrayList3[j]).ID;
												Element elementByID2 = activeModelReference2.GetElementByID(ref num);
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
											if (num2 != 0L)
											{
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num = num2;
												Element elementByID2 = activeModelReference3.GetElementByID(ref num);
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
												for (int k = arrayList.Count - 1; k >= 0; k--)
												{
													if (num2 == ((IdAndColorElement)arrayList[k]).Id)
													{
														arrayList.RemoveAt(k);
														break;
													}
												}
											}
											arrayList2.Add(masterElement3D);
										}
									}
								}
								else
								{
									Point3d position = this.GetPosition(boundObject, elementByID.AsCellElement().Origin);
									string text2 = "";
									Color maudem2 = default(Color);
									string text3 = "";
									this.LayThongTinTrongDoiTuong3D(elementByID, ref text3, ref text2, ref maudem2);
									if (this.ChuyenThanhDoiTuong3D(elementByID, text3, ((IdAndColorElement)arrayList[i]).color, maudem2, 12))
									{
										MasterElement3D masterElement3D = new MasterElement3D();
										masterElement3D.Bound = boundObject;
										masterElement3D.BoundAllElems = boundObject;
										MasterElement3D masterElement3D3 = masterElement3D;
										string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
										string str2 = "\\";
										num = elementByID.ID;
										masterElement3D3.FileImage = thuMucChuaFileAnh2 + str2 + num.ToString() + ".gif";
										masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
										masterElement3D.Id = elementByID.ID;
										masterElement3D.Object3D = 1;
										masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[i]).color);
										masterElement3D.Origin = elementByID.AsCellElement().Origin;
										masterElement3D.PhienHieuDonVi = "";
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
										arrayList2.Add(masterElement3D);
									}
								}
							}
						}
					}
					int num3 = Convert.ToInt32(Math.Abs(bound.Right - bound.Left) / delta);
					int num4 = Convert.ToInt32(Math.Abs(bound.Top - bound.Buttom) / delta);
					for (int i = 0; i < num3 - 1; i++)
					{
						for (int l = 0; l < num4 - 1; l++)
						{
							BoundObject bound2 = new BoundObject(bound.Left + (double)i * delta, bound.Top - (double)i * delta, bound.Left + (double)i * delta + delta, bound.Top - (double)i * delta - delta);
							ArrayList arrayList4 = new ArrayList();
							BoundObject boundAllElems = new BoundObject();
							Point3d origin = default(Point3d);
							Element element = this.ElementFromRect(bound2, arrayList2, ref arrayList4, ref boundAllElems, ref origin);
							if (element != null && this.ChuyenDoiTuongThanhAnh(((Element)arrayList4[0]).ID, element))
							{
								MasterElement3D masterElement3D = new MasterElement3D();
								masterElement3D.Bound = boundEllement.GetBoundElement((Element)arrayList4[0]);
								masterElement3D.BoundAllElems = boundAllElems;
								MasterElement3D masterElement3D4 = masterElement3D;
								string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
								string str3 = "\\";
								long num = ((Element)arrayList4[0]).ID;
								masterElement3D4.FileImage = thuMucChuaFileAnh3 + str3 + num.ToString() + ".png";
								masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
								masterElement3D.Id = ((Element)arrayList4[0]).ID;
								masterElement3D.Object3D = 0;
								masterElement3D.Sort = 5;
								masterElement3D.Origin = origin;
								masterElement3D.PhienHieuDonVi = "";
								masterElement3D.ElementType = element.Type.ToString();
								masterElement3D.Color = ((Element)arrayList4[0]).Color;
								try
								{
									masterElement3D.LineWeight = (double)((Element)arrayList4[0]).LineWeight;
									masterElement3D.LineStyle = ((Element)arrayList4[0]).LineStyle.Name;
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
								masterElement3D.SlaverElement = new ArrayList();
								for (int j = 1; j < arrayList4.Count; j++)
								{
									SlaverElement3D slaverElement3D = new SlaverElement3D();
									slaverElement3D.Bound = boundEllement.GetBoundElement((Element)arrayList4[j]);
									slaverElement3D.Color = ((Element)arrayList4[j]).Color;
									slaverElement3D.Id = ((Element)arrayList4[j]).ID;
									try
									{
										slaverElement3D.LineWeight = (double)((Element)arrayList4[j]).LineWeight;
										slaverElement3D.LineStyle = ((Element)arrayList4[j]).LineStyle.Name;
									}
									catch (Exception ex) { Console.WriteLine(ex.Message); }
									masterElement3D.SlaverElement.Add(slaverElement3D);
								}
								arrayList2.Add(masterElement3D);
							}
						}
					}
					BoundObject bound3 = new BoundObject((double)num3 * delta, (double)num4 * delta, bound.Right, bound.Buttom);
					ArrayList arrayList5 = new ArrayList();
					BoundObject boundAllElems2 = new BoundObject();
					Point3d origin2 = default(Point3d);
					Element element2 = this.ElementFromRect(bound3, arrayList2, ref arrayList5, ref boundAllElems2, ref origin2);
					if (element2 != null && this.ChuyenDoiTuongThanhAnh(((Element)arrayList5[0]).ID, element2))
					{
						MasterElement3D masterElement3D = new MasterElement3D();
						masterElement3D.Bound = boundEllement.GetBoundElement((Element)arrayList5[0]);
						masterElement3D.BoundAllElems = boundAllElems2;
						MasterElement3D masterElement3D5 = masterElement3D;
						string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
						string str4 = "\\";
						long num = ((Element)arrayList5[0]).ID;
						masterElement3D5.FileImage = thuMucChuaFileAnh4 + str4 + num.ToString() + ".png";
						masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
						masterElement3D.Id = ((Element)arrayList5[0]).ID;
						masterElement3D.Object3D = 0;
						masterElement3D.Sort = 5;
						masterElement3D.Origin = origin2;
						masterElement3D.PhienHieuDonVi = "";
						masterElement3D.ElementType = element2.Type.ToString();
						masterElement3D.Color = ((Element)arrayList5[0]).Color;
						try
						{
							masterElement3D.LineWeight = (double)((Element)arrayList5[0]).LineWeight;
							masterElement3D.LineStyle = ((Element)arrayList5[0]).LineStyle.Name;
						}
						catch (Exception ex) { Console.WriteLine(ex.Message); }
						masterElement3D.SlaverElement = new ArrayList();
						for (int j = 1; j < arrayList5.Count; j++)
						{
							SlaverElement3D slaverElement3D = new SlaverElement3D();
							slaverElement3D.Bound = boundEllement.GetBoundElement((Element)arrayList5[j]);
							slaverElement3D.Color = ((Element)arrayList5[j]).Color;
							slaverElement3D.Id = ((Element)arrayList5[j]).ID;
							try
							{
								slaverElement3D.LineWeight = (double)((Element)arrayList5[j]).LineWeight;
								slaverElement3D.LineStyle = ((Element)arrayList5[j]).LineStyle.Name;
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							masterElement3D.SlaverElement.Add(slaverElement3D);
						}
						arrayList2.Add(masterElement3D);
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

		// Token: 0x0600004E RID: 78 RVA: 0x0000F66C File Offset: 0x0000D86C
		public ArrayList ElementsToInfo3D(ArrayList elems, ref ArrayList InfoAllEleme)
		{
			FrmWait frmWait = new FrmWait();
			ArrayList result;
			try
			{
				frmWait.Text = "Xin hãy đợi, chương trình đang chuyển các đối tượng từ MicroStation sang 3D";
				frmWait.Init(elems.Count + 1);
				if (this.showdialogwait)
				{
					frmWait.Show( StaticObjects.DefineObject.handleWait);
				}
				int num = 0;
				int value = elems.Count + 1;
				if (elems != null && elems.Count > 0)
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
					int num2 = arrayList.Count - 1;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					IL_F25:
					while (arrayList.Count > 0)
					{
						num3 = 0;
						num2 = arrayList.Count - 1;
						while (arrayList.Count > 0)
						{
							if (num2 >= arrayList.Count)
							{
								num2 = arrayList.Count - 1;
							}
							if (num2 < 0)
							{
								IL_F07:
								if (num4 == arrayList.Count)
								{
									goto IL_F2D;
								}
								num4 = arrayList.Count;
								goto IL_F25;
							}
							else
							{
								ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
								long num6 = ((IdAndColorElement)arrayList[num2]).Id;
								Element elementByID = activeModelReference.GetElementByID(ref num6);
								if (this.LaMauDichTa(((IdAndColorElement)arrayList[num2]).color) && elementByID.Type != MsdElementType.Text && elementByID.Type != MsdElementType.TextNode)
								{
									BoundObject boundObject = new BoundObject();
									boundObject = boundEllement.GetBoundElement(elementByID);
									if (this.LaDoiTuong3D(elementByID))
									{
										if (elementByID.AsCellElement().Name != "")
										{
											string phienHieuDonVi = "";
											long num7 = 0L;
											this.LayPhienHieuDonVi(elementByID, ref phienHieuDonVi, ref num7);
											ArrayList arrayList2 = this.LayDoiTuongDemMau(elementByID, InfoAllEleme);
											if (arrayList2 != null && arrayList2.Count > 0)
											{
												Color maudem = default(Color);
												this.LayMauDoiTuong(arrayList, ((Element)arrayList2[0]).ID, ref maudem);
												if (this.ChuyenThanhDoiTuong3D(elementByID, elementByID.AsCellElement().Name, ((IdAndColorElement)arrayList[num2]).color, maudem))
												{
													num++;
													frmWait.SetValue(num);
													MasterElement3D masterElement3D = new MasterElement3D();
													masterElement3D.Bound = boundObject;
													masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
													MasterElement3D masterElement3D2 = masterElement3D;
													string thuMucChuaFileAnh = this.ThuMucChuaFileAnh;
													string str = "\\";
													num6 = elementByID.ID;
													masterElement3D2.FileImage = thuMucChuaFileAnh + str + num6.ToString() + ".gif";
													masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
													masterElement3D.Id = elementByID.ID;
													masterElement3D.Object3D = 1;
													masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num2]).color);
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
													arrayList.RemoveAt(num2);
													masterElement3D.SlaverElement = new ArrayList();
													for (int j = 0; j < arrayList2.Count; j++)
													{
														num++;
														frmWait.SetValue(num);
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = ((Element)arrayList2[j]).ID;
														Element elementByID2 = activeModelReference2.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList2[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													if (num7 != 0L)
													{
														num++;
														frmWait.SetValue(num);
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference3 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														Element elementByID2 = activeModelReference3.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (num7 == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													InfoAllEleme.Add(masterElement3D);
												}
												else
												{
													num2--;
												}
											}
											else
											{
												if (num7 != 0L)
												{
													if (arrayList2 != null)
													{
														ArrayList arrayList3 = arrayList2;
														ModelReference activeModelReference4 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														arrayList3.Add(activeModelReference4.GetElementByID(ref num6));
													}
													else
													{
														arrayList2 = new ArrayList();
														ArrayList arrayList4 = arrayList2;
														ModelReference activeModelReference5 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = num7;
														arrayList4.Add(activeModelReference5.GetElementByID(ref num6));
													}
												}
												Point3d point3d = default(Point3d);
												if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList2, ref point3d))
												{
													num++;
													frmWait.SetValue(num);
													MasterElement3D masterElement3D = new MasterElement3D();
													masterElement3D.Bound = boundObject;
													masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
													MasterElement3D masterElement3D3 = masterElement3D;
													string thuMucChuaFileAnh2 = this.ThuMucChuaFileAnh;
													string str2 = "\\";
													num6 = elementByID.ID;
													masterElement3D3.FileImage = thuMucChuaFileAnh2 + str2 + num6.ToString() + ".png";
													masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
													masterElement3D.Id = elementByID.ID;
													masterElement3D.Object3D = 1;
													masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num2]).color);
													masterElement3D.Origin = default(Point3d);
													masterElement3D.PhienHieuDonVi = phienHieuDonVi;
													masterElement3D.ElementType = elementByID.Type.ToString();
													masterElement3D.Color = elementByID.Color;
													try
													{
														masterElement3D.LineWeight = (double)elementByID.LineWeight;
														masterElement3D.LineStyle = elementByID.LineStyle.Name;
													}
													catch (Exception ex) { Console.WriteLine(ex.Message); }
													arrayList.RemoveAt(num2);
													masterElement3D.SlaverElement = new ArrayList();
													for (int j = 0; j < arrayList2.Count; j++)
													{
														num++;
														frmWait.SetValue(num);
														SlaverElement3D slaverElement3D = new SlaverElement3D();
														ModelReference activeModelReference6 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
														num6 = ((Element)arrayList2[j]).ID;
														Element elementByID2 = activeModelReference6.GetElementByID(ref num6);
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
														for (int k = arrayList.Count - 1; k >= 0; k--)
														{
															if (((Element)arrayList2[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
															{
																arrayList.RemoveAt(k);
																break;
															}
														}
													}
													InfoAllEleme.Add(masterElement3D);
												}
												else
												{
													num2--;
												}
											}
										}
										else
										{
											Point3d position = this.GetPosition(boundObject, elementByID.AsCellElement().Origin);
											string text2 = "";
											Color maudem2 = default(Color);
											string text3 = "";
											this.LayThongTinTrongDoiTuong3D(elementByID, ref text3, ref text2, ref maudem2);
											if (this.ChuyenThanhDoiTuong3D(elementByID, text3, ((IdAndColorElement)arrayList[num2]).color, maudem2))
											{
												num++;
												frmWait.SetValue(num);
												MasterElement3D masterElement3D = new MasterElement3D();
												masterElement3D.Bound = boundObject;
												masterElement3D.BoundAllElems = boundObject;
												MasterElement3D masterElement3D4 = masterElement3D;
												string thuMucChuaFileAnh3 = this.ThuMucChuaFileAnh;
												string str3 = "\\";
												num6 = elementByID.ID;
												masterElement3D4.FileImage = thuMucChuaFileAnh3 + str3 + num6.ToString() + ".gif";
												masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
												masterElement3D.Id = elementByID.ID;
												masterElement3D.Object3D = 1;
												masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num2]).color);
												masterElement3D.Origin = elementByID.AsCellElement().Origin;
												masterElement3D.PhienHieuDonVi = "";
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
												InfoAllEleme.Add(masterElement3D);
												arrayList.RemoveAt(num2);
											}
											else
											{
												num2--;
											}
										}
									}
									else
									{
										string phienHieuDonVi = "";
										long num7 = 0L;
										ArrayList arrayList2 = this.LayDoiTuongDemMau(elementByID, InfoAllEleme);
										if (num7 != 0L)
										{
											if (arrayList2 != null)
											{
												ArrayList arrayList5 = arrayList2;
												ModelReference activeModelReference7 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = num7;
												arrayList5.Add(activeModelReference7.GetElementByID(ref num6));
											}
											else
											{
												arrayList2 = new ArrayList();
												ArrayList arrayList6 = arrayList2;
												ModelReference activeModelReference8 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = num7;
												arrayList6.Add(activeModelReference8.GetElementByID(ref num6));
											}
										}
										Point3d point3d = default(Point3d);
										if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList2, ref point3d))
										{
											num++;
											frmWait.SetValue(num);
											MasterElement3D masterElement3D = new MasterElement3D();
											masterElement3D.Bound = boundObject;
											masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
											MasterElement3D masterElement3D5 = masterElement3D;
											string thuMucChuaFileAnh4 = this.ThuMucChuaFileAnh;
											string str4 = "\\";
											num6 = elementByID.ID;
											masterElement3D5.FileImage = thuMucChuaFileAnh4 + str4 + num6.ToString() + ".png";
											masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
											masterElement3D.Id = elementByID.ID;
											masterElement3D.Object3D = 0;
											masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num2]).color);
											masterElement3D.Origin = default(Point3d);
											masterElement3D.PhienHieuDonVi = phienHieuDonVi;
											masterElement3D.ElementType = elementByID.Type.ToString();
											masterElement3D.Color = elementByID.Color;
											try
											{
												masterElement3D.LineWeight = (double)elementByID.LineWeight;
												masterElement3D.LineStyle = elementByID.LineStyle.Name;
											}
											catch (Exception ex) { Console.WriteLine(ex.Message); }
											arrayList.RemoveAt(num2);
											masterElement3D.SlaverElement = new ArrayList();
											for (int j = 0; j < arrayList2.Count; j++)
											{
												num++;
												frmWait.SetValue(num);
												SlaverElement3D slaverElement3D = new SlaverElement3D();
												ModelReference activeModelReference9 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
												num6 = ((Element)arrayList2[j]).ID;
												Element elementByID2 = activeModelReference9.GetElementByID(ref num6);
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
												for (int k = arrayList.Count - 1; k >= 0; k--)
												{
													if (((Element)arrayList2[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
													{
														arrayList.RemoveAt(k);
														break;
													}
												}
											}
											InfoAllEleme.Add(masterElement3D);
										}
										else
										{
											num2--;
										}
									}
									num5++;
									if (num5 > elems.Count)
									{
										num5 = elems.Count;
									}
								}
								else
								{
									num3++;
									num2--;
								}
							}
						}
						
						IL_F2D:
						num2 = 0;
						while (arrayList.Count > 0)
						{
							ModelReference activeModelReference10 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num6 = ((IdAndColorElement)arrayList[num2]).Id;
							Element elementByID = activeModelReference10.GetElementByID(ref num6);
							BoundObject boundObject = new BoundObject();
							boundObject = boundEllement.GetBoundElement(elementByID);
							string phienHieuDonVi = "";
							long num7 = 0L;
							ArrayList arrayList2 = this.LayDoiTuongDemMau(elementByID, InfoAllEleme);
							Point3d point3d = default(Point3d);
							if (this.ChuyenDoiTuongThanhAnh(elementByID, arrayList2, ref point3d))
							{
								num++;
								frmWait.SetValue(num);
								MasterElement3D masterElement3D = new MasterElement3D();
								masterElement3D.Bound = boundObject;
								masterElement3D.BoundAllElems = this.LayVungBaoCuaNhieuDoiTuong(boundObject, arrayList2);
								MasterElement3D masterElement3D6 = masterElement3D;
								string thuMucChuaFileAnh5 = this.ThuMucChuaFileAnh;
								string str5 = "\\";
								num6 = elementByID.ID;
								masterElement3D6.FileImage = thuMucChuaFileAnh5 + str5 + num6.ToString() + ".png";
								masterElement3D.FileImage = masterElement3D.FileImage.Replace("\\\\", "\\");
								masterElement3D.Id = elementByID.ID;
								masterElement3D.Object3D = 0;
								masterElement3D.Sort = this.LayPhanLoaiDoiTuong(elementByID, ((IdAndColorElement)arrayList[num2]).color);
								masterElement3D.Origin = default(Point3d);
								masterElement3D.PhienHieuDonVi = phienHieuDonVi;
								masterElement3D.ElementType = elementByID.Type.ToString();
								masterElement3D.Color = elementByID.Color;
								try
								{
									masterElement3D.LineWeight = (double)elementByID.LineWeight;
									masterElement3D.LineStyle = elementByID.LineStyle.Name;
								}
								catch (Exception ex) { Console.WriteLine(ex.Message); }
								arrayList.RemoveAt(num2);
								masterElement3D.SlaverElement = new ArrayList();
								for (int j = 0; j < arrayList2.Count; j++)
								{
									num++;
									frmWait.SetValue(num);
									SlaverElement3D slaverElement3D = new SlaverElement3D();
									ModelReference activeModelReference11 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
									num6 = ((Element)arrayList2[j]).ID;
									Element elementByID2 = activeModelReference11.GetElementByID(ref num6);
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
									for (int k = 0; k < arrayList.Count; k++)
									{
										if (((Element)arrayList2[j]).ID == ((IdAndColorElement)arrayList[k]).Id)
										{
											arrayList.RemoveAt(k);
											break;
										}
									}
								}
								InfoAllEleme.Add(masterElement3D);
							}
							else
							{
								arrayList.RemoveAt(num2);
							}
							num5++;
							if (num5 > elems.Count)
							{
								num5 = elems.Count;
							}
						}
						InfoAllEleme.Sort(new SortMasterElement3D());
						frmWait.SetValue(value);
						if (this.showdialogwait)
						{
							frmWait.ExitProg();
						}
						return InfoAllEleme;
					}
					
				}
				result = null;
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

		// Token: 0x0600004F RID: 79 RVA: 0x00010A34 File Offset: 0x0000EC34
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

		// Token: 0x06000050 RID: 80 RVA: 0x00010BC4 File Offset: 0x0000EDC4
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

		// Token: 0x06000051 RID: 81 RVA: 0x00010D60 File Offset: 0x0000EF60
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

		// Token: 0x06000052 RID: 82 RVA: 0x00006740 File Offset: 0x00004940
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

		// Token: 0x06000053 RID: 83 RVA: 0x00010EC0 File Offset: 0x0000F0C0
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

		// Token: 0x06000054 RID: 84 RVA: 0x00010F7C File Offset: 0x0000F17C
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

		// Token: 0x06000055 RID: 85 RVA: 0x00011008 File Offset: 0x0000F208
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

		// Token: 0x06000056 RID: 86 RVA: 0x00006B2C File Offset: 0x00004D2C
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

		// Token: 0x06000057 RID: 87 RVA: 0x000065A4 File Offset: 0x000047A4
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

		// Token: 0x06000058 RID: 88 RVA: 0x00011064 File Offset: 0x0000F264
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

		// Token: 0x06000059 RID: 89 RVA: 0x00011260 File Offset: 0x0000F460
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

		// Token: 0x0600005A RID: 90 RVA: 0x0001145C File Offset: 0x0000F65C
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
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000082E8 File Offset: 0x000064E8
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

		// Token: 0x0600005C RID: 92 RVA: 0x00008BE4 File Offset: 0x00006DE4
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

		// Token: 0x0600005D RID: 93 RVA: 0x00011764 File Offset: 0x0000F964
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

		// Token: 0x0600005E RID: 94 RVA: 0x000089EC File Offset: 0x00006BEC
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

		// Token: 0x0600005F RID: 95 RVA: 0x000118F8 File Offset: 0x0000FAF8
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

		// Token: 0x06000060 RID: 96 RVA: 0x00011A68 File Offset: 0x0000FC68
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

		// Token: 0x06000061 RID: 97 RVA: 0x00007EB0 File Offset: 0x000060B0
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

		// Token: 0x06000062 RID: 98 RVA: 0x00011B14 File Offset: 0x0000FD14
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
									int num = CacDoiTuongDaChuyen.BinarySearch(new MasterElement3D(elementEnumerator.Current.ID), new FindElementInArray());
									if (num < 0)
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
									int num = CacDoiTuongDaChuyen.BinarySearch(new MasterElement3D(elementEnumerator.Current.ID), new FindElementInArray());
									if (num < 0)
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
								int num = CacDoiTuongDaChuyen.BinarySearch(new MasterElement3D(elementEnumerator.Current.ID), new FindElementInArray());
								if (num < 0)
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

		// Token: 0x06000063 RID: 99 RVA: 0x0001211C File Offset: 0x0001031C
		public int ConvertObjectSkyLine2DToObjectSkyLine3D(long IdElement)
		{
			int result;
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
				if (this.Object3ds == null || this.Object3ds.Count <= 0)
				{
					result = 0;
				}
				else
				{
					int num = -1;
					for (int i = 0; i < this.Object3ds.Count; i++)
					{
						if (IdElement == ((MasterElement3D)this.Object3ds[i]).Id)
						{
							num = i;
							break;
						}
					}
					if (num < 0)
					{
						result = 0;
					}
					else if (((MasterElement3D)this.Object3ds[num]).Object3D == 1)
					{
						result = 2;
					}
					else
					{
						((MasterElement3D)this.Object3ds[num]).Object3D = 2;
						if (!this.WriteInfo(text2, this.Object3ds))
						{
							result = 0;
						}
						else
						{
							MasterElement3D masterElement3D = new MasterElement3D();
							masterElement3D = (this.Object3ds[num] as MasterElement3D);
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
							result = 1;
						}
					}
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000123F0 File Offset: 0x000105F0
		public int ConvertObjectSkyLine2DToObjectSkyLine3D(long IdElement, string ObjectInfo)
		{
			int result;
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
				MasterElement3D masterElement3D = new MasterElement3D();
				if (!masterElement3D.XMLToObject(ObjectInfo))
				{
					result = 0;
				}
				else if (masterElement3D.Object3D == 1)
				{
					result = 2;
				}
				else
				{
					masterElement3D.Object3D = 2;
					MasterElement3D masterElement3D2 = new MasterElement3D();
					masterElement3D2 = masterElement3D;
					InfomationObject3DSkyLine infomationObject3DSkyLine = new InfomationObject3DSkyLine();
					infomationObject3DSkyLine.ChuyenTuMasterElementSangSkyLine(masterElement3D2,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone,  StaticObjects.DefineObject.TrungBinhLechX,  StaticObjects.DefineObject.TrungBinhLechY);
					if (masterElement3D2.Object3D == 1 || masterElement3D2.Object3D == 2)
					{
						string text2 = this.CreateObject3D(infomationObject3DSkyLine.FileImage, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.Origin, infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.boundelement, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.PhienHieuDonVi, masterElement3D2);
						if (text2 != null && text2.Trim() != "")
						{
							infomationObject3DSkyLine.IdObject = text2;
						}
					}
					result = 1;
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000125A4 File Offset: 0x000107A4
		public int ConvertObjectSkyLine3DToObjectSkyLine2D(long IdElement)
		{
			int result;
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
				if (this.Object3ds == null || this.Object3ds.Count <= 0)
				{
					result = 0;
				}
				else
				{
					int num = -1;
					for (int i = 0; i < this.Object3ds.Count; i++)
					{
						if (IdElement == ((MasterElement3D)this.Object3ds[i]).Id)
						{
							num = i;
							break;
						}
					}
					if (num < 0)
					{
						result = 0;
					}
					else if (((MasterElement3D)this.Object3ds[num]).Object3D == 0)
					{
						result = 2;
					}
					else
					{
						((MasterElement3D)this.Object3ds[num]).Object3D = 0;
						if (!this.WriteInfo(text2, this.Object3ds))
						{
							result = 0;
						}
						else
						{
							MasterElement3D masterElement3D = new MasterElement3D();
							masterElement3D = (this.Object3ds[num] as MasterElement3D);
							InfomationObject3DSkyLine infomationObject3DSkyLine = new InfomationObject3DSkyLine();
							infomationObject3DSkyLine.ChuyenTuMasterElementSangSkyLine(masterElement3D,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone,  StaticObjects.DefineObject.TrungBinhLechX,  StaticObjects.DefineObject.TrungBinhLechY);
							if (masterElement3D.Object3D == 0)
							{
								string text3 = this.CreateObject2D(infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.ElementType, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.FileImage, masterElement3D);
								if (text3 != null && text3.Trim() != "")
								{
									infomationObject3DSkyLine.IdObject = text3;
								}
							}
							result = 1;
						}
					}
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0001285C File Offset: 0x00010A5C
		public int ConvertObjectSkyLine3DToObjectSkyLine2D(long IdElement, string ObjectInfo)
		{
			int result;
			try
			{
				MasterElement3D masterElement3D = new MasterElement3D();
				if (!masterElement3D.XMLToObject(ObjectInfo))
				{
					result = 0;
				}
				else if (masterElement3D.Object3D == 0)
				{
					result = 2;
				}
				else
				{
					masterElement3D.Object3D = 0;
					MasterElement3D masterElement3D2 = new MasterElement3D();
					masterElement3D2 = masterElement3D;
					InfomationObject3DSkyLine infomationObject3DSkyLine = new InfomationObject3DSkyLine();
					infomationObject3DSkyLine.ChuyenTuMasterElementSangSkyLine(masterElement3D2,  StaticObjects.DefineObject.KinhTuyenTruc,  StaticObjects.DefineObject.Zone,  StaticObjects.DefineObject.TrungBinhLechX,  StaticObjects.DefineObject.TrungBinhLechY);
					if (masterElement3D2.Object3D == 0)
					{
						string text = this.CreateObject2D(infomationObject3DSkyLine.IdMasterElement, infomationObject3DSkyLine.ElementType, infomationObject3DSkyLine.Sort, infomationObject3DSkyLine.boundobject, infomationObject3DSkyLine.FileImage, masterElement3D2);
						if (text != null && text.Trim() != "")
						{
							infomationObject3DSkyLine.IdObject = text;
						}
					}
					result = 1;
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x0400000E RID: 14
		public string ThuMucChuaFileAnh = "";

		// Token: 0x0400000F RID: 15
		public ArrayList Object3ds = new ArrayList();

		// Token: 0x04000010 RID: 16
		public bool showdialogwait = false;

		// Token: 0x04000011 RID: 17
		public bool IsUpdate = false;
	}
}

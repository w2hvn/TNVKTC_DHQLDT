using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000015 RID: 21
	public partial class FrmDoiMauChoElement : Form
	{
		// Token: 0x0600012F RID: 303 RVA: 0x00024740 File Offset: 0x00022940
		public FrmDoiMauChoElement()
		{
			this.InitializeComponent();
			this.dataGridView1.CellContentClick += this.dataGridView1_CellContentClick;
			this.dataGridView1.CellClick += this.dataGridView1_CellClick;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00024794 File Offset: 0x00022994
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (e.ColumnIndex == 1 && e.RowIndex >= 0 && e.RowIndex < this.dataGridView1.Rows.Count - 1)
				{
					int num = base.Top + this.dataGridView1.Top;
					for (int i = 0; i <= e.RowIndex; i++)
					{
						num += this.dataGridView1.Rows[i].Height;
					}
					int left = base.Left + this.dataGridView1.Right;
					FrmColorTable frmColorTable = new FrmColorTable();
					frmColorTable.SetPostionShow(num, left);
					frmColorTable.ShowDialog();
					if (!frmColorTable.isCacel)
					{
						this.dataGridView1.Rows[e.RowIndex].Cells[1].Value = frmColorTable.Result.ToString();
						this.dataGridView1.Rows[e.RowIndex].Cells[1].Style.BackColor = frmColorTable.MauThayThe;
						this.dataGridView1.Rows[e.RowIndex].Cells[1].Selected = false;
						this.dataGridView1.Rows[this.dataGridView1.Rows.Count - 1].Cells[1].Selected = true;
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00024948 File Offset: 0x00022B48
		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (e.ColumnIndex == 1 && e.RowIndex >= 0 && e.RowIndex < this.dataGridView1.Rows.Count - 1)
				{
					int num = base.Top + this.dataGridView1.Top;
					for (int i = 0; i <= e.RowIndex; i++)
					{
						num += this.dataGridView1.Rows[i].Height;
					}
					int left = base.Left + this.dataGridView1.Right;
					FrmColorTable frmColorTable = new FrmColorTable();
					frmColorTable.SetPostionShow(num, left);
					frmColorTable.ShowDialog(this);
					if (!frmColorTable.isCacel)
					{
						this.dataGridView1.Rows[e.RowIndex].Cells[2].Style.BackColor = frmColorTable.MauThayThe;
						this.dataGridView1.Rows[e.RowIndex].Cells[2].Selected = false;
						this.dataGridView1.Rows[this.dataGridView1.Rows.Count - 1].Cells[2].Selected = true;
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00024ACC File Offset: 0x00022CCC
		private void FrmDoiMauChoElement_Load(object sender, EventArgs e)
		{
			try
			{
				this.dataGridView1.AutoGenerateColumns = false;
				if (this.arrColor != null && this.arrColor.Count > 0)
				{
					ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
					for (int i = 0; i < this.arrColor.Count; i++)
					{
						if (Convert.ToInt32(this.arrColor[i].ToString()) < 255)
						{
							int colorAtIndex = colorTable.GetColorAtIndex(Convert.ToInt32(this.arrColor[i]));
							byte[] bytes = BitConverter.GetBytes(colorAtIndex);
							if (!BitConverter.IsLittleEndian)
							{
								Array.Reverse(bytes);
							}
							byte red = bytes[0];
							byte green = bytes[1];
							byte blue = bytes[2];
							Color backColor = Color.FromArgb((int)red, (int)green, (int)blue);
							this.dataGridView1.Rows.Add(new object[]
							{
								this.arrColor[i].ToString(),
								""
							});
							this.dataGridView1.Rows[this.dataGridView1.Rows.Count - 2].Cells[0].Style.BackColor = backColor;
						}
					}
					this.dataGridView1.Rows[0].Cells[0].Selected = false;
					this.dataGridView1.Rows[this.dataGridView1.Rows.Count - 1].Cells[1].Selected = true;
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00024CAC File Offset: 0x00022EAC
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IdElement != null && this.IdElement.Count > 0)
				{
					for (int i = 0; i < this.dataGridView1.Rows.Count - 1; i++)
					{
						for (int j = 0; j < this.IdElement.Count; j++)
						{
							ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
							long num = (long)this.IdElement[j];
							Element elementByID = activeModelReference.GetElementByID(ref num);
							if (elementByID != null)
							{
								if (elementByID.Type == MsdElementType.CellHeader)
								{
									ElementEnumerator subElements = elementByID.AsCellElement().GetSubElements();
									while (subElements.MoveNext())
									{
										if (subElements.Current.Color == Convert.ToInt32(this.dataGridView1.Rows[i].Cells[0].Value.ToString()))
										{
											if (this.dataGridView1.Rows[i].Cells[1].Value != null && this.dataGridView1.Rows[i].Cells[1].Value.ToString() != "")
											{
												subElements.Current.Color = Convert.ToInt32(this.dataGridView1.Rows[i].Cells[1].Value.ToString());
												subElements.Current.Redraw(MsdDrawingMode.Normal);
												subElements.Current.Rewrite();
											}
										}
									}
								}
								else if (elementByID.Color == Convert.ToInt32(this.dataGridView1.Rows[i].Cells[0].Value.ToString()))
								{
									if (this.dataGridView1.Rows[i].Cells[1].Value != null && this.dataGridView1.Rows[i].Cells[1].Value.ToString() != "")
									{
										elementByID.Color = Convert.ToInt32(this.dataGridView1.Rows[i].Cells[1].Value.ToString());
										elementByID.Redraw(MsdDrawingMode.Normal);
										elementByID.Rewrite();
									}
								}
							}
						}
					}
					this.DestroyHandle();
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x040000CD RID: 205
		public ArrayList arrColor;

		// Token: 0x040000CE RID: 206
		public ArrayList IdElement;
	}
}

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GifImage;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000014 RID: 20
	public partial class FrmDoiMauChoDoiTuong : Form
	{
		// Token: 0x06000127 RID: 295 RVA: 0x00023E00 File Offset: 0x00022000
		public FrmDoiMauChoDoiTuong()
		{
			this.InitializeComponent();
			this.MauDoi.DrawMode = DrawMode.OwnerDrawVariable;
			this.MauDoi.DropDownStyle = ComboBoxStyle.DropDownList;
			this.MauDoi.DrawItem += this.MauDoi_DrawItem;
			this.MauDoi.MeasureItem += this.TMauDoi_MeasureItem;
			this.pn_MauThayThe.MouseClick += this.pn_MauThayThe_MouseClick;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00023E98 File Offset: 0x00022098
		private void pn_MauThayThe_MouseClick(object sender, MouseEventArgs e)
		{
			try
			{
				int num = this.pn_MauThayThe.Top;
				int num2 = this.pn_MauThayThe.Left;
				num += base.Top;
				num2 += base.Left + 50;
				FrmColorTable frmColorTable = new FrmColorTable();
				frmColorTable.SetPostionShow(num, num2);
				frmColorTable.ShowDialog();
				if (!frmColorTable.isCacel)
				{
					Color mauThayThe = frmColorTable.MauThayThe;
					this.pn_MauThayThe.BackColor = mauThayThe;
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00023F28 File Offset: 0x00022128
		private void MauDoi_DrawItem(object sender, DrawItemEventArgs e)
		{
			try
			{
				if (e.Index < 0)
				{
					e.DrawBackground();
					e.DrawFocusRectangle();
				}
				else if (e.Index <= this.ArrColor.Count - 1)
				{
					Color color = (Color)this.ArrColor[e.Index];
					Rectangle rect = new Rectangle(2, e.Bounds.Top + 2, e.Bounds.Width, e.Bounds.Height - 2);
					e.DrawBackground();
					e.DrawFocusRectangle();
					Brush brush;
					if (e.State == DrawItemState.Selected)
					{
						brush = Brushes.White;
					}
					else
					{
						brush = Brushes.Black;
					}
					e.Graphics.DrawRectangle(new Pen(color), rect);
					e.Graphics.FillRectangle(new SolidBrush(color), rect);
					rect.Inflate(1, 1);
					e.Graphics.DrawRectangle(Pens.Black, rect);
					Font font = new Font("Times New Roman", 14f);
					e.Graphics.DrawString(e.Index.ToString(), font, brush, (float)(e.Bounds.Height + 5), (float)((e.Bounds.Height - font.Height) / 2 + e.Bounds.Top));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Ta_GD1_DrawItem is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002288 File Offset: 0x00000488
		private void TMauDoi_MeasureItem(object sender, MeasureItemEventArgs e)
		{
			e.ItemHeight = 40;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000240F4 File Offset: 0x000222F4
		private void FrmDoiMauChoDoiTuong_Load(object sender, EventArgs e)
		{
			try
			{
				if (this.ArrColor != null && this.ArrColor.Count > 0)
				{
					for (int i = 0; i < this.ArrColor.Count; i++)
					{
						this.MauDoi.Items.Add(i.ToString());
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00024174 File Offset: 0x00022374
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.MauDoi.SelectedItem == null || this.MauDoi.Text.Trim() == "")
				{
					MessageBox.Show("Chưa chọn màu gốc để đổi", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					CellToGif cellToGif = new CellToGif();
					if (!cellToGif.ChangeColorImage(this.filename, ref this.fileout, (Color)this.ArrColor[this.MauDoi.SelectedIndex], this.pn_MauThayThe.BackColor))
					{
						MessageBox.Show("Không đổi được màu cho đối tượng", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						this.DoiDuoc = true;
						this.DestroyHandle();
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x040000C2 RID: 194
		public ArrayList ArrColor;

		// Token: 0x040000C3 RID: 195
		public string filename;

		// Token: 0x040000C4 RID: 196
		public bool DoiDuoc = false;

		// Token: 0x040000C5 RID: 197
		public string fileout = "";
	}
}

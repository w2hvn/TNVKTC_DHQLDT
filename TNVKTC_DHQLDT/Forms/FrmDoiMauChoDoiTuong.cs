using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GifImage;

namespace TNVKTC_DHQLDT
{
	public partial class FrmDoiMauChoDoiTuong : Form
	{
		public FrmDoiMauChoDoiTuong()
		{
			this.InitializeComponent();
			this.MauDoi.DrawMode = DrawMode.OwnerDrawVariable;
			this.MauDoi.DropDownStyle = ComboBoxStyle.DropDownList;
			this.MauDoi.DrawItem += this.MauDoi_DrawItem;
			this.MauDoi.MeasureItem += this.TMauDoi_MeasureItem;
			this.pn_MauThayThe.MouseClick += this.pn_MauThayThe_MouseClick;
		}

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

		private void TMauDoi_MeasureItem(object sender, MeasureItemEventArgs e)
		{
			e.ItemHeight = 40;
		}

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

		public ArrayList ArrColor;

		public string filename;

		public bool DoiDuoc = false;

		public string fileout = "";
	}
}

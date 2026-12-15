using System.Drawing.Printing;
using System.Windows.Forms;

namespace MDI_textEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
        }

        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormChild childForm = new FormChild();
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void openToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FormChild childForm = new FormChild();
                childForm.MdiParent = this;

                if (openFileDialog.FileName.EndsWith(".rtf"))
                {
                    childForm.Controls.OfType<RichTextBox>().FirstOrDefault()?.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    childForm.Controls.OfType<RichTextBox>().FirstOrDefault()?.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.PlainText);
                }

                childForm.Text = openFileDialog.FileName; // Цонхны нэр дээр файлын бүтэн замыг гаргана
                childForm.Show();
            }
        }
        private string stringToPrint;
        private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Одоо идэвхтэй (дээр нь ажиллаж байгаа) FormChild цонхыг олж авна
            FormChild activeChild = this.ActiveMdiChild as FormChild;

            if (activeChild != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    RichTextBox txtBox = activeChild.Controls.OfType<RichTextBox>().FirstOrDefault();
                    if (txtBox != null)
                    {
                        if (saveFileDialog.FileName.EndsWith(".rtf"))
                        {
                            txtBox.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            txtBox.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.PlainText);
                        }
                        activeChild.Text = saveFileDialog.FileName; // Хадгалсан файлын нэрээр цонхны гарчиг солигдоно
                    }
                }
            }
            else
            {
                MessageBox.Show("Хадгалах боломжтой идэвхтэй цонх байхгүй байна.", "Анхааруулга");
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormChild activeChild = this.ActiveMdiChild as FormChild;

            if (activeChild != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*";
                saveFileDialog.Title = "Өөр нэрээр хадгалах (Save As)";

                // шинээр нэр сонгох цонх гаргана
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    RichTextBox txtBox = activeChild.Controls.OfType<RichTextBox>().FirstOrDefault();
                    if (txtBox != null)
                    {
                        if (saveFileDialog.FileName.EndsWith(".rtf"))
                        {
                            txtBox.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            txtBox.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.PlainText);
                        }
                        activeChild.Text = saveFileDialog.FileName;
                    }
                }
            }
            else
            {
                MessageBox.Show("Хадгалах боломжтой идэвхтэй цонх байхгүй байна.", "Анхааруулга");
            }
        }


        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int charactersOnPage = 0;
            int linesPerPage = 0;

            // SizeF гэхийн оронд e.MarginBounds-ийн өргөн, өндрийг шууд дамжуулна
            SizeF marginSize = new SizeF(e.MarginBounds.Width, e.MarginBounds.Height);

            e.Graphics.MeasureString(stringToPrint, this.Font, marginSize,
                StringFormat.GenericTypographic, out charactersOnPage, out linesPerPage);

            // Текстийг цаасан дээр зурах
            e.Graphics.DrawString(stringToPrint, this.Font, System.Drawing.Brushes.Black,
                e.MarginBounds, StringFormat.GenericTypographic);

            // Хэрэв текст нэг хуудаснаас урт байвал дараагийн хуудас руу шилжүүлэх
            stringToPrint = stringToPrint.Substring(charactersOnPage);
            e.HasMorePages = (stringToPrint.Length > 0);
        }

        private void printPreviewToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormChild activeChild = this.ActiveMdiChild as FormChild;
            if (activeChild != null)
            {
                RichTextBox txtBox = activeChild.Controls.OfType<RichTextBox>().FirstOrDefault();
                if (txtBox != null)
                {
                    stringToPrint = txtBox.Text;
                    printPreviewDialog1.Document = printDocument1;
                    printPreviewDialog1.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Хэвлэх боломжтой идэвхтэй цонх байхгүй байна.", "Анхааруулга");
            }
        }

        private void printToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormChild activeChild = this.ActiveMdiChild as FormChild;
            if (activeChild != null)
            {
                RichTextBox txtBox = activeChild.Controls.OfType<RichTextBox>().FirstOrDefault();
                if (txtBox != null)
                {
                    stringToPrint = txtBox.Text;
                    printDialog1.Document = printDocument1;

                    if (printDialog1.ShowDialog() == DialogResult.OK)
                    {
                        printDocument1.Print();
                    }
                }
            }
            else
            {
                MessageBox.Show("Хэвлэх боломжтой идэвхтэй цонх байхгүй байна.", "Анхааруулга");
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Та програмаас гарахдаа итгэлтэй байна уу?", "Гарах", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private RichTextBox GetActiveRichTextBox()
        {
            FormChild activeChild = this.ActiveMdiChild as FormChild;
            if (activeChild == null) return null;
            return activeChild.Controls.OfType<RichTextBox>().FirstOrDefault();
        }

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.Undo();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.Redo();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetActiveRichTextBox()?.SelectAll();
        }

        private void customizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // COLOR
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                    rtb.SelectionColor = colorDialog.Color;
            }
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // FONT
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = rtb.SelectionFont ?? rtb.Font;
                if (fontDialog.ShowDialog() == DialogResult.OK)
                    rtb.SelectionFont = fontDialog.Font;
            }
        }

        private void alignLeftToolStripMenuItem_Click(object sender, EventArgs e)
        {

            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void alignCenterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void alignRightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.ZoomFactor < 4f)
                rtb.ZoomFactor += 0.25f;
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.ZoomFactor > 0.5f)
                rtb.ZoomFactor -= 0.25f;
        }

        private void contentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "АГУУЛГА\n\n" +
                "1. File: New, Open, Save, Save As, Print, Print Preview, Exit\n" +
                "2. Edit: Undo, Redo, Cut, Copy, Paste, Select All\n" +
                "3. Tools: Color, Font, Align, Zoom In, Zoom Out\n" +
                "4. Help: Contents, Index, Search, About",
                "Агуулга",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void indexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "ТОВЧЛОЛЫН ЖАГСААЛТ\n\n" +
                "Ctrl + N    Шинэ баримт\n" +
                "Ctrl + O    Нээх\n" +
                "Ctrl + S    Хадгалах\n" +
                "Ctrl + P    Хэвлэх\n\n" +
                "Ctrl + Z    Undo\n" +
                "Ctrl + Y    Redo\n" +
                "Ctrl + X    Cut\n" +
                "Ctrl + C    Copy\n" +
                "Ctrl + V    Paste\n" +
                "Ctrl + A    Бүгдийг сонгох",
                "Индекс",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/richtextbox-control-overview",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Холбоос нээж чадсангүй: " + ex.Message, "Алдаа");
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "MDI Text Editor\n" +
    "Хувилбар: 1.0\n\n" +
    "Олон баримттай текст засварлагч програм.\n" +
    "Хөгжүүлэгч: А.Одончимэг M.SW23D038\n" +
    "C# Windows Forms",
    "Програмын тухай",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
        }

        private void tileHorizontalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void arrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void aboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "MDI Text Editor\n" +
    "Хувилбар: 1.0\n" +
    "Он: 2026\n\n" +
    "Олон баримттай текст засварлагч програм.\n" +
    "Боломжууд: баримт нээх, хадгалах, хэвлэх, засварлах,\n" +
    "өнгө болон фонт солих, цонх цэгцлэх.\n\n" +
    "Хөгжүүлэгч: А.Одончимэг\n" +
    "Оюутны код: M.SW23D038\n" +
    "Технологи: C# Windows Forms (.NET)",
    "Програмын тухай",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
        }
    }
}

using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task6.V9.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task6.V9
{
    public class FormMain_EKD : Form
    {
        private ToolStrip toolStripMain_EKD;
        private ToolStripButton toolStripButtonOpenFile_EKD;
        private ToolStripButton toolStripButtonRun_EKD;
        private ToolStripButton toolStripButtonHelp_EKD;
        private Panel panelCondition_EKD;
        private Label labelCondition_EKD;
        private Label labelTask_EKD;
        private SplitContainer splitContainerMain_EKD;
        private Label labelInput_EKD;
        private Label labelOutput_EKD;
        private TextBox textBoxIn_EKD;
        private TextBox textBoxOut_EKD;
        private OpenFileDialog openFileDialogData_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();
        private string openFilePath;

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 6 | Вариант 9 | Есиков К. Д.";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            openFileDialogData_EKD = new OpenFileDialog();
            openFileDialogData_EKD.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogData_EKD.Title = "Выберите файл InPutFileTask6V9.txt";

            toolStripMain_EKD = new ToolStrip();
            toolStripMain_EKD.ImageScalingSize = new Size(32, 32);
            toolStripMain_EKD.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_EKD.Padding = new Padding(6, 4, 6, 4);

            toolStripButtonOpenFile_EKD = new ToolStripButton();
            toolStripButtonOpenFile_EKD.Text = "Открыть файл";
            toolStripButtonOpenFile_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpenFile_EKD.AutoToolTip = false;
            toolStripButtonOpenFile_EKD.ToolTipText = "Загрузить файл в поле ввода";
            toolStripButtonOpenFile_EKD.Padding = new Padding(10, 10, 10, 10);
            toolStripButtonOpenFile_EKD.Click += toolStripButtonOpenFile_EKD_Click;

            toolStripButtonRun_EKD = new ToolStripButton();
            toolStripButtonRun_EKD.Text = "Выполнить";
            toolStripButtonRun_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonRun_EKD.AutoToolTip = false;
            toolStripButtonRun_EKD.ToolTipText = "Вывести последнее слово каждой строки";
            toolStripButtonRun_EKD.Padding = new Padding(10, 10, 10, 10);
            toolStripButtonRun_EKD.Click += toolStripButtonRun_EKD_Click;

            toolStripButtonHelp_EKD = new ToolStripButton();
            toolStripButtonHelp_EKD.Text = "?";
            toolStripButtonHelp_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonHelp_EKD.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            toolStripButtonHelp_EKD.Alignment = ToolStripItemAlignment.Right;
            toolStripButtonHelp_EKD.AutoToolTip = false;
            toolStripButtonHelp_EKD.ToolTipText = "О программе";
            toolStripButtonHelp_EKD.Padding = new Padding(10, 4, 10, 4);
            toolStripButtonHelp_EKD.Click += toolStripButtonHelp_EKD_Click;

            toolStripMain_EKD.ShowItemToolTips = true;
            toolStripMain_EKD.Items.Add(toolStripButtonOpenFile_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonRun_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonHelp_EKD);

            panelCondition_EKD = new Panel();
            panelCondition_EKD.Dock = DockStyle.Top;
            panelCondition_EKD.Height = 90;
            panelCondition_EKD.BorderStyle = BorderStyle.FixedSingle;

            labelCondition_EKD = new Label();
            labelCondition_EKD.Text = "Условие:";
            labelCondition_EKD.Location = new Point(10, 6);
            labelCondition_EKD.AutoSize = true;

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Дан файл InPutFileTask6V9.txt, который может находиться в любом месте на диске. Загрузить файл в textBoxIn через openFileDialog. Вывести последнее слово каждой строки в результирующую строку и вывести ее в textBoxOut.";
            labelTask_EKD.Font = new Font("Consolas", 9.5F);
            labelTask_EKD.Location = new Point(10, 26);
            labelTask_EKD.Size = new Size(960, 56);

            panelCondition_EKD.Controls.Add(labelCondition_EKD);
            panelCondition_EKD.Controls.Add(labelTask_EKD);

            splitContainerMain_EKD = new SplitContainer();
            splitContainerMain_EKD.Dock = DockStyle.Fill;

            labelInput_EKD = new Label();
            labelInput_EKD.Text = "Ввод:";
            labelInput_EKD.Dock = DockStyle.Top;
            labelInput_EKD.Height = 22;
            labelInput_EKD.Padding = new Padding(4, 4, 0, 0);

            textBoxIn_EKD = new TextBox();
            textBoxIn_EKD.Multiline = true;
            textBoxIn_EKD.ScrollBars = ScrollBars.Both;
            textBoxIn_EKD.WordWrap = false;
            textBoxIn_EKD.Dock = DockStyle.Fill;
            textBoxIn_EKD.Font = new Font("Consolas", 10F);
            textBoxIn_EKD.ReadOnly = true;
            toolTipMain_EKD.SetToolTip(textBoxIn_EKD, "Содержимое загруженного файла");

            labelOutput_EKD = new Label();
            labelOutput_EKD.Text = "Вывод:";
            labelOutput_EKD.Dock = DockStyle.Top;
            labelOutput_EKD.Height = 22;
            labelOutput_EKD.Padding = new Padding(4, 4, 0, 0);

            textBoxOut_EKD = new TextBox();
            textBoxOut_EKD.Multiline = true;
            textBoxOut_EKD.ScrollBars = ScrollBars.Both;
            textBoxOut_EKD.Dock = DockStyle.Fill;
            textBoxOut_EKD.Font = new Font("Consolas", 10F);
            textBoxOut_EKD.ReadOnly = true;
            toolTipMain_EKD.SetToolTip(textBoxOut_EKD, "Последние слова строк");

            splitContainerMain_EKD.Panel1.Controls.Add(textBoxIn_EKD);
            splitContainerMain_EKD.Panel1.Controls.Add(labelInput_EKD);
            splitContainerMain_EKD.Panel2.Controls.Add(textBoxOut_EKD);
            splitContainerMain_EKD.Panel2.Controls.Add(labelOutput_EKD);

            Load += FormMain_EKD_Load;

            Controls.Add(splitContainerMain_EKD);
            Controls.Add(panelCondition_EKD);
            Controls.Add(toolStripMain_EKD);
        }

        private void FormMain_EKD_Load(object sender, EventArgs e)
        {
            splitContainerMain_EKD.SplitterDistance = splitContainerMain_EKD.Width / 2;
        }

        private void toolStripButtonOpenFile_EKD_Click(object sender, EventArgs e)
        {
            if (openFileDialogData_EKD.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogData_EKD.FileName;
                textBoxIn_EKD.Text = File.ReadAllText(openFilePath);
                textBoxOut_EKD.Text = "";
            }
        }

        private void toolStripButtonRun_EKD_Click(object sender, EventArgs e)
        {
            if (openFilePath == null)
            {
                MessageBox.Show("Сначала загрузите файл кнопкой «Открыть файл»", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                textBoxOut_EKD.Text = ds.CollectTextFromFile(openFilePath);
                textBoxOut_EKD.SelectionLength = 0;
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл: " + openFilePath, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButtonHelp_EKD_Click(object sender, EventArgs e)
        {
            FormAbout_EKD formAbout_EKD = new FormAbout_EKD();
            formAbout_EKD.ShowDialog();
        }
    }
}

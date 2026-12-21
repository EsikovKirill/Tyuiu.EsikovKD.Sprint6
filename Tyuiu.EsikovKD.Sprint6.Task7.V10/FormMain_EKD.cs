using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task7.V10.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task7.V10
{
    public class FormMain_EKD : Form
    {
        private ToolStrip toolStripMain_EKD;
        private ToolStripButton toolStripButtonOpenFile_EKD;
        private ToolStripButton toolStripButtonRun_EKD;
        private ToolStripButton toolStripButtonSave_EKD;
        private ToolStripButton toolStripButtonHelp_EKD;
        private Panel panelCondition_EKD;
        private Label labelCondition_EKD;
        private Label labelTask_EKD;
        private SplitContainer splitContainerMain_EKD;
        private Label labelInput_EKD;
        private Label labelOutput_EKD;
        private DataGridView dataGridViewIn_EKD;
        private DataGridView dataGridViewOut_EKD;
        private OpenFileDialog openFileDialogData_EKD;
        private SaveFileDialog saveFileDialogData_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();
        private string openFilePath;
        private int[,] resultMatrix;

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 7 | Вариант 10 | Есиков К. Д.";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            openFileDialogData_EKD = new OpenFileDialog();
            openFileDialogData_EKD.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogData_EKD.Title = "Выберите файл InPutFileTask7V10.csv";

            saveFileDialogData_EKD = new SaveFileDialog();
            saveFileDialogData_EKD.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogData_EKD.FileName = "OutPutFileTask7.csv";
            saveFileDialogData_EKD.Title = "Сохранить результат";

            toolStripMain_EKD = new ToolStrip();
            toolStripMain_EKD.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_EKD.Padding = new Padding(6, 4, 6, 4);
            toolStripMain_EKD.ShowItemToolTips = true;

            toolStripButtonOpenFile_EKD = new ToolStripButton();
            toolStripButtonOpenFile_EKD.Text = "Открыть файл";
            toolStripButtonOpenFile_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpenFile_EKD.AutoToolTip = false;
            toolStripButtonOpenFile_EKD.ToolTipText = "Загрузить файл в таблицу ввода";
            toolStripButtonOpenFile_EKD.Padding = new Padding(10, 10, 10, 10);
            toolStripButtonOpenFile_EKD.Click += toolStripButtonOpenFile_EKD_Click;

            toolStripButtonRun_EKD = new ToolStripButton();
            toolStripButtonRun_EKD.Text = "Выполнить";
            toolStripButtonRun_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonRun_EKD.AutoToolTip = false;
            toolStripButtonRun_EKD.ToolTipText = "Изменить значения в пятой строке";
            toolStripButtonRun_EKD.Padding = new Padding(10, 10, 10, 10);
            toolStripButtonRun_EKD.Click += toolStripButtonRun_EKD_Click;

            toolStripButtonSave_EKD = new ToolStripButton();
            toolStripButtonSave_EKD.Text = "Сохранить в файл";
            toolStripButtonSave_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_EKD.AutoToolTip = false;
            toolStripButtonSave_EKD.ToolTipText = "Сохранить обработанные данные в файл в формате CSV";
            toolStripButtonSave_EKD.Padding = new Padding(10, 10, 10, 10);
            toolStripButtonSave_EKD.Click += toolStripButtonSave_EKD_Click;

            toolStripButtonHelp_EKD = new ToolStripButton();
            toolStripButtonHelp_EKD.Text = "?";
            toolStripButtonHelp_EKD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonHelp_EKD.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            toolStripButtonHelp_EKD.Alignment = ToolStripItemAlignment.Right;
            toolStripButtonHelp_EKD.AutoToolTip = false;
            toolStripButtonHelp_EKD.ToolTipText = "О программе";
            toolStripButtonHelp_EKD.Padding = new Padding(10, 4, 10, 4);
            toolStripButtonHelp_EKD.Click += toolStripButtonHelp_EKD_Click;

            toolStripMain_EKD.Items.Add(toolStripButtonOpenFile_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonRun_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonSave_EKD);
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
            labelTask_EKD.Text = "Дан файл InPutFileTask7V10.csv, в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить в пятой строке значения от 5 до 10 на 0. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";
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

            dataGridViewIn_EKD = CreateGrid("dataGridViewIn_EKD");
            toolTipMain_EKD.SetToolTip(dataGridViewIn_EKD, "Матрица из файла");

            labelOutput_EKD = new Label();
            labelOutput_EKD.Text = "Вывод:";
            labelOutput_EKD.Dock = DockStyle.Top;
            labelOutput_EKD.Height = 22;
            labelOutput_EKD.Padding = new Padding(4, 4, 0, 0);

            dataGridViewOut_EKD = CreateGrid("dataGridViewOut_EKD");
            toolTipMain_EKD.SetToolTip(dataGridViewOut_EKD, "Обработанная матрица");

            splitContainerMain_EKD.Panel1.Controls.Add(dataGridViewIn_EKD);
            splitContainerMain_EKD.Panel1.Controls.Add(labelInput_EKD);
            splitContainerMain_EKD.Panel2.Controls.Add(dataGridViewOut_EKD);
            splitContainerMain_EKD.Panel2.Controls.Add(labelOutput_EKD);

            Load += FormMain_EKD_Load;

            Controls.Add(splitContainerMain_EKD);
            Controls.Add(panelCondition_EKD);
            Controls.Add(toolStripMain_EKD);
        }

        private DataGridView CreateGrid(string gridName)
        {
            DataGridView grid = new DataGridView();
            grid.Name = gridName;
            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.ColumnHeadersVisible = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.Silver;
            return grid;
        }

        private void FillGrid(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            for (int j = 0; j < columnCount; j++)
            {
                grid.Columns.Add("column" + j + "_EKD", "");
                grid.Columns[j].Width = 40;
            }
            for (int i = 0; i < rowCount; i++)
            {
                grid.Rows.Add();
                for (int j = 0; j < columnCount; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void FormMain_EKD_Load(object sender, EventArgs e)
        {
            splitContainerMain_EKD.SplitterDistance = splitContainerMain_EKD.Width / 2;
        }

        private static int[,] ReadRawMatrix(string path)
        {
            List<string[]> rows = new List<string[]>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (line.Trim().Length > 0)
                {
                    rows.Add(line.Trim().Split(';'));
                }
            }
            int columnCount = 0;
            foreach (string[] row in rows)
            {
                if (row.Length > columnCount)
                {
                    columnCount = row.Length;
                }
            }
            int[,] matrix = new int[rows.Count, columnCount];
            for (int i = 0; i < rows.Count; i++)
            {
                for (int j = 0; j < rows[i].Length; j++)
                {
                    matrix[i, j] = int.Parse(rows[i][j].Trim());
                }
            }
            return matrix;
        }

        private void toolStripButtonOpenFile_EKD_Click(object sender, EventArgs e)
        {
            if (openFileDialogData_EKD.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    openFilePath = openFileDialogData_EKD.FileName;
                    FillGrid(dataGridViewIn_EKD, ReadRawMatrix(openFilePath));
                    dataGridViewOut_EKD.Rows.Clear();
                    dataGridViewOut_EKD.Columns.Clear();
                    resultMatrix = null;
                }
                catch
                {
                    openFilePath = null;
                    MessageBox.Show("Не удалось прочитать файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                resultMatrix = ds.GetMatrix(openFilePath);
                FillGrid(dataGridViewOut_EKD, resultMatrix);
            }
            catch
            {
                MessageBox.Show("Не удалось обработать файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButtonSave_EKD_Click(object sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                MessageBox.Show("Сначала нажмите «Выполнить»", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (saveFileDialogData_EKD.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < resultMatrix.GetLength(0); i++)
                {
                    for (int j = 0; j < resultMatrix.GetLength(1); j++)
                    {
                        if (j > 0)
                        {
                            sb.Append(';');
                        }
                        sb.Append(resultMatrix[i, j]);
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(saveFileDialogData_EKD.FileName, sb.ToString());
                MessageBox.Show("Файл сохранён:\n" + saveFileDialogData_EKD.FileName, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButtonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 7, вариант 10\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nЗагрузка матрицы из CSV, замена значений от 5 до 10 в пятой строке на 0 и сохранение результата в файл OutPutFileTask7.csv", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

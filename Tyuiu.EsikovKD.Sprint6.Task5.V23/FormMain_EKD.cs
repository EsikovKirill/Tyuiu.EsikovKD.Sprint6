using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task5.V23.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task5.V23
{
    public class FormMain_EKD : Form
    {
        private GroupBox groupBoxCondition_EKD;
        private Label labelTask_EKD;
        private Label labelOutput_EKD;
        private Label labelFilePath_EKD;
        private DataGridView dataGridViewResult_EKD;
        private BarChartPanel_EKD chartDiagram_EKD;
        private Button buttonCalculate_EKD;
        private Button buttonOpenFile_EKD;
        private Button buttonHelp_EKD;
        private OpenFileDialog openFileDialogData_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();
        private string openFilePath;

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 5 | Вариант 23 | Есиков К. Д.";
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            openFilePath = Path.Combine(AppContext.BaseDirectory, "DataFiles", "InPutDataFileTask5V23.txt");

            openFileDialogData_EKD = new OpenFileDialog();
            openFileDialogData_EKD.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogData_EKD.Title = "Выберите файл с данными";

            groupBoxCondition_EKD = new GroupBox();
            groupBoxCondition_EKD.Text = "Условие";
            groupBoxCondition_EKD.Location = new Point(12, 6);
            groupBoxCondition_EKD.Size = new Size(560, 96);

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Прочитать данные из файла InPutDataFileTask5V23.txt. Вывести в dataGridView все числа, меньше 0, и построить диаграмму по этим значениям. Вещественные значения округлить до трёх знаков после запятой.";
            labelTask_EKD.Location = new Point(8, 18);
            labelTask_EKD.Size = new Size(544, 50);

            labelFilePath_EKD = new Label();
            labelFilePath_EKD.Text = "Файл: " + Path.GetFileName(openFilePath);
            labelFilePath_EKD.Location = new Point(8, 72);
            labelFilePath_EKD.Size = new Size(544, 18);
            labelFilePath_EKD.ForeColor = Color.DimGray;

            groupBoxCondition_EKD.Controls.Add(labelTask_EKD);
            groupBoxCondition_EKD.Controls.Add(labelFilePath_EKD);

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.BackColor = Color.FromArgb(0, 100, 0);
            buttonCalculate_EKD.ForeColor = Color.White;
            buttonCalculate_EKD.FlatStyle = FlatStyle.Flat;
            buttonCalculate_EKD.Location = new Point(584, 12);
            buttonCalculate_EKD.Size = new Size(98, 86);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Прочитать файл, вывести данные и построить диаграмму");

            buttonOpenFile_EKD = new Button();
            buttonOpenFile_EKD.Text = "Открыть файл";
            buttonOpenFile_EKD.BackColor = Color.FromArgb(65, 105, 225);
            buttonOpenFile_EKD.ForeColor = Color.White;
            buttonOpenFile_EKD.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_EKD.Location = new Point(688, 12);
            buttonOpenFile_EKD.Size = new Size(98, 86);
            buttonOpenFile_EKD.Click += buttonOpenFile_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonOpenFile_EKD, "Выбрать файл с данными");

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "Справка";
            buttonHelp_EKD.BackColor = Color.FromArgb(30, 144, 255);
            buttonHelp_EKD.ForeColor = Color.White;
            buttonHelp_EKD.FlatStyle = FlatStyle.Flat;
            buttonHelp_EKD.Location = new Point(792, 12);
            buttonHelp_EKD.Size = new Size(96, 86);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            labelOutput_EKD = new Label();
            labelOutput_EKD.Text = "Вывод данных:";
            labelOutput_EKD.Location = new Point(12, 112);
            labelOutput_EKD.AutoSize = true;

            dataGridViewResult_EKD = new DataGridView();
            dataGridViewResult_EKD.Location = new Point(12, 134);
            dataGridViewResult_EKD.Size = new Size(180, 454);
            dataGridViewResult_EKD.AllowUserToAddRows = false;
            dataGridViewResult_EKD.AllowUserToDeleteRows = false;
            dataGridViewResult_EKD.ReadOnly = true;
            dataGridViewResult_EKD.RowHeadersVisible = false;
            dataGridViewResult_EKD.BackgroundColor = Color.Silver;
            dataGridViewResult_EKD.Columns.Add("columnNumber_EKD", "№");
            dataGridViewResult_EKD.Columns.Add("columnValue_EKD", "Значение");
            dataGridViewResult_EKD.Columns[0].Width = 40;
            dataGridViewResult_EKD.Columns[1].Width = 110;
            toolTipMain_EKD.SetToolTip(dataGridViewResult_EKD, "Числа меньше нуля");

            chartDiagram_EKD = new BarChartPanel_EKD();
            chartDiagram_EKD.Location = new Point(204, 112);
            chartDiagram_EKD.Size = new Size(684, 476);
            chartDiagram_EKD.TitleText = "Диаграмма значений";
            chartDiagram_EKD.AxisXTitle = "Номер значения";
            chartDiagram_EKD.AxisYTitle = "Значение";

            Controls.Add(groupBoxCondition_EKD);
            Controls.Add(buttonCalculate_EKD);
            Controls.Add(buttonOpenFile_EKD);
            Controls.Add(buttonHelp_EKD);
            Controls.Add(labelOutput_EKD);
            Controls.Add(dataGridViewResult_EKD);
            Controls.Add(chartDiagram_EKD);

            AcceptButton = buttonCalculate_EKD;
        }

        private void buttonOpenFile_EKD_Click(object sender, EventArgs e)
        {
            if (openFileDialogData_EKD.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogData_EKD.FileName;
                labelFilePath_EKD.Text = "Файл: " + Path.GetFileName(openFilePath);
            }
        }

        private void buttonCalculate_EKD_Click(object sender, EventArgs e)
        {
            try
            {
                double[] valueArray = ds.LoadFromDataFile(openFilePath);
                dataGridViewResult_EKD.Rows.Clear();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult_EKD.Rows.Add(i + 1, valueArray[i]);
                }
                chartDiagram_EKD.ValuesY = valueArray;
                chartDiagram_EKD.Invalidate();
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл: " + openFilePath, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 5, вариант 23\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nЧтение чисел из файла InPutDataFileTask5V23.txt, вывод чисел меньше нуля в таблицу и построение диаграммы", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

using System.Drawing;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task3.V7.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task3.V7
{
    public class FormMain_EKD : Form
    {
        private GroupBox groupBoxCondition_EKD;
        private GroupBox groupBoxOutput_EKD;
        private Label labelTask_EKD;
        private Label labelMatrix_EKD;
        private Label labelResult_EKD;
        private DataGridView dataGridViewMatrix_EKD;
        private Button buttonHelp_EKD;
        private Button buttonCalculate_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();
        private int[,] matrix = {
            { 31, 25, -18, 12, 9 },
            { 6, 34, -2, 2, -18 },
            { -5, 4, 27, 4, -1 },
            { 4, 15, 34, -6, -10 },
            { 0, 8, 5, 14, -17 }
        };

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 3 | Вариант 7 | Есиков К. Д.";
            ClientSize = new Size(760, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            groupBoxCondition_EKD = new GroupBox();
            groupBoxCondition_EKD.Text = "Условие";
            groupBoxCondition_EKD.Location = new Point(12, 8);
            groupBoxCondition_EKD.Size = new Size(360, 340);

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в четвертом столбце. Результат вывести в DataGridView.";
            labelTask_EKD.Location = new Point(12, 26);
            labelTask_EKD.Size = new Size(336, 60);

            labelMatrix_EKD = new Label();
            labelMatrix_EKD.Font = new Font("Consolas", 11F);
            labelMatrix_EKD.Location = new Point(12, 100);
            labelMatrix_EKD.Size = new Size(336, 130);
            labelMatrix_EKD.Text = FormatMatrix(matrix);

            groupBoxCondition_EKD.Controls.Add(labelTask_EKD);
            groupBoxCondition_EKD.Controls.Add(labelMatrix_EKD);

            groupBoxOutput_EKD = new GroupBox();
            groupBoxOutput_EKD.Text = "Вывод данных";
            groupBoxOutput_EKD.Location = new Point(384, 8);
            groupBoxOutput_EKD.Size = new Size(364, 340);

            labelResult_EKD = new Label();
            labelResult_EKD.Text = "Результат:";
            labelResult_EKD.Location = new Point(12, 24);
            labelResult_EKD.AutoSize = true;

            dataGridViewMatrix_EKD = new DataGridView();
            dataGridViewMatrix_EKD.Location = new Point(12, 48);
            dataGridViewMatrix_EKD.Size = new Size(340, 200);
            dataGridViewMatrix_EKD.AllowUserToAddRows = false;
            dataGridViewMatrix_EKD.AllowUserToDeleteRows = false;
            dataGridViewMatrix_EKD.AllowUserToResizeColumns = false;
            dataGridViewMatrix_EKD.AllowUserToResizeRows = false;
            dataGridViewMatrix_EKD.ReadOnly = true;
            dataGridViewMatrix_EKD.ColumnHeadersVisible = false;
            dataGridViewMatrix_EKD.RowHeadersVisible = false;
            dataGridViewMatrix_EKD.BackgroundColor = Color.Silver;
            dataGridViewMatrix_EKD.ScrollBars = ScrollBars.None;
            for (int j = 0; j < 5; j++)
            {
                dataGridViewMatrix_EKD.Columns.Add("columnMatrix" + j + "_EKD", "");
                dataGridViewMatrix_EKD.Columns[j].Width = 60;
            }
            for (int i = 0; i < 5; i++)
            {
                dataGridViewMatrix_EKD.Rows.Add();
                dataGridViewMatrix_EKD.Rows[i].Height = 28;
            }
            dataGridViewMatrix_EKD.Size = new Size(5 * 60 + 3, 5 * 28 + 3);
            FillGrid(matrix);
            toolTipMain_EKD.SetToolTip(dataGridViewMatrix_EKD, "Матрица");

            groupBoxOutput_EKD.Controls.Add(labelResult_EKD);
            groupBoxOutput_EKD.Controls.Add(dataGridViewMatrix_EKD);

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "?";
            buttonHelp_EKD.Location = new Point(560, 360);
            buttonHelp_EKD.Size = new Size(40, 30);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.Location = new Point(610, 360);
            buttonCalculate_EKD.Size = new Size(138, 30);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Отсортировать по четвертому столбцу");

            Controls.Add(groupBoxCondition_EKD);
            Controls.Add(groupBoxOutput_EKD);
            Controls.Add(buttonHelp_EKD);
            Controls.Add(buttonCalculate_EKD);

            AcceptButton = buttonCalculate_EKD;
        }

        private string FormatMatrix(int[,] values)
        {
            string text = "";
            for (int i = 0; i < values.GetLength(0); i++)
            {
                for (int j = 0; j < values.GetLength(1); j++)
                {
                    text += string.Format("{0,5}", values[i, j]);
                }
                text += Environment.NewLine;
            }
            return text;
        }

        private void FillGrid(int[,] values)
        {
            for (int i = 0; i < values.GetLength(0); i++)
            {
                for (int j = 0; j < values.GetLength(1); j++)
                {
                    dataGridViewMatrix_EKD.Rows[i].Cells[j].Value = values[i, j];
                }
            }
        }

        private void buttonCalculate_EKD_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(matrix);
            FillGrid(res);
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 3, вариант 7\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nСортировка по возрастанию значений в четвертом столбце матрицы 5 на 5", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

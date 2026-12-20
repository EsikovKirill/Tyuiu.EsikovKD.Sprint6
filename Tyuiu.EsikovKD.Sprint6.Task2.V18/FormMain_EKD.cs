using System.Drawing;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task2.V18.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task2.V18
{
    public class FormMain_EKD : Form
    {
        private GroupBox groupBoxCondition_EKD;
        private GroupBox groupBoxInput_EKD;
        private GroupBox groupBoxOutput_EKD;
        private Label labelTask_EKD;
        private Label labelFormula_EKD;
        private Label labelStartValue_EKD;
        private Label labelStopValue_EKD;
        private Label labelResult_EKD;
        private TextBox textBoxStartValue_EKD;
        private TextBox textBoxStopValue_EKD;
        private DataGridView dataGridViewResult_EKD;
        private ChartPanel_EKD chartFunction_EKD;
        private Button buttonHelp_EKD;
        private Button buttonCalculate_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 2 | Вариант 18 | Есиков К. Д.";
            ClientSize = new Size(1000, 440);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            groupBoxCondition_EKD = new GroupBox();
            groupBoxCondition_EKD.Text = "Условие";
            groupBoxCondition_EKD.Location = new Point(12, 8);
            groupBoxCondition_EKD.Size = new Size(416, 270);

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Протабулировать функцию на заданном диапазоне с шагом 1. Выполнить проверку деления на ноль: при делении на ноль вернуть значение 0. Значения округлить до двух знаков после запятой. Результат вывести в DataGridView и построить график функции.";
            labelTask_EKD.Location = new Point(12, 26);
            labelTask_EKD.Size = new Size(396, 90);

            labelFormula_EKD = new Label();
            labelFormula_EKD.Text = "F(x) = 3cos(x) / (4x − 0,5) + sin(x) − 5x − 2";
            labelFormula_EKD.Font = new Font("Times New Roman", 13F, FontStyle.Italic);
            labelFormula_EKD.Location = new Point(12, 126);
            labelFormula_EKD.Size = new Size(396, 36);

            groupBoxCondition_EKD.Controls.Add(labelTask_EKD);
            groupBoxCondition_EKD.Controls.Add(labelFormula_EKD);

            groupBoxInput_EKD = new GroupBox();
            groupBoxInput_EKD.Text = "Ввод данных";
            groupBoxInput_EKD.Location = new Point(12, 290);
            groupBoxInput_EKD.Size = new Size(262, 140);

            labelStartValue_EKD = new Label();
            labelStartValue_EKD.Text = "Старт шага:";
            labelStartValue_EKD.Location = new Point(12, 28);
            labelStartValue_EKD.AutoSize = true;

            textBoxStartValue_EKD = new TextBox();
            textBoxStartValue_EKD.Text = "-5";
            textBoxStartValue_EKD.Location = new Point(12, 52);
            textBoxStartValue_EKD.Size = new Size(104, 23);
            toolTipMain_EKD.SetToolTip(textBoxStartValue_EKD, "Начало диапазона");

            labelStopValue_EKD = new Label();
            labelStopValue_EKD.Text = "Конец шага:";
            labelStopValue_EKD.Location = new Point(136, 28);
            labelStopValue_EKD.AutoSize = true;

            textBoxStopValue_EKD = new TextBox();
            textBoxStopValue_EKD.Text = "5";
            textBoxStopValue_EKD.Location = new Point(136, 52);
            textBoxStopValue_EKD.Size = new Size(104, 23);
            toolTipMain_EKD.SetToolTip(textBoxStopValue_EKD, "Конец диапазона");

            groupBoxInput_EKD.Controls.Add(labelStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(labelStopValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStopValue_EKD);

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "Справка";
            buttonHelp_EKD.BackColor = Color.FromArgb(30, 144, 255);
            buttonHelp_EKD.ForeColor = Color.White;
            buttonHelp_EKD.Font = new Font("Segoe UI", 8.5F);
            buttonHelp_EKD.FlatStyle = FlatStyle.Flat;
            buttonHelp_EKD.Location = new Point(282, 300);
            buttonHelp_EKD.Size = new Size(74, 128);
            buttonHelp_EKD.Padding = new Padding(0);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.BackColor = Color.FromArgb(0, 100, 0);
            buttonCalculate_EKD.ForeColor = Color.White;
            buttonCalculate_EKD.Font = new Font("Segoe UI", 8.5F);
            buttonCalculate_EKD.FlatStyle = FlatStyle.Flat;
            buttonCalculate_EKD.Location = new Point(360, 300);
            buttonCalculate_EKD.Size = new Size(74, 128);
            buttonCalculate_EKD.Padding = new Padding(0);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Протабулировать функцию и построить график");

            groupBoxOutput_EKD = new GroupBox();
            groupBoxOutput_EKD.Text = "Вывод данных";
            groupBoxOutput_EKD.Location = new Point(440, 8);
            groupBoxOutput_EKD.Size = new Size(548, 422);

            labelResult_EKD = new Label();
            labelResult_EKD.Text = "Результат:";
            labelResult_EKD.Location = new Point(12, 24);
            labelResult_EKD.AutoSize = true;

            dataGridViewResult_EKD = new DataGridView();
            dataGridViewResult_EKD.Location = new Point(12, 46);
            dataGridViewResult_EKD.Size = new Size(170, 364);
            dataGridViewResult_EKD.AllowUserToAddRows = false;
            dataGridViewResult_EKD.AllowUserToDeleteRows = false;
            dataGridViewResult_EKD.ReadOnly = true;
            dataGridViewResult_EKD.RowHeadersVisible = false;
            dataGridViewResult_EKD.BackgroundColor = Color.Silver;
            dataGridViewResult_EKD.Columns.Add("columnX_EKD", "X");
            dataGridViewResult_EKD.Columns.Add("columnFX_EKD", "F(X)");
            dataGridViewResult_EKD.Columns[0].Width = 70;
            dataGridViewResult_EKD.Columns[1].Width = 80;
            toolTipMain_EKD.SetToolTip(dataGridViewResult_EKD, "Таблица значений функции");

            chartFunction_EKD = new ChartPanel_EKD();
            chartFunction_EKD.Location = new Point(192, 46);
            chartFunction_EKD.Size = new Size(344, 364);
            chartFunction_EKD.TitleText = "График функции F(x)";
            chartFunction_EKD.AxisXTitle = "Ось X";
            chartFunction_EKD.AxisYTitle = "Ось Y";

            groupBoxOutput_EKD.Controls.Add(labelResult_EKD);
            groupBoxOutput_EKD.Controls.Add(dataGridViewResult_EKD);
            groupBoxOutput_EKD.Controls.Add(chartFunction_EKD);

            Controls.Add(groupBoxCondition_EKD);
            Controls.Add(groupBoxInput_EKD);
            Controls.Add(buttonHelp_EKD);
            Controls.Add(buttonCalculate_EKD);
            Controls.Add(groupBoxOutput_EKD);

            AcceptButton = buttonCalculate_EKD;
        }

        private void buttonCalculate_EKD_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStartValue_EKD.Text);
                int stopValue = Convert.ToInt32(textBoxStopValue_EKD.Text);
                if (startValue > stopValue)
                {
                    MessageBox.Show("Старт шага не может быть больше конца", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                double[] valueArray = ds.GetMassFunction(startValue, stopValue);
                double[] xArray = new double[valueArray.Length];
                dataGridViewResult_EKD.Rows.Clear();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    xArray[i] = startValue + i;
                    dataGridViewResult_EKD.Rows.Add(startValue + i, valueArray[i]);
                }
                chartFunction_EKD.ValuesX = xArray;
                chartFunction_EKD.ValuesY = valueArray;
                chartFunction_EKD.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введите целые числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 2, вариант 18\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nТабулирование функции F(x) = 3cos(x) / (4x - 0,5) + sin(x) - 5x - 2 и построение графика", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

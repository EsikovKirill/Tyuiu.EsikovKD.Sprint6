using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task1.V20.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task1.V20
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
        private TextBox textBoxOutPutResult_EKD;
        private Button buttonHelp_EKD;
        private Button buttonCalculate_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 1 | Вариант 20 | Есиков К. Д.";
            ClientSize = new Size(900, 440);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            groupBoxCondition_EKD = new GroupBox();
            groupBoxCondition_EKD.Text = "Условие";
            groupBoxCondition_EKD.Location = new Point(12, 8);
            groupBoxCondition_EKD.Size = new Size(500, 270);

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Протабулировать функцию на заданном диапазоне с шагом 1. Выполнить проверку деления на ноль: при делении на ноль вернуть значение 0. Значения округлить до двух знаков после запятой. Результат вывести в виде таблицы.";
            labelTask_EKD.Location = new Point(12, 26);
            labelTask_EKD.Size = new Size(476, 70);

            labelFormula_EKD = new Label();
            labelFormula_EKD.Text = "F(x) = (2x − 3) / (cos(x) − 2x) + 5x − sin(x)";
            labelFormula_EKD.Font = new Font("Times New Roman", 14F, FontStyle.Italic);
            labelFormula_EKD.Location = new Point(12, 110);
            labelFormula_EKD.Size = new Size(476, 36);

            groupBoxCondition_EKD.Controls.Add(labelTask_EKD);
            groupBoxCondition_EKD.Controls.Add(labelFormula_EKD);

            groupBoxInput_EKD = new GroupBox();
            groupBoxInput_EKD.Text = "Ввод данных";
            groupBoxInput_EKD.Location = new Point(12, 290);
            groupBoxInput_EKD.Size = new Size(330, 140);

            labelStartValue_EKD = new Label();
            labelStartValue_EKD.Text = "Старт шага:";
            labelStartValue_EKD.Location = new Point(12, 28);
            labelStartValue_EKD.AutoSize = true;

            textBoxStartValue_EKD = new TextBox();
            textBoxStartValue_EKD.Text = "-5";
            textBoxStartValue_EKD.Location = new Point(12, 52);
            textBoxStartValue_EKD.Size = new Size(140, 23);
            toolTipMain_EKD.SetToolTip(textBoxStartValue_EKD, "Начало диапазона");

            labelStopValue_EKD = new Label();
            labelStopValue_EKD.Text = "Конец шага:";
            labelStopValue_EKD.Location = new Point(172, 28);
            labelStopValue_EKD.AutoSize = true;

            textBoxStopValue_EKD = new TextBox();
            textBoxStopValue_EKD.Text = "5";
            textBoxStopValue_EKD.Location = new Point(172, 52);
            textBoxStopValue_EKD.Size = new Size(140, 23);
            toolTipMain_EKD.SetToolTip(textBoxStopValue_EKD, "Конец диапазона");

            groupBoxInput_EKD.Controls.Add(labelStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(labelStopValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStopValue_EKD);

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "Справка";
            buttonHelp_EKD.BackColor = Color.FromArgb(30, 144, 255);
            buttonHelp_EKD.ForeColor = Color.White;
            buttonHelp_EKD.FlatStyle = FlatStyle.Flat;
            buttonHelp_EKD.Location = new Point(352, 300);
            buttonHelp_EKD.Size = new Size(76, 128);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.BackColor = Color.FromArgb(0, 100, 0);
            buttonCalculate_EKD.ForeColor = Color.White;
            buttonCalculate_EKD.FlatStyle = FlatStyle.Flat;
            buttonCalculate_EKD.Location = new Point(436, 300);
            buttonCalculate_EKD.Size = new Size(76, 128);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Протабулировать функцию");

            groupBoxOutput_EKD = new GroupBox();
            groupBoxOutput_EKD.Text = "Вывод данных";
            groupBoxOutput_EKD.Location = new Point(528, 8);
            groupBoxOutput_EKD.Size = new Size(360, 422);

            labelResult_EKD = new Label();
            labelResult_EKD.Text = "Результат:";
            labelResult_EKD.Location = new Point(12, 24);
            labelResult_EKD.AutoSize = true;

            textBoxOutPutResult_EKD = new TextBox();
            textBoxOutPutResult_EKD.Multiline = true;
            textBoxOutPutResult_EKD.ReadOnly = true;
            textBoxOutPutResult_EKD.ScrollBars = ScrollBars.Vertical;
            textBoxOutPutResult_EKD.Font = new Font("Consolas", 10F);
            textBoxOutPutResult_EKD.Location = new Point(12, 46);
            textBoxOutPutResult_EKD.Size = new Size(336, 364);
            toolTipMain_EKD.SetToolTip(textBoxOutPutResult_EKD, "Таблица значений функции");

            groupBoxOutput_EKD.Controls.Add(labelResult_EKD);
            groupBoxOutput_EKD.Controls.Add(textBoxOutPutResult_EKD);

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
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("+------------+------------+");
                sb.AppendLine("|     x      |    F(x)    |");
                sb.AppendLine("+------------+------------+");
                for (int i = 0; i < valueArray.Length; i++)
                {
                    sb.AppendLine(string.Format("| {0,10} | {1,10:F2} |", startValue + i, valueArray[i]));
                }
                sb.AppendLine("+------------+------------+");
                textBoxOutPutResult_EKD.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Введите целые числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 1, вариант 20\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nТабулирование функции F(x) = (2x - 3) / (cos(x) - 2x) + 5x - sin(x)", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

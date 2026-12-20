using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task4.V26.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task4.V26
{
    public class FormMain_EKD : Form
    {
        private GroupBox groupBoxCondition_EKD;
        private GroupBox groupBoxInput_EKD;
        private Label labelTask_EKD;
        private Label labelStartValue_EKD;
        private Label labelStopValue_EKD;
        private Label labelOutput_EKD;
        private TextBox textBoxStartValue_EKD;
        private TextBox textBoxStopValue_EKD;
        private TextBox textBoxOutPutResult_EKD;
        private ChartPanel_EKD chartFunction_EKD;
        private Button buttonCalculate_EKD;
        private Button buttonSave_EKD;
        private Button buttonHelp_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();
        private double[] valueArray;

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 4 | Вариант 26 | Есиков К. Д.";
            ClientSize = new Size(1000, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            groupBoxCondition_EKD = new GroupBox();
            groupBoxCondition_EKD.Text = "Условие";
            groupBoxCondition_EKD.Location = new Point(12, 6);
            groupBoxCondition_EKD.Size = new Size(430, 96);

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Протабулировать функцию F(x) = 5 − 3x + (1 + sin(x)) / (2x − 0,5) на заданном диапазоне. Результат вывести в textBox, построить график функции и сохранить в файл OutPutFileTask4V26.txt по нажатию кнопки.";
            labelTask_EKD.Location = new Point(8, 18);
            labelTask_EKD.Size = new Size(414, 72);

            groupBoxCondition_EKD.Controls.Add(labelTask_EKD);

            groupBoxInput_EKD = new GroupBox();
            groupBoxInput_EKD.Text = "Ввод данных";
            groupBoxInput_EKD.Location = new Point(452, 6);
            groupBoxInput_EKD.Size = new Size(280, 96);

            labelStartValue_EKD = new Label();
            labelStartValue_EKD.Text = "Старт шага:";
            labelStartValue_EKD.Location = new Point(10, 22);
            labelStartValue_EKD.AutoSize = true;

            textBoxStartValue_EKD = new TextBox();
            textBoxStartValue_EKD.Text = "-5";
            textBoxStartValue_EKD.Location = new Point(10, 46);
            textBoxStartValue_EKD.Size = new Size(120, 23);
            toolTipMain_EKD.SetToolTip(textBoxStartValue_EKD, "Начало диапазона");

            labelStopValue_EKD = new Label();
            labelStopValue_EKD.Text = "Конец шага:";
            labelStopValue_EKD.Location = new Point(145, 22);
            labelStopValue_EKD.AutoSize = true;

            textBoxStopValue_EKD = new TextBox();
            textBoxStopValue_EKD.Text = "5";
            textBoxStopValue_EKD.Location = new Point(145, 46);
            textBoxStopValue_EKD.Size = new Size(120, 23);
            toolTipMain_EKD.SetToolTip(textBoxStopValue_EKD, "Конец диапазона");

            groupBoxInput_EKD.Controls.Add(labelStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStartValue_EKD);
            groupBoxInput_EKD.Controls.Add(labelStopValue_EKD);
            groupBoxInput_EKD.Controls.Add(textBoxStopValue_EKD);

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.BackColor = Color.FromArgb(0, 100, 0);
            buttonCalculate_EKD.ForeColor = Color.White;
            buttonCalculate_EKD.FlatStyle = FlatStyle.Flat;
            buttonCalculate_EKD.Location = new Point(742, 12);
            buttonCalculate_EKD.Size = new Size(78, 86);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Протабулировать функцию и построить график");

            buttonSave_EKD = new Button();
            buttonSave_EKD.Text = "Сохранить";
            buttonSave_EKD.BackColor = Color.FromArgb(65, 105, 225);
            buttonSave_EKD.ForeColor = Color.White;
            buttonSave_EKD.FlatStyle = FlatStyle.Flat;
            buttonSave_EKD.Location = new Point(826, 12);
            buttonSave_EKD.Size = new Size(78, 86);
            buttonSave_EKD.Click += buttonSave_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonSave_EKD, "Сохранить результат в файл OutPutFileTask4V26.txt");

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "Справка";
            buttonHelp_EKD.BackColor = Color.FromArgb(30, 144, 255);
            buttonHelp_EKD.ForeColor = Color.White;
            buttonHelp_EKD.FlatStyle = FlatStyle.Flat;
            buttonHelp_EKD.Location = new Point(910, 12);
            buttonHelp_EKD.Size = new Size(78, 86);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            labelOutput_EKD = new Label();
            labelOutput_EKD.Text = "Вывод:";
            labelOutput_EKD.Location = new Point(12, 112);
            labelOutput_EKD.AutoSize = true;

            textBoxOutPutResult_EKD = new TextBox();
            textBoxOutPutResult_EKD.Multiline = true;
            textBoxOutPutResult_EKD.ReadOnly = true;
            textBoxOutPutResult_EKD.ScrollBars = ScrollBars.Vertical;
            textBoxOutPutResult_EKD.Location = new Point(12, 134);
            textBoxOutPutResult_EKD.Size = new Size(200, 374);
            toolTipMain_EKD.SetToolTip(textBoxOutPutResult_EKD, "Значения функции");

            chartFunction_EKD = new ChartPanel_EKD();
            chartFunction_EKD.Location = new Point(224, 112);
            chartFunction_EKD.Size = new Size(764, 396);
            chartFunction_EKD.TitleText = "График функции F(x)";
            chartFunction_EKD.AxisXTitle = "Ось X";
            chartFunction_EKD.AxisYTitle = "Ось Y";

            Controls.Add(groupBoxCondition_EKD);
            Controls.Add(groupBoxInput_EKD);
            Controls.Add(buttonCalculate_EKD);
            Controls.Add(buttonSave_EKD);
            Controls.Add(buttonHelp_EKD);
            Controls.Add(labelOutput_EKD);
            Controls.Add(textBoxOutPutResult_EKD);
            Controls.Add(chartFunction_EKD);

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
                valueArray = ds.GetMassFunction(startValue, stopValue);
                double[] xArray = new double[valueArray.Length];
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    xArray[i] = startValue + i;
                    sb.AppendLine(valueArray[i].ToString());
                }
                textBoxOutPutResult_EKD.Text = sb.ToString();
                chartFunction_EKD.ValuesX = xArray;
                chartFunction_EKD.ValuesY = valueArray;
                chartFunction_EKD.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введите целые числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_EKD_Click(object sender, EventArgs e)
        {
            if (valueArray == null)
            {
                MessageBox.Show("Сначала нажмите «Выполнить»", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SaveFileDialog saveFileDialogResult_EKD = new SaveFileDialog();
            saveFileDialogResult_EKD.FileName = "OutPutFileTask4V26.txt";
            saveFileDialogResult_EKD.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialogResult_EKD.InitialDirectory = Directory.GetCurrentDirectory();
            if (saveFileDialogResult_EKD.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    sb.AppendLine(valueArray[i].ToString());
                }
                File.WriteAllText(saveFileDialogResult_EKD.FileName, sb.ToString());
                MessageBox.Show("Файл сохранён:\n" + saveFileDialogResult_EKD.FileName, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 4, вариант 26\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nТабулирование функции F(x) = 5 - 3x + (1 + sin(x)) / (2x - 0,5), график и сохранение результата в файл OutPutFileTask4V26.txt", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

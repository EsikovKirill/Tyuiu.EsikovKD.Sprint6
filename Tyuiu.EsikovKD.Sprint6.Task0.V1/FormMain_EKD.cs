using System.Drawing;
using System.Windows.Forms;
using Tyuiu.EsikovKD.Sprint6.Task0.V1.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task0.V1
{
    public class FormMain_EKD : Form
    {
        private Label labelCondition_EKD;
        private Label labelTask_EKD;
        private Label labelInputData_EKD;
        private Label labelInputX_EKD;
        private Label labelOutputData_EKD;
        private Label labelResult_EKD;
        private TextBox textBoxInputX_EKD;
        private TextBox textBoxOutPutResult_EKD;
        private Button buttonCalculate_EKD;
        private Button buttonHelp_EKD;
        private Panel panelFormula_EKD;
        private ToolTip toolTipMain_EKD;
        private DataService ds = new DataService();

        public FormMain_EKD()
        {
            Text = "Спринт 6 | Таск 0 | Вариант 1 | Есиков К. Д.";
            ClientSize = new Size(600, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            toolTipMain_EKD = new ToolTip();

            labelCondition_EKD = new Label();
            labelCondition_EKD.Text = "Условие";
            labelCondition_EKD.Location = new Point(30, 20);
            labelCondition_EKD.AutoSize = true;

            labelTask_EKD = new Label();
            labelTask_EKD.Text = "Вычислить значение выражения при x = 3. Результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            labelTask_EKD.Location = new Point(30, 45);
            labelTask_EKD.Size = new Size(340, 70);

            panelFormula_EKD = new Panel();
            panelFormula_EKD.Location = new Point(400, 20);
            panelFormula_EKD.Size = new Size(170, 90);
            panelFormula_EKD.BackColor = Color.White;
            panelFormula_EKD.BorderStyle = BorderStyle.FixedSingle;
            panelFormula_EKD.Paint += panelFormula_EKD_Paint;

            labelInputData_EKD = new Label();
            labelInputData_EKD.Text = "Ввод данных";
            labelInputData_EKD.Location = new Point(30, 225);
            labelInputData_EKD.AutoSize = true;

            labelInputX_EKD = new Label();
            labelInputX_EKD.Text = "Переменная X:";
            labelInputX_EKD.Location = new Point(30, 255);
            labelInputX_EKD.AutoSize = true;

            textBoxInputX_EKD = new TextBox();
            textBoxInputX_EKD.Text = "3";
            textBoxInputX_EKD.Location = new Point(30, 277);
            textBoxInputX_EKD.Size = new Size(150, 23);
            toolTipMain_EKD.SetToolTip(textBoxInputX_EKD, "Введите целое значение x");

            labelOutputData_EKD = new Label();
            labelOutputData_EKD.Text = "Вывод данных";
            labelOutputData_EKD.Location = new Point(400, 225);
            labelOutputData_EKD.AutoSize = true;

            labelResult_EKD = new Label();
            labelResult_EKD.Text = "Результат";
            labelResult_EKD.Location = new Point(400, 255);
            labelResult_EKD.AutoSize = true;

            textBoxOutPutResult_EKD = new TextBox();
            textBoxOutPutResult_EKD.ReadOnly = true;
            textBoxOutPutResult_EKD.Location = new Point(400, 277);
            textBoxOutPutResult_EKD.Size = new Size(170, 23);
            toolTipMain_EKD.SetToolTip(textBoxOutPutResult_EKD, "Результат вычисления");

            buttonHelp_EKD = new Button();
            buttonHelp_EKD.Text = "?";
            buttonHelp_EKD.Location = new Point(390, 350);
            buttonHelp_EKD.Size = new Size(35, 28);
            buttonHelp_EKD.Click += buttonHelp_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonHelp_EKD, "О программе");

            buttonCalculate_EKD = new Button();
            buttonCalculate_EKD.Text = "Выполнить";
            buttonCalculate_EKD.Location = new Point(440, 350);
            buttonCalculate_EKD.Size = new Size(130, 28);
            buttonCalculate_EKD.Click += buttonCalculate_EKD_Click;
            toolTipMain_EKD.SetToolTip(buttonCalculate_EKD, "Вычислить значение выражения");

            Controls.Add(labelCondition_EKD);
            Controls.Add(labelTask_EKD);
            Controls.Add(panelFormula_EKD);
            Controls.Add(labelInputData_EKD);
            Controls.Add(labelInputX_EKD);
            Controls.Add(textBoxInputX_EKD);
            Controls.Add(labelOutputData_EKD);
            Controls.Add(labelResult_EKD);
            Controls.Add(textBoxOutPutResult_EKD);
            Controls.Add(buttonHelp_EKD);
            Controls.Add(buttonCalculate_EKD);

            AcceptButton = buttonCalculate_EKD;
        }

        private void panelFormula_EKD_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Font font = new Font("Times New Roman", 14F, FontStyle.Italic);
            Brush brush = Brushes.Black;
            g.DrawString("y(x) =", font, brush, 8, 30);
            g.DrawString("x", font, brush, 96, 10);
            g.DrawLine(Pens.Black, 70, 44, 150, 44);
            g.DrawString("x³ + 2", font, brush, 80, 46);
        }

        private void buttonCalculate_EKD_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxInputX_EKD.Text);
                double res = ds.Calculate(x);
                textBoxOutPutResult_EKD.Text = res.ToString();
            }
            catch
            {
                MessageBox.Show("Введите целое число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_EKD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 6, таск 0, вариант 1\nВыполнил: Есиков К. Д., группа ИБКСб-26-1\nВычисление y(x) = x / (x^3 + 2)", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

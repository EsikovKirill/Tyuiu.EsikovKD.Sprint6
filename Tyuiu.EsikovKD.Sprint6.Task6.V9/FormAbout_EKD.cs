using System.Drawing;
using System.Windows.Forms;
namespace Tyuiu.EsikovKD.Sprint6.Task6.V9
{
    public class FormAbout_EKD : Form
    {
        private Label labelAbout_EKD;
        private Button buttonClose_EKD;

        public FormAbout_EKD()
        {
            Text = "О программе";
            ClientSize = new Size(420, 190);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9F);

            labelAbout_EKD = new Label();
            labelAbout_EKD.Text = "Разработчик: Есиков Кирилл Дмитриевич\nгруппа ИБКСб-26-1\n\nПрограмма разработана в рамках изучения языка C#\n\nСпринт 6 | Таск 6 | Вариант 9\nTyuiu.EsikovKD.Sprint6.Task6.V9";
            labelAbout_EKD.Location = new Point(16, 14);
            labelAbout_EKD.Size = new Size(388, 126);

            buttonClose_EKD = new Button();
            buttonClose_EKD.Text = "Закрыть";
            buttonClose_EKD.Location = new Point(314, 148);
            buttonClose_EKD.Size = new Size(90, 28);
            buttonClose_EKD.DialogResult = DialogResult.OK;

            Controls.Add(labelAbout_EKD);
            Controls.Add(buttonClose_EKD);
            AcceptButton = buttonClose_EKD;
        }
    }
}

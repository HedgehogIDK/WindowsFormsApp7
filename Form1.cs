using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp7
{
    public partial class Form1 : Form
    {
        TextBox input;
        Button btn;
        Label output;
        RadioButton rbYears, rbMonths, rbDays, rbHours, rbMinutes, rbSeconds;

        public Form1()
        {
            InitializeComponent();

            input = new TextBox() { Location = new System.Drawing.Point(20, 20), Width = 150 };
            btn = new Button() { Location = new System.Drawing.Point(180, 20), Text = "Рассчитать" };
            output = new Label() { Location = new System.Drawing.Point(20, 160), AutoSize = true };

            rbYears = new RadioButton() { Location = new System.Drawing.Point(20, 60), Text = "Годы" };
            rbMonths = new RadioButton() { Location = new System.Drawing.Point(20, 80), Text = "Месяцы" };
            rbDays = new RadioButton() { Location = new System.Drawing.Point(20, 100), Text = "Дни" };
            rbHours = new RadioButton() { Location = new System.Drawing.Point(20, 120), Text = "Часы" };
            rbMinutes = new RadioButton() { Location = new System.Drawing.Point(100, 60), Text = "Минуты" };
            rbSeconds = new RadioButton() { Location = new System.Drawing.Point(100, 80), Text = "Секунды" };

            rbDays.Checked = true;

            btn.Click += Btn_Click;

            this.Controls.Add(input);
            this.Controls.Add(btn);
            this.Controls.Add(output);
            this.Controls.Add(rbYears);
            this.Controls.Add(rbMonths);
            this.Controls.Add(rbDays);
            this.Controls.Add(rbHours);
            this.Controls.Add(rbMinutes);
            this.Controls.Add(rbSeconds);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (DateTime.TryParse(input.Text, out DateTime target))
            {
                TimeSpan diff = target - DateTime.Now;
                if (diff.TotalSeconds < 0)
                {
                    output.Text = "Эта дата уже прошла.";
                    return;
                }

                if (rbYears.Checked)
                    output.Text = $"Осталось ~ {diff.TotalDays / 365.25:F2} лет";
                else if (rbMonths.Checked)
                    output.Text = $"Осталось ~ {diff.TotalDays / 30.44:F2} месяцев";
                else if (rbDays.Checked)
                    output.Text = $"Осталось {diff.TotalDays:F0} дней";
                else if (rbHours.Checked)
                    output.Text = $"Осталось {diff.TotalHours:F0} часов";
                else if (rbMinutes.Checked)
                    output.Text = $"Осталось {diff.TotalMinutes:F0} минут";
                else if (rbSeconds.Checked)
                    output.Text = $"Осталось {diff.TotalSeconds:F0} секунд";
            }
            else
            {
                MessageBox.Show("Неверный формат даты! Используйте ГГГГ-ММ-ДД или ДД.ММ.ГГГГ.");
            }
        }
    }
}

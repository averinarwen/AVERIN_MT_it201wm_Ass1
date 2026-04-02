using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AVERIN_MT_it201wm_Ass1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double prelim = CalculateTerm(
                    new TextBox[] { txtP_As1, txtP_As2, txtP_Sw1, txtP_Sw2, txtP_Rec1, txtP_Rec2 },
                    new TextBox[] { txtP_Lab1, txtP_Lab2, txtP_Lab3, txtP_Lab4 },
                    new TextBox[] { txtP_Q1, txtP_Q2, txtP_Q3, txtP_Q4 },
                    new TextBox[] { txtP_LE1, txtP_LE2, txtP_LE3, txtP_LE4 },
                    txtP_Exam, "Prelim");
                txtP_Grade.Text = prelim.ToString("F2");

                double midterm = CalculateTerm(
                    new TextBox[] { txtM_As1, txtM_As2, txtM_Sw1, txtM_Sw2, txtM_Rec1, txtM_Rec2 },
                    new TextBox[] { txtM_Lab1, txtM_Lab2, txtM_Lab3, txtM_Lab4 },
                    new TextBox[] { txtM_Q1, txtM_Q2, txtM_Q3, txtM_Q4 },
                    new TextBox[] { txtM_LE1, txtM_LE2, txtM_LE3, txtM_LE4 },
                    txtM_Exam, "Midterm");
                txtM_Grade.Text = midterm.ToString("F2");

                double finals = CalculateTerm(
                    new TextBox[] { txtF_As1, txtF_As2, txtF_Sw1, txtF_Sw2, txtF_Rec1, txtF_Rec2 },
                    new TextBox[] { txtF_Lab1, txtF_Lab2, txtF_Lab3, txtF_Lab4 },
                    new TextBox[] { txtF_Q1, txtF_Q2, txtF_Q3, txtF_Q4 },
                    null, "Finals");
                txtF_Grade.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.34);
                txtOverallGPA.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private double CalculateTerm(TextBox[] cp, TextBox[] lab, TextBox[] quiz, TextBox[] le, TextBox exam, string term)
        {
            double classPerformance = GetGroupAverage(cp);
            double labExercise = GetGroupAverage(lab);
            double quizzes = GetGroupAverage(quiz);
            double writtenExam = ProcessScore(exam);

            if (term == "Finals")
            {
                double pScore = ProcessScore(txtF_Pres);
                double mScore = ProcessScore(txtF_Manu);
                double finalProject = (pScore + mScore) / 2;

                return (classPerformance * 0.05) + (labExercise * 0.10) + (quizzes * 0.20) + (finalProject * 0.25) + (writtenExam * 0.40);
            }
            else
            {
                double labExam = GetGroupAverage(le);
                return (classPerformance * 0.10) + (labExercise * 0.10) + (quizzes * 0.20) + (labExam * 0.20) + (writtenExam * 0.40);
            }
        }

        private double GetGroupAverage(TextBox[] boxes)
        {
            if (boxes == null || boxes.Length == 0) return 0;

            double totalTransmuted = 0;

            for (int i = 0; i < boxes.Length; i++)
            {
                totalTransmuted += ProcessScore(boxes[i]);
            }

            return totalTransmuted / boxes.Length;
        }

        private double ProcessScore(TextBox tb)
        {
            double score = double.Parse(tb.Text);
            double total = 100;

            if (score > total)
            {
                MessageBox.Show("Score cannot be greater than Total.");
                throw new Exception("Validation Error");
            }
            else
            {
                if (score < 0 || total < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    throw new Exception("Validation Error");
                }
            }

            return (score / total) * 60 + 40;
        }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) c.Text = "";
                if (c is GroupBox) { foreach (Control gc in c.Controls) if (gc is TextBox) gc.Text = ""; }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }
    }
}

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
                    txtP_As1, txtP_As2, txtP_Sw1, txtP_Sw2, txtP_Rec1, txtP_Rec2,
                    txtP_Lab1, txtP_Lab2, txtP_Lab3, txtP_Lab4,
                    txtP_Q1, txtP_Q2, txtP_Q3, txtP_Q4,
                    txtP_LE1, txtP_LE2, txtP_LE3, txtP_LE4,
                    txtP_Exam, "Prelim");
                txtP_Grade.Text = prelim.ToString("F2");

                double midterm = CalculateTerm(
                    txtM_As1, txtM_As2, txtM_Sw1, txtM_Sw2, txtM_Rec1, txtM_Rec2,
                    txtM_Lab1, txtM_Lab2, txtM_Lab3, txtM_Lab4,
                    txtM_Q1, txtM_Q2, txtM_Q3, txtM_Q4,
                    txtM_LE1, txtM_LE2, txtM_LE3, txtM_LE4,
                    txtM_Exam, "Midterm");
                txtM_Grade.Text = midterm.ToString("F2");

                double finals = CalculateTerm(
                    txtF_As1, txtF_As2, txtF_Sw1, txtF_Sw2, txtF_Rec1, txtF_Rec2,
                    txtF_Lab1, txtF_Lab2, txtF_Lab3, txtF_Lab4,
                    txtF_Q1, txtF_Q2, txtF_Q3, txtF_Q4,
                    null, null, null, null,
                    txtF_Exam, "Finals");
                txtF_Grade.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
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
                if (ex.Message != "Validation Error")
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private double CalculateTerm(TextBox as1, TextBox as2, TextBox sw1, TextBox sw2, TextBox r1, TextBox r2,
                                    TextBox l1, TextBox l2, TextBox l3, TextBox l4,
                                    TextBox q1, TextBox q2, TextBox q3, TextBox q4,
                                    TextBox le1, TextBox le2, TextBox le3, TextBox le4,
                                    TextBox exam, string term)
        {
            double classPerformance = (ProcessScore(as1) + ProcessScore(as2) + ProcessScore(sw1) +
                                       ProcessScore(sw2) + ProcessScore(r1) + ProcessScore(r2)) / 6;

            double labExercise = (ProcessScore(l1) + ProcessScore(l2) + ProcessScore(l3) + ProcessScore(l4)) / 4;

            double quizzes = (ProcessScore(q1) + ProcessScore(q2) + ProcessScore(q3) + ProcessScore(q4)) / 4;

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
                double labExam = (ProcessScore(le1) + ProcessScore(le2) + ProcessScore(le3) + ProcessScore(le4)) / 4;
                return (classPerformance * 0.10) + (labExercise * 0.10) + (quizzes * 0.20) + (labExam * 0.20) + (writtenExam * 0.40);
            }
        }

        private double ProcessScore(TextBox tb)
        {
            if (tb == null) return 0;

            double score = double.Parse(tb.Text);
            double total = 100;

            if (score > total)
            {
                MessageBox.Show("Score cannot be greater than Total.");
                throw new Exception("Validation Error");
            }
            else if (score < 0)
            {
                MessageBox.Show("Values must not be negative.");
                throw new Exception("Validation Error");
            }

            return (score / total) * 60 + 40;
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

using LifeDecisionSupportSystem_FunctionBased;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sison_IT202WM_LABACT3CDBS_MIDTERM
{
    public partial class Form1 : Form
    {

        DecisionFunctions df = new DecisionFunctions();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (df.IsEmpty(txtBudget.Text) || df.IsEmpty(txtCost.Text) || df.IsEmpty(txtImportance.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!df.IsNumeric(txtBudget.Text) || !df.IsNumeric(txtCost.Text) || !df.IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Invalid numeric input.");
                return;
            }

            double budget = Convert.ToDouble(txtBudget.Text);
            double cost = Convert.ToDouble(txtCost.Text);
            int importance = Convert.ToInt32(txtImportance.Text);

            string urgency = cmbUrgency.Text;
            string riskInput = cmbRisk.Text;

            string affordability = df.CheckAffordability(budget, cost);
            int priority = df.ComputePriority(importance, urgency);
            string risk = df.EvaluateRisk(riskInput);
            string decision = df.GenerateDecision(affordability, priority, risk);
            string explanation = df.GenerateExplanation(affordability, priority, risk);

            df.DisplayResult(
                affordability,
                priority,
                risk,
                decision,
                explanation,
                txt1,
                txt2,
                txt3,
                txt4,
                txt5
            );
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            df.ResetFields(
            txtBudget,
            txtCost,
            cmbUrgency,
            txtImportance,
            cmbRisk,
            txt1,
            txt2,
            txt3,
            txt4,
            txt5
                  );

        }

        private void lblExplanation_Click(object sender, EventArgs e)
        {

        }
    }
 }


using System;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public class DecisionFunctions
    {
        // 1. Validation Functions
        public bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        public bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        // 2. Financial Feasibility
        public string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost)
                return "Affordable";
            else if (budget >= cost * 0.7)
                return "Critical";
            else
                return "Not Affordable";
        }

        // 3. Priority Score
        public int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;

            switch (urgency)
            {
                case "Low": urgencyWeight = 1; break;
                case "Medium": urgencyWeight = 2; break;
                case "High": urgencyWeight = 3; break;
            }

            return importance * urgencyWeight;
        }

        // 4. Risk Evaluation
        public string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                case "High": return "High Risk";
                default: return "Unknown";
            }
        }

        // 5. Decision Engine
        public string GenerateDecision(string affordability, int priority, string risk)
        {
            if (affordability == "Affordable" && priority >= 20 && risk == "Safe")
                return "Proceed Immediately";

            if (affordability != "Not Affordable" && risk != "High Risk")
                return "Proceed with Caution";

            if (affordability == "Critical" || priority < 10)
                return "Delay Decision";

            return "Not Recommended";
        }

        // 6. Explanation Generator
        public string GenerateExplanation(string affordability, int priority, string risk)
        {
            return $"Affordability: {affordability}, Priority Score: {priority}, Risk: {risk}.";
        }

        // 7. Display Function
        public void DisplayResult(
            string affordability,
            int priority,
            string risk,
            string decision,
            string explanation,
            System.Windows.Forms.Label lblAff,
            System.Windows.Forms.Label lblPri,
            System.Windows.Forms.Label lblRisk,
            System.Windows.Forms.Label lblDec,
            System.Windows.Forms.Label lblExp)
        {
            lblAff.Text = affordability;
            lblPri.Text = priority.ToString();
            lblRisk.Text = risk;
            lblDec.Text = decision;
            lblExp.Text = explanation;
        }

        // 8. Reset Function
        public void ResetFields(
            System.Windows.Forms.TextBox txtBudget,
            System.Windows.Forms.TextBox txtCost,
            System.Windows.Forms.ComboBox cmbUrgency,
            System.Windows.Forms.TextBox txtImportance,
            System.Windows.Forms.ComboBox cmbRisk,
            System.Windows.Forms.Label lblAff,
            System.Windows.Forms.Label lblPri,
            System.Windows.Forms.Label lblRisk,
            System.Windows.Forms.Label lblDec,
            System.Windows.Forms.Label lblExp)
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();

            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblAff.Text = "";
            lblPri.Text = "";
            lblRisk.Text = "";
            lblDec.Text = "";
            lblExp.Text = "";
        }
    }
}
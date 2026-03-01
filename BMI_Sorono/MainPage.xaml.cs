namespace BMI_Sorono;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(HeightEntry.Text, out double heightInches) &&
            double.TryParse(WeightEntry.Text, out double weightKg) &&
            heightInches > 0 && weightKg > 0)
        {
            double heightMeters = heightInches * 0.0254;
            double bmi = weightKg / (heightMeters * heightMeters);

            string category;

            if (bmi < 18.5)
                category = "Underweight";
            else if (bmi < 25)
                category = "Normal";
            else if (bmi < 30)
                category = "Overweight";
            else
                category = "Obese";

            BmiResultLabel.Text = bmi.ToString("0.0");
            CategoryLabel.Text = category;
        }
        else
        {
            BmiResultLabel.Text = "";
            CategoryLabel.Text = "Enter valid height and weight.";
        }
    }
}
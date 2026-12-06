using System.Globalization;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnOperacionClicked(object? sender, EventArgs e)
        {
            if (sender is not Button boton)
                return;

            if (!IntentarLeerNumero(Num1Entry.Text, out double num1) ||
                !IntentarLeerNumero(Num2Entry.Text, out double num2))
            {
                ResultadoLabel.Text = "Ingresa dos números válidos";
                return;
            }

            if (boton.Text == "÷" && num2 == 0)
            {
                ResultadoLabel.Text = "No se puede dividir entre 0";
                return;
            }

            double resultado = boton.Text switch
            {
                "+" => num1 + num2,
                "-" => num1 - num2,
                "×" => num1 * num2,
                "÷" => num1 / num2,
                _ => 0
            };

            ResultadoLabel.Text = $"Resultado: {resultado}";
        }

        private static bool IntentarLeerNumero(string? texto, out double numero)
        {
            string normalizado = (texto ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out numero);
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalculadoraIMCAppQ22026.ViewModels;

public partial class IMCViewModel : ObservableObject
{
    [ObservableProperty]
    private string peso = "";

    [ObservableProperty]
    private string estatura = "";

    [ObservableProperty]
    private string resultado = "";

    [RelayCommand]
    private void Calcular()
    {
        bool pesoValido = double.TryParse(Peso, out double pesoKg);
        bool estaturaValida = double.TryParse(Estatura, out double estaturaCm);

        if (!pesoValido || !estaturaValida)
        {
            Resultado = "Ingrese valores numéricos válidos.";
            return;
        }

        double estaturaMetros = estaturaCm / 100;

        double imc = pesoKg / (estaturaMetros * estaturaMetros);

        string categoria = "";

        if (imc < 18.5)
            categoria = "Bajo peso";
        else if (imc < 25)
            categoria = "Peso normal";
        else if (imc < 30)
            categoria = "Sobrepeso";
        else
            categoria = "Obesidad";

        Resultado = $"IMC: {imc:F2} - {categoria}";
    }

    [RelayCommand]
    private void Limpiar()
    {
        Peso = "";
        Estatura = "";
        Resultado = "";
    }
}
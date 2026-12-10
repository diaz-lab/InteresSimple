using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string capital = string.Empty;

        [ObservableProperty]

        private string tasa = string.Empty;

        [ObservableProperty]

        private string tiempo = string.Empty;

        [ObservableProperty]
        private string interes = string.Empty;

        [ObservableProperty]
        private string importeTotal = string.Empty;

        [RelayCommand]


        private void Calcular()
        {
            if (decimal.TryParse(Capital, out decimal monto) &&
                    decimal.TryParse(Tasa, out decimal porcentaje) &&
                    decimal.TryParse(Tiempo, out decimal años))
            {
                if (monto <= 0 || porcentaje < 0 || años <= 0)
                {
                    Interes = "Datos invalidos";
                    ImporteTotal = "Datos invalidos";
                    return;
                }

                decimal resultadoInteres =
                    CalculadoraInteresSimple.CalcularInteresDelPeriodo
                    (monto, porcentaje, años);

                decimal resultadoTotal =
                    CalculadoraInteresSimple.CalcularImporteTotalPagado
                    (monto, porcentaje, años);

                Interes = resultadoInteres.ToString("C2");
                ImporteTotal = resultadoTotal.ToString("C2");
            }
            else
            {
                Interes = "Verifica los datos";
                ImporteTotal = "Verifica los datos";
            }

        }

        [RelayCommand]

        private void Lipiar()
        {
            Capital = string.Empty;
            Tasa = string.Empty;
            Tiempo = string.Empty;
            Interes = string.Empty;
            ImporteTotal = string.Empty;
        }
    }
}

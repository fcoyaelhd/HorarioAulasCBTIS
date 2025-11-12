namespace HorarioAulasCBTIS;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Esta función se llama cuando se toca el botón "Ver Horario Semanal"
    private void OnCounterClicked(object sender, EventArgs e)
    {
        // Ejemplo de lógica: cambia el texto del StatusLabel
        StatusLabel.Text = "Cargando datos del horario...";
        // Aquí es donde iría el código para navegar a otra página o cargar datos reales.
    }
}
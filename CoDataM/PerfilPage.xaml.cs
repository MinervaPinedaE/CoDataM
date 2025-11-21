namespace CoDataM;

public partial class PerfilPage : ContentPage
{
	public PerfilPage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatosUsuario();
    }

    private void CargarDatosUsuario()
    {
        if (txtNombre != null) txtNombre.Text = "Jesús René Zamora Ruelas";
        if (txtCorreo != null) txtCorreo.Text = "correo_ejemplo@uts.edu.mx";
    }

    private async void OnCambiarFotoClicked(object sender, System.EventArgs e)
    {
        await DisplayAlert("Foto", "Función por implementar", "OK");
    }

    private async void OnGuardarCambiosClicked(object sender, System.EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre?.Text))
        {
            await DisplayAlert("Error", "Nombre requerido", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(txtNuevaPassword?.Text) && txtNuevaPassword.Text != txtConfirmarPassword?.Text)
        {
            await DisplayAlert("Error", "Contraseñas no coinciden", "OK");
            return;
        }

        await DisplayAlert("Éxito", "Cambios guardados", "OK");
        await Navigation.PopAsync();
    }
}

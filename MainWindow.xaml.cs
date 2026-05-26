using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
namespace WpfIntro;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnGenerar_Click(object sender, RoutedEventArgs e)
    {
        
        string personaje = txtPersonaje.Text;

          ComboBoxItem item =
            (ComboBoxItem)cmbClase.SelectedItem;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
        string clase = item.Content.ToString();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.


        StringBuilder habilidades =
            new StringBuilder();

        if (chkGuitarra.IsChecked == true)
            habilidades.AppendLine("- Guitarra");

        if (chkExplosion.IsChecked == true)
            habilidades.AppendLine("- Explosión");

        if (chkReportear.IsChecked == true)
            habilidades.AppendLine("- Reportear");
            
        switch (clase)
        {
            case "Conejo":
                imgPersonaje.Source =
                    new BitmapImage(
                        new Uri("Images/Bodoque.jpg",
                        UriKind.Relative));

                break;

            case "Mago":
                imgPersonaje.Source =
                    new BitmapImage(
                        new Uri("Images/Maguito.jpg",
                        UriKind.Relative));

                break;

             case "Perro":
                imgPersonaje.Source =
                    new BitmapImage(
                        new Uri("Images/MarioHugo.jpg",
                        UriKind.Relative));

                break;


            default:
                imgPersonaje.Source = new BitmapImage(
                    new Uri("https://i.pinimg.com/736x/8a/cc/fa/8accfa3be42fc88254e47813f60bf524.jpg", 
                    UriKind.Absolute));
                MessageBox.Show("Clase no reconocida. Mostrando imagen por defecto.");
                break;
        }

        txtResultado.Text =

            $"Personaje: {personaje}\n" +

            $"Clase: {clase}\n" +

            $"Habilidades:\n{habilidades}";
    }
}
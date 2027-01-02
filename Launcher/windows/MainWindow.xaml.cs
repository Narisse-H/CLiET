using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using Launcher.functions.tires;
using Launcher.functions;
using System.Xml.Linq;

namespace Launcher;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        options = OptionsTool.Load();
    }

    private OptionsJson options = new();

    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OptionsWindow(object sender, RoutedEventArgs e)
    {
        HomePageDisplay.Visibility = Visibility.Collapsed;
		DownloadPageDisplay.Visibility = Visibility.Collapsed;
        OptionsPageDisplay.Visibility = Visibility.Visible;
	}
    private void HomeWindow(object sender, RoutedEventArgs e)
    {
        HomePageDisplay.Visibility = Visibility.Visible;
        DownloadPageDisplay.Visibility = Visibility.Collapsed;
		OptionsPageDisplay.Visibility = Visibility.Collapsed;
	}
    private void DownloadWindow(object sender, RoutedEventArgs e)
    {
        HomePageDisplay.Visibility = Visibility.Collapsed;
        DownloadPageDisplay.Visibility = Visibility.Visible;
		OptionsPageDisplay.Visibility = Visibility.Collapsed;
	}
    private void DownloadMinecraftPage(object sender, RoutedEventArgs e)
    {
        SelectDownloadTitle.Text = "Minecraft Java Edition";
        FilterButtons.Visibility = Visibility.Visible;
		//MessageBox.Show("MinecraftPage is showed.");
    }
	private void DownloadJavaPage(object sender, RoutedEventArgs e)
	{
		SelectDownloadTitle.Text = "Java Environment";
        FilterButtons.Visibility = Visibility.Collapsed;
	}
	private void DownloadModPage(object sender, RoutedEventArgs e)
	{
		SelectDownloadTitle.Text = "Forge/Fabric & Mods";
        FilterButtons.Visibility = Visibility.Collapsed;
	}
    private void SelectAllVersion(object sender, RoutedEventArgs e)
    {
        //
    }
	private void SelectReleaseVersion(object sender, RoutedEventArgs e)
	{
		//
	}
	private void SelectSnapshotVersion(object sender, RoutedEventArgs e)
	{
		//
	}
    private void SettingFilePath_Input(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            options.BasicPage.OptionsPath = SettingFilePath.Text;
            OptionsTool.Save(options);
            MessageBox.Show("Options is saved.");
        }
    }
	private void LoginWindow(object sender, RoutedEventArgs e)
    {
        var login_window = new Login
        {
            Owner = this
        };
        login_window.Show();
        //MessageBox.Show("OptionsWindow clicked!");
    }
}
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
        init_json = OptionsTool.LoadInit();
        options_json = OptionsTool.LoadOptions(init_json.OptionsPath);
        SettingFilePath.Text = init_json.OptionsPath;
    }

    //OptionsPage
    private bool options_changed = false;
    private InitJson init_json = new();
    private OptionsJson options_json = new();

    private void CloseWindow(object sender, RoutedEventArgs e)
    {
		SaveOptionsFile();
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
		SaveOptionsFile();
		HomePageDisplay.Visibility = Visibility.Visible;
        DownloadPageDisplay.Visibility = Visibility.Collapsed;
		OptionsPageDisplay.Visibility = Visibility.Collapsed;
	}
    private void DownloadWindow(object sender, RoutedEventArgs e)
    {
		SaveOptionsFile();
		HomePageDisplay.Visibility = Visibility.Collapsed;
        DownloadPageDisplay.Visibility = Visibility.Visible;
		OptionsPageDisplay.Visibility = Visibility.Collapsed;
	}
    private void DownloadMinecraftPage(object sender, RoutedEventArgs e)
    {
        SelectDownloadTitle.Text = "Minecraft Java Edition";
        FilterButtons.Visibility = Visibility.Visible;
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

    private void BasicOptionsPage(object sender, RoutedEventArgs e)
    {
        if (BasicOptionsDisplay.Visibility == Visibility.Collapsed)
        {
            SaveOptionsFile();

			BasicOptionsDisplay.Visibility = Visibility.Visible;
            GameOptionsDisplay.Visibility = Visibility.Collapsed;
            JavaOptionsDisplay.Visibility = Visibility.Collapsed;
        }
    }
	private void GameOptionsPage(object sender, RoutedEventArgs e)
	{
		if (GameOptionsDisplay.Visibility == Visibility.Collapsed)
		{
            SaveOptionsFile();
			BasicOptionsDisplay.Visibility = Visibility.Collapsed;
			GameOptionsDisplay.Visibility = Visibility.Visible;
			JavaOptionsDisplay.Visibility = Visibility.Collapsed;
		}
	}
	private void JavaOptionsPage(object sender, RoutedEventArgs e)
	{
		if (JavaOptionsDisplay.Visibility == Visibility.Collapsed)
		{
            SaveOptionsFile();
			BasicOptionsDisplay.Visibility = Visibility.Collapsed;
			GameOptionsDisplay.Visibility = Visibility.Collapsed;
			JavaOptionsDisplay.Visibility = Visibility.Visible;
		}
	}
	private void SettingFilePath_Input(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            init_json.OptionsPath = SettingFilePath.Text;
            OptionsTool.SaveInitJson(init_json);
            options_json = OptionsTool.LoadOptions(init_json.OptionsPath);
            options_changed = true;
        }
    }
    private void SaveOptionsFile()
    {
		if (options_changed)
		{
			OptionsTool.SaveOptions(init_json, options_json);
            options_changed = false;
		}
	}
    private void JavaFilePath_Input(object sender, KeyEventArgs e)
    {
		MessageBox.Show("Debug: Options is saved.");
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
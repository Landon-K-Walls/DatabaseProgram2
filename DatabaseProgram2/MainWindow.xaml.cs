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
using DatabaseProgram2.Stores;
using DatabaseProgram2.ViewModels;

namespace DatabaseProgram2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    MainViewModel mainViewModel;
    private readonly NavigationStore _navigationStore;

    public MainWindow()
    {
        InitializeComponent();
        _navigationStore = new NavigationStore();
        _navigationStore.CurrentViewModel = new SubmitDataViewModel(_navigationStore, CreateListDataViewModel);
        mainViewModel = new MainViewModel(_navigationStore);

        DataContext = mainViewModel;
    }

    private ListDataViewModel CreateListDataViewModel()
    {
        return new ListDataViewModel(_navigationStore, CreateSubmitDataViewModel);
    }

    private SubmitDataViewModel CreateSubmitDataViewModel()
    {
        return new SubmitDataViewModel(_navigationStore, CreateListDataViewModel);
    }
}
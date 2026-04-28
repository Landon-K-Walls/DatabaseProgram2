using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using DatabaseProgram2.Commands;
using DatabaseProgram2.Stores;

namespace DatabaseProgram2.ViewModels
{
    class ListDataViewModel : ViewModelBase
    {
        public ICommand NavigateCommand { get; }
        public ListDataViewModel(NavigationStore navigationStore, Func<SubmitDataViewModel> createSubmitDataViewModel)
        {
            NavigateCommand = new NavigateCommand(createSubmitDataViewModel, navigationStore);
        }
    }
}

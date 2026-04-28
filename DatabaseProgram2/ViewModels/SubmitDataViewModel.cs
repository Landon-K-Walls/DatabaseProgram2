using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseProgram2.Commands;
using DatabaseProgram2.Stores;
using System.Windows.Input;

namespace DatabaseProgram2.ViewModels
{
    class SubmitDataViewModel : ViewModelBase
    {

        private string _name = "";
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                NotifyChanged(nameof(Name));
            }
        }

        public string _data = "";
        public string Data
        {
            get => _data;
            set
            {
                _data = value;
                NotifyChanged(nameof(Data));
            }
        }

        public ICommand SubmitDataCommand { get; }
        public ICommand NavigateCommand { get; }

        public SubmitDataViewModel(NavigationStore _navigationStore, Func<ListDataViewModel> createListViewModel)
        {
            SubmitDataCommand = new SubmitItemCommand(this);
            NavigateCommand = new NavigateCommand(createListViewModel, _navigationStore);
        }
    }
}

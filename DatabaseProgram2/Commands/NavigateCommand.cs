using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using DatabaseProgram2.Stores;
using DatabaseProgram2.ViewModels;

namespace DatabaseProgram2.Commands
{
    class NavigateCommand : CommandBase
    {
        Func<ViewModelBase> _createViewModel;
        NavigationStore _store;
        public NavigateCommand(Func<ViewModelBase> createViewModel, NavigationStore store)
        {
            _createViewModel = createViewModel;
            _store = store;
        }

        public override void Execute(object? parameter)
        {
            Navigate();
        }

        private void Navigate()
        {
            _store.CurrentViewModel = _createViewModel();
        }
    }
}

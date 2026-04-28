using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using DatabaseProgram2.ViewModels;

namespace DatabaseProgram2.Commands
{
    class SubmitItemCommand : CommandBase
    {
        SubmitDataViewModel _viewModel;

        public SubmitItemCommand(SubmitDataViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            MessageBox.Show($"NAME: {_viewModel.Name}\nDATA: {_viewModel.Data}");
        }
    }
}

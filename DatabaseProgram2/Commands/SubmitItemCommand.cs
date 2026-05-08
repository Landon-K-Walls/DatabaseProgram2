using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.SqlClient;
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
            SubmitData(_viewModel.Name, _viewModel.Data);
            MessageBox.Show($"NAME: {_viewModel.Name}\nDATA: {_viewModel.Data}");
        }

        private void SubmitData(string name, string data)
        {
            string connectionString = "Server=DESKTOP-C7LFL3A;Database=FirstDatabase;Integrated Security=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql =
                        "INSERT INTO UserData (Username, Data) VALUES (@name, @data)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@data", data);

                        command.ExecuteNonQuery();
                    }
                }
            } catch (SqlException e)
            {
                MessageBox.Show($"{e.Message}");
            }
        }
    }
}

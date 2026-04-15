using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace SMSWpf.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    public ObservableCollection<EnvironmentVariableViewModel> Variables { get; } = new();

    public MainWindowViewModel()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File($"sms-wpf-app-{DateTime.Now:yyyyMMdd}.log")
            .CreateLogger();

        LoadVariablesFromConfig();
    }

    private void LoadVariablesFromConfig()
    {
        try
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var names = config.GetSection("EnvironmentVariables").Get<List<string>>() ?? new();

            foreach (var name in names)
            {
                var systemValue = Environment.GetEnvironmentVariable(name, Constants.EnvironmentScope);
                var systemComment = Environment.GetEnvironmentVariable(name + Constants.CommentSuffix, Constants.EnvironmentScope);

                Variables.Add(new EnvironmentVariableViewModel
                {
                    Name = name,
                    Value = systemValue ?? string.Empty,
                    Comment = systemComment ?? string.Empty
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Критическая ошибка при загрузке конфигурации");
            MessageBox.Show("Не удалось загрузить appsettings.json");
        }
    }
}
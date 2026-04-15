using Serilog;

namespace SMSWpf.ViewModels
{
    public class EnvironmentVariableViewModel : BaseViewModel
    {
        public string Name { get; init; } = string.Empty;

        private string _value = string.Empty;

        public string Value
        {
            get => _value;
            set
            {
                if (SetProperty(ref _value, value))
                    SaveToSystem();
            }
        }

        private string _comment = string.Empty;

        public string Comment
        {
            get => _comment;
            set
            {
                if (SetProperty(ref _comment, value))
                    SaveToSystem();
            }
        }

        private void SaveToSystem()
        {
            try
            {
                Environment.SetEnvironmentVariable(Name, Value, Constants.EnvironmentScope);
                Environment.SetEnvironmentVariable(Name + Constants.CommentSuffix, Comment, Constants.EnvironmentScope);

                Log.Information("Сохранение: {Name}. Value: {Value}, Comment: {Comment}",
                    Name, Value, Comment);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка сохранения переменной {Name}", Name);
            }
        }
    }
}

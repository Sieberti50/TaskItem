using System.ComponentModel;

namespace TaskItem
{
    public class TaskItem : INotifyPropertyChanged
    {
        private string _text;
        private bool _isCompleted;

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged(nameof(Text));
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                _isCompleted = value;
                OnPropertyChanged(nameof(IsCompleted));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{Text}|{IsCompleted}";
        }

        public static TaskItem Parse(string line)
        {
            var parts = line.Split(new[] { '|' }, 2);
            return new TaskItem
            {
                Text = parts[0],
                IsCompleted = bool.Parse(parts[1])
            };
        }
    }
}
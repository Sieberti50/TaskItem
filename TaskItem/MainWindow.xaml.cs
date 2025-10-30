// MainWindow.xaml.cs
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace TaskItem
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> _tasks;
        private readonly string _filePath = "tasks.txt";

        public MainWindow()
        {
            InitializeComponent();
            _tasks = new ObservableCollection<TaskItem>();
            TaskListBox.ItemsSource = _tasks;
            LoadTasks();
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string text = TaskTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(text))
            {
                _tasks.Add(new TaskItem { Text = text, IsCompleted = false });
                TaskTextBox.Clear();
                SaveTasks();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is TaskItem task)
            {
                _tasks.Remove(task);
                SaveTasks();
            }
        }

        private void SaveTasks()
        {
            try
            {
                var lines = _tasks.ConvertAll(t => t.ToString());
                File.WriteAllLines(_filePath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTasks()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    var lines = File.ReadAllLines(_filePath);
                    foreach (var line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            _tasks.Add(TaskItem.Parse(line));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd odczytu: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            SaveTasks();
            base.OnClosed(e);
        }
    }
}
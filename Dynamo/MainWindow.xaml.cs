using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Dynamo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string m_DynamoFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Dynamo");
        private string m_ProfilesFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Dynamo\\Profiles");

        private Settings Settings;

        private TextMessageBox m_CurrentTextMessageBox;
        private bool m_AutoUpdateRunning = false;

        private ObservableCollection<string> m_Profiles = new ObservableCollection<string>();

        public MainWindow()
        {
            InitializeComponent();

            TryCreateDataFolder();
            LoadProfileNames();
            TryLoadSettings();
        }

        private void CreateProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateSettings();

            if (m_CurrentTextMessageBox == null)
            {
                if (!Directory.Exists(Settings.DeadlockDirectory))
                {
                    MessageBox.Show("Could not find Deadlock game directory");
                    return;
                }

                if (!Directory.Exists(Settings.UserDataDirectory))
                {
                    MessageBox.Show("Could not find User data directory");
                    return;
                }

                m_CurrentTextMessageBox = new TextMessageBox(CreateProfileCallback);

                m_CurrentTextMessageBox.Show();
                m_CurrentTextMessageBox.Focus();
                m_CurrentTextMessageBox.Closed += CloseTextMessageBox;
            }
        }

        private void CloseTextMessageBox(object? sender, EventArgs e)
        {
            m_CurrentTextMessageBox = null;
        }

        private bool CreateProfileCallback()
        {
            if (m_CurrentTextMessageBox != null)
            {
                string newProfileName = m_CurrentTextMessageBox.ProfileNameTxt.Text;
                if (Directory.Exists(Path.Combine(m_ProfilesFolder, newProfileName)))
                {
                    MessageBox.Show("A profile already exists with that name!");
                    return false;
                }

                Directory.CreateDirectory(Path.Combine(m_ProfilesFolder, newProfileName));

                CopyConfigFiles(newProfileName);

                m_Profiles.Add(newProfileName);
                ProfileComboBox.SelectedItem = newProfileName;
                m_CurrentTextMessageBox = null;
            }

            return true;
        }

        private void CopyConfigFiles(string profileName)
        {
            if (!string.IsNullOrEmpty((string)ProfileComboBox.SelectedItem))
            {
                File.Copy($"{Settings.DeadlockDirectory}\\game\\citadel\\gameinfo.gi", $"{m_ProfilesFolder}\\{profileName}\\gameinfo.gi", true);

                CopyDirectory($"{Settings.UserDataDirectory}\\1422450\\remote", $"{m_ProfilesFolder}\\{profileName}\\remote");
                CopyDirectory($"{Settings.UserDataDirectory}\\1422450\\local", $"{m_ProfilesFolder}\\{profileName}\\local");
            }
        }

        private void CopyDirectory(string sourcePath, string destinationPath)
        {
            DirectoryInfo source = new DirectoryInfo(sourcePath);
            DirectoryInfo[] dirs = source.GetDirectories();

            if (!Directory.Exists(destinationPath))
            {
                Directory.CreateDirectory(destinationPath);
            }

            foreach (FileInfo file in source.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationPath, file.Name);
                file.CopyTo(targetFilePath, true);
            }

            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(destinationPath, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir);
            }
        }

        private void TryCreateDataFolder()
        {
            if (!Directory.Exists(m_DynamoFolder))
            {
                Directory.CreateDirectory(m_DynamoFolder);
            }
        }

        private void LoadProfileNames()
        {
            if (!Directory.Exists(m_ProfilesFolder))
            {
                Directory.CreateDirectory(m_ProfilesFolder);
            }

            Directory.GetDirectories(m_ProfilesFolder).ToList().ForEach(x => m_Profiles.Add(Path.GetFileName(x)));
            ProfileComboBox.ItemsSource = m_Profiles;
        }
        
        private void TryLoadSettings()
        {
            if (!File.Exists(Path.Combine(m_DynamoFolder, "Settings.json")))
            {
                File.WriteAllText(Path.Combine(m_DynamoFolder, "Settings.json"), JsonSerializer.Serialize(Settings.DefaultSettings(), new JsonSerializerOptions()
                {
                    WriteIndented = true
                }));
            }

            Settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(Path.Combine(m_DynamoFolder, "Settings.json")));

            DeadlockDirectoryTxt.Text = Settings.DeadlockDirectory;
            UserDataDirectoryTxt.Text = Settings.UserDataDirectory;

            if (!string.IsNullOrEmpty(Settings.SelectedProfile) && ProfileComboBox.ItemsSource.Cast<string>().Where(x => x == Settings.SelectedProfile).Any())
            {
                ProfileComboBox.SelectedItem = Settings.SelectedProfile;
            }
        }

        private void UpdateProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateSettings();

            CopyConfigFiles((string)ProfileComboBox.SelectedItem);

            MessageBox.Show("Profile Updated");
        }

        private void RemoveProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateSettings();

            string selectedProfile = (string)ProfileComboBox.SelectedItem;

            if (!string.IsNullOrEmpty(selectedProfile))
            {
                m_Profiles.Remove(selectedProfile);

                if (ProfileComboBox.Items.Count > 0)
                    ProfileComboBox.SelectedItem = ProfileComboBox.Items.GetItemAt(0);
                else
                    ProfileComboBox.SelectedItem = null;

                Directory.Delete($"{m_ProfilesFolder}\\{selectedProfile}", true);
            }
        }

        private void RenameProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateSettings();

            if (m_CurrentTextMessageBox == null && !string.IsNullOrEmpty((string)ProfileComboBox.SelectedItem))
            {
                m_CurrentTextMessageBox = new TextMessageBox(RenameProfileCallback);

                m_CurrentTextMessageBox.Show();
            }
        }

        private bool RenameProfileCallback()
        {
            if (m_CurrentTextMessageBox != null)
            {
                string currentProfileName = (string)ProfileComboBox.SelectedItem;

                if (!string.IsNullOrEmpty(currentProfileName))
                {

                    string newProfileName = m_CurrentTextMessageBox.ProfileNameTxt.Text;
                    if (Directory.Exists($"{m_ProfilesFolder}\\{newProfileName}"))
                    {
                        MessageBox.Show("A profile already exists with that name!");
                        return false;
                    }

                    Directory.CreateDirectory($"{m_ProfilesFolder}\\{newProfileName}");

                    CopyDirectory($"{m_ProfilesFolder}\\{currentProfileName}", $"{m_ProfilesFolder}\\{newProfileName}");

                    Directory.Delete($"{m_ProfilesFolder}\\{currentProfileName}", true);

                    m_Profiles.Remove(currentProfileName);
                    m_Profiles.Add(newProfileName);

                    ProfileComboBox.SelectedItem = newProfileName;

                    m_CurrentTextMessageBox = null;
                }
            }
            
            return true;
        }

        private void StartGameBtn_Click(object sender, RoutedEventArgs e)
        {
            string currentProflieName = (string)ProfileComboBox.SelectedItem;

            if (!string.IsNullOrEmpty(currentProflieName))
            {
                File.Copy($"{m_ProfilesFolder}\\{currentProflieName}\\gameinfo.gi", $"{Settings.DeadlockDirectory}\\game\\citadel\\gameinfo.gi", true);

                CopyDirectory($"{m_ProfilesFolder}\\{currentProflieName}\\remote", $"{Settings.UserDataDirectory}\\1422450\\remote");
                CopyDirectory($"{m_ProfilesFolder}\\{currentProflieName}\\local", $"{Settings.UserDataDirectory}\\1422450\\local");
            }

            ProcessStartInfo processInfo = new ProcessStartInfo("C:\\Program Files (x86)\\Steam\\steam.exe")
            {
                WorkingDirectory = "C:\\Program Files (x86)\\Steam",
                Arguments = "-applaunch 1422450"
            };

            Process.Start(processInfo);

            if (AutoUpdateChck.IsChecked.Value)
            {
                AutoUpdateStatusLbl.Content = "Waiting to find Deadlock...";

                GameCloseListener();
            }
        }

        private async void GameCloseListener()
        {
            m_AutoUpdateRunning = true;

            await Task.Delay(new TimeSpan(0, 0, 5));

            Process? deadlockProcess = Process.GetProcessesByName("deadlock").FirstOrDefault();
            if (deadlockProcess != null)
            {
                Dispatcher.Invoke(() =>
                {
                    if (AutoUpdateChck.IsChecked.Value)
                    {
                        AutoUpdateStatusLbl.Content = "Found Deadlock, closing the game now will automatically update the selected profile";
                    }
                    else
                    {
                        AutoUpdateStatusLbl.Content = "Auto Update Profile not selected";
                    }
                });

                deadlockProcess.EnableRaisingEvents = true;
                deadlockProcess.Exited += DeadlockClosed;
            }
            else
            {
                await Dispatcher.Invoke(async () =>
                {
                    m_AutoUpdateRunning = false;
                    AutoUpdateStatusLbl.Content = "Could not find Deadlock";
                    await Task.Delay(new TimeSpan(0, 0, 2));

                    if (AutoUpdateChck.IsChecked.Value)
                    {
                        AutoUpdateStatusLbl.Content = "Waiting to start game...";
                    }
                    else
                    {
                        AutoUpdateStatusLbl.Content = "Auto Update Profile not selected";
                    }
                });
            }
        }

        private void DeadlockClosed(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(async () =>
            {
                if (AutoUpdateChck.IsChecked.Value)
                {
                    AutoUpdateStatusLbl.Content = "Automatically updated selected profile";
                    await Task.Delay(new TimeSpan(0, 0, 2));
                    CopyConfigFiles((string)ProfileComboBox.SelectedItem);
                    AutoUpdateStatusLbl.Content = "Waiting to start game...";
                }
                else
                {
                    AutoUpdateStatusLbl.Content = "Auto Update Game Profile unchecked, not updating profile";
                    await Task.Delay(new TimeSpan(0, 0, 2));
                    AutoUpdateStatusLbl.Content = "Auto Update Profile not selected";
                }

                m_AutoUpdateRunning = false;
            });
            
        }

        private void WindowClosed(object sender, EventArgs e)
        {
            UpdateSettings();

            File.WriteAllText(Path.Combine(m_DynamoFolder, "Settings.json"), JsonSerializer.Serialize(Settings, new JsonSerializerOptions()
            {
                WriteIndented = true
            }));
        }

        private void UpdateSettings()
        {
            Settings.DeadlockDirectory = DeadlockDirectoryTxt?.Text;
            Settings.UserDataDirectory = UserDataDirectoryTxt?.Text;
            Settings.SelectedProfile = (string)ProfileComboBox?.SelectedItem;
            Settings.AutoUpdateGameProfile = AutoUpdateChck.IsChecked.Value;
        }

        private void AutoUpdateChck_Checked(object sender, RoutedEventArgs e)
        {
            if (AutoUpdateChck.IsChecked.Value)
            {
                AutoUpdateStatusLbl.Content = "Waiting to start game...";
            }
            else
            {
                if (!m_AutoUpdateRunning)
                {
                    AutoUpdateStatusLbl.Content = "Auto Update Profile not selected";
                }
            }
        }
    }
}
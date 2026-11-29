using System.IO;
using System.Windows;

namespace Dynamo
{
    /// <summary>
    /// Interaction logic for TextMessageBox.xaml
    /// </summary>
    public partial class TextMessageBox : Window
    {
        private Func<bool> m_ResultCallback; 

        public TextMessageBox(Func<bool> resultCallback)
        {
            InitializeComponent();

            m_ResultCallback = resultCallback;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ProfileNameTxt.Text))
            {
                MessageBox.Show("Profile Name is required");
                return;
            }

            ProfileNameTxt.Text = string.Concat(ProfileNameTxt.Text.Split(Path.GetInvalidFileNameChars()));

            if (m_ResultCallback.Invoke())
            {
                this.Close();
            }
        }
    }
}

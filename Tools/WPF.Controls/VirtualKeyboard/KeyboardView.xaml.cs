using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using UserControl = System.Windows.Controls.UserControl;

namespace WPF.CustomControls
{
    /// <summary>
    /// Interaction logic for KeyboardView.xaml
    /// </summary>
    public partial class KeyboardView : UserControl
    {
        public KeyboardView()
        {
            InitializeComponent();
            DataContext = new KeyboardViewModel();
        }

        private void UserControl_IsVisibleChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            if (DataContext == null || ((KeyboardViewModel)DataContext).Model == null) return;

            ((KeyboardViewModel)DataContext).Model.ReleaseKey(Keys.ShiftKey);
            ((KeyboardViewModel)DataContext).Model.ReleaseKey(Keys.LShiftKey);
            ((KeyboardViewModel)DataContext).Model.ReleaseKey(Keys.RShiftKey);
        }

        public void SendKey(Keys key)
        {
            ((KeyboardViewModel)DataContext).Model.SendKey(key);
        }

        private void ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Selector selector = (Selector)sender;
            if (selector != null)
            {
                InputLanguage MyInput = InputLanguage.InstalledInputLanguages[selector.SelectedIndex];
                InputLanguage.CurrentInputLanguage = MyInput;
                //ICommand command = selector.GetValue(CommandProperty) as ICommand;
                //if (command != null)
                //{
                //    command.Execute(selector.SelectedItem);
                //}
            }
        }
    }
}

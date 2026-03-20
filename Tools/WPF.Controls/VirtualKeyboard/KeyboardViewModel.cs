using System.Collections.Generic;
using System.Windows.Forms;

namespace WPF.CustomControls
{
    public class KeyboardViewModel
    {
        public VKeyboard Model { get; set; }
        public DelegateCommand<VKey> PressKeyCommand { get; set; }

        public KeyboardViewModel()
        {
            Model = new VKeyboard();
            PressKeyCommand = new DelegateCommand<VKey>(OnKeyPress);
            ImeName=new List<string>();
            foreach (InputLanguage ime in InputLanguage.InstalledInputLanguages)
            {
                ImeName.Add(ime.LayoutName);
            }
            

        }

        private void OnKeyPress(VKey obj)
        {
            Model.ProcessKey(obj.VirtualKey);
        }

        public InputLanguageCollection ImeAll { get; set; }
        public List<string> ImeName { get; set; }


        
    }
}

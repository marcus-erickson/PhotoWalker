using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public class Helpers
    {
        public static void ApplySkin(Form form)
        {
            form.BackColor = Globals.BackColor_Form;
            form.ForeColor = Globals.ForeColor_Form;

            SetFormControls(form.Controls);
        }

        public static void SetFormControls(Control.ControlCollection controls)
        { 
            foreach (Control control in controls)
            {
                if (control is Button )
                {
                    control.BackColor = Globals.BackColor_Button;
                    control.ForeColor = Globals.ForeColor_Button;
                    ((Button)control).FlatStyle = FlatStyle.Popup;
                }
                else if (control is Label)
                {
                    control.BackColor = Globals.BackColor_Label;
                    control.ForeColor = Globals.ForeColor_Label;
                }
                else if (control is TextBox)
                {
                    control.BackColor = Globals.BackColor_Textbox;
                    control.ForeColor = Globals.ForeColor_Textbox;
                    ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox)
                {
                    control.BackColor = Globals.BackColor_Textbox;
                    control.ForeColor = Globals.ForeColor_Textbox;
                    ((ComboBox)control).FlatStyle = FlatStyle.Popup;
                }
                else if (control is RadioButton)
                {
                    control.BackColor = Globals.BackColor_RadioButton;
                    control.ForeColor = Globals.ForeColor_RadioButton;
                }
                else if (control is CheckBox)
                {
                    control.BackColor = Globals.BackColor_Checkbox;
                    control.ForeColor = Globals.ForeColor_Checkbox;
                }
                else if ( control is ListBox)
                {
                    control.BackColor = Globals.BackColor_ListBox;
                    control.ForeColor = Globals.ForeColor_ListBox;
                    ((ListBox)control).BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ListView)
                {
                    control.BackColor = Globals.BackColor_ListView;
                    control.ForeColor = Globals.ForeColor_ListView;
                }

                if (control.Controls != null && controls.Count > 0)
                {
                    SetFormControls(control.Controls);
                }
            }
        }
    }
}


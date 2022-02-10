using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Convert_XYWH_ValueFromPS_to_Unity
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// 
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            TextBox[] TB = new TextBox[]
            {
                TextBox_PS_X,
                TextBox_PS_Y,
                TextBox_PS_W,
                TextBox_PS_H,
                TextBox_Picture_W,
                TextBox_Picture_H,
            };

            for (int a = 0; a < TB.Length; a++)
            {
                //TB[a].Text = "0";

                TB[a].KeyPress += (Sender, E) =>
                 {
                     if ((int)E.KeyChar < 48 || (int)E.KeyChar > 57)
                         E.Handled = true;
                 };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Calc(object sender, EventArgs e)
        {
            //X
            TextBox_Unity_X.Text = int.Parse(TextBox_PS_X.Text).ToString();
            //Y
            TextBox_Unity_Y.Text = (int.Parse(TextBox_Picture_H.Text) - int.Parse(TextBox_PS_Y.Text) - int.Parse(TextBox_PS_H.Text)).ToString();
            //W
            TextBox_Unity_W.Text = int.Parse(TextBox_PS_W.Text).ToString();
            //H
            TextBox_Unity_H.Text = int.Parse(TextBox_PS_H.Text).ToString();
        }
    }
}

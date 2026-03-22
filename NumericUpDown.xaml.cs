using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Polyhedron_Viewer
{
    /// <summary>
    /// Interaction logic for NumericUpDown.xaml
    /// </summary>
    public partial class NumericUpDown : UserControl
    {
        public double increment = 1;
        public string value_txt { get; set; }
        public double value { get; set; }
        public double bt_Width { get; set; }
        public double font_size { get; set; }
        public NumericUpDown()
        {
            InitializeComponent();
            this.DataContext = this;
            tb_value.Text = "0";
            value = 0;
        }
        public double GetValue()
        {
            Double.TryParse(tb_value.Text, out double value_tmp);
            return value_tmp;
        }
        public void SetValue(string value_tmp)
        {
            tb_value.Text = value_tmp;
        }
        private void btDown_Click(object sender, RoutedEventArgs e)
        {
            Double.TryParse(tb_value.Text, out double value_tmp);
            tb_value.Text = Convert.ToString(value_tmp -= increment);
            value = value_tmp;
        }

        private void btUp_Click(object sender, RoutedEventArgs e)
        {
            Double.TryParse(tb_value.Text, out double value_tmp);
            tb_value.Text = Convert.ToString(value_tmp += increment);
            value = value_tmp;
        }

        private void tb_value_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[\\D]$");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}

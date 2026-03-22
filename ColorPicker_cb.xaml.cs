using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Interaction logic for ColorPicker_cb.xaml
    /// </summary>
    public partial class ColorPicker_cb : UserControl
    {
        static public string[] colors = { "#000000", "#FF0000", "#00FF00", "#0000FF", "#FFFF00", "#00FFFF", "#FF00FF" };
        static public SolidColorBrush[] brushes = new SolidColorBrush[colors.Length];
        public Rectangle[] rectangles = new Rectangle[colors.Length];
        public ColorPicker_cb()
        {
            InitializeComponent();
            this.DataContext = this;
            for (int i = 0; i < brushes.Length; i++)
            {
                brushes[i] = (SolidColorBrush)new BrushConverter().ConvertFrom(colors[i]);

                rectangles[i] = new Rectangle();
                rectangles[i].Stroke = brushes[i];
                rectangles[i].Fill = brushes[i];
                rectangles[i].StrokeThickness = 1;
                rectangles[i].Width = 10;
                rectangles[i].Height = 10;

                cb_color_pick.Items.Add(rectangles[i]);
            }
        }

        public int GetIndex()
        {
            return cb_color_pick.SelectedIndex;
        }
        public void SetIndex(int index)
        {
            cb_color_pick.SelectedIndex = index;
        }
    }
}

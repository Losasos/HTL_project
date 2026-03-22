using Polyhedron_Viewer.data.classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Shell;
using System.Windows.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Polyhedron_Viewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class Vertex
    {
        //public bool empty = true;
        public char name;
        public double x; 
        public double y;
        public double z;
    }
    public class Edge
    {
        public char name;
        public int vertex1;
        public int vertex2;
    }
    public class Shape3D
    {
        public string name;
        public Vertex[] vertex = new Vertex[100];
        public Vertex[] vertex_dynamic = new Vertex[100];
        public Edge[] edge = new Edge[100];
        public int vertex_length = 0;
        public int edge_length = 0;
    }

    public partial class MainWindow : Window
    {
        // objects and structures init
        static public List<string> shape_names = new List<string>();
        static public Shape3D shape = new Shape3D();
        public Line[] points = new Line[shape.vertex.Length];
        public Line[] lines = new Line[shape.edge.Length];
        public TextBlock[] point_names = new TextBlock[shape.vertex.Length];
        public Point mousePosition = new Point();
        public Point mousePosition_new = new Point();
        BackgroundWorker Thread_Animation = new BackgroundWorker();
        BackgroundWorker Thread_Mouse = new BackgroundWorker();
        static public string[] colors = { "#000000", "#FF0000", "#00FF00", "#0000FF", "#FFFF00", "#00FFFF", "#FF00FF" };
        static public SolidColorBrush[] brushes = new SolidColorBrush[colors.Length];
        public Rectangle[] rectangles = new Rectangle[colors.Length];

        // constants and parametrs
        public double zeroX = 240;
        public double zeroY = 240;
        public double scale = 40;
        public const double velocity_constat = 0.001;
        public double velocity_x = 0.001;
        public double velocity_y = 0.001;
        public double velocity_z = 0.001;
        public double point_diameter = 10;
        public double point_name_position = 10;
        public bool points_visibility = false;
        public bool point_names_visibility = false;
        public string default_shape = "!Cube";

        public void Fill_Shape_Object()
        {
            for (int i = 0; i < shape.vertex.Length; i++)
            {
                Vertex tmp = new Vertex();
                Vertex tmp_dynamic = new Vertex();
                shape.vertex[i] = tmp;
                shape.vertex_dynamic[i] = tmp_dynamic;
                //shape.vertex[i].empty = false;
            }
            for (int i = 0; i < shape.edge.Length; i++)
            {
                Edge tmp = new Edge();
                shape.edge[i] = tmp;
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            Fill_Shape_Object();
            SQL_GetSettings();
            SQL_GetShapeList();
            SQL_GetShape(default_shape);
            Init_vertex_dynamic();
            Init_Shape();

            Thread_Animation.WorkerReportsProgress = true;
            Thread_Animation.WorkerSupportsCancellation = true;
            Thread_Animation.DoWork += Animation_Timer;
            Thread_Animation.ProgressChanged += Animation_ProgressChanged;
            Thread_Animation.RunWorkerCompleted += Animation_RunWorkerCompleted;

            Thread_Mouse.WorkerReportsProgress = true;
            Thread_Mouse.WorkerSupportsCancellation = true;
            Thread_Mouse.DoWork += Mouse_Rotation_Timer;
            Thread_Mouse.ProgressChanged += Mouse_Rotation_ProgressChanged;
            Thread_Mouse.RunWorkerCompleted += Mouse_Rotation_RunWorkerCompleted;
        }

        public void SQL_GetSettings()
        {
            List<string[]> requested_data = ConnectSQL("execute GetSettings");

            for (int i = 0; i < brushes.Length; i++)
            {
                brushes[i] = (SolidColorBrush)new BrushConverter().ConvertFrom(colors[i]);
            }
            default_shape = requested_data[0][1];
            cb_color_prime.SetIndex(Int32.Parse(requested_data[0][2]));
            cb_color_second.SetIndex(Int32.Parse(requested_data[0][3]));
            cb_e_color_points.SetIndex(Int32.Parse(requested_data[0][4]));
            cb_v_color_points.SetIndex(Int32.Parse(requested_data[0][4]));
            cb_e_color_name.SetIndex(Int32.Parse(requested_data[0][5]));
            cb_v_color_name.SetIndex(Int32.Parse(requested_data[0][5]));
            cb_color_select.SetIndex(Int32.Parse(requested_data[0][6]));
            cb_points_visibility.IsChecked = Int32.Parse(requested_data[0][7]) == 1;
            cb_point_names_visibility.IsChecked = Int32.Parse(requested_data[0][8]) == 1;
            cb_SelectNames.IsChecked = Int32.Parse(requested_data[0][9]) == 1;
            cb_points_visibility.IsChecked = Int32.Parse(requested_data[0][10]) == 0;
            cb_points_visibility.IsChecked = Int32.Parse(requested_data[0][10]) == 1;
            string[] velocity_setting = requested_data[0][11].Split(',');
            r_speed_x.SetValue(velocity_setting[0]);
            r_speed_y.SetValue(velocity_setting[1]);
            r_speed_z.SetValue(velocity_setting[2]);
        }

        public void SQL_SaveSettings()
        {
            int[] setting_tmp = {0,0,0};
            if (cb_points_visibility.IsChecked == true){setting_tmp[0] = 1;}
            if (cb_points_visibility.IsChecked == true){setting_tmp[1] = 1;}
            if (cb_points_visibility.IsChecked == true){setting_tmp[2] = 1;}
            string velocity_tmp = $"{r_speed_x.GetValue()},{r_speed_y.GetValue()},{r_speed_z.GetValue()}";
            ConnectSQL($"execute SaveSettings {cb_e_shape_select.SelectedValue},{cb_color_prime.GetIndex()}," +
                $"{cb_color_second.GetIndex()},{cb_e_color_points.GetIndex()},{cb_e_color_name.GetIndex()},{cb_color_select.GetIndex()}," +
                $"{setting_tmp[0]},{setting_tmp[1]},{setting_tmp[2]},{velocity_tmp}");
        }

        public void SQL_GetShapeList()
        {
            List<string[]> requested_data = ConnectSQL("execute GetShapeList");
            shape_names.Clear();
            for (int i = 0; i < requested_data.Count(); i++)
            {
                shape_names.Add(requested_data[i][0]);
            }
            cb_v_shape_select.ItemsSource = shape_names;
            cb_e_shape_select.ItemsSource = shape_names;
            cb_v_shape_select.Items.Refresh();
            cb_e_shape_select.Items.Refresh();
        }

        public void SQL_GetShape(string shape_name)
        {
            List<string[]> requested_data = ConnectSQL($"execute GetShape '{shape_name}'");
            string[] raw_vertex = requested_data[0][0].Split(',');
            string[] raw_edges = requested_data[0][1].Split(',');
            int counter = 0;
            for (int i = 0; i < raw_vertex.Length; i += 3)
            {
                shape.vertex[counter].name = (char)(65 + counter);
                shape.vertex[counter].x = double.Parse(raw_vertex[i].Replace('.',','));
                shape.vertex[counter].y = double.Parse(raw_vertex[i + 1].Replace('.', ','));
                shape.vertex[counter].z = double.Parse(raw_vertex[i + 2].Replace('.', ','));
                counter++;
            }
            shape.vertex_length = counter;
            counter = 0;
            for (int i = 0; i < raw_edges.Length; i += 2)
            {
                shape.edge[counter].vertex1 = int.Parse(raw_edges[i]);
                shape.edge[counter].vertex2 = int.Parse(raw_edges[i + 1]);
                counter++;
            }
            shape.edge_length = counter;

            cb_point_remove.Items.Clear();
            cb_vertex1.Items.Clear();
            cb_vertex2.Items.Clear();
            for (int i = 0; i < shape.vertex_length; i++)
            {
                cb_point_remove.Items.Add(shape.vertex[i].name);
                cb_vertex1.Items.Add(shape.vertex[i].name);
                cb_vertex2.Items.Add(shape.vertex[i].name);
            }
            cb_e_shape_select.SelectedValue = shape_name;
            cb_v_shape_select.SelectedValue = shape_name;
        }

        public void Init_Shape()
        {
            Edge_init();
            Points_init();
            Point_names_init();
        }
        public void Init_vertex_dynamic()
        {
            for (int i = 0; i < shape.vertex_length; i++)
            {
                shape.vertex_dynamic[i].x = scale * shape.vertex[i].x;
                shape.vertex_dynamic[i].y = scale * -shape.vertex[i].y;
                shape.vertex_dynamic[i].z = scale * shape.vertex[i].z;
            }
        }
        public void Edge_init()
        {
            int colorindex;
            for (int i = 0; i < shape.edge_length; i++)
            {
                lines[i] = new Line();
                if (i == Get_edge_index_by_points())
                {
                    colorindex = cb_color_select.GetIndex();
                }
                else
                {
                    colorindex = cb_color_prime.GetIndex();
                }
                lines[i].Stroke = brushes[colorindex];
                lines[i].StrokeThickness = 1;
                canvas.Children.Add(lines[i]);
            }
            Rerender_Edge();
        }
        public void Points_init()
        {
            if (points_visibility == false)
            {
                return;
            }
            int colorindex;
            for (int i = 0; i < shape.vertex_length; i++)
            {
                if (i == cb_point_remove.SelectedIndex || i == cb_vertex1.SelectedIndex || i == cb_vertex2.SelectedIndex)
                {
                    colorindex = cb_color_select.GetIndex();
                }
                else
                {
                    colorindex = cb_e_color_points.GetIndex();
                }
                points[i] = new Line();
                points[i].Stroke = brushes[colorindex];
                points[i].StrokeThickness = point_diameter;
                canvas.Children.Add(points[i]);
            }
            Rerender_Points();
        }
        public void Point_names_init()
        {
            if (point_names_visibility == false)
            {
                return;
            }
            for (int i = 0; i < shape.vertex_length; i++)
            {
                point_names[i] = new TextBlock();
                point_names[i].Foreground = brushes[cb_e_color_name.GetIndex()];
                //point_names[i].FontSize = 16;
                point_names[i].Text += shape.vertex[i].name;
                canvas.Children.Add(point_names[i]);
            }
            Rerender_Points_Names();
        }

        public void Point_single_init()
        {
            if (points_visibility == false)
            {
                return;
            }
            double point_diameter_half = point_diameter * 1.414 / 4;
            int i = shape.vertex_length;
            points[i] = new Line();
            points[i].Stroke = brushes[cb_e_color_points.GetIndex()];
            points[i].StrokeThickness = point_diameter;
            points[i].X1 = zeroX + shape.vertex_dynamic[i].x - point_diameter_half;
            points[i].X2 = zeroX + shape.vertex_dynamic[i].x + point_diameter_half;
            points[i].Y1 = zeroY + shape.vertex_dynamic[i].y - point_diameter_half;
            points[i].Y2 = zeroY + shape.vertex_dynamic[i].y + point_diameter_half;
            canvas.Children.Add(points[i]);
        }
        public void Point_names_single_init()
        {
            if (point_names_visibility == false)
            {
                return;
            }
            int i = shape.vertex_length;
            point_names[i] = new TextBlock();
            point_names[i].Foreground = brushes[cb_e_color_name.GetIndex()];
            //point_names[i].FontSize = 16;
            point_names[i].Text += shape.vertex[i].name;
            canvas.Children.Add(point_names[i]);
            Canvas.SetLeft(point_names[i], zeroX + shape.vertex_dynamic[i].x - point_name_position);
            Canvas.SetTop(point_names[i], zeroY + shape.vertex_dynamic[i].y + point_name_position);
        }
        public void Edge_single_init()
        {
            int i = shape.edge_length;
            lines[i] = new Line();
            lines[i].Stroke = brushes[cb_color_prime.GetIndex()];
            lines[i].StrokeThickness = 1;
            lines[i].X1 = zeroX + shape.vertex_dynamic[shape.edge[i].vertex1].x;
            lines[i].X2 = zeroX + shape.vertex_dynamic[shape.edge[i].vertex2].x;
            lines[i].Y1 = zeroY + shape.vertex_dynamic[shape.edge[i].vertex1].y;
            lines[i].Y2 = zeroY + shape.vertex_dynamic[shape.edge[i].vertex2].y;
            canvas.Children.Add(lines[i]);
        }

        void Rerender_Points()
        {
            if (points_visibility == false)
            {
                return;
            }
            double point_diameter_half = point_diameter * 1.414 / 4;
            for (int i = 0; i < shape.vertex_length; i++)
            {
                points[i].X1 = zeroX + shape.vertex_dynamic[i].x - point_diameter_half;
                points[i].X2 = zeroX + shape.vertex_dynamic[i].x + point_diameter_half;
                points[i].Y1 = zeroY + shape.vertex_dynamic[i].y - point_diameter_half;
                points[i].Y2 = zeroY + shape.vertex_dynamic[i].y + point_diameter_half;
            }
        }
        void Rerender_Edge()
        {
            for (int i = 0; i < shape.edge_length; i++)
            {
                lines[i].X1 = zeroX + shape.vertex_dynamic[shape.edge[i].vertex1].x;
                lines[i].X2 = zeroX + shape.vertex_dynamic[shape.edge[i].vertex2].x;
                lines[i].Y1 = zeroY + shape.vertex_dynamic[shape.edge[i].vertex1].y;
                lines[i].Y2 = zeroY + shape.vertex_dynamic[shape.edge[i].vertex2].y;
            }
        }
        void Rerender_Points_Names()
        {
            if (point_names_visibility == false)
            {
                return;
            }
            for (int i = 0; i < shape.vertex_length; i++)
            {
                Canvas.SetLeft(point_names[i], zeroX + shape.vertex_dynamic[i].x - point_name_position - 5);
                Canvas.SetTop(point_names[i], zeroY + shape.vertex_dynamic[i].y + point_name_position - 5);
            }
        }

        public void Recenter()
        {
            zeroX = canvas.Width / 2;
            zeroY = canvas.Height / 2;
        }

        void Animation_Timer(object sender, DoWorkEventArgs e)
        {
            while (Thread_Animation.CancellationPending == false)
            {
                (sender as BackgroundWorker).ReportProgress(0);
                Thread.Sleep(10);
            }
            e.Result = true;
        }
        void Mouse_Rotation_Timer(object sender, DoWorkEventArgs e)
        {
            while (Thread_Mouse.CancellationPending == false)
            {
                (sender as BackgroundWorker).ReportProgress((int)e.Argument);
                Thread.Sleep(10);
            }
            e.Result = true;
        }
        void Animation_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            rotate_Z(velocity_z);
            rotate_X(velocity_x);
            rotate_Y(velocity_y);
            Rerender_Edge();
            Rerender_Points();
            Rerender_Points_Names();
        }
        void Mouse_Rotation_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            mousePosition_new = Mouse.GetPosition(this);
            double y = mousePosition.Y - mousePosition_new.Y;
            double x = mousePosition_new.X - mousePosition.X;
            if (e.ProgressPercentage == 1)
            {
                rotate_X(y * 0.01);
                rotate_Y(x * 0.01);
            }
            else if (e.ProgressPercentage == 2)
            {
                rotate_Z(x * 0.01);
            }
            else if (e.ProgressPercentage == 3)
            {
                zeroX += x;
                zeroY -= y;
            }
            Rerender_Edge();
            Rerender_Points();
            Rerender_Points_Names();
            mousePosition = mousePosition_new;
        }

        void Scale_Shape(double scale_new)
        {
            for (int i = 0; i < shape.vertex_length; i++)
            {
                shape.vertex_dynamic[i].x *= scale_new;
                shape.vertex_dynamic[i].y *= scale_new;
                shape.vertex_dynamic[i].z *= scale_new;
            }
            Rerender_Edge();
            Rerender_Points();
            Rerender_Points_Names();
        }

        void Animation_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

        }
        void Mouse_Rotation_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

        }

        // new_x=x*cos(a)−y*sin(a)
        public void rotate_Z(double angle)
        {
            double sinus = Math.Sin(angle);
            double cosinus = Math.Cos(angle);
            for (int i = 0; i < shape.vertex_length; i++)
            {
                double x = shape.vertex_dynamic[i].x;
                double y = shape.vertex_dynamic[i].y;
                shape.vertex_dynamic[i].x = x * cosinus - y * sinus;
                shape.vertex_dynamic[i].y = y * cosinus + x * sinus;
            }
        }
        public void rotate_X(double angle)
        {
            double sinus = Math.Sin(angle);
            double cosinus = Math.Cos(angle);
            for (int i = 0; i < shape.vertex_length; i++)
            {
                double z = shape.vertex_dynamic[i].z;
                double y = shape.vertex_dynamic[i].y;
                shape.vertex_dynamic[i].z = z * cosinus - y * sinus;
                shape.vertex_dynamic[i].y = y * cosinus + z * sinus;
            }
        }
        public void rotate_Y(double angle)
        {
            double sinus = Math.Sin(angle);
            double cosinus = Math.Cos(angle);
            for (int i = 0; i < shape.vertex_length; i++)
            {
                double x = shape.vertex_dynamic[i].x;
                double z = shape.vertex_dynamic[i].z;
                shape.vertex_dynamic[i].x = x * cosinus - z * sinus;
                shape.vertex_dynamic[i].z = z * cosinus + x * sinus;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            velocity_x = r_speed_x.GetValue() * velocity_constat;
            velocity_y = r_speed_y.GetValue() * velocity_constat;
            velocity_z = r_speed_z.GetValue() * velocity_constat;
            if (Thread_Animation.IsBusy == false)
            {
                Thread_Animation.RunWorkerAsync();
            }
            else
            {
                Thread_Animation.CancelAsync();
            }
        }

        private void canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Thread_Mouse.IsBusy == false)
            {
                mousePosition = Mouse.GetPosition(this);
                Thread_Mouse.RunWorkerAsync(1); // left button
            }
        }
        private void canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Thread_Mouse.CancelAsync();
        }

        private void canvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Thread_Mouse.IsBusy == false)
            {
                mousePosition = Mouse.GetPosition(this);
                Thread_Mouse.RunWorkerAsync(2); // right button
            }
        }

        private void canvas_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            Thread_Mouse.CancelAsync();
        }

        private void canvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            // 0.05 is constant to alter speed
            double tmp = scale + e.Delta * 0.05;
            if (tmp > 0)
            {
                tmp /= scale;
                scale += e.Delta * 0.05;
                Scale_Shape(tmp);
            }
        }

        private void canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Pressed && Thread_Mouse.IsBusy == false)
            {
                mousePosition = Mouse.GetPosition(this);
                Thread_Mouse.RunWorkerAsync(3); // middle button
            }
        }

        private void canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Released)
            {
                Thread_Mouse.CancelAsync();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            shape.name = tb_ShapeName.Text;
        }

        private void bt_vertex_add_Click(object sender, RoutedEventArgs e)
        {
            if (tb_vertex_x.Text == String.Empty || tb_vertex_y.Text == String.Empty || tb_vertex_z.Text == String.Empty)
            {
                MessageBox.Show("All the vertex coordinates values musst have a value, to add a vertex.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Vertex vertex = new Vertex();
            // Free name creation func
            bool nameistaken;
            vertex.name = (char)(65 + shape.vertex_length);
            for (int i = 0; i < shape.vertex_length; i++)
            {
                if (shape.vertex[i].name == (char)(65 + i))
                {
                    continue;
                }
                nameistaken = false;
                for (int j = 0; j < shape.vertex_length; j++)
                {
                    if (shape.vertex[j].name == (char)(65 + i))
                    {
                        nameistaken = true;
                    }
                }
                if (!nameistaken)
                {
                    vertex.name = (char)(65 + i);
                }
            }

            double.TryParse(tb_vertex_x.Text, out vertex.x);
            double.TryParse(tb_vertex_y.Text, out vertex.y);
            double.TryParse(tb_vertex_z.Text, out vertex.z);
            shape.vertex[shape.vertex_length] = vertex;
            cb_vertex1.Items.Add(shape.vertex[shape.vertex_length].name);
            cb_vertex2.Items.Add(shape.vertex[shape.vertex_length].name);
            cb_point_remove.Items.Add(shape.vertex[shape.vertex_length].name);
            Point_single_init();
            Point_names_single_init();
            shape.vertex_length++;
            Init_vertex_dynamic();
            Rerender_Points();
            Rerender_Edge();
            Rerender_Points_Names();
        }

        private void btn_clear_shape_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult tmp = MessageBox.Show("The shape will be lost if not saved.","Warning",MessageBoxButton.YesNo,MessageBoxImage.Warning);
            if(tmp == MessageBoxResult.No)
            {
                return;
            }
            canvas.Children.Clear();
            shape.edge_length = 0;
            shape.vertex_length = 0;
            cb_vertex1.Items.Clear();
            cb_vertex2.Items.Clear();
        }

        private void btn_edge_add_Click(object sender, RoutedEventArgs e)
        {
            if (cb_vertex1.SelectedIndex == cb_vertex2.SelectedIndex)
            {
                MessageBox.Show("You can't create an edge with a single vertex", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (cb_vertex1.SelectedIndex < 0 || cb_vertex2.SelectedIndex < 0)
            {
                MessageBox.Show("Both vertexes should be chosen to create an edge", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            shape.edge[shape.edge_length].vertex1 = cb_vertex1.SelectedIndex;
            shape.edge[shape.edge_length].vertex2 = cb_vertex2.SelectedIndex;
            Edge_single_init();
            shape.edge_length++;
            Rerender_Edge();
        }

        private void cb_points_visibility_Click(object sender, RoutedEventArgs e)
        {
            if (cb_points_visibility.IsChecked == true)
            {
                points_visibility = true;
                Points_init();
            }
            else
            {
                points_visibility = false;
                canvas.Children.Clear();
                Init_Shape();
            }
        }

        private void cb_point_names_visibility_Click(object sender, RoutedEventArgs e)
        {
            if (cb_point_names_visibility.IsChecked == true)
            {
                point_names_visibility = true;
                Point_names_init();
            }
            else
            {
                point_names_visibility = false;
                canvas.Children.Clear();
                Init_Shape();
            }
        }

        private void Tab_menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb_point_names_visibility.IsChecked == false)
            {
                point_names_visibility = false;
            }
            if (cb_points_visibility.IsChecked == false)
            {
                points_visibility = false;
            }
            if (Tab_menu.SelectedIndex == 1)
            {
                points_visibility = true;
                point_names_visibility = true;
                cb_v_color_name.SetIndex(cb_e_color_name.GetIndex());
                cb_v_color_points.SetIndex(cb_e_color_points.GetIndex());
            }
            else if (Tab_menu.SelectedIndex == 0)
            {
                cb_e_color_name.SetIndex(cb_v_color_name.GetIndex());
                cb_e_color_points.SetIndex(cb_v_color_points.GetIndex());
            }
            canvas.Children.Clear();
            Init_Shape();
        }

        private void btn_point_remove_Click(object sender, RoutedEventArgs e)
        {
            if (cb_point_remove.SelectedIndex < 0)
            {
                MessageBox.Show("Vertex sould be selected to remove it.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            for (int i = 0; i < shape.edge_length; i++)
            {
                if (cb_point_remove.SelectedIndex == shape.edge[i].vertex1 || cb_point_remove.SelectedIndex == shape.edge[i].vertex2)
                {
                    MessageBox.Show("Selected vertex has one or more adjacent edges thees should be removed befor deleting the vertex.",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            shape.vertex_length--;
            for (int i = cb_point_remove.SelectedIndex; i < shape.vertex_length; i++)
            {
                shape.vertex[i].name = shape.vertex[i + 1].name;
                shape.vertex[i].x = shape.vertex[i + 1].x;
                shape.vertex[i].y = shape.vertex[i + 1].y;
                shape.vertex[i].z = shape.vertex[i + 1].z;
                //shape.vertex[i] = shape.vertex[i + 1];
            }
            for (int i = 0; i < shape.edge_length; i++)
            {
                if (shape.edge[i].vertex1 > cb_point_remove.SelectedIndex)
                {
                    shape.edge[i].vertex1--;
                }
                if (shape.edge[i].vertex2 > cb_point_remove.SelectedIndex)
                {
                    shape.edge[i].vertex2--;
                }
            }
            //shape.vertex[cb_point_remove.SelectedIndex].empty = true;
            cb_point_remove.Items.Clear();
            cb_vertex1.Items.Clear();
            cb_vertex2.Items.Clear();
            for (int i = 0; i < shape.vertex_length; i++)
            {
                cb_point_remove.Items.Add(shape.vertex[i].name);
                cb_vertex1.Items.Add(shape.vertex[i].name);
                cb_vertex2.Items.Add(shape.vertex[i].name);
            }
            canvas.Children.Clear();
            Init_vertex_dynamic();
            Init_Shape(); 
        }

        private void btn_edge_remove_Click(object sender, RoutedEventArgs e)
        {
            int edge_index = Get_edge_index_by_points();
            if (edge_index < 0)
            {
                MessageBox.Show("Edge does not exist", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            shape.edge_length--;
            for (int i = edge_index; i < shape.edge_length; i++)
            {
                shape.edge[i].vertex1 = shape.edge[i+1].vertex1;
                shape.edge[i].vertex2 = shape.edge[i+1].vertex2;
            }
            canvas.Children.Clear();
            Init_Shape();
        }

        public int Get_edge_index_by_points()
        {
            int edge_index = -1;
            for (int i = 0; i < shape.edge_length; i++)
            {
                if (cb_vertex1.SelectedIndex == shape.edge[i].vertex1 && cb_vertex2.SelectedIndex == shape.edge[i].vertex2)
                {
                    edge_index = i;
                }
                else if (cb_vertex1.SelectedIndex == shape.edge[i].vertex2 && cb_vertex2.SelectedIndex == shape.edge[i].vertex1)
                {
                    edge_index = i;
                }
            }
            return edge_index;
        }

        private void cb_point_remove_DropDownOpened(object sender, EventArgs e)
        {
            cb_vertex1.SelectedIndex = -1;
            cb_vertex2.SelectedIndex = -1;
        }

        private void cb_vertex1_DropDownOpened(object sender, EventArgs e)
        {
            cb_point_remove.SelectedIndex = -1;
        }

        private void cb_vertex2_DropDownOpened(object sender, EventArgs e)
        {
            cb_point_remove.SelectedIndex = -1;
        }

        private void cb_v_shape_select_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cb_e_shape_select.SelectedValue = cb_v_shape_select.SelectedValue;
            if (cb_e_shape_select.SelectedIndex != -1)
            {
                SQL_GetShape(cb_v_shape_select.SelectedValue.ToString());
            }
            Init_vertex_dynamic();
            Init_Shape();
        }

        private void cb_e_shape_select_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cb_v_shape_select.SelectedValue = cb_e_shape_select.SelectedValue;
            if (cb_e_shape_select.SelectedIndex != -1)
            {
                SQL_GetShape(cb_e_shape_select.SelectedValue.ToString());
            }
            Init_vertex_dynamic();
            Init_Shape();
        }

        private void btn_SaveToDB_Click(object sender, RoutedEventArgs e)
        {
            if (tb_ShapeName.Text == string.Empty)
            {
                MessageBox.Show("Shape Name can't be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            for (int i = 0; i < shape_names.Count; i++)
            {
                if (tb_ShapeName.Text == shape_names[i])
                {
                    MessageBox.Show("Shape named this way already exists.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            SQL_SaveShape();
            MessageBox.Show("The shape was successfully saved to the database.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void SQL_SaveShape()
        {
            string vertex_string = string.Empty;
            for (int i = 0; i < shape.vertex_length; i++)
            {
                vertex_string += shape.vertex[i].x + ",";
                vertex_string += shape.vertex[i].y + ",";
                vertex_string += shape.vertex[i].z + ",";
            }
            vertex_string = vertex_string.Substring(0, vertex_string.Length - 1);
            string edge_string = string.Empty;
            for (int i = 0; i < shape.edge_length; i++)
            {
                edge_string += shape.edge[i].vertex1 + ",";
                edge_string += shape.edge[i].vertex2 + ",";
            }
            edge_string = edge_string.Substring(0, edge_string.Length - 1);
            ConnectSQL($"execute SaveShape '{tb_ShapeName.Text}', '{vertex_string}', '{edge_string}'");
            SQL_GetShapeList();
        }

        private void btn_DeleteFromDB_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult tmp = MessageBox.Show($"Are you sure you want to delete '{cb_e_shape_select.SelectedValue}' from the database the shape will be lost permanently.",
                    "Warning", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (tmp == MessageBoxResult.No)
            {
                return;
            }
            SQL_DeleteShape();
            cb_e_shape_select.SelectedIndex = -1;
            MessageBox.Show("The shape was successfully deleted from the database.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void SQL_DeleteShape()
        {
            ConnectSQL($"execute DeleteShape '{cb_e_shape_select.SelectedValue}'");
            SQL_GetShapeList();
        }

        // SQL========================================================================================================
        static List<string[]> ConnectSQL(string inputQuery)
        {
            string dbName = "PolyhedronDB";
            string connectionstring = @"Data Source=IBUDKO\SQLEXPRESS;" +
                "Trusted_Connection=yes;" +
                $"database={dbName};" +
                "connection timeout=10";
            List<string[]> requested_data = new List<string[]>();
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand(inputQuery, connection))
                {
                    try
                    {
                        // Open sql connection
                        command.Connection.Open();

                        // Execute command and read data
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    string[] data = new string[reader.FieldCount];
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        data[i] = reader.GetValue(i).ToString();
                                    }
                                    requested_data.Add(data);
                                }
                            }
                        }
                    }
                    catch (SqlException exc)
                    {
                        StringBuilder errorMessages = new StringBuilder();
                        for (int i = 0; i < exc.Errors.Count; i++)
                        {
                            errorMessages.Append("Index #" + i + "\n" +
                                "Message: " + exc.Errors[i].Message + "\n" +
                                "LineNUmber: " + exc.Errors[i].LineNumber + "\n" +
                                "Source: " + exc.Errors[i].Source + "\n" +
                                "Procedure: " + exc.Errors[i].Procedure + "\n");
                        }
                        Console.WriteLine("SQLexeption: " + errorMessages.ToString());
                    }
                    catch (Exception exc)
                    {
                        Console.WriteLine("Exeption: " + exc.Message);
                    }
                }
            }
            return requested_data;
        }

        void DataWindow_Closing(object sender, CancelEventArgs e)
        {
            SQL_SaveSettings();
            MessageBoxResult tmp = MessageBox.Show("Are you sure you want close the window? Unsaved shape will be lost permanently.",
                    "Warning", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (tmp == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
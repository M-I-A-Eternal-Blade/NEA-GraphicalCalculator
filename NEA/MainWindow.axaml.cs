using Avalonia.Controls;
using Avalonia.Interactivity; // Required for RoutedEventArgs
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries; // Required for PointF
using SkiaSharp;
using System.Collections.ObjectModel; // Required for ObservableCollection
using System.Drawing; // Required for PointF
using LiveChartsCore.Kernel;

namespace NEA
{
    public partial class MainWindow : Window
    {
        // Collections for series and axes
        public ObservableCollection<ISeries> Series { get; set; }
        public ObservableCollection<LiveChartsCore.SkiaSharpView.Axis> XAxis { get; set; }
        public ObservableCollection<LiveChartsCore.SkiaSharpView.Axis> YAxis { get; set; }

        // Field to hold the parser. We'll create it once.
        private readonly ExpressionParser _parser;
        
        public MainWindow()
        {
            InitializeComponent();            

            // Ensure the XAML file is correctly linked
            // Ensure the XAML file is correctly linked
            _parser = new();
    
            // Simplified collection initializations
            Series = new() { };
            XAxis = new() 
            {
                new()
                {
                    MinLimit = -10,
                    MaxLimit = 10
                }
            };
            YAxis = new() 
            {
                new()
                {
                    MinLimit = -10,
                    MaxLimit = 10
                }
            };

            // Set the DataContext so the chart can find the properties
            this.DataContext = this;

                // Configure LiveCharts to map PointF
                LiveCharts.Configure(config =>
                {
                    config.HasMap<PointF>((point, mapper) =>
                    {
                        return new Coordinate(point.X, point.Y);
                    });
                });

                // Setup UI logic for graph type selection
                var graphTypeBox = this.FindControl<ComboBox>("GraphTypeBox");
                var equationLabel = this.FindControl<TextBlock>("EquationLabel");
                var equationBoxY = this.FindControl<TextBox>("EquationBoxY");
                if (graphTypeBox != null && equationLabel != null && equationBoxY != null)
                {
                    graphTypeBox.SelectionChanged += (s, e) =>
                    {
                        switch (graphTypeBox.SelectedIndex)
                        {
                            case 0: // Polar
                                equationLabel.Text = "r =";
                                equationBoxY.IsVisible = false;
                                break;
                            case 1: // Parametric
                                equationLabel.Text = "x(t) =";
                                equationBoxY.IsVisible = true;
                                break;
                            case 2: // Cartesian
                                equationLabel.Text = "y =";
                                equationBoxY.IsVisible = false;
                                break;
                        }
                    };
                }
        }

        // This method is called when the "Plot" button is clicked
        public void PlotButton_Click(object sender, RoutedEventArgs e)
        {
            var graphTypeBox = this.FindControl<ComboBox>("GraphTypeBox");
            var equationBox = this.FindControl<TextBox>("EquationBox");
            var equationBoxY = this.FindControl<TextBox>("EquationBoxY");
            try
            {
                int selectedIndex = graphTypeBox?.SelectedIndex ?? 0;
                string eqX = equationBox?.Text ?? string.Empty;
                string eqY = equationBoxY?.Text ?? string.Empty;

                // Update axis limits
                UpdateAxisLimits();

                switch (selectedIndex)
                {
                    case 0: // Polar
                        PlotPolar(eqX);
                        break;
                    case 1: // Parametric
                        PlotParametric(eqX, eqY);
                        break;
                    case 2: // Cartesian
                        PlotCartesian(eqX);
                        break;
                }
            }
            catch (Exception ex)
            {
                Series.Clear();
                Console.WriteLine(ex.Message);
            }
        }

        // Plot polar graph
        private void PlotPolar(string infix)
        {
            string[] rpn = ExpressionParser.InfixToRPN(infix);
            IMathFunction func = new ParsedFunction(rpn, _parser);
            PolarPointGenerator gen = new PolarPointGenerator(func);
            var points = gen.GeneratePoints(func, 360, 0, 2 * Math.PI);

            var lineSeries = new LineSeries<PointF>
            {
                Values = points,
                Fill = null,
                GeometryFill = null,
                GeometryStroke = null,
                Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 2 }
            };
            Series.Clear();
            Series.Add(lineSeries);
        }

        // Plot parametric graph
        private void PlotParametric(string infixX, string infixY)
        {
            string[] rpnX = ExpressionParser.InfixToRPN(infixX);
            string[] rpnY = ExpressionParser.InfixToRPN(infixY);
            ParametricPointGenerator gen = new ParametricPointGenerator(rpnX, rpnY, _parser);
            var points = gen.GeneratePointsForParametric(0, 2 * Math.PI, 360);

            var lineSeries = new LineSeries<PointF>
            {
                Values = points,
                Fill = null,
                GeometryFill = null,
                GeometryStroke = null,
                Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 2 }
            };
            Series.Clear();
            Series.Add(lineSeries);
        }

        // Update axis limits from UI controls
        private void UpdateAxisLimits()
        {
            try
            {
                var xMin = double.Parse(this.FindControl<TextBox>("XMinBox")?.Text ?? "-10");
                var xMax = double.Parse(this.FindControl<TextBox>("XMaxBox")?.Text ?? "10");
                var yMin = double.Parse(this.FindControl<TextBox>("YMinBox")?.Text ?? "-10");
                var yMax = double.Parse(this.FindControl<TextBox>("YMaxBox")?.Text ?? "10");

                if (XAxis.Count > 0) XAxis[0].MinLimit = xMin;
                if (XAxis.Count > 0) XAxis[0].MaxLimit = xMax;
                if (YAxis.Count > 0) YAxis[0].MinLimit = yMin;
                if (YAxis.Count > 0) YAxis[0].MaxLimit = yMax;
            }
            catch (Exception ex)
            {
                // If parsing fails, use default values
                if (XAxis.Count > 0)
                {
                    XAxis[0].MinLimit = -10;
                    XAxis[0].MaxLimit = 10;
                }
                if (YAxis.Count > 0)
                {
                    YAxis[0].MinLimit = -10;
                    YAxis[0].MaxLimit = 10;
                }
                Console.WriteLine($"Error setting axis limits: {ex.Message}");
            }
        }

        // Plot cartesian graph
        private void PlotCartesian(string infix)
        {
            string[] rpn = ExpressionParser.InfixToRPN(infix);
            IMathFunction func = new ParsedFunction(rpn, _parser);
            var points = new List<PointF>();
            
            // Get axis ranges from UI
            var xMin = double.Parse(this.FindControl<TextBox>("XMinBox")?.Text ?? "-10");
            var xMax = double.Parse(this.FindControl<TextBox>("XMaxBox")?.Text ?? "10");
            var numPoints = 200; // Number of points to plot
            var step = (xMax - xMin) / numPoints;
            
            for (double x = xMin; x <= xMax; x += step)
            {
                float y = (float)func.Evaluate(x);
                points.Add(new PointF((float)x, y));
            }
            var lineSeries = new LineSeries<PointF>
            {
                Values = points,
                Fill = null,
                GeometryFill = null,
                GeometryStroke = null,
                Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 }
            };
            Series.Clear();
            Series.Add(lineSeries);
        }
    }
}
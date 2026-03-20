
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace WPF.CustomControls
{
	public class DazzleButtonHorizontal : Button
	{
		public static readonly DependencyProperty MyMoverBrushProperty;
		public static readonly DependencyProperty MyEnterBrushProperty;
		public Brush MyMoverBrush
		{
			get
			{
				return base.GetValue(DazzleButtonHorizontal.MyMoverBrushProperty) as Brush;
			}
			set
			{
				base.SetValue(DazzleButtonHorizontal.MyMoverBrushProperty, value);
			}
		}
		public Brush MyEnterBrush
		{
			get
			{
				return base.GetValue(DazzleButtonHorizontal.MyEnterBrushProperty) as Brush;
			}
			set
			{
				base.SetValue(DazzleButtonHorizontal.MyEnterBrushProperty, value);
			}
		}
		static DazzleButtonHorizontal()
		{
            DazzleButtonHorizontal.MyMoverBrushProperty = DependencyProperty.Register("MyMoverBrush", typeof(Brush), typeof(DazzleButtonHorizontal), new PropertyMetadata(null));
            DazzleButtonHorizontal.MyEnterBrushProperty = DependencyProperty.Register("MyEnterBrush", typeof(Brush), typeof(DazzleButtonHorizontal), new PropertyMetadata(null));
            FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DazzleButtonHorizontal), new FrameworkPropertyMetadata(typeof(DazzleButtonHorizontal)));
		}
        public DazzleButtonHorizontal()
		{
			base.Content = "";
			base.Background = Brushes.Orange;
		}
	}
}

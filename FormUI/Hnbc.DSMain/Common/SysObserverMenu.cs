using System.Text;
using System.Windows.Markup;
using System.Windows.Controls;
namespace Hnbc.DSMain
{
    public class SysObserverMenu
    {
        /// <summary>
        /// 常量命名空间
        /// </summary>
        public const string NamespaceXMLNS = "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"   xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"";
        public static Button CreateButtonTool(string imgName)
        {
            string stringbtn =
             "<Button " + NamespaceXMLNS + " Height=\"118\" FontWeight =\"Bold\" FontSize =\"15\" Cursor=\"Hand\"  Background=\"Transparent\"    Foreground=\"White\"  Width=\"90\">"
                   + " <Button.Template>"
                        + " <ControlTemplate TargetType=\"Button\">"
                          + "   <Border x:Name=\"Chrome\" BorderBrush=\"{TemplateBinding BorderBrush}\"  Background=\"{TemplateBinding  Button.Background}\" SnapsToDevicePixels=\"true\">"
                              + "   <Grid>"
                                 + "    <Image x:Name=\"image\" Stretch=\"Fill\" VerticalAlignment=\"Bottom\" HorizontalAlignment=\"Center\" Margin=\"0,0,0,15\" Height=\"90\" Width=\"90\" Source=\"/Hnbc.DSMain;component/Resources/Img/" + imgName + "\" />"
                                  + "   <ContentPresenter HorizontalAlignment=\"{TemplateBinding HorizontalContentAlignment}\" Margin=\"{TemplateBinding Padding}\" RecognizesAccessKey=\"True\" SnapsToDevicePixels=\"{TemplateBinding SnapsToDevicePixels}\" VerticalAlignment=\"Bottom\"/>"
                                + " </Grid>"
                            + " </Border>"
                            + " <ControlTemplate.Triggers>"
                            + "     <Trigger Property=\"IsEnabled\" Value=\"false\">"
                            + "         <Setter Property=\"Foreground\" Value=\"#ADADAD\"/>"
                            + "     </Trigger>"
                            + "     <Trigger Property=\"IsMouseOver\" Value=\"true\">"
                            + "     <Setter TargetName=\"image\" Property=\"Height\" Value=\"95\" />"
                            + "     <Setter TargetName=\"image\" Property=\"Width\" Value=\"95\" />"
                            + "     </Trigger>"
                            + "</ControlTemplate.Triggers>"
                        + "  </ControlTemplate>"
                   + "  </Button.Template>"
               + "  </Button>";
            return XamlReader.Parse(stringbtn) as Button;
        }
        public static Button CreateButtonHome(string imageName, string text)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" <Button  " + NamespaceXMLNS + "  FontSize=\"15\" FontWeight=\"Bold\" Cursor=\"Hand\" HorizontalAlignment=\"Right\"   Foreground=\"Black\" Width=\"475\" Margin=\"2,2,2,2\"   Height=\"300\" >");
            sb.Append("                  <Button.Template>");
            sb.Append("                   <ControlTemplate>");
            sb.Append("                      <Border   BorderThickness=\"1\" Width=\"470\" Height=\"295\"  CornerRadius=\"20,20,20,20\" Name=\"PART_Background\">");
            sb.Append("                       <Border.Background>");
            sb.Append("                         <LinearGradientBrush EndPoint=\"1,1\" StartPoint=\"1,0\">");
            sb.Append("                           <GradientStop Offset=\"2\" Color=\"#87CEFA\"/>");
            sb.Append("                         <GradientStop Offset=\"0.1\" Color=\"#63B8FF\"/>");
            sb.Append("                        <GradientStop Offset=\"1\" Color=\"#87CEFA\"/>");
            sb.Append("                   </LinearGradientBrush>");
            sb.Append("              </Border.Background>");
            sb.Append("             <StackPanel  Orientation=\"Horizontal\"  HorizontalAlignment=\"Left\" >");
            sb.AppendFormat("                <Image Source=\"/Hnbc.Tools.SrtImgResoures;component/Images/Home/{0}.png\" Width=\"150\" Height=\"150\" ></Image>", imageName);
            sb.AppendFormat("               <Label Content=\"{0}\" ToolTip=\"{0}\"  FontSize=\"40\" Foreground=\"Black\" VerticalAlignment=\"Center\"></Label>", text);
            sb.Append("           </StackPanel>");
            sb.Append("      </Border>");
            sb.Append("      <ControlTemplate.Triggers>");
            sb.Append("         <Trigger Property=\"IsMouseOver\" Value=\"true\">");
            sb.Append("            <Setter TargetName=\"PART_Background\" Property=\"Background\" Value=\"#5CACEE\" />");
            sb.Append("       </Trigger>");
            sb.Append("   </ControlTemplate.Triggers>");
            sb.Append("  </ControlTemplate>");
            sb.Append("  </Button.Template>");
            sb.Append("  </Button>");
            return XamlReader.Parse(sb.ToString()) as Button; ;
        }
    }
}

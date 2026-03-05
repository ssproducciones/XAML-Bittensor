// Test to verify the XAML files are well-formed
using System;
using System.IO;
using System.Xml;

class Program
{
    static int Main(string[] args)
    {
        var files = new[] {
            "./src/MainDemo.Wpf/Home.xaml",
            "./src/MainDemo.Wpf/ColorZones.xaml",
            "./src/MainDemo.Wpf/NavigationRail.xaml",
            "./src/MaterialDesign3.Demo.Wpf/Home.xaml",
            "./src/MaterialDesign3.Demo.Wpf/ColorZones.xaml",
            "./src/MainDemo.Wpf/PopupBox.xaml",
            "./src/MaterialDesignThemes.Wpf/Themes/MaterialDesignTheme.RichTextBox.xaml"
        };

        int errors = 0;
        foreach (var file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"MISSING: {file}");
                errors++;
                continue;
            }

            try
            {
                var content = File.ReadAllText(file);
                // Quick check - just verify file is readable XML
                var reader = XmlReader.Create(new StringReader(content));
                while (reader.Read()) { }
                
                Console.WriteLine($"OK: {file}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in {file}: {ex.Message}");
                errors++;
            }
        }

        Console.WriteLine($"\nTotal errors: {errors}");
        return errors > 0 ? 1 : 0;
    }
}
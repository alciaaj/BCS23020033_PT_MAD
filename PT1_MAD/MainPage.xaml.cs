using System.Collections.ObjectModel;
using Microsoft.Maui.Controls; // You might need this reference for ContentPage

namespace PT1_MAD; // IMPORTANT: Must match your project name

public partial class MainPage : ContentPage
{
    public ObservableCollection<ArtWork> Artworks { get; set; }

    public MainPage()
    {
        InitializeComponent();

        // Data for the Gallery (using your filenames)
        Artworks = new ObservableCollection<ArtWork>
        {
            new ArtWork { Title = "Cafe Terrace at Night", Price = "$1,920,000", ImageName = "drawseven.jpeg" },
            new ArtWork { Title = "Peach Tree in Blossom", Price = "$950,000", ImageName = "drawfive.jpeg" },
            new ArtWork { Title = "Starry Night", Price = "$100,000,000", ImageName = "drawtwo.jpeg" },
            new ArtWork { Title = "Wheat Field", Price = "$80,000,000", ImageName = "drawfour.jpeg" }
        };

        BindingContext = this;
    }
}

// Fixed ArtWork class to remove C# warnings
public class ArtWork
{
    public string? Title { get; set; }
    public string? Price { get; set; }
    public string? ImageName { get; set; }
}
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CasinoApp.TagHelpers;

[HtmlTargetElement("game-result")]
public class GameResultTagHelper : TagHelper
{
    public double Multiplier { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span"; // Zamień <game-result> na <span>
        
        if (Multiplier > 0)
        {
            output.Attributes.SetAttribute("class", "badge bg-success");
            output.Content.SetContent("WYGRANA");
        }
        else
        {
            output.Attributes.SetAttribute("class", "badge bg-danger");
            output.Content.SetContent("PRZEGRANA");
        }
    }
}
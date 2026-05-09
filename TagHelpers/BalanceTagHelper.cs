using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CasinoApp.TagHelpers;

[HtmlTargetElement("div", Attributes = "balance")] //działa na tagu <div balance="...">
public class BalanceTagHelper : TagHelper
{
    public decimal Balance { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.SetAttribute("class", "badge " + (Balance > 1000 ? "bg-success" : "bg-warning"));
        output.Content.SetContent($"Stan konta: {Balance:C}");
    }
}
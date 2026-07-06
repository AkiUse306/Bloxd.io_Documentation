using Microsoft.AspNetCore.Mvc.RazorPages;
using website.Services;

namespace website.Pages.Docs;

public class IndexModel : PageModel
{
    private readonly DocumentationProvider _documentationProvider;

    public IndexModel(DocumentationProvider documentationProvider)
    {
        _documentationProvider = documentationProvider;
    }

    public IReadOnlyList<DocSection> DocSections { get; private set; } = Array.Empty<DocSection>();
    public string? RootIndexHtml { get; private set; }

    public void OnGet(string? section)
    {
        var sections = _documentationProvider.GetSections();
        if (!string.IsNullOrWhiteSpace(section))
        {
            DocSections = sections.Where(s => string.Equals(s.Name, section, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        else
        {
            DocSections = sections;
        }

        RootIndexHtml = _documentationProvider.GetRootIndexHtml();
    }
}

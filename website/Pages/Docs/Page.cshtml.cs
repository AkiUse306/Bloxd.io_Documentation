using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using website.Services;

namespace website.Pages.Docs;

public class DocPageModel : PageModel
{
    private readonly DocumentationProvider _documentationProvider;

    public DocPageModel(DocumentationProvider documentationProvider)
    {
        _documentationProvider = documentationProvider;
    }

    [BindProperty(SupportsGet = true)]
    public string Slug { get; set; } = string.Empty;

    public DocPage? DocPage { get; private set; }
    public string? PageHtml { get; private set; }
    public IReadOnlyList<DocSection> DocSections { get; private set; } = Array.Empty<DocSection>();

    public IActionResult OnGet()
    {
        DocSections = _documentationProvider.GetSections();
        DocPage = _documentationProvider.GetPageBySlug(Slug ?? string.Empty);
        if (DocPage == null)
        {
            return PageNotFound();
        }

        PageHtml = _documentationProvider.ToHtml(System.IO.File.ReadAllText(DocPage.FilePath));
        return Page();
    }

    private IActionResult PageNotFound()
    {
        DocPage = null;
        PageHtml = null;
        return Page();
    }
}

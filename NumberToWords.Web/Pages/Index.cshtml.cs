using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NumberToWords.Core;

namespace NumberToWords.Web.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string? Input { get; set; }

        public string Output { get; private set; } = "";
        public string Error { get; private set; } = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            try
            {
                Error = "";
                Output = "";

                if (string.IsNullOrWhiteSpace(Input))
                {
                    Error = "Please enter a value.";
                    return;
                }

                Output = MoneyToWordsConverter.Convert(Input.Trim());
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}

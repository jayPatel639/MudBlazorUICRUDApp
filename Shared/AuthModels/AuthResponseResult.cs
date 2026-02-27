namespace MudBlazorUICRUDApp.Shared.AuthModels
{
    public class AuthResponseResult
    {
        public bool Successful { get; set; }
        public IEnumerable<string> Errors { get; set; }
    }
}

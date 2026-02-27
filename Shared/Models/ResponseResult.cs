namespace MudBlazorUICRUDApp.Shared.Models
{
    public class ResponseResult
    {
        public bool Successful { get; set; }
        public IEnumerable<string> Errors { get; set; }
    }
}

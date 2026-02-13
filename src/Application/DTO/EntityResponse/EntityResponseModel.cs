namespace Naava.Application.DTO.EntityResponse
{
    public record EntityResponseModel
    {
        public APIResponse.APIResponse? APIResponse { get; set; }

        public object? Entity { get; set; }
        public object? EntityResponse { get; set; }


    }
}

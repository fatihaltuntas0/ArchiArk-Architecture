namespace ArchiArk.WebUI.DTOs.Base
{
    // Shared contract for Create/Update DTOs that have an image upload field.
    // File comes from the form (it is not sent to the API); ImageUrl is filled in after the S3 upload.
    public interface IImageUpload
    {
        string ImageUrl { get; set; }
        IFormFile File { get; set; }
    }
}

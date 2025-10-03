using System.ComponentModel.DataAnnotations;

namespace test.AllServices.CommonServices.Application.Contracts.Validators
{
    public class AllowedExtensions : ValidationAttribute
    {
        public string[] extensions;
        public string enErrorMessage;
        public string faErrorMessage;
        public string lang = "fa-IR";
        //public AllowedExtensions ( string enErrorMessage ,string faErrorMessage) 
        //{
        //    this.enErrorMessage = enErrorMessage;
        //    this.faErrorMessage = faErrorMessage;
        //}

        protected override ValidationResult IsValid(
        object value, ValidationContext validationContext)
        {

            if (value is List<IFormFile>)
            {
                var files = value as List<IFormFile>;
                if (files[0] != null)
                {
                    foreach (var file in files)
                    {
                        var extension = Path.GetExtension(file.FileName);
                        if (!extensions.Contains(extension.ToLower()))
                        {
                            return new ValidationResult(GetErrorMessage());
                        }
                    }

                }
            }
            else
            {
                var file = value as IFormFile;
                if (file != null)
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (!extensions.Contains(extension.ToLower()))
                    {
                        return new ValidationResult(GetErrorMessage());
                    }
                }
            }

            return ValidationResult.Success;
        }

        public string GetErrorMessage()
        {
            if (lang == "en")
            {
                return enErrorMessage;
            }
            return faErrorMessage;
        }
    }
}
